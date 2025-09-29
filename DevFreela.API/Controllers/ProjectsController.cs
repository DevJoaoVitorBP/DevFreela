using DevFreela.Application.InputModels;
using DevFreela.Application.Services.Interfaces;
using DevFreela.Application.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace DevFreela.API.Controllers
{
    [Route("Api/Projects")]
    public class ProjectsController : ControllerBase
    {
        private readonly IProjectService _projectService;

        public ProjectsController(IProjectService projectService)
        {
            _projectService = projectService;
        }

        [HttpGet]
        public IActionResult Get(string query)
        {
            List<ProjectViewModel> project = _projectService.GetAll(query);
            return Ok(project);
        }
        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            ProjectViewDetailsModel project = _projectService.GetById(id);

            if (project == null)
            {
                return NotFound(); //Error 404
            }

            return Ok(project); // Sucesso - Code 200
        }
        [HttpPost]
        public IActionResult Post([FromBody] NewProjectInputModel input)
        {
            int id = _projectService.Create(input);

            return CreatedAtAction(nameof(GetById), new { id = id }, input);
        }
        [HttpPut("{id}")]
        public IActionResult Put(int id, [FromBody] UpdateProjectInputModel input)
        {
            _projectService.Update(input);
            return NoContent();
        }
        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            _projectService.Delete(id);
            return NoContent();
        }
        [HttpPost("{id}/comments")]
        public IActionResult PostComment(int id, [FromBody] CreateCommentInputModel input)
        {
            _projectService.CreateComment(input);

            return NoContent();
        }

        [HttpPut("{id}/start")]
        public IActionResult Start(int id)
        {
            _projectService.Start(id);
            return NoContent();
        }

        [HttpPut("{id}/finish")]
        public IActionResult Finish(int id)
        {
            _projectService.Finish(id);
            return NoContent();
        }
    }
}
