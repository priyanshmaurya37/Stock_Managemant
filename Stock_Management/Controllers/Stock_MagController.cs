using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Stock_Management.Models;
using System.Diagnostics.Metrics;

namespace Stock_Management.Controllers
{
    [Authorize]
    public class Stock_MagController : Controller
    {
        private readonly DatabaseConnection con;
        private readonly IWebHostEnvironment env;

        public Stock_MagController(DatabaseConnection con, IWebHostEnvironment env)
        {
            this.con = con;
            this.env = env;
        }

        // Vendor Data Add 
        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Index(Stock_Vendor data, IFormFile Doc_Upload)
        {
            if (ModelState == null)
            {
                return View(data);
            }

            var exitdata = con.Stock_Vendor.FirstOrDefault(x => x.Email == data.Email && x.Mobile == data.Mobile && x.Account_Num == data.Account_Num);


            if (exitdata != null)
            {
                TempData["error"] = "Email and Mobile and Account Check"; 
                return RedirectToAction("Index");
            }
            string Imgfolder = Path.Combine(env.WebRootPath, "Upload_Img");

            string filename = Guid.NewGuid().ToString() + Path.GetExtension(Doc_Upload.FileName);
            using (var file = new FileStream(Path.Combine(Imgfolder, filename), FileMode.Create))

            await Doc_Upload.CopyToAsync(file);
            data.Doc_Upload = filename;

            con.Stock_Vendor.Add(data);
            TempData["success"] = "Data fill Successfully";
            con.SaveChanges();
            return RedirectToAction("Stock_Listing");
        }

        // Vendor Listing
        public IActionResult Stock_Listing()
        {
            var data = con.Stock_Vendor.ToList();
            return View(data);
        }


        // Stock in Entry Data
        public IActionResult Stock_in()
        {
            string currentYear = DateTime.Now.Year.ToString();
            string invoiceNum;
            try
            {
                var rec = con.InvoiceCounter.FirstOrDefault(x => x.year == currentYear);
                if (rec == null)
                {
                    rec = new InvoiceCounter { year = currentYear, Prefix = "PRI", lastNumber = 0 };
                    con.InvoiceCounter.Add(rec);
                    con.SaveChanges();
                }
                invoiceNum = $"{rec.Prefix}/{currentYear}/{rec.lastNumber + 1:D4}";
            }
            catch { invoiceNum = $"PRI/{currentYear}/0001"; }

            return View(new Add_Stock_Gropu
            {
                Stock_Vendor = con.Stock_Vendor.ToList(),
                InvoiceNum = invoiceNum
            });
        }

        [HttpPost]
        public IActionResult Stock_in(Add_Stock_Gropu model)
        {
            try
            {
                var master = new Master_Stock
                {
                    Invoice_Number  = model.InvoiceNum,
                    Vendor_ID       = model.Vendor_ID,
                    Company_Name    = model.Company_Name,
                    Transpoart_Name = model.Transport_Name,
                    Item_Total_Amt  = model.Grand_Total,
                    Discount_Pre    = model.Discount_Pct,
                    Discount_Amt    = model.Discount_Amt,
                    Final_Amt       = model.Final_Amt,
                    Received_Amt    = 0,
                    Balance_Amt     = model.Final_Amt,
                    Create_Date     = DateTime.Now,
                    Create_By       = "",
                    Update_On       = "",
                    Update_By       = ""
                    
                };
                con.Master_Stock.Add(master);
                con.SaveChanges();

                if (model.Stock_Detail != null)
                {
                    foreach (var item in model.Stock_Detail)
                    {
                        if (string.IsNullOrWhiteSpace(item.Item_Name)) continue;
                        con.Stock_Detail.Add(new Stock_Details
                        {
                            Invoice_Number = model.InvoiceNum,
                            Order_Master_Id = master.Id.ToString(),
                            Item_Name      = item.Item_Name,
                            HSN            = item.HSN,
                            Quantity       = item.Quantity,
                            UnitRate       = item.UnitRate,
                            TotalAmount    = item.TotalAmount,
                            Status         = true

                        });

                        var exitProduct = con.Stock_Product.FirstOrDefault(x=>x.HSN == item.HSN);
                        if(exitProduct != null)
                        {
                            exitProduct.Quantity += item.Quantity;
                            exitProduct.UnitRate = item.UnitRate;

                            exitProduct.Item_Name = item.Item_Name; 
                            exitProduct.Created_On = DateTime.Now;
                        }

                        else
                        {
                            con.Stock_Product.Add(new Stock_Product
                            {
                                Item_Name = item.Item_Name,
                                HSN = item.HSN,
                                UnitRate = item.UnitRate,
                                Quantity = item.Quantity,
                                Created_On = DateTime.Now
                            });
                        }
                    }
                }

                //if(model.Stock_Product != null)
                //{
                //    foreach (var item in model.Stock_Product)
                //    {
                //        if (string.IsNullOrWhiteSpace(item.Item_Name)) continue;
                //        con.Stock_Product.Add(new Stock_Product
                //        {
                //            Item_Name = item.Item_Name,
                //            HSN = item.HSN,
                //            UnitRate = item.UnitRate,
                //            Quantity = item.Quantity,

                //            Created_On = DateTime.Now,
                //            Created_By = "",
                //            Updated_On = "",
                //            Updated_By = "",
                            

                //        });
                //    }
                //}

                string currentYear = DateTime.Now.Year.ToString();
                var invoiceRecord = con.InvoiceCounter.FirstOrDefault(x => x.year == currentYear);
                if (invoiceRecord == null)
                    con.InvoiceCounter.Add(new InvoiceCounter { year = currentYear, Prefix = "PRI", lastNumber = 1 });
                else
                    invoiceRecord.lastNumber += 1;

                con.SaveChanges();
                TempData["success"] = "Stock saved successfully!";
                return RedirectToAction("Stock_in");
            }
            catch (Exception ex)
            {
                TempData["error"] = "Save failed: " + (ex.InnerException?.Message ?? ex.Message);
                return View(new Add_Stock_Gropu { Stock_Vendor = con.Stock_Vendor.ToList(), InvoiceNum = model.InvoiceNum });
            }
        }

