using DevFreela.Core.Entitites;
using DevFreela.Core.Enums;

namespace DevFreela.API.Models
{
    public class CreateProjectModel
    {
        public int Id { get; set; }
        public string Title { get; private set; } = string.Empty;
        public string? Description { get; private set; }
        public int IdClient { get; private set; }
        public int IdFreeLancer { get; private set; }
        public decimal? TotalCost { get; set; }

        public DateTime CreatedAt { get; private set; }
        public DateTime? StartedAt { get; private set; }
        public ProjectStatusEnum Status { get; private set; }
        public List<ProjectComment>? Comments { get; private set; }
    }
}
