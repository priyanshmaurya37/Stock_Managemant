namespace Stock_Management.Models
{
    public class PrintView
    {
        public Bill_Master Bill_Master {  get; set; }
        public List<Bill_Payment> Bill_Payment { get; set; }

        public Customer_Details Customer_Details { get; set; }

        public List<Bill_Details> Bill_Details { get; set; }
    }
}
    