using Microsoft.EntityFrameworkCore;

namespace Stock_Management.Models
{
    public class Group_Sale_Billing
    {
        public List<Customer_Details> Customer_Details {  get; set; }
        public List<Bill_Details> Bill_Details { get; set; }
        public List<Bill_Master> Bill_Master {  get; set; }
        public List<Bill_Payment> Bill_Payment { get; set; }
        public DbSet<OrderInvoices> OrderInvoices { get; set; }

        public List<Stock_Product> stock_Products { get; set; }
        

    }
}
