using System.ComponentModel.DataAnnotations;

namespace SmsGatewayMonitoringSystem.Models
{
    public class LoginVm
    {
        [Required(ErrorMessage = "Work email is required.")]
        [EmailAddress(ErrorMessage = "Enter a valid email address.")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Password is required.")]
        [DataType(DataType.Password)]
        public string Password { get; set; } = string.Empty;

        public bool RememberMe { get; set; }
    }
}
