namespace Tidrapport.Api.Models;

public class Project
{
    public Guid Id { get; set; }
    public string Name { get; set; }
    public string Description { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
    public DateTime ExpiresAt { get; set; }

    public Guid CreatedByUserId { get; set; }
    public List<User> Users { get; } = [];
}