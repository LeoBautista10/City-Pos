using ITNS.ERP.Model;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Synchronizer.Reports.ViewModels.ModelHotspot
{
    class DiscountCreditNoteVM
    {
        public string Estatus { get; set; }
        public string Folio { get; set; }
        public string FacturaOrigen { get; set; }
        public string FacturaAplicada { get; set; }
        public DateTime Fecha { get; set; }
        public decimal? CantidadFacturaMNX { get; set; }
        [JsonIgnore]
        public decimal? Total { get; set; }

        public DiscountCreditNoteVM() { }
        public DiscountCreditNoteVM(CFDI_Invoice c)
        {
            Customer Customer = c.Customer;
            //this.Id = cN.Id;
            this.Estatus = c.InvoiceStatus.Name;
            this.Folio = string.Format("{0}{1}", c.Company.CompanyStartFolio.PrefixCreditNote, c.Folio);
            if (c.InvoiceRelationNC.Count > 0)
            {
                if (c.InvoiceRelationNC.FirstOrDefault().Invoice_OR != null)
                {
                    int FolioOr = c.InvoiceRelationNC.FirstOrDefault().Invoice_OR.Folio;
                    int FolioAp = c.InvoiceRelationNC.FirstOrDefault().Invoice_AP.Folio;
                    //this.InvoiceId = cN.InvoiceRelationNC.FirstOrDefault().InvoiceId_OR;
                    this.FacturaOrigen = string.Format("{0}{1}", c.Company.CompanyStartFolio.PrefixInvoice, FolioOr);
                    this.FacturaAplicada = string.Format("{0}{1}", c.Company.CompanyStartFolio.PrefixInvoice, FolioAp);
                }
            }
            //this.FolioCreditNotereturn = string.Format("{0}{1}", cN.Company.CompanyStartFolio.PrefixCreditNote, cN.Folio);
            //this.CustomerId = Customer.Id;
            //this.Customer = Customer.Name;
            //this.Date = cN.Created_Date;
            //this.Total = cN.Total;
            //this.UUID = cN.UUID;

            //decimal USD_EX = USD.ExchangeRateHistoric.SingleOrDefault(s => s.Created_Date.Date == cN.Created_Date.Date).ExchangeRate;
            this.Total = c.Total;
            if (c.Cat_CurrencyId_FK == 2)
            {
                this.CantidadFacturaMNX = this.Total * c.ExchangeRate;
            }
            else
            {
                this.CantidadFacturaMNX = this.Total.Value;
            }
            this.Fecha = c.Created_Date;
            
            this.Total = c.Total;
            //this.Folio = string.Format("{0}{1}", c.Company.CompanyStartFolio.PrefixCreditNote, c.Folio);
            //this.FacturaOrigen = string.Format("{0}{1}", c.Company.CompanyStartFolio.PrefixInvoice, c.Folio);
            ////this.FacturaAplicada = string.Format("{0}",c.CFDI_InvoiceChildren);

            //this.CantidadFacturaMNX = c.Total;
        }
    }
}
