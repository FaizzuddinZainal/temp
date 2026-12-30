namespace SmsGatewayMonitoringSystem.Models
{
    public class ECertRequest
    {
        public int Guid { get; set; }
        public string? RefNo { get; set; }
        public string? EmailAddress { get; set; }
        public string? MaturityDate { get; set; }
        public string? EmailType { get; set; }
    }
}
