namespace SmsGatewayMonitoringSystem.Models
{
    public class ArchiveECertVm
    {
        public int GUID { get; set; }
        public string? EmailAddress { get; set; }
        public string? EmailType { get; set; }
        public string? EmailTypeDesc { get; set; }
        public string? MaturityDate { get; set; }
        public string? ProductCategory { get; set; }
        public string? AccountNumber { get; set; }
        public string? BatchFile { get; set; }
        public string? RefNo { get; set; }
        public string? ExtractionDateTime { get; set; }
    }

    public class ArchiveEcertMaturityVm : ArchiveECertVm
    {
        public string? EmailSubject { get; set; }
        public string? EmailContent { get; set; }
        public string? Status { get; set; }
        public string? ErrorCode { get; set; }
        public string? ErrorDescription { get; set; }
        public string? SentDateTime { get; set; }
    }

    public class ArchiveEcertPlacementRenewalVm : ArchiveECertVm
    {
        public string? EmailSubject { get; set; }
        public string? EmailContent { get; set; }
        public string? PdfContent { get; set; }
        public string? Status { get; set; }
        public string? ErrorCode { get; set; }
        public string? ErrorDescription { get; set; }
        public string? SentDateTime { get; set; }

        //Renewal
        public string? AccountGroup { get; set; }
        public string? Tenure { get; set; }
        public string? CreditToAccount { get; set; }
        public string? PrincipalAmount { get; set; }
        public string? RenewalDate { get; set; }
        public string? ProfitAmount { get; set; }
        public string? CertNumber { get; set; }
        public string? CustomerShortName { get; set; }
        public string? IDNumber { get; set; }
        public string? ProfitDisposition { get; set; }
        public string? ProfitRate { get; set; }
        public string? CustomerName1 { get; set; }
        public string? CustomerName2 { get; set; }
        public string? CustomerName3 { get; set; }
        public string? CustomerName4 { get; set; }
        public string? CBSExtractionDate { get; set; }
        public string? CBSExtractionTime { get; set; }
        public string? UserID { get; set; }
    }
}
