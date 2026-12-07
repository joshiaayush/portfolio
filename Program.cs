using System.Text.Json;
using AayushPortfolio.Models;

var builder = WebApplication.CreateBuilder(args);

// Hosts like Render tell the app which port to use through the PORT environment variable
var port = Environment.GetEnvironmentVariable("PORT");
if (!string.IsNullOrEmpty(port))
{
    builder.WebHost.UseUrls($"http://0.0.0.0:{port}");
}

// Razor Pages = server-rendered pages (Pages/*.cshtml)
builder.Services.AddRazorPages();

// Load resume data once from Data/resume.json and make it injectable everywhere (dependency injection)
var path = Path.Combine(builder.Environment.ContentRootPath, "Data", "resume.json");
var resume = JsonSerializer.Deserialize<Resume>(
    File.ReadAllText(path),
    new JsonSerializerOptions { PropertyNameCaseInsensitive = true })
    ?? throw new InvalidOperationException("Could not read Data/resume.json");
builder.Services.AddSingleton(resume);

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    // Note: no HTTPS redirect here. The host (Render) handles HTTPS before traffic reaches the app.
    app.UseExceptionHandler("/Error");
}

app.UseStaticFiles();   // serves wwwroot/ (CSS etc.)
app.UseRouting();

app.MapRazorPages();

// // A tiny Minimal API endpoint: your resume as JSON at /api/resume
// app.MapGet("/api/resume", (Resume r) => r);

app.Run();
