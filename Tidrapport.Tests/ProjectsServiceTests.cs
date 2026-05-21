using Moq;
using Tidrapport.Api.Repositories;
using Tidrapport.Api.Models;
using Tidrapport.Api.Services;

namespace Tidrapport.Tests;

public class ProjectsServiceTests
{
    private readonly Mock<IProjectRepository> _projectRepository;

    public ProjectsServiceTests()
    {
        _projectRepository = new Mock<IProjectRepository>();
    }

    [Fact]
    public async Task GetAllProjects_ReturnsProjectsFromRepository()
    {
        // Arrange
        var projectName1 = "Test Project 1";
        var projectName2 = "Test Project 2";
        var service = new ProjectService(_projectRepository.Object);
        var mockProjects = new[]
        {
            new Project { Id = Guid.NewGuid(), Name = projectName1 },
            new Project { Id = Guid.NewGuid(), Name = projectName2 }
        };
        _projectRepository.Setup(repository => repository.GetAllAsync()).ReturnsAsync(mockProjects);

        // Act
        var projects = await service.GetAllAsync();
        var projectsList = projects.ToList();

        // Assert
        _projectRepository.Verify(repository => repository.GetAllAsync(), Times.Once);
        Assert.Equal(projectName1, projectsList[0].Name);
        Assert.Equal(projectName2, projectsList[1].Name);
        Assert.IsType<Guid>(projectsList[0].Id);
        Assert.Equal(2, projectsList.Count);
    }

    [Fact]
    public async Task GetProjectById_ReturnsProjectFromRepository()
    {
        // Arrange 
        var projectId = Guid.NewGuid();
        var projectName = "Test Project";
        var service = new ProjectService(_projectRepository.Object);
        var mockProject = new Project { Id = projectId, Name = projectName };
        _projectRepository.Setup(repository => repository.GetByIdAsync(projectId)).ReturnsAsync(mockProject);

        // Act
        var project = await service.GetByIdAsync(projectId);

        // Assert
        _projectRepository.Verify(repository => repository.GetByIdAsync(projectId), Times.Once);
        Assert.Equal(projectName, project?.Name);
        Assert.Equal(projectId, project?.Id);
        Assert.IsType<Guid>(project?.Id);
    }

    [Fact]
    public async Task CreateProject_Valid()
    {
        // Arrange
        var mockProject = new Project
        {
            Name = "New Project 3000",
            Description = "Description of the new project",
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow,
        };
        var service = new ProjectService(_projectRepository.Object);
        _projectRepository.Setup(repository => repository.CreateAsync(mockProject)).ReturnsAsync(mockProject);

        // Act
        var result = await service.CreateAsync(mockProject);

        // Assert
        _projectRepository.Verify(repository => repository.CreateAsync(mockProject), Times.Once);
        Assert.Equal(mockProject.Id, result.Id);
        Assert.Equal(mockProject.Name, result.Name);
        Assert.Equal(mockProject.Description, result.Description);
        Assert.Equal(mockProject.CreatedAt, result.CreatedAt);
        Assert.Equal(mockProject.UpdatedAt, result.UpdatedAt);
        Assert.IsType<Guid>(result.Id);
    }
}