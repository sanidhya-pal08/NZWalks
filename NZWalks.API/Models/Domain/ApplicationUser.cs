using Microsoft.AspNetCore.Identity;

namespace NZWalks.API.Models.Domain
{
    public class ApplicationUser : IdentityUser
    {
        public bool RequestedPromotion { get; set; } = false;
    }
}