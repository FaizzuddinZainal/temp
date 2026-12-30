namespace SmsGatewayMonitoringSystem.Models
{
    public class DashboardVm
    {
        public int TotalEmail { get; set; }
        public int SuccessEmail { get; set; }
        public int FailedEmail { get; set; }
        public int PendingEmail { get; set; }
        public List<EmailLogVm> RecentEmails { get; set; } = [];
    }
}
