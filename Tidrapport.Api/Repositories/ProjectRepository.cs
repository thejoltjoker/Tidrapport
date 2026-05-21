using Microsoft.EntityFrameworkCore;
using Tidrapport.Api.Contexts;
using Tidrapport.Api.Models;

namespace Tidrapport.Api.Repositories;

public class ProjectRepository : IProjectRepository
{
    private readonly AppDbContext _context;

    public ProjectRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Project>> GetAllAsync()
    {
        return await _context.Projects
            .ToListAsync();
    }


    public async Task<IEnumerable<Project>> GetAllByUserIdAsync(Guid userId, int? skip, int? take)
    {
        return await _context.Projects
            .Where(p => p.Users.Any(u => u.Id == userId.ToString()))
            // TODO Implement filtering
            // .OrderBy(p => p.Id)
            // .Skip(skip)
            // .Take(take)
            .ToListAsync();
    }

    public async Task<Project?> GetByIdAsync(Guid id)
    {
        return await _context.Projects.FirstOrDefaultAsync(project => Equals(project.Id, id));
    }

    public async Task<Project> CreateAsync(Project project)
    {
        _context.Projects.Add(project);
        await _context.SaveChangesAsync();

        return project;
    }

    public async Task UpdateAsync(Project project)
    {
        _context.Projects.Update(project);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(Project project)
    {
        _context.Projects.Remove(project);
        await _context.SaveChangesAsync();
    }
}