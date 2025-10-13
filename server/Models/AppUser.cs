using Microsoft.AspNetCore.Identity;

namespace API.Models
{
    public class AppUser : IdentityUser
    {
        public static implicit operator string(AppUser v)
        {
            throw new NotImplementedException();
        }
    }

    
}
