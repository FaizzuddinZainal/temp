using ECert.Helpers;
using ECert.Models;
using Scriban;
using System.Net.Mail;
using System.Text;

namespace ECert.Services
{
    public class EmailService(
        DbService db,
        PdfService pdfService,
        IConfiguration configuration,
        ILogger<EmailService> logger,
        LogService logService)
    {
        private readonly List<string> uatEmail = [.. configuration.GetSection("EmailSettings:UatEmail").Get<string[]>()];

        public async Task Extract()
        {
            var parameter = new { };
            var result = await db.QueryFirstOrDefault<dynamic>("EmailQueue_GetEmails_InsertECert", parameter);

            if (result != null)
            {
                var message = $"ECertRenewalInserted: {result.ECertRenewalInserted}, " +
                    $"ECertMaturityInserted: {result.ECertMaturityInserted}, " +
                    $"EmailQueueInserted: {result.EmailQueueInserted}, " +
                    $"SourceDeleted: {result.SourceDeleted}";
                logger.LogInformation(message);
                logService.WriteToFile(message, "Extract");
            }
        }

        public async Task Send()
        {
            int count1 = await ProcessEmailQueues("AP");
            int count2 = await ProcessEmailQueues("AR");
            int count3 = await ProcessEmailQueues("AM");

            if (count1 != 0 || count2 != 0 || count3 != 0)
            {
                var action = "to send";

                if (configuration["EmailSettings:Send"] == "Y")
                    action = "sent";

                var message = $"Placement {action}: {count1}, " +
                $"Renewal {action}: {count2}, " +
                $"Maturity {action}: {count3}";
                logger.LogInformation(message);
                logService.WriteToFile(message, "Send");
            }
        }

        public async Task<int> ProcessEmailQueues(string emailType)
        {
            int count = 0;
            var queues = await GetEmailQueues(emailType);

            if (configuration["EmailSettings:Send"] == "Y")
            {
                if (queues != null)
                {
                    foreach (var queue in queues)
                    {
                        try
                        {
                            await EmailAction(data: queue, delete: true);
                        }
                        catch (Exception)
                        {
                            //skip to next email queue
                        }
                    }
                    count = queues.Count();
                }
            }
            return count;
        }

        private async Task<IEnumerable<Email>> GetEmailQueues(string emailType)
        {
            var parameter = new { EmailType = emailType };
            var allResults = await db.Query<Email>("EmailQueue_GetEmailAndAccountData", parameter);
            return allResults;
        }

        public async Task EmailAction(Email data, bool delete = false)
        {
            if (!string.IsNullOrEmpty(data.EmailAddress))
            {
                string templatePath;
                string emailType;

                (emailType, templatePath) = data.EmailType switch
                {
                    "AP" => ("Placement", configuration["EmailSettings:Templates:EmailTemplatePlacement"] ?? string.Empty),
                    "AR" => ("Renewal", configuration["EmailSettings:Templates:EmailTemplateRenewal"] ?? string.Empty),
                    "AM" => ("Maturity", configuration["EmailSettings:Templates:EmailTemplateMaturity"] ?? string.Empty),
                    _ => throw new Exception("Invalid email type")
                };

                var products = await GetProducts(data);
                var body = await GetBody(templatePath, data, products);

                byte[] pdfBytes = [];
                if (!data.EmailType.Equals("AM"))
                {
                    pdfBytes = pdfService.GeneratePDF(data);
                }

                var env = configuration["EmailSettings:Env"] ?? string.Empty;

                string subject = StringHelper.BuildSubject(env, emailType, data.ProductCategory, products);

                if (!StringHelper.IsValidEmail(data.EmailAddress ?? string.Empty))
                {
                    string errorMessage = $"[{data.RefNo}] Email address format is invalid: {data.EmailAddress}, skipping...";
                    logger.LogInformation(errorMessage);
                    logService.WriteToFile(errorMessage, "Send");
                }
                else
                {
                    if (env.StartsWith("UAT", StringComparison.OrdinalIgnoreCase) && !uatEmail.Any(e => string.Equals(data.EmailAddress, e, StringComparison.OrdinalIgnoreCase)))
                    {
                        string errorMessage = $"[{data.RefNo}] Email is not whitelisted: {data.EmailAddress}, skipping...";
                        logger.LogInformation(errorMessage);
                        logService.WriteToFile(errorMessage, "Send");

                        //update the status without sending email
                        await UpdateStatusEmail(
                            refNo: data.RefNo,
                            recipientEmail: data.EmailAddress,
                            pdfBytes: pdfBytes,
                            errorCode: string.Empty,
                            errorDescription: "Skip - Email not whitelisted",
                            isDeleteFromQueue: delete ? 1 : 0
                        );

                        throw new Exception($"Email is not whitelisted: {data.EmailAddress}");
                    }
                    else
                    {
                        await SendEmail(
                            subject: subject,
                            toAddress: data.EmailAddress,
                            body: body,
                            fileBytes: pdfBytes,
                            fileName: pdfService.GetFileName(data)
                        );

                        string message = $"Email sent successfully to {data.EmailAddress}";
                        logger.LogInformation(message);
                        logService.WriteToFile(message, "Send");

                        await UpdateStatusEmail(
                            refNo: data.RefNo,
                            recipientEmail: data.EmailAddress,
                            pdfBytes: pdfBytes,
                            errorCode: string.Empty,
                            errorDescription: string.Empty,
                            isDeleteFromQueue: delete ? 1 : 0
                        );
                    }
                }
            }
        }

        private async Task<List<Product>> GetProducts(Email data)
        {
            if (data.EmailType.Equals("AM"))
            {
                var parameter = new
                {
                    data.RefNo,
                    data.EmailAddress,
                    data.MaturityDate
                };
                var raw = await db.Query<dynamic>("EmailQueue_GetEmailAndAccountDataMaturity", parameter);

                var products = raw
                    .GroupBy(x => (string)StringHelper.RemapToBaseCategory(x.ProductCategory))
                    .Select(g => new Product
                    {
                        Productcategory = StringHelper.RemapToBaseCategory(g.Key),
                        Accountnumber = g.Select(x => (string)StringHelper.MaskAccountNumber(x.AccountNumber)).ToList()
                    })
                    .ToList();
                return products;
            }
            return [];
        }

        private static async Task<string> GetBody(string templatePath, Email data, List<Product>? products)
        {
            var templateContent = await File.ReadAllTextAsync(templatePath);
            var template = Template.Parse(templateContent);

            string htmlBody = string.Empty;

            if (!string.IsNullOrEmpty(data.EmailType) && data.EmailType.Equals("AM"))
            {
                var finalData = new EmailDataMaturity
                {
                    Maturitydate = StringHelper.FormatDate(data.MaturityDate ?? string.Empty),
                    Products = products
                };
                htmlBody = template.Render(finalData);
            }
            else
            {
                var finalData = new EmailDataPlacementRenewal
                {
                    Productcategory = StringHelper.RemapToBaseCategory(data.ProductCategory)
                };
                htmlBody = template.Render(finalData);
            }
            return htmlBody;
        }

        private async Task SendEmail(
            string subject,
            string toAddress,
            string body,
            byte[] fileBytes,
            string fileName
        )
        {
            try
            {
                using var mail = new MailMessage();
                string senderEmail = configuration["EmailSettings:SenderEmail"] ?? string.Empty;
                string displayName = configuration["EmailSettings:DisplayName"] ?? string.Empty;
                string host = string.Empty;
                string port = string.Empty;

                if (configuration["EmailSettings:AWS"] == "Y")
                {
                    mail.From = new MailAddress(senderEmail, displayName, System.Text.Encoding.UTF8);
                    host = configuration["EmailSettings:AWS_SMTP_Host"] ?? string.Empty;
                    port = configuration["EmailSettings:AWS_SMTP_Port"] ?? string.Empty;
                }
                else
                {
                    mail.From = new MailAddress(displayName + " <" + senderEmail + ">");
                    host = configuration["EmailSettings:SMTP_Host"] ?? string.Empty;
                    port = configuration["EmailSettings:SMTP_Port"] ?? string.Empty;
                }

                mail.To.Add(toAddress);

                // Add BCC if configured
                string bccAddress = configuration["EmailSettings:BCC"] ?? string.Empty;
                if (!string.IsNullOrEmpty(bccAddress))
                {
                    mail.Bcc.Add(bccAddress);
                }

                mail.Subject = subject;
                mail.Body = body;
                mail.IsBodyHtml = true;

                Attachment? attachment = null;
                MemoryStream? attachmentStream = null;

                if (fileBytes.Length > 0)
                {
                    byte[] attachmentData = fileBytes;
                    attachmentStream = new MemoryStream(attachmentData);
                    attachment = new Attachment(attachmentStream, fileName);
                    attachment.ContentType = new System.Net.Mime.ContentType("application/pdf");
                    mail.Attachments.Add(attachment);
                }

                try
                {
                    using var smtpClient = new SmtpClient(host);
                    smtpClient.Port = int.Parse(port);
                    smtpClient.Timeout = 10000; // 10 seconds

                    if (configuration["EmailSettings:AWS"] == "Y")
                    {
                        smtpClient.Credentials = new System.Net.NetworkCredential(
                            configuration["EmailSettings:AWS_SMTP_ID"],
                            configuration["EmailSettings:AWS_SMTP_PWD"]
                        );

                        smtpClient.EnableSsl = true;
                        smtpClient.DeliveryMethod = SmtpDeliveryMethod.Network;
                        mail.BodyEncoding = Encoding.Default;
                    }

                    await smtpClient.SendMailAsync(mail);
                }
                catch (SmtpException smtpEx)
                {
                    string message = $"SMTP Error: {smtpEx.Message}";
                    logger.LogInformation(message);
                    logService.WriteToFile(message, "Send");
                    throw;
                }
                catch (Exception ex)
                {
                    string message = $"General Error: {ex.Message}";
                    logger.LogInformation(message);
                    logService.WriteToFile(message, "Send");
                    throw;
                }
                finally
                {
                    if (attachment != null)
                    {
                        attachment.Dispose();
                    }
                    if (attachmentStream != null)
                    {
                        attachmentStream.Dispose();
                    }
                }
            }
            catch (Exception ex)
            {
                string message = $"Message={ex.Message}, InnerException={ex.InnerException}, StackTrace={ex.StackTrace}";
                logger.LogInformation(message);
                logService.WriteToFile(message, "Send");
                throw;
            }
        }

        private async Task<int> UpdateStatusEmail(
            Guid? refNo,
            string recipientEmail,
            byte[] pdfBytes,
            string errorCode,
            string errorDescription,
            int isDeleteFromQueue)
        {
            var parameter = new
            {
                RefNo = refNo,
                RecipientEmail = recipientEmail,
                PdfByte = Convert.ToBase64String(pdfBytes),
                ErrorCode = errorCode,
                ErrorDescription = errorDescription,
                IsDeleteFromQueue = isDeleteFromQueue
            };
            var rows = await db.QueryFirstOrDefault<int>("EmailQueue_Update", parameter);
            return rows;
        }
    }
}
