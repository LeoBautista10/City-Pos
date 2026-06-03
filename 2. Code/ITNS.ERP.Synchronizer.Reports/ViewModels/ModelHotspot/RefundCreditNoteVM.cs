using ITNS.ERP.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Synchronizer.Reports.ViewModels.ModelHotspot
{
    class RefundCreditNoteVM
    {
        public string Estatus { get; set; }
        public string Folio { get; set; }
        public string FacturaOrigen { get; set; }
        public  string FacturaAplicada { get; set; }
        public DateTime Fecha { get; set; }
        public decimal CantidadFacturaMNX { get; set; }
        public string Tipo { get; set; }
        public RefundCreditNoteVM(CFDI_Invoice c, List<ExchangeRateHistoric> ExchangeRateHistoricsUSD, string FAcAPP, string FACORi)
        {
            
            
            this.Folio = string.Format("{0}{1}", c.Company.CompanyStartFolio.PrefixCreditNote, c.Folio);
            var folios=c.InvoiceRelationAP?.Select(a => a.Invoice_AP.Folio).ToList();

            this.Fecha = c.Created_Date;

            this.CantidadFacturaMNX = c.Total;

            this.FacturaOrigen = FACORi;
            this.FacturaAplicada = FAcAPP;

            decimal USD_EX = ExchangeRateHistoricsUSD.SingleOrDefault(s => s.Created_Date.Date == c.Created_Date.Date).ExchangeRate;
            if (c.Cat_CurrencyId_FK == 2)    
                this.CantidadFacturaMNX = (c.Total * c.ExchangeRate);
            this.Estatus = c.InvoiceStatus.Name;

            string code = c.TypeInvoice.Code;

            switch (code)
            {
                case "NCF":
                    this.Tipo = "financiera";
                    break;
                case "NCD":
                    this.Tipo = "devolucion";
                    break;
                default:
                    break;
            }

        }
    }
}
