using ITNS.ERP.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Synchronizer.Notification.Model
{
    public class VMInvoice
    {
        public VMInvoice() { }

        public string Folio { get; set; }
        public string UUID { get; set; }
        public string InvoiceDate { get; set; }
        public string PaidDate { get; set; }
        public string Currency { get; set; }

        public decimal Total { get; set; }
        public double Day { get; set; }
        public string OrdenCompra { get; set; }

        public string CustumerName { get; set; }
        public string CustumerEmail { get; set; }
        public string SellerEmail { get; set; }

        public VMInvoice(CFDI_Invoice In)
        {
            this.Folio = string.Format("{0}{1}", In.Company.CompanyStartFolio.PrefixInvoice, In.Folio.ToString("#####")); ;
            this.UUID = In.UUID;

            this.InvoiceDate = In.Created_Date.ToShortDateString();



            this.CustumerEmail = In.Customer.Email;
            this.CustumerName = In.Customer.Name;
            if (In.CFDI_InvoiceItem.FirstOrDefault().SaleItem == null)
                this.SellerEmail = In.Customer.User == null ? "" : In.Customer.User.Email;
            else
                this.SellerEmail = In.CFDI_InvoiceItem.FirstOrDefault().SaleItem.Sale.User_Seller == null ? "" : In.CFDI_InvoiceItem.FirstOrDefault().SaleItem.Sale.User_Seller.Email;

            int PaidDay = In.CFDI_InvoiceItem.Any(a => a.SaleItem != null) ? In.CFDI_InvoiceItem.FirstOrDefault().SaleItem.Sale.PaymentTerms.Days : In.Customer.PaymentTerms.Days;


            if (In.Cat_TypeInvoiceId_FK == 1)
            {
                if (In.CFDI_InvoiceItem.Any(w => w.PickingListItem != null))
                {
                    if (In.CFDI_InvoiceItem.Any(w => w.PickingListItem.PickingList.Transit != null))
                    {
                        var d = In.CFDI_InvoiceItem.Where(w => w.PickingListItem.PickingList.Transit != null).Max(m => m.PickingListItem.PickingList.Transit.Name);
                        if (d != null && d != "")
                        {
                            PaidDay += Convert.ToInt32(d);
                        }
                    }

                    if (In.CFDI_InvoiceItem.Any(w => w.PickingListItem.SaleItem != null))
                        this.OrdenCompra = In.CFDI_InvoiceItem.Where(w => w.PickingListItem.SaleItem != null).FirstOrDefault().SaleItem.Sale.PurchaseOrder;
                }
            }

            if (In.Company.CompanySystemAlteration.StartDateCanBeModifiedForCreditDays && In.Cat_TypeInvoiceId_FK == 1 && In.StartDateForCreditDays != null)
            {
                this.PaidDate = In.StartDateForCreditDays.Value.AddDays(PaidDay).ToShortDateString();
                this.Day = Math.Ceiling((In.StartDateForCreditDays.Value.AddDays(PaidDay) - DateTime.Now).TotalDays);
            }
            else
            {
                this.PaidDate = In.Created_Date.AddDays(PaidDay).ToShortDateString();
                this.Day = Math.Ceiling((In.Created_Date.AddDays(PaidDay) - DateTime.Now).TotalDays);
            } 
            this.Currency = In.Currency.Code;
            this.Total = In.ToPay;
        }
    }
}
