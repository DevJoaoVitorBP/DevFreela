using DevFreela.Application.InputModels;
using DevFreela.Application.ViewModels;

namespace DevFreela.Application.Services.Interfaces
{
    public interface IProjectService
    {
        List<ProjectViewModel> GetAll(string query);
        ProjectViewDetailsModel GetById(int id);
        int Create(NewProjectInputModel newProjectInputModel);
        void Update(UpdateProjectInputModel updateProjectInputModel);
        void Delete(int id);
        void CreateComment(CreateCommentInputModel createCommentInputModel);
        void Start(int id);
        void Finish(int id);

    }
}
