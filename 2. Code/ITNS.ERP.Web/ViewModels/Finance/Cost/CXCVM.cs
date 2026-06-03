using ITNS.ERP.Model;
using ITNS.ERP.Services.Stamped.Utilities;
using ITNS.ERP.Web.ViewModels.Bank;
using System;
using System.Collections.Generic;
using System.Linq; 
using System.Web.Mvc;

namespace ITNS.ERP.Web.ViewModels.Finance
{
    public class CXCVM
    {
        public CXCVM()
        { }

        public int InvoiceId { get; set; }
        public string FolioInvoice { get; set; }
        public string FoliosSale { get; set; }
        public string UUID { get; set; }
        public int SaleId { get; set; }
        public int CompanyId { get; set; }
        public string Company { get; set; }
        public int CustomerId { get; set; }
        public string Customer { get; set; } 
        public int? CurrencyId { get; set; }
        public string Currency { get; set; }
        public decimal Amount { get; set; }
        public decimal ToPay { get; set; }
        public decimal AmountER { get; set; }
        public decimal ExchangeRate { get; set; }
        public decimal ExchangeRateToDay { get; set; }
        public decimal Total { get; set; }
        public decimal SubTotal { get; set; }
        public decimal Imp { get; set; }
        public int PaymentDays { get; set; }
        public string SaleFolio { get; set; }
        public decimal AamountPayable { get; set; }
        public string InvoiceDate { get; set; }
        public int StatusID { get; set; }
        public string Status { get; set; }
        public DateTime PaymentDate { get; set; }
        public DateTime? Date_Bank { get; set; }
        public string PaymentDate_Text { get; set; }
        public DateTime LimitPaymentDate { get; set; } 
        public double PaymentDaysActual { get; set; }

        public string FolioBankTran { get; set; }
        public int? BankTranId { get; set; }
        public string TransactionDate { get; set; }
        public string Reference { get; set; }
        public string BankName { get; set; }

        public string ShipTo { get; set; }
        public string Observation { get; set; }
        public string PurchaseOrder { get; set; }
        public int TypeInvoiceId  { get; set; }
        public List<SelectListItem> BankTransaction { get; set; }
        public List<SelectListItem> CP { get; set; } 
        public List<SelectListItem> InvoiceFileName { get; set; }
        public int? SellerId { get; set; }
        public string Seller { get; set; }
        public string Warehouse { get; set; }
        public decimal? CreditLimit { get; set; }
        public decimal ? CreditUsed { get; set; }
        public int? InvoiceTranslateId { get; set; }
        public int? CreditNoteId { get; set; }
        public int? FinancialCreditNoteId { get; set; }
        public int? ServiceInvoiceId { get; set; }
        public int? AdvanceId { get; set; } 
        public int position { get; set; }
        public string PaymentMethod { get; set; }
        public string WayToPay { get; set; }

