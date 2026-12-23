namespace ClubAPI.Models;

public class Enrollment
{
    public int Id { get; set; }
    public string UserId { get; set; } = string.Empty;
    public int ClubId { get; set; }
    public Club Club { get; set; } = null!;
    public string StudentName { get; set; } = string.Empty;
    public int Grade { get; set; }
    public DateTime CreatedAt { get; set; }
}