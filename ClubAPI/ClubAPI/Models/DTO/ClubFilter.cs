namespace ClubAPI.Models.DTO;

public class ClubFilter
{
    public string? Category { get; set; }
    public DayOfWeek? Day { get; set; }
    public bool? OnlyFree { get; set; }
}