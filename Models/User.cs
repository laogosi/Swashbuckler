using Microsoft.AspNetCore.Identity;

namespace Swashbuckler.Models
{
    public class User : IdentityUser<int>
    {
        public string Role { get; set; } = "participant";
    }
}
