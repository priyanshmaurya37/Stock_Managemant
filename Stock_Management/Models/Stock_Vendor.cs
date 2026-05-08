using System.ComponentModel.DataAnnotations;

namespace Stock_Management.Models
{
    public class Stock_Vendor
    {
        [Key]

        public int ID { get; set; }

        [Required(ErrorMessage = "Enter your Name")]
        public string Name { get; set; }

        [Required(ErrorMessage = "Enter your Mobile Number")]
        [RegularExpression(@"^[0-9]{10}$", ErrorMessage = "Mobile number Enter 10 digits")]
        public string Mobile { get; set; }

        [Required(ErrorMessage = "Enter your Address")]
        public string Address { get; set; }

        [Required(ErrorMessage = "Enter your Email")]
        [RegularExpression(@"^[a-zA-Z0-9]+@gmail\.com$", ErrorMessage = "Enter Email @gmail.com address")]
        public string Email { get; set; }

        [Required(ErrorMessage = "Enter your Account Number")]
        [RegularExpression(@"^[0-9]{16}$", ErrorMessage = "Account number must be exactly 16 digits")]
        public string Account_Num { get; set; }

        [Required(ErrorMessage = "Enter IFSC Code")]
        [RegularExpression(@"^[A-Z]{4}0[A-Z0-9]{6}$", ErrorMessage = "Invalid IFSC Code Ex = SBIN0123456")]
        public string IFSC { get; set; }

        [Required(ErrorMessage = "Enter Bank Name")]
        public string Bank_Name { get; set; }

        [Required(ErrorMessage = "Enter Company Name")]
        public string Company_Name { get; set; }

        public string Doc_Upload { get; set; }
    }
}

