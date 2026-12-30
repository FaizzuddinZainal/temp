using System.ComponentModel.DataAnnotations;

namespace SmsGatewayMonitoringSystem.Models
{
    public class LoginVm
    {
        [Required(ErrorMessage = "UserName is required.")]
        public string UserName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Password is required.")]
        [DataType(DataType.Password)]
        public string Password { get; set; } = string.Empty;

        //public bool RememberMe { get; set; }
    }
}
