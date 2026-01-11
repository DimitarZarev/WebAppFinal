using Microsoft.AspNetCore.Identity;

namespace WebAppFinal.Data.Domain
{
    public class AppUser:IdentityUser
    {
        public string FirstName { get; set; }= string.Empty;
        public string LastName { get; set; } = string.Empty;
    }
}
