using ECert.Helpers;
using ECert.Models;
using MigraDoc.DocumentObjectModel;
using MigraDoc.DocumentObjectModel.Shapes;
using MigraDoc.DocumentObjectModel.Tables;
using MigraDoc.Rendering;
using PdfSharp.Drawing;
using PdfSharp.Pdf;
using PdfSharp.Pdf.Security;

namespace ECert.Services
{
    public class PdfService
    {
        private readonly IConfiguration _configuration;

        public PdfService(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public byte[] GeneratePDF(Email data, bool? isFromAPI = false)
        {
            /* SAMPLE PDF LAYOUT
             * =======================================================================================================================
             *         
             *                              BANK ISLAM
             *              (Company Registration No. 198301002944 (98127-X))         
             *          
             *                            E-CERTIFICATE
             *                      CONFIDENTIAL & PRIVATE USE
             *          
             *          
             *          _______________________________________________________________________
             *          | Placement Date                            |  Friday, 01 January 2024 |
             *          | Renewal Date                              |  N/A                     |
             *          | Certificate No.                           |  N/A                     |
             *          | Customer Name                             |  Nursyamimi Binti Daud   |
             *          | Product Category                          |  Term Deposit-i Tawarruq |
             *          | Account Number                            |  12038400008056          |
             *          | Account Group                             |  12720240000010          |
             *          | Principle Amount/ Investment Amount       |  RM10,000.00             |
             *          | Tenure                                    |  1 Month                 |
             *          | Maturity Date                             |  01 February 2024        |
             *          | Profit Rate/ Expected Profit Rate         |  1.60%                   |
             *          | Profit Disposition                        |  D - Transfer            |
             *          | Credit to Account                         |  12038019034349          |
             *          | Profit Amount (for TDT/ TDTS)             |  RM13.59                 |
             *          |______________________________________________________________________|
             *
             *
             *       Disclaimer:
             *       1. The maturity reminder will be sent to customer for tenure 1 month and above only.
             *       2. If no withdrawal/redemption is made on the Maturity Date,the Customer is regarded to have agreed to renew 
             *          it with the same tenure and profit distribution automatically.
             *       3. If the maturity date falls on a public/state holiday, withdrawal/auto renewal will be processed on the next
             *          business day.
             *       4. Customer’s Profit Amount (for Wafiyah) is computed based on the expected profit rate agreed upon at placement 
             *          and is subject to the applicable Terms & Conditions of the product.
             *       
             *       
             *       
             *       
             *       
             *       
             *       
             *          Wafiyah Investment Account is not protected by PIDM
             *      Term Deposit -I (Tawarruq) is protected by PIDM up to RM250,000 for each depositor
             *          This is computer generated document and does not require signatures.
             *          Date/Time
             *          User ID Number
             * =======================================================================================================================
             */

            /* 
             * ==============
             * CONFIGURATION
             * ==============
             */
            if (String.IsNullOrEmpty(data.CustomerShortName))
            {
                throw new Exception("Missing short name for account: " + data.AccountNumber);
            }

            string password = GeneratePassword(data.CustomerShortName ?? string.Empty, data.IdNumber ?? string.Empty);

            //Create document
            var document = new MigraDoc.DocumentObjectModel.Document();
            Section section = document.AddSection();
            section.PageSetup.PageFormat = PageFormat.A4;
            section.PageSetup.TopMargin = 30;
            section.PageSetup.LeftMargin = 47;
            section.PageSetup.RightMargin = 47;

            // Style 1
            Style fontTitle = document.Styles.AddStyle("FontTitle", "Normal");
            fontTitle.Font.Name = "Arial";
            fontTitle.Font.Size = 12;
            fontTitle.Font.Bold = true;

            // Style 2
            Style fontMedium = document.Styles.AddStyle("FontMedium", "Normal");
            fontMedium.Font.Name = "Arial";
            fontMedium.Font.Size = 10;

            // Style 3
            Style fontMediumBold = document.Styles.AddStyle("FontMediumBold", "FontMedium");
            fontMediumBold.Font.Bold = true;

            // Style 4
            Style fontMediumBoldWhite = document.Styles.AddStyle("FontMediumBoldWhite", "FontMedium");
            fontMediumBoldWhite.Font.Bold = true;
            fontMediumBoldWhite.Font.Color = Colors.White;

            // Style 5
            Style fontMediumBoldBlue = document.Styles.AddStyle("FontMediumBoldBlue", "FontMedium");
            fontMediumBoldBlue.Font.Bold = true;
            fontMediumBoldBlue.Font.Color = new Color(75, 147, 215);

            // Small Size
            // ==========
            // Style 6
            Style fontSmall = document.Styles.AddStyle("FontSmall", "Normal");
            fontSmall.Font.Name = "Arial";
            fontSmall.Font.Size = 8;

            // Style 7
            Style fontSmallBoldRed = document.Styles.AddStyle("FontSmallBoldRed", "Normal");
            fontSmallBoldRed.Font.Bold = true;
            fontSmallBoldRed.Font.Color = Colors.Red;

            /* 
             * ==============
             * HEADER SECTION 
             * ==============
             */

            var header = section.Headers.Primary;

            TextFrame tf = header.AddTextFrame();
            tf.Width = Unit.FromCentimeter(5);
            tf.Height = Unit.FromCentimeter(1);
            tf.RelativeHorizontal = RelativeHorizontal.Margin;
            tf.RelativeVertical = RelativeVertical.Page;
            tf.Top = "0.5cm";
            tf.Left = ShapePosition.Right;

            Paragraph p = tf.AddParagraph("CONFIDENTIAL");
            p.Format.Font.Bold = true;
            p.Format.Font.Size = 9;
            p.Format.Alignment = ParagraphAlignment.Right;

            // Title
            // ==========
            string logoPath = _configuration["EmailSettings:Images:LogoPath"] ?? string.Empty;
            if (!File.Exists(logoPath))
            {
                throw new FileNotFoundException($"Logo file not found at {logoPath}");
            }

            MigraDoc.DocumentObjectModel.Shapes.Image logo = section.AddImage(logoPath ?? string.Empty);
            logo.LockAspectRatio = true;
            logo.Width = "5cm";

            // Center the image
            logo.Left = ShapePosition.Center;
            logo.RelativeHorizontal = RelativeHorizontal.Margin;

            Paragraph companyRegNo = section.AddParagraph();
            Paragraph title = section.AddParagraph();
            Paragraph confidential = section.AddParagraph();

            companyRegNo.Format.Alignment = ParagraphAlignment.Center;
            title.Format.Alignment = ParagraphAlignment.Center;
            confidential.Format.Alignment = ParagraphAlignment.Center;

            companyRegNo.Format.SpaceBefore = "0.1cm";
            companyRegNo.AddFormattedText("(Company Registration No. 198301002944 (98127-X))", "FontSmall");
            companyRegNo.Format.SpaceAfter = "0.8cm";

            title.AddFormattedText("E-CERTIFICATE", "FontTitle");
            title.Format.SpaceAfter = "0.1cm";

            confidential.AddFormattedText("CONFIDENTIAL & PRIVATE USE ONLY", "FontSmallBoldRed");
            confidential.Format.SpaceAfter = "1.0cm";

            /* 
             * ============== 
             * TABLE SECTION 
             * ==============
             */

            var table = section.AddTable();
            table.Rows.Alignment = RowAlignment.Center; //Centered table
            table.Borders.Width = 0.8;
            table.Borders.Color = Colors.Black;

            table.AddColumn("6cm");
            table.AddColumn("7cm");

            //Helper
            void AddRow(string label, string value)
            {
                Row row = table.AddRow();
                row.Height = "0.7cm";
                row.HeightRule = RowHeightRule.AtLeast; // row will grow if content is bigger

                var labelColumn = row.Cells[0].AddParagraph();
                row.Cells[0].Shading.Color = new Color(192, 0, 0); //Add background dark red color
                labelColumn.AddFormattedText(label, "FontMediumBoldWhite");

                var valueColumn = row.Cells[1].AddParagraph();
                valueColumn.AddFormattedText(value, "FontMedium");
            }

            AddRow("Placement Date", StringHelper.LongDate(data.PlacementDate));                   // Friday, 01 January 2024
            AddRow("Renewal Date", StringHelper.LongDate(data.RenewalDate));                       // N/A
            AddRow("Certificate No.", StringHelper.CertAndAccountNumber(data.CertNumber));         // N/A

            //handle customer name up to 4 names
            List<string> nameList = [StringHelper.Name(data.CustomerName1Primary)];

            if (!string.IsNullOrWhiteSpace(data.CustomerName2Joint))
                nameList.Add(StringHelper.Name(data.CustomerName2Joint));

            if (!string.IsNullOrWhiteSpace(data.CustomerName3Joint))
                nameList.Add(StringHelper.Name(data.CustomerName3Joint));

            if (!string.IsNullOrWhiteSpace(data.CustomerName4Joint))
                nameList.Add(StringHelper.Name(data.CustomerName4Joint));

            string customerNames = string.Join("\n", nameList);

            AddRow("Customer Name", customerNames);                                                // Nursyamimi Binti Daud
            AddRow("Product Category", StringHelper.RemapToBaseCategory(data.ProductCategory));    // Term Deposit-i Tawarruq
            AddRow("Account Number", StringHelper.CertAndAccountNumber(data.AccountNumber));       // 12038400008056
            AddRow("Account Group", StringHelper.CertAndAccountNumber(data.AccountGroup));         // 12720240000010      
            AddRow("Principal/ Investment Amount", StringHelper.Money(data.PrincipalAmount));      // RM10,000.00
            AddRow("Tenure", StringHelper.Duration(data.Tenure));                                  // 1 Month
            AddRow("Maturity Date", StringHelper.ShortDate(data.MaturityDate));                    // 01 February 2024
            AddRow("Profit Rate/ Expected Profit Rate", StringHelper.Percent(data.ProfitRate));    // 1.60%
            AddRow("Profit Disposition", StringHelper.Value(data.ProfitDisposition));              // D - Transfer
            AddRow("Credit to Account", StringHelper.CertAndAccountNumber(data.CreditToAccount));  // 12038019034349
            AddRow("Profit Amount (for TDT/ TDTS)", StringHelper.ProfitAmount(data.ProfitAmount)); // RM13.59

            /* 
             * ============== 
             * FOOTER SECTION 
             * ==============
             */

            Paragraph disclaimer = section.AddParagraph();
            disclaimer.Format.SpaceBefore = "1cm";
            disclaimer.AddFormattedText("Disclaimer:", "FontMediumBold");
            disclaimer.Format.LeftIndent = "0.7cm";

            var table2 = section.AddTable();
            table2.Rows.Alignment = RowAlignment.Center; //Centered table
            table2.Borders.Visible = false;
            table2.Format.LeftIndent = "0.5cm";

            // Columns
            table2.AddColumn("0.8cm");   // number column
            table2.AddColumn("15cm");  // text column

            //Helper
            void AddNumberedRow(Table table2, int number, string text)
            {
                var row = table2.AddRow();

                var c1 = row.Cells[0].AddParagraph();
                c1.AddFormattedText($"{number}.", "FontMediumBold");

                var c2 = row.Cells[1].AddParagraph();
                c2.AddFormattedText(text, "FontMediumBold");
                c2.Format.Alignment = ParagraphAlignment.Justify;
                c2.Format.LineSpacingRule = LineSpacingRule.Multiple;
                c2.Format.LineSpacing = 1.1;
            }

            AddNumberedRow(table2, 1, "The maturity reminder will be sent to customer for tenure 1 month and above only.");
            AddNumberedRow(table2, 2, "If no withdrawal/redemption is made on the Maturity Date, the Customer is regarded to have agreed to renew it with the same tenure and profit distribution automatically.");
            AddNumberedRow(table2, 3, "If the maturity date falls on a public/state holiday, withdrawal/auto renewal will be processed on the next business day.");
            AddNumberedRow(table2, 4, "Customer's Profit Amount (for Wafiyah) is computed based on the expected profit rate agreed upon at placement and is subject to the applicable Terms & Conditions of the product.");

            Paragraph footer = section.AddParagraph();

            footer.Format.SpaceBefore = "1.0cm";
            footer.Format.Alignment = ParagraphAlignment.Center;
            footer.Format.LineSpacingRule = LineSpacingRule.Multiple;
            footer.Format.LineSpacing = 1.1;

            footer.AddFormattedText("\nWafiyah Investment Account is not protected by PIDM", "FontMediumBold");
            footer.AddFormattedText("\nTerm Deposit-i (Tawarruq) is protected by PIDM up to RM250,000 for each depositor", "FontMediumBold");

            string datetime = string.Empty;
            string extractDate = string.Empty;
            string extractTime = string.Empty;

            if (!string.IsNullOrEmpty(data.CBSExtractionDate))
            {
                extractDate = StringHelper.FormatDateToDDMMMMYYYY(data.CBSExtractionDate);
                datetime = extractDate;
            }
            if (!string.IsNullOrEmpty(data.CBSExtractionTime))
            {
                extractTime = StringHelper.FormatTime(data.CBSExtractionTime);
                datetime = !string.IsNullOrEmpty(datetime) ? $"{datetime}, {extractTime}" : $"{extractTime}";
            }

            // Create a centered block underneath
            Table tableFooter = section.AddTable();
            tableFooter.Borders.Visible = false;
            tableFooter.AddColumn("3cm");
            tableFooter.AddColumn("13cm");

            Row row1 = tableFooter.AddRow();

            var p1 = row1.Cells[1].AddParagraph();
            p1.Format.SpaceBefore = 0;
            p1.Format.SpaceAfter = 0.5;
            p1.AddFormattedText("This is computer generated document and does not require signatures.", "FontMediumBold");

            if (!string.IsNullOrEmpty(datetime))
            {
                Row row2 = tableFooter.AddRow();

                var p2 = row2.Cells[1].AddParagraph();
                p2.Format.SpaceBefore = 0;
                p2.Format.SpaceAfter = 0;
                p2.AddFormattedText($"{datetime}", "FontSmall");
            }

            if (!string.IsNullOrEmpty(data.UserId))
            {
                Row row3 = tableFooter.AddRow();

                var p3 = row3.Cells[1].AddParagraph();
                p3.Format.SpaceBefore = 0;
                p3.Format.SpaceAfter = 0;
                p3.AddFormattedText($"{data.UserId}", "FontSmall");
            }

            //Start Render
            PdfDocumentRenderer pdfRenderer = new()
            {
                Document = document
            };
            pdfRenderer.RenderDocument();

            // Watermark
            // ==========
            foreach (PdfPage page in pdfRenderer.PdfDocument.Pages)
            {
                using (XGraphics gfx = XGraphics.FromPdfPage(page, XGraphicsPdfPageOptions.Prepend))
                {
                    XFont font = new XFont("Arial", 20, XFontStyleEx.Bold);
                    XBrush brush = new XSolidBrush(XColor.FromArgb(140, 200, 200, 200));

                    gfx.TranslateTransform(page.Width / 2, page.Height / 2);
                    gfx.RotateTransform(-45);

                    gfx.DrawString(
                        "CONFIDENTIAL",
                        font,
                        brush,
                        new XPoint(0, 0),
                        XStringFormats.Center
                    );
                }
            }

            PdfDocument pdfDoc = pdfRenderer.PdfDocument;

            if (isFromAPI != null && !(bool)isFromAPI) // Enforce password only for requests that do not originate from the API
            {
                //security
                PdfSecuritySettings securitySettings = pdfDoc.SecuritySettings;
                securitySettings.UserPassword = password;
                securitySettings.OwnerPassword = password;

                securitySettings.PermitPrint = false;
                securitySettings.PermitExtractContent = false;
                securitySettings.PermitAnnotations = false;
                securitySettings.PermitAssembleDocument = false;
                securitySettings.PermitFormsFill = false;
                securitySettings.PermitFullQualityPrint = false;
                securitySettings.PermitModifyDocument = false;
            }

            //only for testing
            //pdfRenderer.Save("C:/Users/mfaizzuddin/Downloads/ecert_sample.pdf"); //save to disk

            // Save to memory stream
            using MemoryStream outputStream = new MemoryStream();
            pdfDoc.Save(outputStream, false);

            // Get PDF bytes
            return outputStream.ToArray();
        }

        public string GeneratePassword(string name, string idNumber)
        {
            string firstTwoChars = name.Substring(0, 2).ToUpper();

            string lastSixDigits = idNumber.Length < 6
                ? idNumber + new string('*', 6 - idNumber.Length) // Pad with '*' at the end if less than 6 digits
                : idNumber.Substring(idNumber.Length - 6); // Otherwise, take the last 6 digits

            string password = firstTwoChars + lastSixDigits;

            return password;
        }

        public string GetFileName(Email data)
        {
            string date = string.Empty;
            string renewalDate = StringHelper.FormatDateToYYYYMMDD(data.RenewalDate ?? string.Empty);
            string placementDate = StringHelper.FormatDateToYYYYMMDD(data.PlacementDate ?? string.Empty);

            if (!renewalDate.Equals("N/A"))
                date = $"_{renewalDate}";
            else if (!placementDate.Equals("N/A"))
                date = $"_{placementDate}";

            if (string.IsNullOrEmpty(data.AccountNumber))
                return "eCert.pdf";

            return $"eC_{StringHelper.MaskAccountNumberSixthToNinth(data.AccountNumber)}{date}.pdf";
        }
    }
}