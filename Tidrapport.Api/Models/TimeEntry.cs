namespace Tidrapport.Api.Models;

public class TimeEntry
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Description { get; set; }
    public DateTime StartTime { get; set; }
    public DateTime EndTime { get; set; }
    public TimeEntryStatus Status { get; set; }

    public Guid ProjectId { get; set; }
    public Project Project { get; set; }

    public Guid UserId { get; set; }
    public User User { get; set; }
}