        public IActionResult Master_Show()
        {
            return View(new Add_Stock_Gropu
            {
                Master_Stocks = con.Master_Stock.ToList(),
                Stock_Detail  = con.Stock_Detail.ToList()
            });
        }

        // Customer Data
        public IActionResult Cus_Details()
        {
            ViewBag.States = con.States.ToList();
            return View();
        }

        [HttpPost]
        public IActionResult Cus_Details(Customer_Details data)
        {
            
            var exit = con.Customer_Details.FirstOrDefault(x => x.Mobile == data.Mobile);
            if(exit != null)
            {
                return RedirectToAction("Cus_Details");
            }
            con.Customer_Details.Add(data);
            con.SaveChanges();
            return RedirectToAction("show_Custmar");
        }

        // Customer edit data

        public IActionResult Cus_Edit(int id)
        {
            var data = con.Customer_Details.Find(id);
            ViewBag.States = con.States.ToList();
            return View(data);
        }

        [HttpPost]
        public IActionResult Cus_Edit(Customer_Details data)
        {
            var exit = con.Customer_Details.Find(data.Id);
            if (exit != null)
            {
                exit.Customer_Name = data.Customer_Name;
                exit.Address = data.Address;
                exit.GST_No = data.GST_No;
                exit.State = data.State;
                exit.City = data.City;
                con.Customer_Details.Update(exit);
                con.SaveChanges();
            }
            return RedirectToAction("show_Custmar");
        }

        public JsonResult GetCities(int stateId)
        {
            var cities = con.Cities.Where(x => x.StateId == stateId)
                .Select(x => new { x.CityId, x.CityName }).ToList();
            return Json(cities);
        }

        public IActionResult show_Custmar()
        {
            
            var data = con.Customer_Details.ToList();
            return View(data);
        }

        // Sala Billing
        public IActionResult Sala_Billing()
        {
            if (TempData["success"] != null) ViewBag.Success = TempData["success"];
            if (TempData["error"] != null) ViewBag.Error = TempData["error"];
            return View();
        }

        public JsonResult GetBillInvoice()
        {
            string year;
            var now = DateTime.Now;

            if (now.Month >= 4)
                year = $"{now.Year % 100:D2}-{(now.Year + 1) % 100:D2}";
            else
                year = $"{(now.Year - 1) % 100:D2}-{now.Year % 100:D2}";

            using (var transaction = con.Database.BeginTransaction())
            {
                try
                {
                    var rec = con.OrderInvoices
                                 .FirstOrDefault(x => x.year == year);

                    if (rec == null)
                    {
                        rec = new OrderInvoices
                        {
                            year = year,
                            Prefix = "ORG",
                            lastNumber = 0
                        };
                        con.OrderInvoices.Add(rec);
                        con.SaveChanges();
                    }

                    // increment + save
                    rec.lastNumber += 1;
                    string invoiceNum = $"{rec.Prefix}/{year}/{rec.lastNumber:D4}";
                    rec.InvoiceNumber = invoiceNum;

                    con.SaveChanges();
                    transaction.Commit();

                    return Json(new { invoiceNum });
                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    return Json(new { invoiceNum = $"ORG/{year}/0001", error = ex.Message });
                }
            }
        }

