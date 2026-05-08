namespace Stock_Management.Models
{
    public class Add_Stock_Gropu
    {
        
        public List<Stock_Vendor> Stock_Vendor { get; set; }
        // Invoice Number 
        public string InvoiceNum { get; set; }
       
        // add data in Stock in
        public string Vendor_ID { get; set; }
        public string Company_Name { get; set; }
        public string Transport_Name { get; set; }
        public decimal Grand_Total { get; set; }
        public decimal Discount_Pct { get; set; }
        public decimal Discount_Amt { get; set; }
        public decimal Final_Amt { get; set; }


        
        public List<Stock_Details> Stock_Detail { get; set; }
        public List<Master_Stock> Master_Stocks {  get; set; }
        public List<Stock_Product> Stock_Product { get; set; }

        public List<Customer_Details> Customer_Details { get; set; }

       




        public List<Bill_Details> Bill_Details { get; set; }
        public List<Bill_Master> Bill_Master { get; set; }
        public List<Bill_Payment> Bill_Payment { get; set; }

        

        //public int CustomerId { get; set; }
        //public string OrderNumber { get; set; }
        //public decimal ItemPrice { get; set; }
        //public decimal DiscountAmt { get; set; }
        //public decimal Discount { get; set; }
        //public decimal TotalTax { get; set; }
        //public decimal GrandTotal { get; set; }
        //public decimal AmtReceived { get; set; }
        //public decimal BalanceAmt { get; set; }








    }
}
