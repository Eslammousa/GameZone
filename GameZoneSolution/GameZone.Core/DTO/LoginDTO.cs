using System.ComponentModel.DataAnnotations;

namespace GameZone.Core.DTO
{
    public class LoginDTO
    {
        [Required(ErrorMessage = "Please write your Email Address")]
        [EmailAddress(ErrorMessage = "Email is not valid")]
        [DataType(DataType.EmailAddress)]
        public string Email { get; set; } = null!;

        [Required(ErrorMessage = "Please write your Password")]
        [DataType(DataType.Password)]
        public string Password { get; set; } = null!;

        public bool RememberMe { get; set; }


    }
}
