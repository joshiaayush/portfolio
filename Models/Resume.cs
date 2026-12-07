namespace AayushPortfolio.Models;

public record Job(string Title, string Company, string Period, List<string> Highlights);

public record Project(string Name, string Period, string Description);

public record SkillGroup(string Category, List<string> Items);

public record Education(string Degree, string Institution, string Years, string Grade);

public record Contact(string Email, string LinkedIn, string GitHub, string Location);

public record Resume(
    string Name,
    string Title,
    string Tagline,
    string Summary,
    Contact Contact,
    List<Job> Experience,
    List<Project> Projects,
    List<SkillGroup> Skills,
    List<string> Certifications,
    List<Education> Education);
