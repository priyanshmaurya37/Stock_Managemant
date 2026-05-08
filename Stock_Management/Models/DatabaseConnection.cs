using Microsoft.EntityFrameworkCore;

namespace Stock_Management.Models
{
    public class DatabaseConnection : DbContext
    {
        public DatabaseConnection(DbContextOptions options) : base(options)
        {
        }

        public DbSet<Stock_Vendor> Stock_Vendor { get; set; }

        // InvoiceNumber ka add
        public DbSet<InvoiceCounter> InvoiceCounter {  get; set; }

        public DbSet<Master_Stock> Master_Stock { get; set; }  

        public DbSet<Stock_Details> Stock_Detail { get; set; }

        public DbSet<Customer_Details> Customer_Details {  get; set; }

        public DbSet<States> States { get; set; }

        public DbSet<Cities> Cities { get; set; } 
        
        // Bill

        public DbSet<Bill_Master> Bill_Master { get; set; }
        public DbSet<Bill_Details> Bill_Details {  get; set; }
        public DbSet<Bill_Payment> Bill_Payment { get; set; }

        // Invoice Order 
        public DbSet<OrderInvoices> OrderInvoices { get; set; }

        // User Registion 
        public DbSet<User_Reg> User_Reg {  get; set; }

        // Stock_Product
        public DbSet<Stock_Product> Stock_Product {  get; set; }


    }
}
