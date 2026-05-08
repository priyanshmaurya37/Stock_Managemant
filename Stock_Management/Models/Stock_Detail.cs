using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Stock_Management.Models
{
    public class Stock_Details
    {
        [Key]
        public int Detail_Id { get; set; }

        public string? Invoice_Number { get; set; }
        public string? Order_Master_Id { get; set; }
        public string? Item_Name { get; set; }
        public string? HSN { get; set; }
        public decimal? UnitRate { get; set; }
        public decimal? Quantity { get; set; }
        public decimal? TotalAmount { get; set; }
        public bool? Status { get; set; } = true;
    }
}
