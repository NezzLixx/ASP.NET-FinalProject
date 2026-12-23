using System.ComponentModel.DataAnnotations;

namespace ClubAPI.Models.Options;

public class JwtOptions
{
    [Required(ErrorMessage = "The jwt token is required")]
    [MinLength(32, ErrorMessage = "The jwt token must be at least 32 characters long")]
    public string Key { get; set; } = null!;

    [Required(ErrorMessage = "The jwt issuer is required")]
    public string Issuer { get; set; } = null!;

    [Required(ErrorMessage = "The jwt Audience is required")]
    public string Audience { get; set; } = null!;

    [Required(ErrorMessage = "The jwt ExpiresInMinutes is required")]
    [Range(1, int.MaxValue, ErrorMessage = "The jwt ExpiresInMinutes must be greater than or equal to 1")]
    public int ExpiresInMinutes { get; set; }
}