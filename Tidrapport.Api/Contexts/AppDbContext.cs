using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Tidrapport.Api.Models;

namespace Tidrapport.Api.Contexts;

public class AppDbContext(DbContextOptions options) : IdentityDbContext<User>(options)
{
    public DbSet<Project> Projects { get; set; } = null!;
}