        //public JsonResult GetBillInvoice()
        //{
        //    string currentYear = DateTime.Now.Year.ToString();
        //    try
        //    {
        //        var rec = con.OrderInvoices.FirstOrDefault(x => x.year == currentYear);
        //        if (rec == null)
        //        {
        //            rec = new OrderInvoices { year = currentYear, Prefix = "ORG", lastNumber = 0, InvoiceNumber = "" };
        //            con.OrderInvoices.Add(rec);
        //            con.SaveChanges();
        //        }
        //        int nextNum = rec.lastNumber + 1;
        //        string invoiceNum = $"{rec.Prefix}/{currentYear}/{nextNum:D4}";
        //        return Json(new { invoiceNum });
        //    }
        //    catch (Exception ex)
        //    {
        //        return Json(new { invoiceNum = $"ORG/{currentYear}/0001", error = ex.Message });
        //    }
        //}

        [HttpPost]
        public IActionResult Sala_Billing(
            string orderInvoiceNum,
            int customerId,
            decimal itemTotPrice,
            decimal disAmt,
            decimal discount,
            decimal totalTax,
            decimal grandTotal,
            decimal upi,
            decimal card,
            decimal neft,
            decimal cash,
            List<string> itemName, 
            List<string> hsn,
            List<decimal> unitRate,
            List<decimal> qty,
            List<decimal> taxPre,
            List<decimal> taxAmt,
            List<decimal> totalAmt)
        {
            try
            {
                decimal amtReceived = upi + card + neft + cash;

                // Bill_Master save
                var master = new Bill_Master
                {
                    Customer_ID    = customerId,
                    Order_Number   = orderInvoiceNum,
                    Item_Tot_Price = itemTotPrice,
                    Dis_Amt        = disAmt,
                    Discount       = discount,
                    Total_Tax      = totalTax,
                    Grand_total    = grandTotal,
                    Amt_Recived    = amtReceived,
                    Balance_Amt    = grandTotal - amtReceived,
                    Created_On     = DateTime.Now,
                    Created_By     = "",
                    Updated_On     = "",
                    Updated_By     = ""
                };
                con.Bill_Master.Add(master);
                con.SaveChanges();

                // Bill_Details value 
                for (int i = 0; i < itemName.Count; i++)
                {
                    if (string.IsNullOrWhiteSpace(itemName[i])) continue;

                    string currentHSN = hsn.Count > i ? hsn[i] : "";
                    decimal currentQty = qty.Count > i ? qty[i] : 0;
                    decimal currentRate = unitRate.Count > i ? unitRate[i] : 0;
                    decimal currentTaxP = taxPre.Count > i ? taxPre[i] : 0;
                    decimal currentTaxA = taxAmt.Count > i ? taxAmt[i] : 0;
                    decimal currentAmt = totalAmt.Count > i ? totalAmt[i] : 0;

                    var stockProduct = con.Stock_Product.FirstOrDefault(x => x.HSN == currentHSN);

                    if (stockProduct == null)
                    {
                        TempData["error"] = $"Stock not found for HSN : {currentHSN}";
                        return RedirectToAction("Billing");
                    }

                    
                    if (stockProduct.Quantity < currentQty)
                    {
                        TempData["error"] = $"Insufficient stock for HSN : {currentHSN}";
                        return RedirectToAction("Billing");
                    }


                    con.Bill_Details.Add(new Bill_Details
                    {
                        Order_Num       = orderInvoiceNum,
                        Order_Master_Id = master.Id,
                        Item_Name       = itemName[i],
                        HSN             = hsn.Count > i ? hsn[i] : "",
                        UnitRate        = unitRate.Count > i ? unitRate[i] : 0,
                        Quantity        = qty.Count > i ? qty[i] : 0,
                        Tax_Pre         = taxPre.Count > i ? taxPre[i] : 0,
                        Tax_Amt         = taxAmt.Count > i ? taxAmt[i] : 0,
                        TotalAmount     = totalAmt.Count > i ? totalAmt[i] : 0,
                        Status          = true
                    });

                    stockProduct.Quantity -= currentQty;

                    
                    stockProduct.Updated_On = DateTime.Now.ToString();
                }

                // Bill_Payment
                var payments = new[] {
                    new { amt = upi,  mode = "UPI"  },
                    new { amt = card, mode = "Card" },
                    new { amt = neft, mode = "NEFT" },
                    new { amt = cash, mode = "Cash" }
                };
                foreach (var p in payments)
                {
                    if (p.amt <= 0) continue;
                    con.Bill_Payment.Add(new Bill_Payment
                    {
                        Order_Num       = orderInvoiceNum,
                        Order_Master_Id = master.Id,
                        Amount          = p.amt,
                        PayMode         = p.mode,
                        Created_On      = DateTime.Now,
                        Created_By      = "",
                        Updated_On      = "",
                        Updated_By      = ""
                    });
                }

                // OrderInvoices update karo
                string currentYear = DateTime.Now.Year.ToString();
                var orderInvoice = con.OrderInvoices.FirstOrDefault(x => x.year == currentYear);
                if (orderInvoice == null)
                    con.OrderInvoices.Add(new OrderInvoices { year = currentYear, Prefix = "ORG", lastNumber = 1, InvoiceNumber = orderInvoiceNum });
                else
                {
                    orderInvoice.lastNumber += 1;
                    orderInvoice.InvoiceNumber = orderInvoiceNum;
                }

                con.SaveChanges();
                TempData["success"] = "Bill saved! Invoice: " + orderInvoiceNum;
                return RedirectToAction("BillPrint", "Stock_Mag", new
                {
                    OrdNumber = orderInvoiceNum,
                    id = customerId
                });
            }
            catch (Exception ex)
            {
                TempData["error"] = ex.InnerException?.Message ?? ex.Message;
                return RedirectToAction("Sala_Billing");
            }
        }

