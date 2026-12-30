namespace SmsGatewayMonitoringSystem.Models
{
    public class UserVm
    {
        public Guid GUID { get; set; }
        public string UserName { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Role { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public DateTime? LastActiveDateTime { get; set; }
        public DateTime CreatedDateTime { get; set; }

        // Pagination
        public int TotalRecords { get; set; }
    }
}
