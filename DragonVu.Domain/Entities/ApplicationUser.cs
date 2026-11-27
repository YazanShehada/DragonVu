using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.SignalR;
namespace DragonVu.Models;

public class ApplicationUser : IdentityUser
{
    public string Name { get; set; }

    public bool IsActive { get; set; } = true;

    public int? CollegeId { get; set; }

    public College? College { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
