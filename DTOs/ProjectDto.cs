using TestGadith.Models;

namespace TestGadith.DTOs
{
    public class ProjectDto
    {
        public string? Id { get; set; }
        public string ProcessName { get; set; } = string.Empty;
        public string ProcessDescription { get; set; } = string.Empty;
        public List<string> Stages { get; set; } = new List<string>();
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }

        public static ProjectDto FromProject(Project project)
        {
            var israelTimeZone = TimeZoneInfo.FindSystemTimeZoneById("Israel Standard Time");
            
            return new ProjectDto
            {
                Id = project.Id,
                ProcessName = project.ProcessName,
                ProcessDescription = project.ProcessDescription,
                Stages = project.Stages,
                CreatedAt = TimeZoneInfo.ConvertTimeFromUtc(project.CreatedAt, israelTimeZone),
                UpdatedAt = TimeZoneInfo.ConvertTimeFromUtc(project.UpdatedAt, israelTimeZone)
            };
        }
    }
}
