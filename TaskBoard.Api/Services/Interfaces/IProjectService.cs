using TaskBoard.Api.DTOs;

namespace TaskBoard.Api.Services.Interfaces;

public interface IProjectService
{
    Task<IReadOnlyCollection<ProjectListItemDto>> GetProjectsAsync();

    Task<ProjectDetailDto> GetProjectByIdAsync(int id);

    Task<ProjectDetailDto> CreateProjectAsync(ProjectCreateRequest request);

    Task<ProjectDetailDto> UpdateProjectAsync(int id, ProjectUpdateRequest request);

    Task DeleteProjectAsync(int id);
}
