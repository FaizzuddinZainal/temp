namespace SmsGatewayMonitoringSystem.Models
{
    public class DashboardVm
    {
        public List<JobVm> Jobs { get; set; } = new();
    }

    public class JobVm
    {
        public string? JobId { get; set; }
        public string? JobName { get; set; }
        public string? LastRunAt { get; set; }
        public string? HealthStatus { get; set; }
    }
}