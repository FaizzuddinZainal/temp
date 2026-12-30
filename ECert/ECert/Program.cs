using ECert.Crons;
using ECert.Services;
using PdfSharp.Fonts;
using Quartz;

GlobalFontSettings.UseWindowsFontsUnderWindows = true;

var builder = WebApplication.CreateBuilder(args);

builder.Host.UseWindowsService();

builder.WebHost.ConfigureKestrel((context, options) =>
{
    var kestrelSection = context.Configuration.GetSection("Kestrel");

    var port = kestrelSection.GetValue<int>("Port");

    var certPath = kestrelSection
        .GetSection("Certificates:Default")
        .GetValue<string>("Path");

    var certPassword = kestrelSection
        .GetSection("Certificates:Default")
        .GetValue<string>("Password");

    options.ListenAnyIP(port, listenOptions =>
    {
        listenOptions.UseHttps(certPath, certPassword);
        listenOptions.Protocols = Microsoft.AspNetCore.Server.Kestrel.Core.HttpProtocols.Http1;
    });
});

builder.Services.AddControllers();
builder.Services.AddScoped<DbService>();
builder.Services.AddScoped<EmailService>();
builder.Services.AddScoped<PdfService>();
builder.Services.AddScoped<LogService>();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddQuartz(q =>
{
    var ecertJobKey = new JobKey("ECertJob");
    q.AddJob<ECertJob>(opts => opts.WithIdentity(ecertJobKey));
    q.AddTrigger(opts => opts
        .ForJob(ecertJobKey)
        .WithIdentity("ECertJob-trigger")
        .WithCronSchedule("0/10 * * ? * *")
    );
});
builder.Services.AddQuartzHostedService(q =>
{
    q.WaitForJobsToComplete = true;
});

builder.Logging.AddEventLog(options =>
{
    options.SourceName = "ECert";
    options.LogName = "Application";
});

var app = builder.Build();

// Configure the HTTP request pipeline.
//if (app.Environment.IsDevelopment())
//{
app.UseSwagger();
app.UseSwaggerUI();
//}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
