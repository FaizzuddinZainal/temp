namespace ECert.Models
{
    public class Email

    {  //basic
        public Guid RefNo { get; set; }
        public string EmailAddress { get; set; }
        public string EmailType { get; set; }

        //additional
        public string? PlacementDate { get; set; }
        public string? PlacementAmount { get; set; }
        public string? RenewalDate { get; set; }
        public string? CertNumber { get; set; }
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
        public string? CustomerShortName { get; set; }
        public string? CustomerName1Primary { get; set; }
        public string? CustomerName2Joint { get; set; }
        public string? CustomerName3Joint { get; set; }
        public string? CustomerName4Joint { get; set; }
        public string? IdNumber { get; set; }
        public string? CBSExtractionDate { get; set; }
        public string? CBSExtractionTime { get; set; }
        public string? UserId { get; set; }
    }

    public class EmailDataPlacementRenewal
    {
        public string? Productcategory { get; set; }
    }

    public class EmailDataMaturity
    {
        public string? Productcategory { get; set; }
        public string? Maturitydate { get; set; }
        public List<Product>? Products { get; set; }
    }

    public class Product
    {
        public string? Productcategory { get; set; }
        public List<string>? Accountnumber { get; set; }
    }
}
