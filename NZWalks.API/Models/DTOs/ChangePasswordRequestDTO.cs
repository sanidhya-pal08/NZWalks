using System.ComponentModel.DataAnnotations;

namespace NZWalks.API.Models.DTO
{
    public class ChangePasswordRequestDTO
    {
        [Required]
        public string CurrentPassword { get; set; }

        [Required]
        public string NewPassword { get; set; }
    }
}