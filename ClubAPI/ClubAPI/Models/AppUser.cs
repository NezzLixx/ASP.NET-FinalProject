using Microsoft.AspNetCore.Identity;

namespace ClubAPI.Models;

public class AppUser : IdentityUser
{
    public string DisplayName { get; set; } = string.Empty;
}