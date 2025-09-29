using DevFreela.Core.Entitites;

namespace DevFreela.Infraestructure.Persistence
{
    public class DevFreelaDBContext
    {
        public DevFreelaDBContext()
        {
            Projects = new List<Project>
            {
                new Project("Projeto Teste", "Descrição teste", 1, 1, 10000),
                new Project("Projeto Teste 2", "Descrição teste 2", 1, 1, 10000),
                new Project("Projeto Teste 3", "Descrição teste 3", 1, 1, 10000)
            };

            Users = new List<User> {
                new User("Teste", "teste@teste.com", new DateTime(2000, 1, 1)),
                new User("Teste 2", "teste2@teste.com", new DateTime(2000, 1, 1)),
                new User("Teste 3", "teste3@teste.com", new DateTime(2000, 1, 1)),
            };

            Skills = new List<Skills> {
                new Skills(".Net Core"),
                new Skills("Treinador de cachorro"),
                new Skills("Domador de leão")
            };

            ProjectComments = new List<ProjectComment>();
        }

        public List<Project> Projects { get; set; }
        public List<User> Users { get; set; }
        public List<Skills> Skills { get; set; }
        public List<ProjectComment> ProjectComments { get; set; }
    }
}
