namespace ECert.Models
{
    public class ECertRequest
    {
        public string? EmailType { get; set; }
        public string? PlacementDate { get; set; }
        public string? RenewalDate { get; set; }
        public string? CertificateNumber { get; set; }
        public string? CustomerName1Primary { get; set; }
        public string? CustomerName2Joint { get; set; }
        public string? CustomerName3Joint { get; set; }
        public string? CustomerName4Joint { get; set; }
        public string? ProductCategory { get; set; }
        public string? AccountNumber { get; set; }
        public string? AccountGroup { get; set; }
        public string? PrincipalAmount { get; set; }
        public string? Tenure { get; set; }
        public string? MaturityDate { get; set; }
        public string? CreditToAccount { get; set; }
        public string? ProfitDisposition { get; set; }
        public string? ProfitAmount { get; set; }
        public string? ProfitRate { get; set; }
        public string? ShortName { get; set; }
        public string? IdNumber { get; set; }
        public string? ExtractDate { get; set; }
        public string? ExtractTime { get; set; }
        public string? UserId { get; set; }
    }

    public class ECertSendRequest : ECertRequest
    {
        public string? EmailAddress { get; set; }
    }
}
