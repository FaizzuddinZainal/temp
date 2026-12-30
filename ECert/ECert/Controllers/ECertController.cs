using ECert.Helpers;
using ECert.Models;
using ECert.Services;
using Microsoft.AspNetCore.Mvc;
using System.Text.Json;

namespace ECert.Controllers
{
    [ApiController]
    [Route("ecert")]
    public class EcertController(
        EmailService emailService,
        PdfService pdfService,
        IConfiguration configuration,
        LogService logService) : ControllerBase
    {
        [HttpPost("send")]
        public async Task<IActionResult> SendEcert(ECertSendRequest request)
        {
            if (configuration["LogSettings:Log"] == "Y")
                logService.WriteToFile($"SendEcert at {DateTime.Now}: Request: {JsonSerializer.Serialize(request)}", "Api");

            var validationResult = ValidateRequest(
                action: "EMAIL",
                request: request,
                email: request.EmailAddress);

            if (!validationResult.IsValid)
            {
                return BadRequest(new { message = validationResult.ErrorMessage });
            }
            else
            {
                try
                {
                    var data = MapToEmail(request, request.EmailAddress);
                    await emailService.EmailAction(data, delete: false);
                    return Ok(new { message = $"Email sent to {request.EmailAddress}" });
                }
                catch (Exception ex)
                {
                    string message = $"SendEcert exception: {ex.Message}";
                    logService.WriteToFile(message, "Api");
                    return StatusCode(500, new { message });
                }
            }
        }

        [HttpPost("pdf")]
        public IActionResult GeneratePDF(ECertRequest request)
        {
            if (configuration["LogSettings:Log"] == "Y")
                logService.WriteToFile($"GeneratePDF at {DateTime.Now}: Request: {JsonSerializer.Serialize(request)}", "Api");

            var validationResult = ValidateRequest(
              action: "PDF",
              request: request);

            if (!validationResult.IsValid)
            {
                return BadRequest(new { message = validationResult.ErrorMessage });
            }
            else
            {
                try
                {
                    var data = MapToEmail(request);
                    byte[] pdfBytes = pdfService.GeneratePDF(data, true);

                    return Ok(new
                    {
                        FileName = pdfService.GetFileName(data),
                        Base64 = Convert.ToBase64String(pdfBytes),
                    });
                }
                catch (Exception ex)
                {
                    string message = $"GeneratePDF exception: {ex.Message}";
                    logService.WriteToFile(message, "Api");
                    return StatusCode(500, new { message });
                }
            }
        }

        // Helper to validate input
        private (bool IsValid, string? ErrorMessage) ValidateRequest(string action, ECertRequest request, string? email = "")
        {
            if (action.Equals("EMAIL") && !StringHelper.IsValidEmail(email ?? string.Empty))
                return (false, "Email address format is invalid");

            if (string.IsNullOrEmpty(request.ShortName))
                return (false, "Short name is required");

            if (string.IsNullOrEmpty(request.IdNumber))
                return (false, "ID number is required");

            if (string.IsNullOrEmpty(request.ProductCategory))
                return (false, "Product category is required");

            if (StringHelper.Duration(request.Tenure).Equals("N/A"))
                return (false, "Tenure format is invalid");

            return (true, null);
        }

        // Helper to map request to Email
        private static Email MapToEmail(dynamic request, string email = "")
        {
            return new Email()
            {
                EmailType = request.EmailType,
                EmailAddress = email,
                PlacementDate = request.PlacementDate,
                RenewalDate = request.RenewalDate,
                CertNumber = request.CertificateNumber,
                CustomerName1Primary = request.CustomerName1Primary,
                CustomerName2Joint = request.CustomerName2Joint,
                CustomerName3Joint = request.CustomerName3Joint,
                CustomerName4Joint = request.CustomerName4Joint,
                ProductCategory = request.ProductCategory,
                AccountNumber = request.AccountNumber,
                AccountGroup = request.AccountGroup,
                PrincipalAmount = request.PrincipalAmount,
                Tenure = request.Tenure,
                MaturityDate = request.MaturityDate,
                ProfitRate = request.ProfitRate,
                ProfitDisposition = request.ProfitDisposition,
                CreditToAccount = request.CreditToAccount,
                ProfitAmount = request.ProfitAmount,
                CustomerShortName = request.ShortName,
                IdNumber = request.IdNumber,
                CBSExtractionDate = request.ExtractDate,
                CBSExtractionTime = request.ExtractTime,
                UserId = request.UserId
            };
        }
    }
}
