using System.ComponentModel.DataAnnotations;

namespace Stock_Management.Models
{
    public class Stock_Product
    {
        [Key]
        public int ID { get; set; }
        public string Item_Name { get; set; }
        public string HSN {  get; set; }
        public decimal? UnitRate {  get; set; }
        public decimal? Quantity { get; set; }
        public decimal? MRP { get; set; }
        public DateTime? Created_On { get; set; } = DateTime.Now;
        public string? Created_By { get; set; }
        public string? Updated_On { get; set; }
        public string? Updated_By { get; set; }

    }
}