        public CXCVM(Model.CFDI_Invoice Pin)
        {
            string Prefix = Pin.Cat_TypeInvoiceId_FK == 1 || Pin.Cat_TypeInvoiceId_FK == 4 || Pin.Cat_TypeInvoiceId_FK == 5 ? Pin.Company.CompanyStartFolio.PrefixInvoice : Pin.Company.CompanyStartFolio.PrefixCreditNote;
            this.UUID = Pin.UUID;
            this.SubTotal = Pin.SubTotal;
            this.PaymentMethod = Pin.SAT_PaymentMethod == null ? "" : Pin.SAT_PaymentMethod.Code;
            this.WayToPay = Pin.SAT_WayToPay == null ? "" : Pin.SAT_WayToPay.Name;

            if (Pin.Cat_TypeInvoiceId_FK == 6)
                Prefix = "CP";

            if (Pin.Cat_TypeInvoiceId_FK == 8)
                Prefix = "FC";

            if (Pin.Cat_TypeInvoiceId_FK == 7)
                Prefix = "TAS";

            this.InvoiceId = Pin.Id;
            this.TypeInvoiceId = Pin.Cat_TypeInvoiceId_FK.Value;
            if(Pin.CFDI_InvoiceChildren != null && Pin.CFDI_InvoiceChildren.Count > 0)
            {
                this.InvoiceTranslateId = Pin.CFDI_InvoiceChildren.FirstOrDefault().Id;
            }
            if(Pin.Cat_TypeInvoiceId_FK == 3)
            {
                this.CreditNoteId = Pin.Id;
            }
            if(Pin.Cat_TypeInvoiceId_FK == 2)
            {
                this.FinancialCreditNoteId = Pin.Id;
            }
            if(Pin.Cat_TypeInvoiceId_FK == 5)
            {
                this.ServiceInvoiceId = Pin.Id;
            }
            if(Pin.Cat_TypeInvoiceId_FK == 4)
            {
                this.AdvanceId = Pin.Id;
            }
            this.FolioInvoice = string.Format("{0}{1}", Prefix, Pin.Folio.ToString("#####"));
            this.CompanyId = Pin.Cat_CompanyId_FK;
            this.Company = string.Format("{0} | {1}  ", Pin.Company.Name, Pin.Company.RFC);
            this.CustomerId = Pin.Cat_CustomerId_FK;
            this.Customer = string.Format("{0} | {1}  ", Pin.Customer.Code, Pin.Customer.Name); ;
            this.CurrencyId = Pin.Cat_CurrencyId_FK;
            this.Currency = Pin.Currency.Code;
            this.StatusID = Pin.InvoiceStatusId_FK;
            this.Status = Pin.InvoiceStatus.Name;
            this.ExchangeRateToDay = Pin.Currency.ExchangeRate;
            if (Prefix != "CP")
            {
                this.Total = Pin.Total;
                this.Amount = Pin.ToPay;
                this.ToPay = Pin.ToPay;
                this.ExchangeRate = Pin.ExchangeRate;
                this.AmountER = Total * ExchangeRate;
            }
            else
            {
                if (Pin.BankTransaction != null && Pin.BankTransaction.Count > 0)
                {
                    this.BankTranId = Pin.BankTransaction.FirstOrDefault().Id;
                    this.Total = Pin.BankTransaction.FirstOrDefault().Deposit;
                    this.Amount = Pin.BankTransaction.FirstOrDefault().Deposit;
                    this.ToPay = Pin.BankTransaction.FirstOrDefault().Deposit;
                    this.ExchangeRate = Pin.BankTransaction.FirstOrDefault().Bank.Currency.ExchangeRate;
                    this.AmountER = Total * ExchangeRate;
                }

            }
            this.PaymentDays = Pin.CFDI_InvoiceItem.Any(a=> a.SaleItem!=null)? Pin.CFDI_InvoiceItem.FirstOrDefault().SaleItem.Sale.PaymentTerms.Days: Pin.Customer.PaymentTerms==null?0: Pin.Customer.PaymentTerms.Days;
            this.SaleId = Pin.CFDI_InvoiceItem.Any(a => a.SaleItem != null) ? Pin.CFDI_InvoiceItem.FirstOrDefault().SaleItem.SA_SaleId_FK : 0;
            this.SaleFolio = Pin.CFDI_InvoiceItem.Any(a => a.SaleItem != null) ? string.Format("{0}{1}", Pin.Company.CompanyStartFolio.PrefixSale, Pin.CFDI_InvoiceItem.FirstOrDefault().SaleItem.Sale.Folio.ToString("#####")) : "";

            if (Pin.Cat_TypeInvoiceId_FK == 1&& Pin.Company.CompanySystemAlteration.StartDateCanBeModifiedForCreditDays && Pin.StartDateForCreditDays!=null)//Factura
            {
                this.PaymentDate = Pin.StartDateForCreditDays.Value.Date;
                this.PaymentDate_Text = Pin.StartDateForCreditDays.Value.ToShortDateString();
           
            }
            else
            {
                this.PaymentDate = Pin.Created_Date.Date;
                this.PaymentDate_Text = Pin.Created_Date.ToShortDateString();
                
            }
            if (Pin.Cat_TypeInvoiceId_FK == 1)
            {
                if (Pin.CFDI_InvoiceItem.Any(w => w.PickingListItem != null))
                    if (Pin.CFDI_InvoiceItem.Any(w => w.PickingListItem.PickingList.Transit != null))
                    {
                        var d = Pin.CFDI_InvoiceItem.Where(w => w.PickingListItem.PickingList.Transit != null).Max(m => m.PickingListItem.PickingList.Transit.Name);
                        if (d != null && d != "")
                        {
                            this.PaymentDays += Convert.ToInt32(d);
                        }
                    }
            }
            this.LimitPaymentDate = PaymentDate.AddDays(this.PaymentDays);
            this.PaymentDaysActual = Math.Ceiling((LimitPaymentDate - DateTime.Now.Date).TotalDays);

            this.Observation = Pin.Observations;
            int? TypeOperationId = null;
            
            if(Pin != null)
            {
                if (Pin.Customer.CreditLimit)
                {
                    this.CreditLimit = Pin.Customer.CreditLimitValue;
                    if (this.CreditLimit > 1)
                        this.CreditUsed = Pin.Customer.CreditUsed / Pin.Customer.CreditLimitValue;
                    else
                        this.CreditUsed = 0;
                }
                else
                {
                    this.CreditUsed = 0;
                }
            }

            if (Pin != null)
            {
                if (Pin.CFDI_InvoiceItem != null)
                {
                    foreach (var item in Pin.CFDI_InvoiceItem)
                    {
                        if (item.SaleItem != null)
                        {
                            if (item.SaleItem.Sale != null)
                            {
                                if (item.SaleItem.Sale.User_Seller != null)
                                {
                                    this.SellerId = item.SaleItem.Sale.SellerId_FK;
                                    this.Seller = item.SaleItem.Sale.User_Seller.FullName;
                                }
                            }
                            else
                                this.Seller = "";
                        }
                        else
                            this.Seller = "";
                    }
                }
                else
                    this.Seller = "";
            }
            else
                this.Seller = "";



            if (Pin.Seller != null)
            {
                this.SellerId = Pin.Seller.Id;
                this.Seller = Pin.Seller.FullName;
            }

            this.Warehouse = Pin.Warehouse ==null ? Pin.CFDI_InvoiceItem.Count==0?"": Pin.CFDI_InvoiceItem.FirstOrDefault().SaleItem?.Sale?.Warehouse.Name: Pin.Warehouse?.Name;
            if (Pin.CustomerShipTo != null)
            {
                this.ShipTo = Pin.CustomerShipTo.Name;
                TypeOperationId = Pin.CustomerShipTo.TypeOperationId;
            }
            else
            {
                if (Pin.CFDI_InvoiceItem!=null && Pin.CFDI_InvoiceItem.Count() > 0)
                    if (Pin.CFDI_InvoiceItem.FirstOrDefault().PickingListItem != null)
                    {
                        this.ShipTo = Pin.CFDI_InvoiceItem.FirstOrDefault().PickingListItem.PickingList.Sale.CustomerShipTo.Name;
                        TypeOperationId = Pin.CFDI_InvoiceItem.FirstOrDefault().PickingListItem.PickingList.Sale.CustomerShipTo.TypeOperationId;
                        //this.Seller = Pin.CFDI_InvoiceItem.FirstOrDefault().PickingListItem.SaleItem.Sale.User_Seller.FullName;
                        //this.SellerId = Pin.CFDI_InvoiceItem.FirstOrDefault().PickingListItem.SaleItem.Sale.SellerId_FK;
                    }
            }
            if (Pin.Cat_TypeInvoiceId_FK == 2 || Pin.Cat_TypeInvoiceId_FK == 3 || Pin.Cat_TypeInvoiceId_FK == 6)
            {
                this.Total *= -1;
                this.AmountER *= -1;
            }

            if (Pin.TransactionInvoice.Count() != 0)
            {
                BankTransaction = new List<SelectListItem>();
                CP = new List<SelectListItem>();
                foreach (var tin in Pin.TransactionInvoice)
                {
                    SelectListItem item = new SelectListItem();
                    item.Value = tin.Bk_BankTransactionId_FK + "";
                    item.Text = string.Format("{0}{1} | {2} | {3} ", Pin.Company.CompanyStartFolio.PrefixBankTran, tin.BankTransaction.Folio.ToString("0000"), tin.BankTransaction.Date_Bank.Value.ToShortDateString(), tin.BankTransaction.Bank.Name);
                    BankTransaction.Add(item);
                    this.Date_Bank = Pin.TransactionInvoice.Max(s => s.BankTransaction.Date_Bank);
                    item = new SelectListItem();
                    if (tin.BankTransaction.CFDI_Invoice != null)
                    {
                        if (tin.BankTransaction.CFDI_Invoice.UUID != null)
                        {
                            item.Value = tin.Bk_BankTransactionId_FK + "";
                            item.Text = string.Format("{0}{1}  ", "CP", tin.BankTransaction.CFDI_Invoice.Folio.ToString("0000"));
                            CP.Add(item);

                            this.PaymentMethod = tin.BankTransaction.CFDI_Invoice.SAT_PaymentMethod == null ? "" : tin.BankTransaction.CFDI_Invoice.SAT_PaymentMethod.Code;
                            this.WayToPay = tin.BankTransaction.CFDI_Invoice.SAT_WayToPay == null ? "" : tin.BankTransaction.CFDI_Invoice.SAT_WayToPay.Name;
                        }
                    }
                }
            }

            PurchaseOrder = "";
            if (Pin.Cat_TypeInvoiceId_FK == 1)
            {
                if (Pin.CFDI_InvoiceItem.FirstOrDefault().SaleItem != null)
                {
                    Warehouse_LotItem LotItemParent = new Warehouse_LotItem();
                    if (Pin.CFDI_InvoiceItem.Count > 0)
                        foreach (var i in Pin.CFDI_InvoiceItem)
                        {
                            if (i.PickingListItem != null)
                            {
                                if (LotItemParent.ReceptionItem.Count > 0)
                                {
                                    LotItemParent = GetLotItemParent(i.PickingListItem.PickingListItemLot.FirstOrDefault().Warehouse_LotItem);
                                    string folio = string.Format("{0}{1}", Pin.Company.CompanyStartFolio.PrefixPurchaseOrder,
                                        LotItemParent.ReceptionItem.FirstOrDefault().PurchaseOrderItem.PurchaseOrder.Folio);

                                    if (!PurchaseOrder.Contains(folio))
                                        PurchaseOrder += " " + folio;
                                }
                            }
                        }
                }
            }
            else
            if (Pin.Cat_TypeInvoiceId_FK == 3)
            {
                if (Pin.InvoiceRelationNC != null && Pin.InvoiceRelationNC.Count > 0)
                {
                    if (Pin.InvoiceRelationNC.FirstOrDefault().Invoice_AP != null)
                    {
                        if (Pin.InvoiceRelationNC.FirstOrDefault().Invoice_AP.CFDI_InvoiceItem.FirstOrDefault().SaleItem != null)
                        {
                            Warehouse_LotItem LotItemParent = new Warehouse_LotItem();
                            if (Pin.InvoiceRelationNC.Count > 0)
                            {
                                foreach (var i in Pin.InvoiceRelationNC.FirstOrDefault().Invoice_AP.CFDI_InvoiceItem)
                                {
                                    if (i.PickingListItem != null)
                                    {
                                        if (LotItemParent.ReceptionItem.Count > 0)
                                        {
                                            LotItemParent = GetLotItemParent(i.PickingListItem.PickingListItemLot.FirstOrDefault().Warehouse_LotItem);
                                            string folio = string.Format("{0}{1}", Pin.Company.CompanyStartFolio.PrefixPurchaseOrder,
                                                LotItemParent.ReceptionItem.FirstOrDefault().PurchaseOrderItem.PurchaseOrder.Folio);

                                            if (!PurchaseOrder.Contains(folio))
                                                PurchaseOrder += " " + folio;
                                        }
                                    }
                                }
                            }
                        }
                    }
                }
            }
            else
            if (Pin.Cat_TypeInvoiceId_FK == 6)
            {
                if (Pin.BankTransaction.Count > 0)
                    foreach (var invoice in Pin.BankTransaction.FirstOrDefault().TransactionInvoice)
                    {
                        if (invoice.Invoice.CFDI_InvoiceItem.FirstOrDefault().SaleItem != null)
                        {
                            Warehouse_LotItem LotItemParent = new Warehouse_LotItem();
                            foreach (var i in invoice.Invoice.CFDI_InvoiceItem)
                            {
                                if (i.PickingListItem != null)
                                {
                                    if (LotItemParent.ReceptionItem.Count > 0)
                                    {
                                        LotItemParent = GetLotItemParent(i.PickingListItem.PickingListItemLot.FirstOrDefault().Warehouse_LotItem);
                                        string folio = string.Format("{0}{1}", Pin.Company.CompanyStartFolio.PrefixPurchaseOrder,
                                            LotItemParent.ReceptionItem.FirstOrDefault().PurchaseOrderItem.PurchaseOrder.Folio);

                                        if (!PurchaseOrder.Contains(folio))
                                            PurchaseOrder += " " + folio;
                                    }
                                }

                            }
                        }
                    }
            }
            else
                if (Pin.Cat_TypeInvoiceId_FK == 4 && Pin.InvoiceStatusId_FK == 5)
            {
                if(Pin.InvoiceRelationOR !=null)
                if (Pin.InvoiceRelationOR.Where(w => w.Invoice_NC.InvoiceStatusId_FK != 9).Count() != 0)
                {
                    var usado = Pin.InvoiceRelationOR.Where(w => w.Invoice_NC.InvoiceStatusId_FK != 9).Sum(s => s.Amount);
                    this.Amount = Pin.Total - usado;
                    this.AmountER = (Pin.Total - usado) * Pin.ExchangeRate;
                    this.ToPay = this.AmountER;
                }
                else
                {
                    this.ToPay = Pin.Total;
                }
            }
        }

