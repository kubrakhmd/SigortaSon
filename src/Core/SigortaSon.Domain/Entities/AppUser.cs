using Microsoft.AspNetCore.Identity;


namespace SigortaSon.Domain.Entities
{
    public class AppUser:IdentityUser
    {
        public string FullName { get; set; }
        public string? RefreshToken { get; set; }
        public DateTime? RefreshToxenExpiredAt { get; set; }


    }
}
