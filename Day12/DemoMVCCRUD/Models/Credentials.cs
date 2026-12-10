using System.ComponentModel.DataAnnotations;

namespace DemoMVCCRUD.Models
{
    public class Credentials
    {
        [Required(ErrorMessage = "User Name is required")]
        public string UserName { get; set; }

        [Required(ErrorMessage = "Password is required")]
        public string Password { get; set; }
       
    }
}