        public CXCVM(Model.Sale Pin)
        {
            string Prefix =   Pin.Company.CompanyStartFolio.PrefixSale;
              
            this.SaleId = Pin.Id;//this.InvoiceId = Pin.Id;
            this.FolioInvoice = string.Format("{0}{1}", Prefix, Pin.Folio.ToString("#####"));
            this.CompanyId = Pin.Cat_CompanyId_FK;
            this.Company = string.Format("{0} | {1}  ", Pin.Company.Name, Pin.Company.RFC);
            this.CustomerId = Pin.Cat_CustomerId_FK;
            this.Customer = string.Format("{0} | {1}  ", Pin.Customer.Code, Pin.Customer.Name); ;
            this.CurrencyId = Pin.Cat_CurrencyId_FK;
            this.Currency = Pin.Currency.Code;
            //this.TypeInvoiceId = 1;
            this.ExchangeRateToDay = Pin.Currency.ExchangeRate;
            
            this.PaymentDays = Pin.PaymentTerms.Days ;

            this.PaymentDate = Pin.Created_Date;
            this.PaymentDate_Text = Pin.Created_Date.ToShortDateString();
            this.LimitPaymentDate = PaymentDate.AddDays(this.PaymentDays);
            this.PaymentDaysActual = Math.Ceiling((LimitPaymentDate - DateTime.Now).TotalDays);
            this.Observation = Pin.Observations;
            this.Total = Pin.SaleItem.Sum(s => s.Quantity * s.UnitPrice);

            this.Seller = Pin.User_Seller!=null? Pin.User_Seller.FullName:"";
            this.SellerId = Pin.SellerId_FK;
            this.Warehouse =  Pin.Warehouse?.Name;
            if (Pin.SaleItem.Any(A=> A.CFDI_InvoiceItem.Count!=0))
                this.Total = Pin.SaleItem.Sum(s => s.Quantity * s.UnitPrice)-Pin.SaleItem.Sum(s => s.CFDI_InvoiceItem.Sum(ins => ins.Quantity * ins.UnitPrice));


            this.ExchangeRate = Pin.ExchangeRate;
            if (Pin != null)
            {
                if (Pin.Customer.CreditLimit)
                {
                    this.CreditLimit = Pin.Customer.CreditLimitValue;
                    if (this.CreditLimit > 1)
                        this.CreditUsed = Pin.Customer.CreditUsed / Pin.Customer.CreditLimitValue;
                    else
                        this.CreditUsed = 0;
                }
                else
                {
                    this.CreditUsed = 0;
                }
            }  
        }
         
