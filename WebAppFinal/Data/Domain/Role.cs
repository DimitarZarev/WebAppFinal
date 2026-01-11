using Microsoft.AspNetCore.Identity;
using System.Data;

namespace WebAppFinal.Data.Domain
{
    public class Role:IdentityRole
    {
        public DateTime OnCreate = DateTime.Now;
    }
}
