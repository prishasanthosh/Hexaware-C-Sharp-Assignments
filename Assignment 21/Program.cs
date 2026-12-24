var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

app.MapGet("/health", () => Results.Ok(new { status = "Healthy", service = "HealthcareReporting" }));

app.MapPost("/reports/month-end", () => Results.Ok(new
{
    reportId = Guid.NewGuid(),
    generatedAt = DateTime.UtcNow,
    status = "Queued for PDF/CSV export to Object Storage"
}));

app.Run();
