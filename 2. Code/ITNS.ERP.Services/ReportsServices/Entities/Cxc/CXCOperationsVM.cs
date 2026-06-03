using ITNS.ERP.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Services.ReportsServices.Entities.Cxc
{
   public class CXCOperationsVM
    {
        public CXCOperationsVM()
        { }

       
        public string FolioInvoice { get; set; }
        public string CustomerCode { get; set; }
        public string Customer { get; set; }
        
        public string Currency { get; set; }
        public decimal Amount { get; set; }
        public decimal AmountER { get; set; }
        public decimal ExchangeRate { get; set; }
      
        public decimal Total { get; set; }
       
        public int PaymentDays { get; set; }
        public string SaleFolio { get; set; }
        public decimal AamountPayable { get; set; }
       
        public DateTime PaymentDate { get; set; }
       
        public string PaymentDate_Text { get; set; }
        public DateTime LimitPaymentDate { get; set; }
        public double PaymentDaysActual { get; set; }

       

        public string ShipTo { get; set; }
        public string Observation { get; set; }
        public string PurchaseOrder { get; set; }
        public int TypeInvoiceId { get; set; }
    
       
        public string Seller { get; set; }
        public decimal? CreditLimit { get; set; }
        public decimal? CreditUsed { get; set; }
       

        public CXCOperationsVM(Model.CFDI_Invoice Pin)
        {
            string Prefix = Pin.Cat_TypeInvoiceId_FK == 1 || Pin.Cat_TypeInvoiceId_FK == 4 || Pin.Cat_TypeInvoiceId_FK == 5 ? Pin.Company.CompanyStartFolio.PrefixInvoice : Pin.Company.CompanyStartFolio.PrefixCreditNote;

    
            if (Pin.Cat_TypeInvoiceId_FK == 6)
                Prefix = "CP";

            if (Pin.Cat_TypeInvoiceId_FK == 8)
                Prefix = "FC";

            if (Pin.Cat_TypeInvoiceId_FK == 7)
                Prefix = "TAS";

         
            this.TypeInvoiceId = Pin.Cat_TypeInvoiceId_FK.Value;



            

           


            this.FolioInvoice = string.Format("{0}{1}", Prefix, Pin.Folio.ToString("#####"));
                       this.Customer = Pin.Customer.Name;
            this.CustomerCode = Pin.Customer.Code;
                     this.Currency = Pin.Currency.Code;
            
            
            if (Prefix != "CP")
            {
                this.Total = Pin.Total;
                this.Amount = Pin.ToPay;
                this.ExchangeRate = Pin.ExchangeRate;
                this.AmountER = Total * ExchangeRate;
            }
            else
            {
                if (Pin.BankTransaction != null && Pin.BankTransaction.Count > 0)
                {
                    
                    this.Total = Pin.BankTransaction.FirstOrDefault().Deposit;
                    this.Amount = Pin.BankTransaction.FirstOrDefault().Deposit;
                    this.ExchangeRate = Pin.BankTransaction.FirstOrDefault().Bank.Currency.ExchangeRate;
                    this.AmountER = Total * ExchangeRate;
                }

            }
            this.PaymentDays = Pin.CFDI_InvoiceItem.Any(a => a.SaleItem != null) ? Pin.CFDI_InvoiceItem.FirstOrDefault().SaleItem.Sale.PaymentTerms.Days : Pin.Customer.PaymentTerms.Days;
            this.SaleFolio = Pin.CFDI_InvoiceItem.Any(a => a.SaleItem != null) ? string.Format("{0}{1}", Pin.Company.CompanyStartFolio.PrefixSale, Pin.CFDI_InvoiceItem.FirstOrDefault().SaleItem.Sale.Folio.ToString("#####")) : "";

            if (Pin.Cat_TypeInvoiceId_FK == 1 && Pin.Company.CompanySystemAlteration.StartDateCanBeModifiedForCreditDays && Pin.StartDateForCreditDays != null)//Factura
            {
                this.PaymentDate = Pin.StartDateForCreditDays.Value;
                this.PaymentDate_Text = Pin.StartDateForCreditDays.Value.ToShortDateString();

            }
            else
            {
                this.PaymentDate = Pin.Created_Date;
                this.PaymentDate_Text = Pin.Created_Date.ToShortDateString();

            }

            this.LimitPaymentDate = PaymentDate.AddDays(this.PaymentDays);
            this.PaymentDaysActual = Math.Ceiling((LimitPaymentDate - DateTime.Now).TotalDays);

            this.Observation = Pin.Observations;
            int? TypeOperationId = null;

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

            if (Pin != null)
            {
                if (Pin.CFDI_InvoiceItem != null)
                {
                    foreach (var item in Pin.CFDI_InvoiceItem)
                    {
                        if (item.SaleItem == null)
                            continue;

                        if (item.SaleItem.Sale == null)
                            continue;

                        if (item.SaleItem.Sale.User_Seller == null)
                            continue;

                        
                        this.Seller = item.SaleItem.Sale.User_Seller.FullName;
                    }
                }

            }
            else
                this.Seller = "";

            if (Pin.CustomerShipTo != null)
            {
                this.ShipTo = Pin.CustomerShipTo.Name;
                TypeOperationId = Pin.CustomerShipTo.TypeOperationId;
            }
            else
            {
                if (Pin.CFDI_InvoiceItem != null && Pin.CFDI_InvoiceItem.Count() > 0)
                    if (Pin.CFDI_InvoiceItem.FirstOrDefault().PickingListItem != null)
                    {
                        this.ShipTo = Pin.CFDI_InvoiceItem.FirstOrDefault().PickingListItem.PickingList.Sale.CustomerShipTo.Name;
                        TypeOperationId = Pin.CFDI_InvoiceItem.FirstOrDefault().PickingListItem.PickingList.Sale.CustomerShipTo.TypeOperationId;
                       
                    }
            }
            if (Pin.Cat_TypeInvoiceId_FK == 2 || Pin.Cat_TypeInvoiceId_FK == 3 || Pin.Cat_TypeInvoiceId_FK == 6)
            {
                this.Total *= -1;
                this.AmountER *= -1;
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
                                    LotItemParent =_Utils._Utilities.GetLotItemParent(i.PickingListItem.PickingListItemLot.FirstOrDefault().Warehouse_LotItem);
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
                                            LotItemParent =_Utils._Utilities.GetLotItemParent(i.PickingListItem.PickingListItemLot.FirstOrDefault().Warehouse_LotItem);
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
                                        LotItemParent =_Utils._Utilities.GetLotItemParent(i.PickingListItem.PickingListItemLot.FirstOrDefault().Warehouse_LotItem);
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
}
