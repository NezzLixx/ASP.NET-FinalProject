namespace ClubAPI.Models;

public class Club
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
    public DayOfWeek DayOfWeek { get; set; }
    public int Capacity { get; set; }
    public ICollection<Enrollment> Enrollments { get; set; } = new List<Enrollment>();
}