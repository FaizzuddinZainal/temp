namespace SmsGatewayMonitoringSystem.Models
{
    public class DashboardVm
    {
        public List<JobVm> Jobs { get; set; } = new();
        public List<HourlyEmailVm> HourlyEmailActivity { get; set; } = new();
    }

    public class JobVm
    {
        public string? JobId { get; set; }
        public string? JobName { get; set; }
        public string? LastRunAt { get; set; }
        public string? HealthStatus { get; set; }
    }

    public class HourlyEmailVm
    {
        public int HourNo { get; set; }
        public string HourLabel { get; set; }
        public int TotalSent { get; set; }
    }
}