using DevFreela.Core.Entitites;

namespace DevFreela.API.Models
{
    public class CreateUserModel
    {
        public int Id { get; set; }
        public string? FullName { get; private set; }
        public string? Email { get; private set; }
        public DateTime BirthDate { get; private set; }
        public DateTime CreatedAt { get; private set; }
        public bool Active { get; set; }
        public List<UserSkill>? Skills { get; private set; }
        public List<Project>? OwnedProjects { get; private set; }
        public List<Project>? FreelanceProjects { get; private set; }
    }
}