        public JsonResult Search(string term)
        {
            var list = con.Customer_Details.Where(x => x.Customer_Name.Contains(term))
                .Select(x => new { x.Id, name = x.Customer_Name }).ToList();
            return Json(list);
        }

        public JsonResult Get(int id) => Json(con.Customer_Details.Find(id));

        public JsonResult ItemSerch(string term)
        {
            var list = con.Stock_Product
                .Where(x => x.Item_Name.Contains(term))
                .GroupBy(x => new { x.Item_Name, x.HSN, x.MRP })
                .Select(g => new {
                    detail_Id = g.Min(x => x.ID),
                    name      = g.Key.Item_Name,
                    hsn       = g.Key.HSN,
                    unitRate  = g.Key.MRP,
                    totalQty  = g.Sum(x => x.Quantity)
                }).ToList();
            return Json(list);
        }

        public JsonResult GetIn(int id)
        {
            var item = con.Stock_Product.Find(id);
            if (item == null) return Json(null);
            var totalQty = con.Stock_Product.Where(x => x.Item_Name == item.Item_Name).Sum(x => x.Quantity);
            return Json(new { item.Item_Name, item.HSN, item.UnitRate, totalQty });
        }


        public IActionResult Daily_Report()
        {
            return View();
        }

        [HttpPost]
        public IActionResult SearchOrders(string CustomerName, string MobileNumber, string BillNumber, DateTime? FromDate, DateTime? ToDate, string CreatedBy)
        {
            var query = from b in con.Bill_Master
                        join c in con.Customer_Details
                        on b.Customer_ID equals c.Id
                        select new
                        {
                            Id = b.Id, 
                            CustomerName = c.Customer_Name,
                            MobileNumber = c.Mobile,
                            OrderNumber = b.Order_Number,
                            CreatedOn = b.Created_On,
                            CreatedBy = b.Created_By,
                            GrandTotal = b.Grand_total,
                            ItemTotal = b.Item_Tot_Price,
                            Discount = b.Discount,
                            Tax = b.Total_Tax,
                            Received = b.Amt_Recived,
                            Balance = b.Balance_Amt
                        };

            // Filters
            if (!string.IsNullOrWhiteSpace(CustomerName))
                query = query.Where(x => x.CustomerName.Contains(CustomerName));

            if (!string.IsNullOrWhiteSpace(MobileNumber))
                query = query.Where(x => x.MobileNumber.Contains(MobileNumber));

            if (!string.IsNullOrWhiteSpace(BillNumber))
                query = query.Where(x => x.OrderNumber.Contains(BillNumber));

            if (!string.IsNullOrWhiteSpace(CreatedBy))
                query = query.Where(x => x.CreatedBy.Contains(CreatedBy));

            //  DATE FILTER 
            if (FromDate.HasValue && ToDate.HasValue)
            {
                var from = FromDate.Value.Date;
                var to = ToDate.Value.Date.AddDays(1);

                query = query.Where(x => x.CreatedOn >= from && x.CreatedOn < to);
            }
            else if (FromDate.HasValue)
            {
                var from = FromDate.Value.Date;
                var to = from.AddDays(1);

                query = query.Where(x => x.CreatedOn >= from && x.CreatedOn < to);
            }
            else if (ToDate.HasValue)
            {
                var to = ToDate.Value.Date.AddDays(1);
                query = query.Where(x => x.CreatedOn < to);
            }

            var result = query
                         .OrderByDescending(x => x.CreatedOn) 
                         .ToList();

            return Json(result);
        }

