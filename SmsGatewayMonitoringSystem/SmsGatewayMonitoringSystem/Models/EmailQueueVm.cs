namespace SmsGatewayMonitoringSystem.Models
{
    public class EmailQueueVm
    {
        public int Guid { get; set; }
        public string EmailType { get; set; } = "";
        public string RecipientEmail { get; set; } = "";
        public string CustomerName { get; set; } = "";
        public string AccountNumber { get; set; } = "";
        public string RefNo { get; set; } = "";
        public DateTime CreatedDate { get; set; }
    }
}
