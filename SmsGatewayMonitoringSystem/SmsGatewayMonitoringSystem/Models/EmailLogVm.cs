namespace SmsGatewayMonitoringSystem.Models
{
    public class EmailLogVm
    {
        public int GUID { get; set; }
        public string? EmailAddress { get; set; }
        public string? RefNo { get; set; }
        public string? EmailSubject { get; set; }
        public string? Status { get; set; }
        public string? ErrorCode { get; set; }
        public string? ErrorDescription { get; set; }
        public string? SentDateTime { get; set; }
    }
}
