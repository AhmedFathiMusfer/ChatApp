
using Microsoft.AspNetCore.Identity;

namespace ChatApp.Models
{
    public class ApplicationUser : IdentityUser<Guid>
    {
        public string FullName { get; set; }
        public override string PhoneNumber { get; set; }

        public string? ProfileImageUrl { get; set; }
        public string? FcmToken { get; set; }
    }
}