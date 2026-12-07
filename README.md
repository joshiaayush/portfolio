# Aayush Joshi – Portfolio (ASP.NET Core Razor Pages)

## Run it

1. Install the .NET SDK from https://dotnet.microsoft.com/download
2. The project targets .NET 10 (`net10.0`). You need the .NET 10 SDK.
3. In this folder run:

   dotnet run

4. Open the URL printed in the terminal (for example https://localhost:5001).

## Where things live (this is your ASP.NET learning map)

| File | What it teaches |
|------|-----------------|
| `Program.cs` | App startup, middleware pipeline, dependency injection, Minimal API endpoint (`/api/resume`) |
| `Models/Resume.cs` | C# records as data models |
| `Data/resume.json` | All your content. Edit this file to update the site |
| `Pages/Index.cshtml` | Razor view: HTML mixed with C# (`@foreach`, `@Model`) |
| `Pages/Index.cshtml.cs` | PageModel: the code-behind that handles requests |
| `Pages/Shared/_Layout.cshtml` | Shared layout (header, footer) |
| `wwwroot/css/site.css` | Static styling |

## Next steps to deepen it

- Add a contact form (Razor Page with `OnPost` and validation).
- Move the data from JSON to SQLite with Entity Framework Core.
- Add an admin page protected by authentication.
- Deploy to Azure App Service or Docker and add the link to your resume.
