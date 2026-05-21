using Tidrapport.Api.Models;

namespace Tidrapport.Api.Services;

public interface IProjectService
{
    Task<IEnumerable<Project>> GetAllAsync();
    Task<Project?> GetByIdAsync(Guid id);
    Task<Project> CreateAsync(Project project);
    Task<bool> UpdateAsync(Guid id, Project project);
    Task<bool> DeleteAsync(Guid id);
}