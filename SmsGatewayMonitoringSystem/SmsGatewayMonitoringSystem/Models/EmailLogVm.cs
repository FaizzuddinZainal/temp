namespace SmsGatewayMonitoringSystem.Models
{
    public class EmailLogVm
    {
        public long Guid { get; set; }
        public string ReferenceNo { get; set; } = "";
        public string ApplicationName { get; set; } = "";
        public string ToEmail { get; set; } = "";
        public string Subject { get; set; } = "";
        public string Status { get; set; } = "";
        public string ErrorCode { get; set; } = "";
        public string ErrorDescription { get; set; } = "";
        public DateTime SentDateTime { get; set; }

        // Pagination
        //public int TotalRecords { get; set; }
        //public int FilteredRecords { get; set; }
    }
}