        public CXCVM(BankTransaction Pin)
        {
            string Prefix = Pin.Bank.Company.CompanyStartFolio.PrefixBankTran;
            var Customer = Pin.TransactionInvoice.FirstOrDefault().Invoice.Customer;
            this.BankTranId = Pin.Id;//this.InvoiceId = Pin.Id;
            this.FolioInvoice = string.Format("{0}{1}", Prefix, Pin.Folio.ToString("#####"));
            this.CompanyId = Pin.Bank.Cat_CompanyId_FK;
            this.Company = string.Format("{0} | {1}  ", Pin.Bank.Company.Name, Pin.Bank.Company.RFC);
            this.CustomerId = Customer.Id;
            this.Customer = string.Format("{0} | {1}  ", Customer.Code, Customer.Name); ;
            this.CurrencyId = Pin.Bank.Cat_CurrencyId_FK;
            this.Currency = Pin.Bank.Currency.Code;
            this.TypeInvoiceId =6;
            this.ExchangeRateToDay = Pin.Bank.Currency.ExchangeRate;

            this.PaymentDays = Customer.PaymentTerms.Days;

            this.PaymentDate = Pin.Created_Date;
            this.PaymentDate_Text = Pin.Created_Date.ToShortDateString();
            this.LimitPaymentDate = PaymentDate.AddDays(this.PaymentDays);
            this.PaymentDaysActual = Math.Ceiling((LimitPaymentDate - DateTime.Now).TotalDays);
            this.Observation = Pin.Concept;
            this.Total = Pin.Deposit;
             


            this.ExchangeRate = Pin.ExchangeRate.Value;
            if (Pin != null)
            {
                if (Pin.TransactionInvoice.FirstOrDefault().Invoice.Customer.CreditLimit)
                {
                    this.CreditLimit = Customer.CreditLimitValue;
                    if (this.CreditLimit > 1)
                        this.CreditUsed = Customer.CreditUsed / Customer.CreditLimitValue;
                    else
                        this.CreditUsed = 0;
                }
                else
                {
                    this.CreditUsed = 0;
                }
            }
        }


