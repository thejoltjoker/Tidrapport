using Microsoft.AspNetCore.Identity;

namespace Tidrapport.Api.Models;

public class User : IdentityUser
{
    public List<Project> Projects { get; } = [];
}