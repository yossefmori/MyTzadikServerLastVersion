using System.ComponentModel.DataAnnotations;

namespace MyTzadikDAL.Models
{
    public class LoginModel
    {
        [Required(ErrorMessage = "יש להזין כתובת דוא\"ל")]
        [EmailAddress(ErrorMessage = "כתובת הדוא\"ל אינה תקינה")]
        public string UserName { get; set; }
        [Required(ErrorMessage = "יש להזין סיסמה")]
        [StringLength(100, MinimumLength = 6, ErrorMessage = "הסיסמה חייבת להכיל לפחות 6 תווים")]
        public string Password { get; set; }
    }
}