        public CXCVM(Model.CXCCXPHistory Pin)
        {
            string Prefix = Pin.CFDI_Invoice.Cat_TypeInvoiceId_FK == 1 || Pin.CFDI_Invoice.Cat_TypeInvoiceId_FK == 4 || Pin.CFDI_Invoice.Cat_TypeInvoiceId_FK == 5 ? Pin.CFDI_Invoice.Company.CompanyStartFolio.PrefixInvoice : Pin.CFDI_Invoice.Company.CompanyStartFolio.PrefixCreditNote;

            if (Pin.CFDI_Invoice.Cat_TypeInvoiceId_FK == 6)
                Prefix = "CP";

            if (Pin.CFDI_Invoice.Cat_TypeInvoiceId_FK == 8)
                Prefix = "FC";

            if (Pin.CFDI_Invoice.Cat_TypeInvoiceId_FK == 7)
                Prefix = "TAS";

            this.InvoiceId = Pin.Id;
            this.TypeInvoiceId = Pin.CFDI_Invoice.Cat_TypeInvoiceId_FK.Value;
            if (Pin.CFDI_Invoice.CFDI_InvoiceChildren != null && Pin.CFDI_Invoice.CFDI_InvoiceChildren.Count > 0)
            {
                this.InvoiceTranslateId = Pin.CFDI_Invoice.CFDI_InvoiceChildren.FirstOrDefault().Id;
            }
            if (Pin.CFDI_Invoice.Cat_TypeInvoiceId_FK == 3)
            {
                this.CreditNoteId = Pin.Id;
            }
            if (Pin.CFDI_Invoice.Cat_TypeInvoiceId_FK == 2)
            {
                this.FinancialCreditNoteId = Pin.Id;
            }
            if (Pin.CFDI_Invoice.Cat_TypeInvoiceId_FK == 5)
            {
                this.ServiceInvoiceId = Pin.Id;
            }
            if (Pin.CFDI_Invoice.Cat_TypeInvoiceId_FK == 4)
            {
                this.AdvanceId = Pin.Id;
            }
            this.FolioInvoice = string.Format("{0}{1}", Prefix, Pin.CFDI_Invoice.Folio.ToString("#####"));
            this.CompanyId = Pin.CFDI_Invoice.Cat_CompanyId_FK;
            this.Company = string.Format("{0} | {1}  ", Pin.CFDI_Invoice.Company.Name, Pin.CFDI_Invoice.Company.RFC);
            this.CustomerId = Pin.CFDI_Invoice.Cat_CustomerId_FK;
            this.Customer = string.Format("{0} | {1}  ", Pin.CFDI_Invoice.Customer.Code, Pin.CFDI_Invoice.Customer.Name); ;
            this.CurrencyId = Pin.CFDI_Invoice.Cat_CurrencyId_FK;
            this.Currency = Pin.Currency.Code;
            this.StatusID = Pin.CFDI_Invoice.InvoiceStatusId_FK;
            this.Status = Pin.CFDI_Invoice.InvoiceStatus.Name;
            this.ExchangeRateToDay = Pin.Currency.ExchangeRate;
            if (Prefix != "CP")
            {
                this.Total = Pin.CFDI_Invoice.Total;
                this.Amount = Pin.ToPaid;
                this.ToPay = Pin.ToPaid;
                this.ExchangeRate = Pin.ExchangeRate;
                this.AmountER = Total * ExchangeRate;
            }
            else
            {
                if (Pin.CFDI_Invoice.BankTransaction != null && Pin.CFDI_Invoice.BankTransaction.Count > 0)
                {
                    this.BankTranId = Pin.CFDI_Invoice.BankTransaction.FirstOrDefault().Id;
                    this.Total = Pin.CFDI_Invoice.BankTransaction.FirstOrDefault().Deposit;
                    this.Amount = Pin.CFDI_Invoice.BankTransaction.FirstOrDefault().Deposit;
                    this.ToPay = Pin.CFDI_Invoice.BankTransaction.FirstOrDefault().Deposit;
                    this.ExchangeRate = Pin.CFDI_Invoice.BankTransaction.FirstOrDefault().Bank.Currency.ExchangeRate;
                    this.AmountER = Total * ExchangeRate;
                }

            }
            this.PaymentDays = Pin.CFDI_Invoice.CFDI_InvoiceItem.Any(a => a.SaleItem != null) ? Pin.CFDI_Invoice.CFDI_InvoiceItem.FirstOrDefault().SaleItem.Sale.PaymentTerms.Days : Pin.CFDI_Invoice.Customer.PaymentTerms.Days;
            this.SaleId = Pin.CFDI_Invoice.CFDI_InvoiceItem.Any(a => a.SaleItem != null) ? Pin.CFDI_Invoice.CFDI_InvoiceItem.FirstOrDefault().SaleItem.SA_SaleId_FK : 0;
            this.SaleFolio = Pin.CFDI_Invoice.CFDI_InvoiceItem.Any(a => a.SaleItem != null) ? string.Format("{0}{1}", Pin.CFDI_Invoice.Company.CompanyStartFolio.PrefixSale, Pin.CFDI_Invoice.CFDI_InvoiceItem.FirstOrDefault().SaleItem.Sale.Folio.ToString("#####")) : "";

            if(Pin.CFDI_Invoice.Cat_TypeInvoiceId_FK==1 && Pin.CFDI_Invoice.Company.CompanySystemAlteration.StartDateCanBeModifiedForCreditDays && Pin.CFDI_Invoice.StartDateForCreditDays != null)
            {
                this.PaymentDate = Pin.CFDI_Invoice.StartDateForCreditDays.Value;
                this.PaymentDate_Text = Pin.CFDI_Invoice.StartDateForCreditDays.Value.ToShortDateString();
            }
            else
            {
                this.PaymentDate = Pin.CFDI_Invoice.Created_Date;
                this.PaymentDate_Text = Pin.CFDI_Invoice.Created_Date.ToShortDateString();
            }
            

            this.LimitPaymentDate = PaymentDate.AddDays(this.PaymentDays);
            this.PaymentDaysActual = Math.Ceiling((LimitPaymentDate - Pin.Created_Date).TotalDays);
            this.Observation = Pin.CFDI_Invoice.Observations;
            int? TypeOperationId = null;

            if (Pin != null)
            {
                if (Pin.CFDI_Invoice.Customer.CreditLimit)
                {
                    this.CreditLimit = Pin.CFDI_Invoice.Customer.CreditLimitValue;
                    if (this.CreditLimit > 1)
                        this.CreditUsed = Pin.CFDI_Invoice.Customer.CreditUsed / Pin.CFDI_Invoice.Customer.CreditLimitValue;
                    else
                        this.CreditUsed = 0;
                }
                else
                {
                    this.CreditUsed = 0;
                }
            }

            if (Pin != null)
            {
                if (Pin.CFDI_Invoice.CFDI_InvoiceItem != null)
                {
                    foreach (var item in Pin.CFDI_Invoice.CFDI_InvoiceItem)
                    {
                        if (item.SaleItem != null)
                        {
                            if (item.SaleItem.Sale != null)
                            {
                                this.SellerId = item.SaleItem.Sale.SellerId_FK;
                                this.Seller = item.SaleItem.Sale.User_Seller.FullName;
                            }
                            else
                                this.Seller = "";
                        }
                        else
                            this.Seller = "";
                    }
                }
                else
                    this.Seller = "";
            }
            else
                this.Seller = "";


            if (Pin.CFDI_Invoice.Seller != null)
            {
                this.SellerId = Pin.CFDI_Invoice.Seller.Id;
                this.Seller = Pin.CFDI_Invoice.Seller.FullName;
            }

            this.Warehouse = Pin.CFDI_Invoice.Warehouse == null ? Pin.CFDI_Invoice.Sale?.Warehouse.Name : Pin.CFDI_Invoice.Warehouse?.Name;
            if (Pin.CFDI_Invoice.CustomerShipTo != null)
            {
                this.ShipTo = Pin.CFDI_Invoice.CustomerShipTo.Name;
                TypeOperationId = Pin.CFDI_Invoice.CustomerShipTo.TypeOperationId;
            }
            else
            {
                if (Pin.CFDI_Invoice.CFDI_InvoiceItem != null && Pin.CFDI_Invoice.CFDI_InvoiceItem.Count() > 0)
                    if (Pin.CFDI_Invoice.CFDI_InvoiceItem.FirstOrDefault().PickingListItem != null)
                    {
                        this.ShipTo = Pin.CFDI_Invoice.CFDI_InvoiceItem.FirstOrDefault().PickingListItem.PickingList.Sale.CustomerShipTo.Name;
                        TypeOperationId = Pin.CFDI_Invoice.CFDI_InvoiceItem.FirstOrDefault().PickingListItem.PickingList.Sale.CustomerShipTo.TypeOperationId; 
                    }
            }
            if (Pin.CFDI_Invoice.Cat_TypeInvoiceId_FK == 2 || Pin.CFDI_Invoice.Cat_TypeInvoiceId_FK == 3 || Pin.CFDI_Invoice.Cat_TypeInvoiceId_FK == 6)
            {
                this.Total *= -1;
                this.AmountER *= -1;
            }

            if (Pin.CFDI_Invoice.TransactionInvoice.Count() != 0)
            {
                BankTransaction = new List<SelectListItem>();
                CP = new List<SelectListItem>();
                foreach (var tin in Pin.CFDI_Invoice.TransactionInvoice)
                { 
                    SelectListItem item = new SelectListItem();
                    item.Value = tin.Bk_BankTransactionId_FK + "";
                    item.Text = string.Format("{0}{1} | {2}  ", Pin.CFDI_Invoice.Company.CompanyStartFolio.PrefixBankTran, tin.BankTransaction.Folio.ToString("0000"), tin.BankTransaction.Date_Bank.Value.ToShortDateString());
                    BankTransaction.Add(item);
                    this.Date_Bank = Pin.CFDI_Invoice.TransactionInvoice.Max(s => s.BankTransaction.Date_Bank);
                    item = new SelectListItem();
                    if (tin.BankTransaction.CFDI_Invoice != null)
                    {
                        if (tin.BankTransaction.CFDI_Invoice.UUID != null)
                        {
                            item.Value = tin.Bk_BankTransactionId_FK + "";
                            item.Text = string.Format("{0}{1}  ", "CP", tin.BankTransaction.CFDI_Invoice.Folio.ToString("0000"));
                            CP.Add(item);
                        }
                    }
                }
            }

            PurchaseOrder = "";
            if (Pin.CFDI_Invoice.Cat_TypeInvoiceId_FK == 1)
            {
                if (Pin.CFDI_Invoice.CFDI_InvoiceItem.FirstOrDefault().SaleItem != null)
                {
                    Warehouse_LotItem LotItemParent = new Warehouse_LotItem();
                    if (Pin.CFDI_Invoice.CFDI_InvoiceItem.Count > 0)
                        foreach (var i in Pin.CFDI_Invoice.CFDI_InvoiceItem)
                        {
                            if (i.PickingListItem != null)
                            {
                                if (LotItemParent.ReceptionItem.Count > 0)
                                {
                                    LotItemParent = GetLotItemParent(i.PickingListItem.PickingListItemLot.FirstOrDefault().Warehouse_LotItem);
                                    string folio = string.Format("{0}{1}", Pin.CFDI_Invoice.Company.CompanyStartFolio.PrefixPurchaseOrder,
                                        LotItemParent.ReceptionItem.FirstOrDefault().PurchaseOrderItem.PurchaseOrder.Folio);

                                    if (!PurchaseOrder.Contains(folio))
                                        PurchaseOrder += " " + folio;
                                }
                            }
                        }
                }
            }
            else
            if (Pin.CFDI_Invoice.Cat_TypeInvoiceId_FK == 3)
            {
                if (Pin.CFDI_Invoice.InvoiceRelationNC != null && Pin.CFDI_Invoice.InvoiceRelationNC.Count > 0)
                {
                    if (Pin.CFDI_Invoice.InvoiceRelationNC.FirstOrDefault().Invoice_AP != null)
                    {
                        if (Pin.CFDI_Invoice.InvoiceRelationNC.FirstOrDefault().Invoice_AP.CFDI_InvoiceItem.FirstOrDefault().SaleItem != null)
                        {
                            Warehouse_LotItem LotItemParent = new Warehouse_LotItem();
                            if (Pin.CFDI_Invoice.InvoiceRelationNC.Count > 0)
                            {
                                foreach (var i in Pin.CFDI_Invoice.InvoiceRelationNC.FirstOrDefault().Invoice_AP.CFDI_InvoiceItem)
                                {
                                    if (i.PickingListItem != null)
                                    {
                                        if (LotItemParent.ReceptionItem.Count > 0)
                                        {
                                            LotItemParent = GetLotItemParent(i.PickingListItem.PickingListItemLot.FirstOrDefault().Warehouse_LotItem);
                                            string folio = string.Format("{0}{1}", Pin.CFDI_Invoice.Company.CompanyStartFolio.PrefixPurchaseOrder,
                                                LotItemParent.ReceptionItem.FirstOrDefault().PurchaseOrderItem.PurchaseOrder.Folio);

                                            if (!PurchaseOrder.Contains(folio))
                                                PurchaseOrder += " " + folio;
                                        }
                                    }
                                }
                            }
                        }
                    }
                }
            }
            else
            if (Pin.CFDI_Invoice.Cat_TypeInvoiceId_FK == 6)
            {
                if (Pin.CFDI_Invoice.BankTransaction.Count > 0)
                    foreach (var invoice in Pin.CFDI_Invoice.BankTransaction.FirstOrDefault().TransactionInvoice)
                    {
                        if (invoice.Invoice.CFDI_InvoiceItem.FirstOrDefault().SaleItem != null)
                        {
                            Warehouse_LotItem LotItemParent = new Warehouse_LotItem();
                            foreach (var i in invoice.Invoice.CFDI_InvoiceItem)
                            {
                                if (i.PickingListItem != null)
                                {
                                    if (LotItemParent.ReceptionItem.Count > 0)
                                    {
                                        LotItemParent = GetLotItemParent(i.PickingListItem.PickingListItemLot.FirstOrDefault().Warehouse_LotItem);
                                        string folio = string.Format("{0}{1}", Pin.CFDI_Invoice.Company.CompanyStartFolio.PrefixPurchaseOrder,
                                            LotItemParent.ReceptionItem.FirstOrDefault().PurchaseOrderItem.PurchaseOrder.Folio);

                                        if (!PurchaseOrder.Contains(folio))
                                            PurchaseOrder += " " + folio;
                                    }
                                }

                            }
                        }
                    }
            }
        }
        public Warehouse_LotItem GetLotItemParent(Warehouse_LotItem wli)
        {
            if (wli.Warehouse_LotItem_Parent != null)
            {
                var Parent = GetLotItemParent(wli.Warehouse_LotItem_Parent);
                return Parent;
            }
            else
                return wli;
        }
    }
}
