using Tidrapport.Api.Models;
using Tidrapport.Api.Repositories;

namespace Tidrapport.Api.Services;

public class ProjectService : IProjectService
{
    private readonly IProjectRepository _repository;

    public ProjectService(IProjectRepository repository)
    {
        _repository = repository;
    }

    public Task<IEnumerable<Project>> GetAllAsync()
    {
        return _repository.GetAllAsync();
    }

    public Task<Project?> GetByIdAsync(Guid id)
    {
        return _repository.GetByIdAsync(id);
    }

    public Task<Project> CreateAsync(Project project)
    {
        return _repository.CreateAsync(project);
    }

    public Task<bool> UpdateAsync(Guid id, Project project)
    {
        throw new NotImplementedException();
    }

    public Task<bool> DeleteAsync(Guid id)
    {
        throw new NotImplementedException();
    }
}