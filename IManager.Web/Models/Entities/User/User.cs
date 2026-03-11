using Microsoft.AspNetCore.Identity;

namespace IManager.Web.Models.Entities.User;

public class User : IdentityUser<Guid>
{
    public UserProfile? UserProfile { get; set; }
}
