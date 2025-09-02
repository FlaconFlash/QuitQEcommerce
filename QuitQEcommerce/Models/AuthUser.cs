using System.ComponentModel.DataAnnotations;

namespace QuitQEcommerce.Models
{
    public class AuthUser
    {
        [Key] 
        public string Username { get; set; } = string.Empty;

        [Required]
        public byte[] Password { get; set; } 

        [Required]
        public byte[] HashKey { get; set; }

        [Required]
        [StringLength(20)] 
        public string Role { get; set; } = string.Empty;

        public int? RefId { get; set; } 

    }
}
