namespace ECert.Services
{
    public class LogService(
        IConfiguration configuration
    )
    {
        public void WriteToFile(string message, string module)
        {
            //string basePath = AppDomain.CurrentDomain.BaseDirectory;
            //string logDirectory = Path.Combine(basePath, "Logs");

            string logDirectory = configuration["LogSettings:LogFolder"] ?? string.Empty;

            if (module == "Extract")
            {
                logDirectory = configuration["LogSettings:ExtractLogFolder"] ?? string.Empty;
            }
            else if (module == "Send")
            {
                logDirectory = configuration["LogSettings:SendLogFolder"] ?? string.Empty;
            }
            else if (module == "Api")
            {
                logDirectory = configuration["LogSettings:ApiLogFolder"] ?? string.Empty;
            }

            string logDate = DateTime.Now.ToString("yyyy-MM-dd");
            string logTime = DateTime.Now.ToString("HH:mm:ss"); // Use 24-hour format

            if (!Directory.Exists(logDirectory))
            {
                Directory.CreateDirectory(logDirectory);
            }
            string filePath = Path.Combine(logDirectory, $"ServiceLog_{logDate}.txt");
            using (StreamWriter sw = new StreamWriter(filePath, append: true))
            {
                sw.WriteLine($"{logDate} {logTime} {message}");
                Console.WriteLine($"{logDate} {logTime} {message}");
            }
        }
    }
}
