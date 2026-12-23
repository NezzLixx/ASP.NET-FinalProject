namespace ClubAPI.Models.DTO;

public class PageRequest<T> where T : class
{
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 5;
    public T? Filter { get; set; }
}