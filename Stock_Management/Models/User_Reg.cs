using System.ComponentModel.DataAnnotations;

namespace Stock_Management.Models
{
    public class User_Reg
    {
        [Key]
        public int ID { get; set; }
        [Required(ErrorMessage = "Username is required")]
        [RegularExpression(@"^[^\s]+$", ErrorMessage = "Username cannot contain spaces")]
        public string User_Name { get; set; }


        [Required(ErrorMessage = "Mobile number is required")]
        [RegularExpression(@"^[6-9]\d{9}$", ErrorMessage = "Enter valid 10-digit Indian mobile number")]
        public string User_Mobile { get; set; }


        [Required(ErrorMessage = "Email is required")]
        [RegularExpression(@"^[a-zA-Z0-9._%+-]+@gmail\.com$", ErrorMessage = "Only Gmail addresses are allowed")]
        public string Email { get; set; }


        [Required(ErrorMessage = "Password is required")]
        [RegularExpression(@"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[@$!%*?&]).{8,}$",
            ErrorMessage = "Password must contain uppercase, lowercase, number and special character")]
        public string Password { get; set; }


        [Required(ErrorMessage = "Valid date is required")]
        [DataType(DataType.Date)]
        public string Vaild_Date { get; set; }


        [Required(ErrorMessage = "Address is required")]
        public string Address { get; set; }
        public DateTime? Created_On { get; set; } = DateTime.Now;
        public string? Created_By { get; set; }
        public string? Updated_On { get; set; }
        public string? Updated_By { get; set; }
    }
}
