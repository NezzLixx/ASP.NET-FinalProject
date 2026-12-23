namespace ClubAPI.Models.DTO;

public class EnrollmentDto
{
    public int Id { get; set; }
    public int ClubId { get; set; }
    public string StudentName { get; set; } = string.Empty;
    public int Grade { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class CreateEnrollmentDto
{
    public int Grade { get; set; }
}