using ITNS.ERP.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Web;

namespace ITNS.ERP.Web.ViewModels.Finance
{
    public class ReportInvRec
    { 
        public string PO_Folio { get; set; }
        public DateTime? PO_Date { get; set; }
        public string Prov_Name { get; set; }
        public string Inv_Folio { get; set; }
        public DateTime Inv_Date { get; set; }
        public string Inv_Pol_Folio { get; set; }
        public decimal Inv_Subtotal { get; set; }
        public decimal Inv_IVA { get; set; }
        public decimal Inv_Total { get; set; }

        public bool Complement { get; set; }
        public bool CreditNote { get; set; }
        public bool Tax { get; set; }
        public string Rec_Folio { get; set; }
        public DateTime? Rec_Date { get; set; }
        public string Rec_Pol_Folio { get; set; }
        public decimal Rec_Total { get; set; }
        public decimal PO_Total { get; set; }
        public string PO_Provider { get; set; }
        public string PO_FolioS { get; set; }
        public DateTime? OperationDate { get; set; }

        public List<string> PO_Folios { get; set; }
        public List<decimal> PO_Totals { get; set; }
        public string Inv_Status { get; set; }
        public string Observations { get; set; }

        public ReportInvRec() { }

        public ReportInvRec(PPInvoice PP, IQueryable<SyncPOL> SyncPOL)
        {
           

            Prov_Name = PP.Provider.Name;
            this.PO_Folios = new List<string>(); 
            this.PO_Totals= new List<decimal>();
            var sbObservations = new StringBuilder();
            foreach (var p in PP.PPInvoiceOC)
            {
                PO_Folio = string.Format("{0}{1}",PP.Company.CompanyStartFolio.PrefixPurchaseOrder, p.PurchaseOrder.Folio);
                PO_FolioS = PP.Cat_TypeInvoiceId_FK==1? string.Format("{0}{1}", PP.Company.CompanyStartFolio.PrefixPurchaseOrder, p.PurchaseOrder.Folio):"";
                PO_Provider = p.PurchaseOrder.Provider.Name;
                PO_Date = p.PurchaseOrder.Created_Date;
                PO_Total = p.PurchaseOrder.Total;
                
                var comments = p.PurchaseOrder.Quotation.RequisitionItem.FirstOrDefault()?.Requisition?.Observations;
                if (!string.IsNullOrWhiteSpace(comments))
                {
                    sbObservations.AppendLine(comments);
                }


                PO_Folios.Add(PO_FolioS);
                PO_Totals.Add(PO_Total);
            }
            Observations = sbObservations.ToString().Trim();
            this.Complement = PP.Complement;
            this.CreditNote = PP.CreditNote;
            this.Tax = PP.Tax;
            if (SyncPOL.Any(a => a.ReferenceId == PP.Id && (a.Sys_PolicyProcessTypeId_FK == 220 || a.Sys_PolicyProcessTypeId_FK == 221 || a.Sys_PolicyProcessTypeId_FK == 222 || a.Sys_PolicyProcessTypeId_FK == 223)))
            {
                var pol = SyncPOL.FirstOrDefault(a => a.ReferenceId == PP.Id && (a.Sys_PolicyProcessTypeId_FK == 220|| a.Sys_PolicyProcessTypeId_FK == 221 || a.Sys_PolicyProcessTypeId_FK == 222 || a.Sys_PolicyProcessTypeId_FK == 223));
                Inv_Pol_Folio = pol.Folio.ToString();
            }

            Inv_Folio = PP.InvoiceFolio;
            Inv_Status = PP.PPInvoiceStatus.Name;
            Inv_Date = PP.InvoiceDate.Value;
            Inv_Total = PP.Amount * PP.Rate;
            Inv_Subtotal = (PP.Amount + PP.PPTaxs.Where(w => w.Retention).Sum(s => s.Total) - PP.PPTaxs.Where(w => w.IVA).Sum(s => s.Total)) * PP.Rate;
            Inv_IVA =   PP.PPTaxs.Where(w => w.IVA).Sum(s => s.Total) * PP.Rate;

            foreach (var p in PP.PPInvoiceOC)
            {
                foreach (var r in p.PurchaseOrder.Reception.Where(w => w.Cancel != true))
                {
                    if (r.Cancel ==false)
                    {
                        Rec_Folio += string.Format("{0}{1} - {2}", PP.Company.CompanyStartFolio.PrefixReception, r.Folio, r.Created_Date.ToShortDateString()) + " | ";
                        Rec_Date = r.Created_Date;

                        if (SyncPOL.Any(a => a.ReferenceId == r.Id && a.Sys_PolicyProcessTypeId_FK == 120))
                        {
                            var pol = SyncPOL.FirstOrDefault(a => a.ReferenceId == r.Id && a.Sys_PolicyProcessTypeId_FK == 120);
                            Rec_Pol_Folio += pol.Folio.ToString() + " | ";
                            Rec_Total += pol.Ammount;
                        }

                    }
                }
            }

            this.OperationDate = PP.InvoiceFolio != null ? PP.InvoiceDate : PO_Date;
            
        }
    }
}