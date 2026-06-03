using Microsoft.AspNetCore.Identity;

namespace Ticket_8.Models
{
    public class AppUser:IdentityUser
    {

        public string Name { get; set; }
        public string SurName { get; set; }
    }
}
