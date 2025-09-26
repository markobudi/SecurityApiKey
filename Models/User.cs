using Microsoft.AspNetCore.Identity;

namespace SecurityApiKey.Models;

public class User : IdentityUser<Guid>
{
    public virtual ICollection<IdentityRole>? Roles { get; set; }
}
