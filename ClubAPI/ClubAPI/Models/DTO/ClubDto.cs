namespace ClubAPI.Models.DTO;

public class ClubDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
    public DayOfWeek DayOfWeek { get; set; }
    public int Capacity { get; set; }

    public int AvailableSpots { get; set; }
}

public class CreateUpdateClubDto
{
    public string Name { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
    public DayOfWeek DayOfWeek { get; set; }
    public int Capacity { get; set; }
}