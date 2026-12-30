namespace SmsGatewayMonitoringSystem.Models
{
    public class EmailQueueVm
    {
        public int GUID { get; set; }
        public string? EmailType { get; set; }
        public string? EmailTypeDesc { get; set; }
        public string? RecipientEmail { get; set; }
        public string? CustomerName { get; set; }
        public string? AccountNumber { get; set; }
        public string? AccountGroup { get; set; }
        public string? AccountType { get; set; }
        public string? MaturityDate { get; set; }
        public string? BatchFile { get; set; }
        public string? RefNo { get; set; }
        public string? CreatedDate { get; set; }
    }
}
