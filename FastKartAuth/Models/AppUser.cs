using Microsoft.AspNetCore.Identity;

namespace FastKartAuth.Models
{
    public class AppUser:IdentityUser
    {
       public string FullName { get; set; }
        public ICollection<BasketItem> BasketItems { get; set; }

    }
}
