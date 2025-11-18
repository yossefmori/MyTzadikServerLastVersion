using System.ComponentModel.DataAnnotations;

namespace MyTzadikDAL
{
    public class RegisterModel
    {
        [Required(ErrorMessage = "יש להזין שם משתמש")]
        [StringLength(50, MinimumLength = 3, ErrorMessage = "שם המשתמש חייב להכיל בין 3 ל־50 תווים")]
        public string UserName { get; set; }

        [Required(ErrorMessage = "יש להזין כתובת דוא\"ל")]
        [EmailAddress(ErrorMessage = "כתובת הדוא\"ל אינה תקינה")]
        public string Email { get; set; }

        [Required(ErrorMessage = "יש להזין סיסמה")]
        [StringLength(100, MinimumLength = 6, ErrorMessage = "הסיסמה חייבת להכיל לפחות 6 תווים")]
        public string Password { get; set; }

        [Required(ErrorMessage = "יש להזין אימות סיסמה")]
        [Compare("Password", ErrorMessage = "הסיסמאות אינן תואמות")]
        public string ConfirmPassword { get; set; }
    }
}