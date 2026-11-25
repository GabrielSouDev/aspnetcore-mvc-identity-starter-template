using Microsoft.AspNetCore.Identity;

namespace StarterTemplate.Web.Models.Entities.User;

public class User : IdentityUser<Guid>
{
    public UserProfile? UserProfile { get; set; }
}
