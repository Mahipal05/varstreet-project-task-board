using Microsoft.AspNetCore.Mvc;
using TaskBoard.Api.DTOs;
using TaskBoard.Api.Services.Interfaces;

namespace TaskBoard.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class ProjectsController(IProjectService projectService) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyCollection<ProjectListItemDto>>> GetProjects()
    {
        var projects = await projectService.GetProjectsAsync();
        return Ok(projects);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<ProjectDetailDto>> GetProject(int id)
    {
        var project = await projectService.GetProjectByIdAsync(id);
        return Ok(project);
    }

    [HttpPost]
    public async Task<ActionResult<ProjectDetailDto>> CreateProject(ProjectCreateRequest request)
    {
        var project = await projectService.CreateProjectAsync(request);
        return CreatedAtAction(nameof(GetProject), new { id = project.Id }, project);
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<ProjectDetailDto>> UpdateProject(int id, ProjectUpdateRequest request)
    {
        var project = await projectService.UpdateProjectAsync(id, request);
        return Ok(project);
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> DeleteProject(int id)
    {
        await projectService.DeleteProjectAsync(id);
        return NoContent();
    }
}