        [HttpPost]
        public IActionResult SavePayment(int BillId, decimal upi,
             decimal card, decimal neft, decimal cash)
        {
            var bill = con.Bill_Master.FirstOrDefault(x => x.Id == BillId);

            if (bill == null)
                return Json(new { success = false, message = "Bill not found" });

            decimal totalPaid =
                (upi > 0 ? upi : 0) +
                (card > 0 ? card : 0) +
                (neft > 0 ? neft : 0) +
                (cash > 0 ? cash : 0);

            // validation
            if (totalPaid > bill.Balance_Amt)
            {
                return Json(new
                {
                    success = false,
                    message = "Payment due amount se jyada nahi ho sakta"
                });
            }

            var payments = new[]
            {
                new { amt = upi,  mode = "UPI"  },
                new { amt = card, mode = "CARD" },
                new { amt = neft, mode = "NEFT" },
                new { amt = cash, mode = "CASH" }
            };

            foreach (var item in payments)
            {
                if (item.amt > 0)
                {
                    con.Bill_Payment.Add(new Bill_Payment
                    {
                        Order_Master_Id = BillId,
                        Order_Num = bill.Order_Number,
                        Amount = item.amt,
                        PayMode = item.mode,
                        Created_On = DateTime.Now,
                        Created_By = "",
                        Updated_On = "",
                        Updated_By = ""
                    });
                }
            }

            bill.Amt_Recived = bill.Amt_Recived + totalPaid;
            bill.Balance_Amt = bill.Grand_total - bill.Amt_Recived;

            bill.Updated_On = DateTime.Now.ToString();
            bill.Updated_By = "";

            con.SaveChanges();

            return Json(new { success = true });
        }

        // Bill_Payment show 
        public IActionResult GetPaymentHistory(int billId)
        {
            var data = con.Bill_Payment
                .Where(x => x.Order_Master_Id == billId)
                .OrderByDescending(x => x.Created_On)
                .Select(x => new
                {
                    x.PayMode,
                    x.Amount,
                    x.Created_On
                })
                .ToList();

            return Json(data);
        }
        public IActionResult User_Show()
        {
            var data = con.User_Reg.ToList();
            return View(data);
        }

        public async Task<IActionResult> Searchs(string Keyword)
        {
            if (string.IsNullOrEmpty(Keyword))
            {
                var allData = await con.User_Reg.ToListAsync();
                return Json(allData);
            }

            var result = await con.User_Reg.Where(x => x.User_Name.Contains(Keyword) || x.User_Mobile.Contains(Keyword)).ToListAsync();
            return Json(result);
        }


        // Deshboard logout

        [HttpPost]
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return RedirectToAction("LoginPage","User");
        }


        // Sell bill Print
        public IActionResult BillPrint(string OrdNumber)
        {
            var billMaster = con.Bill_Master
                .FirstOrDefault(x => x.Order_Number == OrdNumber);

            if (billMaster == null)
            {
                return NotFound();
            }

            var customer = con.Customer_Details
                .FirstOrDefault(x => x.Id == billMaster.Customer_ID);

            var billPayments = con.Bill_Payment
                .Where(x => x.Order_Num == OrdNumber)
                .ToList();

            var billDetails = con.Bill_Details
                .Where(x => x.Order_Num == OrdNumber)
                .ToList();

            PrintView model = new PrintView()
            {
                Bill_Master = billMaster,
                Customer_Details = customer,
                Bill_Payment = billPayments,
                Bill_Details = billDetails
            };

            return View(model);
        }


        // Stock Show
        public IActionResult Stock_Show()
        {
            var data = con.Stock_Product.ToList();
            return View(data);
        }

        // Stock Update

        public IActionResult Stock_Update(int id)
        {

            var data = con.Stock_Product.Find(id);
            return View(data);
        }



        [HttpPost]

        public IActionResult Stock_Update(Stock_Product data)
        {
            var exitedata = con.Stock_Product.Find(data.ID);

            if (exitedata != null)
            {
                exitedata.Quantity = data.Quantity;
                exitedata.UnitRate = data.UnitRate;
                exitedata.MRP = data.MRP;

                con.Stock_Product.Update(exitedata);
                con.SaveChanges();
            }

            return RedirectToAction("Stock_Show");
        }

        

        



    }

}
