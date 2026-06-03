using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Synchronizer.ViewModels.HubSpot
{
  public  class InvoicVM
    {

        public string Estatus { get; set; }
        public DateTime FechaDeFacturacion { get; set; }

        public string Folio { get; set; }
        public decimal CantidadMNX { get; set; }
        public string OV { get; set; }

        public string CodigoCliente { get; set; }
        //public List<InvoicItemVM> Articulos { get; set; }


        public int Diasdepago { get; set; }
        public DateTime FechaCobro { get; set; }
        public double DiasCobro { get; set; }
        public decimal? Total { get; set; }
        public decimal AlCorriente { get; set; }
        public int Dias30 { get; set; }
        public int Dias60 { get; set; }
        public int Dias90 { get; set; }
        public decimal PorcentajeCarteraVencida { get; set; }
        public decimal ProcentajeCreditoUsuado { get; set; }



        #region Json Ignores
        [JsonIgnore]
        public List<string> Seller { get; set; }
        [JsonIgnore]
        public decimal AmountUSD { get; set; }
        [JsonIgnore]
        public List<string> InvoiceFolio { get; set; }
        [JsonIgnore]
        public int? TraslateId { get; set; }
        #endregion
        public InvoicVM(Model.CFDI_Invoice I, decimal USD, decimal MNX, string PrefixPIL, bool Index)
        {
            this.Estatus = I.InvoiceStatus.Name;
            this.Folio = string.Format("{0}{1}", I.Company.CompanyStartFolio.PrefixInvoice, I.Folio);
            this.FechaDeFacturacion = I.Created_Date;
            this.CodigoCliente = string.Format("{0}", I.Customer.Code);
            this.OV = string.Format("{0}{1}", I.Company.CompanyStartFolio.PrefixSale, I.CFDI_InvoiceItem.Select(a => a.SaleItem.Sale.Folio).FirstOrDefault());

            if (I.InvoiceStatusId_FK == 9 || I.InvoiceStatusId_FK == 10)
                this.Total = 0;
            else
                this.Total = I.Total;

            if (I.Cat_CurrencyId_FK == 2)
            {
                this.AmountUSD = this.Total.Value;
                this.CantidadMNX = 0;
            }
            else
            {
                this.CantidadMNX = this.Total.Value;
                this.AmountUSD = 0;
            }


            if (I.Customer.CreditLimit)
            {
                decimal CreditLimitValue = I.Customer.CreditLimitValue;
                this.ProcentajeCreditoUsuado = ((100 / (CreditLimitValue == 0 ? 1 : CreditLimitValue)) * I.Customer.CreditUsed);
            }

            this.Diasdepago = I.Customer.PaymentTerms.Days;

            DateTime DateInvoice = I.Created_Date;
            this.FechaCobro = DateInvoice.AddDays(this.Diasdepago);

            this.DiasCobro = Math.Ceiling((FechaCobro - DateTime.Now).TotalDays);
            this.AlCorriente = this.CantidadMNX;


        }


    }
}
