using ITNS.ERP.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Synchronizer.Notification.Model
{
    class VMReception
    {
        public int PurchaseOrderId { get; set; }
        public int PurchaseOrder { get; set; }
        public string PurchaseOrderFolio { get; set; }
        public int Reception { get; set; }
        public string ReceptionFolio { get; set; }
        public int ReceptionId { get; set; }
        public DateTime DatePurchaseOrder { get; set; }
        public DateTime PurchaseOrderRequiredDate { get; set; }
        public DateTime ReceptionDate { get; set; }
        public string Provider { get; set; }
        public string Warehouse { get; set; }
        public bool? Received { get; set; }
        public bool OnTime { get; set; }
        public decimal ExchangeRate { get; set; }
        public bool Foreign { get; set; }
        public int? PedimentoId { get; set; }
        public string Pedimento { get; set; }
        public bool Select { get; set; }
        public bool Closed { get; set; }
        public bool Invoice { get; set; }
        public bool InvoiceC { get; set; }
        public bool RecivedLate { get; set; }
        public decimal Efficiency { get; set; }
        public string Requisitions { get; set; } 

        public bool DirectPurchase { get; set; }
        public bool ArticleService { get; set; }//Article=true, service=false
        public bool PO_RelatedToAProject { get; set; }

        //pallets
        public bool LotQuantity { get; set; }
        public int? Cat_UnitMeasurementId { get; set; }
        public decimal? Quantity { get; set; }
        public string PalletDescription { get; set; }
        public bool Cancelled { get; set; }
        public bool IsEntryNote { get; set; }
        public bool Inspection { get; set; }
        public bool IsInvoicePaymed { get; set; }

        public VMReception(PurchaseOrder po, bool WithInvoice)
        {
            this.PurchaseOrderId = po.Id;
            this.PurchaseOrder = po.Folio;
            this.PurchaseOrderFolio = string.Format("{0}{1}", po.Company.CompanyStartFolio.PrefixPurchaseOrder, po.Folio);
            this.DatePurchaseOrder = po.Created_Date;
            this.PurchaseOrderRequiredDate = po.RequiredDate;
            this.Received = po.Received;
            this.Provider = string.Format("{0} | {1}", po.Provider.Code, po.Provider.Name);
            this.Warehouse = string.Format("{0} | {1}", po.Warehouse.Code, po.Warehouse.Name);
            this.OnTime = true;
            this.Inspection = po.Warehouse.Inspection;
            if (po.PPInvoiceOC.Count > 0 && po.PPInvoiceOC.Any(a => !a.PPInvoice.Complement && !a.PPInvoice.Advance))
            {
                if (po.PPInvoiceOC.Where(a => !a.PPInvoice.Complement && !a.PPInvoice.Advance).FirstOrDefault().PPInvoice.WinLostHistoryItem.Count == 0)
                    this.ExchangeRate = po.PPInvoiceOC.Where(a => !a.PPInvoice.Complement && !a.PPInvoice.Advance).FirstOrDefault().PPInvoice.Rate;
                else
                    this.ExchangeRate = po.PPInvoiceOC.Where(a => !a.PPInvoice.Complement && !a.PPInvoice.Advance).FirstOrDefault().PPInvoice.WinLostHistoryItem.OrderByDescending(S => S.Created_Date).FirstOrDefault().ExchangeRate_OR;
            }
            else
                this.ExchangeRate = po.Quotation.Currency.ExchangeRate;

            this.Foreign = po.Provider.Foreign;
            this.InvoiceC = false;
            this.RecivedLate = false;
            if (WithInvoice)
            {
                this.Invoice = po.PPInvoiceOC.Where(w => (w.PPInvoice.PP_InvoiceStatusID_FK != 9 || (w.PPInvoice.PP_InvoiceStatusID_FK != 2 && w.PPInvoice.FromPortalP)) && !w.PPInvoice.Complement && !w.PPInvoice.Advance && !w.PPInvoice.CreditNote).Any();
                this.InvoiceC = po.PPInvoiceOC.Where(w => (w.PPInvoice.PP_InvoiceStatusID_FK != 9 || (w.PPInvoice.PP_InvoiceStatusID_FK != 2 && w.PPInvoice.FromPortalP)) && w.PPInvoice.Complement && !w.PPInvoice.Advance && !w.PPInvoice.CreditNote).Any();
                if (this.InvoiceC && this.Invoice)
                {
                    DateTime InvoceD = po.PPInvoiceOC.Where(w => (w.PPInvoice.PP_InvoiceStatusID_FK != 9 || (w.PPInvoice.PP_InvoiceStatusID_FK != 2 && w.PPInvoice.FromPortalP)) && w.PPInvoice.Complement && !w.PPInvoice.Advance && !w.PPInvoice.CreditNote).FirstOrDefault().PPInvoice.Created_Date;
                    var diffOfDates = DateTime.Now - InvoceD;
                    if (diffOfDates.Days > 3)
                        this.RecivedLate = true;
                }
            }
            else
            {
                this.Invoice = true;
                this.InvoiceC = true;
            }

            if (DateTime.Now > po.RequiredDate)
                this.OnTime = false;
              
            this.DirectPurchase = po.DirectPurchase;
            this.ArticleService = po.ArticleService;
            this.PO_RelatedToAProject = po.PO_RelatedToAProject;

            //this.IsEntryNote = (po.Reception.Any(a => a.ReceptionItem.Any(b => b.ReceptionItemItems.Any())));
        }

        public VMReception(PurchaseOrder po, bool WithInvoice, bool LotQuantity)
        {
            this.PurchaseOrderId = po.Id;
            this.PurchaseOrder = po.Folio;
            this.PurchaseOrderFolio = string.Format("{0}{1}", po.Company.CompanyStartFolio.PrefixPurchaseOrder, po.Folio);
            this.DatePurchaseOrder = po.Created_Date;
            this.PurchaseOrderRequiredDate = po.RequiredDate;
            this.Received = po.Received;
            this.Provider = string.Format("{0} | {1}", po.Provider.Code, po.Provider.Name);
            this.Warehouse = string.Format("{0} | {1}", po.Warehouse.Code, po.Warehouse.Name);
            this.OnTime = true;
            this.Inspection = po.Warehouse.Inspection;
            if (po.PPInvoiceOC.Count > 0 && po.PPInvoiceOC.Any(a => !a.PPInvoice.Complement && !a.PPInvoice.Advance))
            {
                if (po.PPInvoiceOC.Where(a => !a.PPInvoice.Complement && !a.PPInvoice.Advance && !a.PPInvoice.CreditNote).FirstOrDefault().PPInvoice.WinLostHistoryItem.Count == 0)
                    this.ExchangeRate = po.PPInvoiceOC.Where(a => !a.PPInvoice.Complement && !a.PPInvoice.Advance && !a.PPInvoice.CreditNote).FirstOrDefault().PPInvoice.Rate;
                else
                    this.ExchangeRate = po.PPInvoiceOC.Where(a => !a.PPInvoice.Complement && !a.PPInvoice.Advance && !a.PPInvoice.CreditNote).FirstOrDefault().PPInvoice.WinLostHistoryItem.OrderByDescending(S => S.Created_Date).FirstOrDefault().ExchangeRate_OR;
            }
            else
                this.ExchangeRate = po.Quotation.Currency.ExchangeRate;


            this.Foreign = po.Provider.Foreign;
            this.LotQuantity = LotQuantity;
            this.InvoiceC = false;
            this.RecivedLate = false;
            if (WithInvoice)
            {
                this.Invoice = po.PPInvoiceOC.Where(w => (w.PPInvoice.PP_InvoiceStatusID_FK != 9 || (w.PPInvoice.PP_InvoiceStatusID_FK != 2 && w.PPInvoice.FromPortalP)) && !w.PPInvoice.Complement && !w.PPInvoice.Advance && !w.PPInvoice.CreditNote).Any();
                this.InvoiceC = po.PPInvoiceOC.Where(w => (w.PPInvoice.PP_InvoiceStatusID_FK != 9 || (w.PPInvoice.PP_InvoiceStatusID_FK != 2 && w.PPInvoice.FromPortalP)) && w.PPInvoice.Complement && !w.PPInvoice.Advance && !w.PPInvoice.CreditNote).Any();
                if (this.InvoiceC && this.Invoice)
                {
                    DateTime InvoceD = po.PPInvoiceOC.Where(w => (w.PPInvoice.PP_InvoiceStatusID_FK != 9 || (w.PPInvoice.PP_InvoiceStatusID_FK != 2 && w.PPInvoice.FromPortalP)) && w.PPInvoice.Complement && !w.PPInvoice.Advance && !w.PPInvoice.CreditNote).FirstOrDefault().PPInvoice.Created_Date;
                    var diffOfDates = DateTime.Now - InvoceD;
                    if (diffOfDates.Days > 3)
                        this.RecivedLate = true;
                }
            }
            else
            {
                this.Invoice = true;
                this.InvoiceC = true;
            }
            if (DateTime.Now > po.RequiredDate)
                this.OnTime = false;
  
            this.DirectPurchase = po.DirectPurchase;
            this.ArticleService = po.ArticleService;
            this.PO_RelatedToAProject = po.PO_RelatedToAProject;
        }


    }
}
