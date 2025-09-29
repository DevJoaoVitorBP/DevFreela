using Dapper;
using DevFreela.Application.InputModels;
using DevFreela.Application.Services.Interfaces;
using DevFreela.Application.ViewModels;
using DevFreela.Core.Entitites;
using DevFreela.Infraestructure.Persistence;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using System.Data.SqlClient;

namespace DevFreela.Application.Services.Implementations
{
    public class ProjectService : IProjectService
    {
        private readonly DevFreelaDBContext _dbContext;
        private readonly string _connectionString;

        public ProjectService(DevFreelaDBContext dbContext, IConfiguration configuration) 
        {
            _dbContext = dbContext;
            _connectionString = configuration.GetConnectionString("DevFreela");
        }   

        public int Create(NewProjectInputModel inputModel)
        {
            Project project = new Project(inputModel.Title, inputModel.Description, inputModel.IdClient, inputModel.IdFreeLancer, inputModel.TotalCost);

            _dbContext.Projects.Add(project);

            return project.id;
        }

        public void CreateComment(CreateCommentInputModel inputModel)
        {
            ProjectComment projectComment = new ProjectComment(inputModel.Content, inputModel.IdProject, inputModel.IdUser);

            _dbContext.ProjectComments.Add(projectComment);
        }

        public void Delete(int id)
        {
            Project? project = _dbContext.Projects.SingleOrDefault(p => p.id == id);

            if (project is not null)
            {
                project.Cancel();
            }
            else
            {
                throw new InvalidOperationException($"Project with id {id} not found.");
            }
        }

        public void Finish(int id)
        {
            Project? project = _dbContext.Projects.SingleOrDefault(p => p.id == id);

            if(project is not null)
            {
                project.Finish();
            }
            else
            {
                throw new InvalidOperationException($"Project with id {id} not found.");
            }
        }

        public List<ProjectViewModel> GetAll(string query)
        {
           List<Project> project = _dbContext.Projects;

           List<ProjectViewModel> projectViewModel = project
                .Select(p => new ProjectViewModel(p.id, p.Title, p.CreatedAt))
                .ToList();

           return projectViewModel;
        }

        public ProjectViewDetailsModel GetById(int id)
        {
            Project? project = _dbContext.Projects.SingleOrDefault(p => p.id == id);
            
            if (project is null) return null;
            
            ProjectViewDetailsModel projectViewModel = new ProjectViewDetailsModel(
                project?.id, project?.Title, project?.Description, project?.TotalCost, project?.StartedAt, project?.FinishedAt
                );
            
            return projectViewModel;
        }

        public void Start(int id)
        {
            Project? project = _dbContext.Projects.SingleOrDefault(p => p.id == id);

            project?.Start();
            
            using(SqlConnection SqlConnection = new SqlConnection(_connectionString))
            {
                SqlConnection.Open();

                string script = "UPDATE PROJECTS SET STATUS = @Status, StartedAt = @StartedAt WHERE Id = @Id";

                SqlConnection.Execute(script, new { project?.Status, project?.StartedAt, id });
            }
        }

        public void Update(UpdateProjectInputModel inputModel)
        {
            Project? project = _dbContext.Projects.SingleOrDefault(p => p.id == inputModel.id);

            if (project is not null) {
                project.Update(inputModel.Title, inputModel.Description, inputModel.TotalCost);
            }
            else
            {
                throw new InvalidOperationException($"Project with id {inputModel.id} not found.");
            }

        }
    }
}
