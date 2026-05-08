using System.ComponentModel.DataAnnotations;

namespace Stock_Management.Models
{
    public class Customer_Details
    {
        [Key]

        public int Id { get; set; }

        public string Customer_Name { get; set; }
        public string Mobile {  get; set; }
        public string Address { get; set; }
        public string State {  get; set; }
        public string City {  get; set; }
        public String GST_No {  get; set; }
    }
}
