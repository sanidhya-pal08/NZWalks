using System.ComponentModel.DataAnnotations;

namespace NZWalks.API.Models.DTOs
{
    public class AddRegionRequestDTO
    {
        [Required]
        [MaxLength(3,ErrorMessage ="Code has to be of 3 characters")]
        [MinLength(3, ErrorMessage = "Code has to be of 3 characters")]
        public string Code { get; set; }

        [Required]
        [MaxLength(100,ErrorMessage ="Name has to be under 100 characters")]
        public string Name { get; set; }


        public string? ImageUrl { get; set; }  //makes it optional , can be null
        public bool IsVisible { get; set; }
    }
}
