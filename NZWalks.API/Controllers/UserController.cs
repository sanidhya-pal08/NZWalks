using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using NZWalks.API.Models.DTO;
using NZWalks.API.Models.Domain;

namespace NZWalks.API.Controllers
{
    public class UserController : ControllerBase
    {
        private readonly UserManager<ApplicationUser> userManager;

        public UserController(UserManager<ApplicationUser> userManager)
        {
            this.userManager = userManager;
        }

        //GET: https://localhost:7191/api/users
        [Route("api/users")]
        [Authorize(Roles = "Admin")]
        [HttpGet]
        public IActionResult GetAllUsersAsync()
        {
            var users = userManager.Users
                .Select(u => new UserSummaryDTO
                {
                    Id = u.Id,
                    UserName = u.UserName,
                    RequestedPromotion = u.RequestedPromotion
                })
                .OrderByDescending(u => u.RequestedPromotion)
                .ToList();

            return Ok(users);
        }
    }
}