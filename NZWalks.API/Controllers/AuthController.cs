using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using NZWalks.API.Models.DTO;
using NZWalks.API.Models.DTOs;
using NZWalks.API.Models.Domain;
using NZWalks.API.Repositories;
using System.Security.Claims;

namespace NZWalks.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly UserManager<ApplicationUser> userManager;
        private readonly ITokenRepository tokenRepository;

        public AuthController(UserManager<ApplicationUser> userManager, ITokenRepository tokenRepository)
        {
            this.userManager = userManager;
            this.tokenRepository = tokenRepository;
        }

        //POST: /api/Auth/Register
        [HttpPost]
        [Route("Register")]
        public async Task<IActionResult> Register([FromBody] RegisterRequestDTO registerRequestDTO)
        {
            var applicationUser = new ApplicationUser
            {
                UserName = registerRequestDTO.Username,
                Email = registerRequestDTO.Username
            };
            var identityResult = await userManager.CreateAsync(applicationUser, registerRequestDTO.Password);
            if (identityResult.Succeeded)
            {
                // Every new user starts as Reader only. No client-supplied roles anymore.
                identityResult = await userManager.AddToRoleAsync(applicationUser, "Reader");
                if (identityResult.Succeeded)
                {
                    return Ok("User was Registered Successfully. Please Login Now");
                }
            }
            return BadRequest("Something went wrong");
        }

        //POST: /api/Auth/Login
        [HttpPost]
        [Route("Login")]
        public async Task<IActionResult> Login([FromBody] LoginRequestDTO loginRequestDTO)
        {
            var user = await userManager.FindByEmailAsync(loginRequestDTO.Username);

            if (user != null)
            {
                var checkPasswordResult = await userManager.CheckPasswordAsync(user, loginRequestDTO.Password);

                if (checkPasswordResult)
                {
                    var roles = await userManager.GetRolesAsync(user);
                    if (roles != null)
                    {
                        var jwtToken = tokenRepository.CreateJWTToken(user, roles.ToList());
                        var response = new LoginResponseDTO { JwtToken = jwtToken };
                        return Ok(response);
                    }
                }
            }
            return BadRequest("Username or Password incorrect");
        }

        //POST: /api/Auth/ChangePassword
        [HttpPost]
        [Route("ChangePassword")]
        [Authorize]
        public async Task<IActionResult> ChangePassword([FromBody] ChangePasswordRequestDTO changePasswordRequestDTO)
        {
            var username = User.FindFirstValue(ClaimTypes.Email);
            if (string.IsNullOrEmpty(username))
            {
                return Unauthorized("Could not identify current user from token");
            }

            var user = await userManager.FindByEmailAsync(username);
            if (user == null)
            {
                return NotFound("User not found");
            }

            var result = await userManager.ChangePasswordAsync(
                user,
                changePasswordRequestDTO.CurrentPassword,
                changePasswordRequestDTO.NewPassword);

            if (result.Succeeded)
            {
                return Ok("Password changed successfully");
            }

            var errors = result.Errors.Select(e => e.Description);
            return BadRequest(string.Join("; ", errors));
        }

        //POST: /api/Auth/RequestPromotion
        [HttpPost]
        [Route("RequestPromotion")]
        [Authorize]
        public async Task<IActionResult> RequestPromotion()
        {
            var username = User.FindFirstValue(ClaimTypes.Email);
            if (string.IsNullOrEmpty(username))
            {
                return Unauthorized("Could not identify current user from token");
            }

            var user = await userManager.FindByEmailAsync(username);
            if (user == null)
            {
                return NotFound("User not found");
            }

            user.RequestedPromotion = true;
            var result = await userManager.UpdateAsync(user);

            if (result.Succeeded)
            {
                return Ok("Promotion request submitted");
            }

            var errors = result.Errors.Select(e => e.Description);
            return BadRequest(string.Join("; ", errors));
        }

        //POST: /api/Auth/PromoteUser/{id}
        [HttpPost]
        [Route("PromoteUser/{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> PromoteUser([FromRoute] string id)
        {
            var user = await userManager.FindByIdAsync(id);
            if (user == null)
            {
                return NotFound("User not found");
            }

            var addRoleResult = await userManager.AddToRoleAsync(user, "Writer");
            if (!addRoleResult.Succeeded)
            {
                var errors = addRoleResult.Errors.Select(e => e.Description);
                return BadRequest(string.Join("; ", errors));
            }

            user.RequestedPromotion = false;
            await userManager.UpdateAsync(user);

            return Ok("User promoted to Writer");
        }

        //POST: /api/Auth/RejectPromotion/{id}
        [HttpPost]
        [Route("RejectPromotion/{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> RejectPromotion([FromRoute] string id)
        {
            var user = await userManager.FindByIdAsync(id);
            if (user == null)
            {
                return NotFound("User not found");
            }

            user.RequestedPromotion = false;
            var result = await userManager.UpdateAsync(user);

            if (result.Succeeded)
            {
                return Ok("Promotion request rejected");
            }

            var errors = result.Errors.Select(e => e.Description);
            return BadRequest(string.Join("; ", errors));
        }
    }
}