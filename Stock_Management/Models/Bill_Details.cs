using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Stock_Management.Models
{
    public class Bill_Details
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Datail_Id { get; set; }
        public string? Order_Num { get; set; }
        public int Order_Master_Id { get; set; }
        public string? Item_Name { get; set; }
        public string? HSN { get; set; }
        public decimal UnitRate { get; set; }
        public decimal Quantity { get; set; }
        public decimal Tax_Pre { get; set; }
        public decimal Tax_Amt { get; set; }
        public decimal TotalAmount { get; set; }
        public bool Status { get; set; } = true;
    }
}
