using System.ComponentModel.DataAnnotations;

namespace Stock_Management.Models
{
    public class Bill_Master
    {
        [Key]
        public int Id { get; set; }

        public int Customer_ID{ get; set; }
        public string Order_Number { get; set; }
        public decimal Item_Tot_Price { get; set; }
        public decimal Dis_Amt { get; set; }
        public decimal Discount { get; set; }
        public decimal Total_Tax {  get; set; }
        public decimal Grand_total { get; set; }
        public decimal Amt_Recived {  get; set; }
        public decimal Balance_Amt { get; set; }
        public DateTime? Created_On { get; set; }= DateTime.Now;
        public string? Created_By {  get; set; }
        public string? Updated_On { get ; set; }
        public string? Updated_By { get; set; }
       

    }
}
