using Dapper;
using DevFreela.Application.Services.Interfaces;
using DevFreela.Application.ViewModels;
using DevFreela.Infraestructure.Persistence;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;


namespace DevFreela.Application.Services.Implementations
{
    public class SkillService : ISkillService
    {
        private readonly DevFreelaDBContext _dbContext;
        private readonly string _connectionString;
        public SkillService(DevFreelaDBContext dbContext, IConfiguration configuration)
        {
            _dbContext = dbContext;
            _connectionString = configuration.GetConnectionString("DevFreela");
        }

        public List<SkillViewModel> GetAll()
        {
            // Uso de dapper 
            using (SqlConnection connection = new SqlConnection(_connectionString))
            {
                connection.Open();

                string script = "SELECT * FROM SKILLS";

                return connection.Query<SkillViewModel>(script).ToList();

            }

            // Uso em memoria

            //List<Skills> skills = _dbContext.Skills;
            //
            //List<SkillViewModel> skillViewModels = new List<SkillViewModel>();
            //
            //skillViewModels = skills
            //    .Select(s => new SkillViewModel(s.id, s.Description))
            //    .ToList();
            //
            //return skillViewModels;
        }
    }
}
