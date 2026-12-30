using ECert.Services;
using Quartz;

namespace ECert.Crons
{
    [DisallowConcurrentExecution]
    public class ECertJob(
        EmailService emailService,
        IConfiguration configuration,
        ILogger<ECertJob> logger,
        LogService logService) : IJob
    {
        public async Task Execute(IJobExecutionContext context)
        {
            var token = context.CancellationToken;

            // Step 1: Extract
            try
            {
                if (configuration["LogSettings:Log"] == "Y")
                    logService.WriteToFile($"Extract data ran at {DateTime.Now}", "Extract");
                await Task.Run(() => emailService.Extract(), token);
            }
            catch (OperationCanceledException)
            {
                string message = "Extracting canceled by Quartz";
                logger.LogError(message);
                logService.WriteToFile(message, "Extract");
                return;
            }
            catch (Exception ex)
            {
                string message = $"Extracting failed: {ex.Message}";
                logger.LogError(message);
                logService.WriteToFile(message, "Extract");
                return;
            }

            // Step 2: Send (only after successful extract)
            try
            {
                if (configuration["LogSettings:Log"] == "Y")
                    logService.WriteToFile($"Send email ran at {DateTime.Now}", "Send");
                await Task.Run(() => emailService.Send(), token);
            }
            catch (OperationCanceledException)
            {
                string message = "Sending canceled by Quartz";
                logger.LogError(message);
                logService.WriteToFile(message, "Send");
            }
            catch (Exception ex)
            {
                string message = $"Sending failed: {ex.Message}";
                logger.LogError(message);
                logService.WriteToFile(message, "Send");
            }
        }
    }
}
