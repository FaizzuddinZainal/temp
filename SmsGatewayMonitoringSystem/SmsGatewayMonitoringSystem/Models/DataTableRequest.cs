namespace SmsGatewayMonitoringSystem.Models
{
    public class DataTableRequest
    {
        public int Draw { get; set; }
        public int Start { get; set; }
        public int Length { get; set; }

        public string? SearchValue { get; set; }
        public string? DateFilter { get; set; }
        public string? EmailType { get; set; }
    }
}
