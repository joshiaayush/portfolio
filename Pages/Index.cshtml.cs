using Microsoft.AspNetCore.Mvc.RazorPages;
using AayushPortfolio.Models;

namespace AayushPortfolio.Pages;

public class IndexModel : PageModel
{
    // Resume is supplied by dependency injection (registered in Program.cs)
    public Resume Resume { get; }

    public IndexModel(Resume resume) => Resume = resume;

    public void OnGet()
    {
        // Runs on every GET request to "/". Nothing extra needed: the data is already loaded.
    }
}
