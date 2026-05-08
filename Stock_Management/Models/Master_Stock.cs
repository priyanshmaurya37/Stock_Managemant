using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Stock_Management.Models
{
    public class Master_Stock
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        public string? Vendor_ID { get; set; }
        public string? Invoice_Number { get; set; }
        public string? Company_Name { get; set; }
        public string? Transpoart_Name { get; set; }
        public decimal? Item_Total_Amt { get; set; }
        public decimal? Discount_Amt { get; set; }
        public decimal? Discount_Pre { get; set; }
        public decimal? Final_Amt { get; set; }
        public decimal? Received_Amt { get; set; }
        public decimal? Balance_Amt { get; set; }
        public DateTime Create_Date { get; set; } = DateTime.Now;
        public string? Create_By { get; set; }
        public string? Update_On { get; set; }
        public string? Update_By { get; set; }
    }
}
