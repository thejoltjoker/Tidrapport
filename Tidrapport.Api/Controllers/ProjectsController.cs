using Microsoft.AspNetCore.Mvc;
using Tidrapport.Api.Models;
using Tidrapport.Api.Services;

namespace Tidrapport.Api.Controllers;

[ApiController]
[Route("[controller]")]
public class ProjectsController : ControllerBase
{
    private IProjectService _service;

    public ProjectsController(IProjectService projectService)
    {
        _service = projectService;
    }

    [HttpGet]
    public async Task<IEnumerable<Project>> GetAll()
    {
        return await _service.GetAllAsync();
    }
}