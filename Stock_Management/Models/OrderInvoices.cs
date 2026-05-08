using System.ComponentModel.DataAnnotations;

namespace Stock_Management.Models
{
    public class OrderInvoices
    {
        [Key]
        public int id { get; set; }
        public string year { get; set; }
        public int lastNumber { get; set; }
        public string Prefix { get; set; }
        public string InvoiceNumber { get; set; }
    }
}
