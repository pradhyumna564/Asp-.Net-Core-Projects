using System.ComponentModel.DataAnnotations;

namespace SportsStore.API.DTOS
{
    public class RegisterDTO
    {
        [Required]
        public string DisplayName { get; set; }
        [Required]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;
        [Required]
        public string Password { get; set; }
    }
}
