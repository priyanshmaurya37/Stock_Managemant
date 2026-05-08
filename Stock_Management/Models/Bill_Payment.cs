using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Stock_Management.Models
{
    public class Bill_Payment
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }
        public string? Order_Num { get; set; }
        public int Order_Master_Id { get; set; }
        public decimal Amount { get; set; }
        public string? PayMode { get; set; }
        public DateTime Created_On { get; set; } = DateTime.Now;
        public string? Created_By { get; set; }
        public string? Updated_On { get; set; }
        public string? Updated_By { get; set; }
    }
}
