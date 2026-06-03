using ITNS.ERP.Model;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Synchronizer.Reports.ViewModels.ModelHotspot
{
    class AccountStatusVM
    {
        public string CodigoCliente { get; set; }
        public string FolioFactura { get; set; }
        public int DiasDePago { get; set; }
        public DateTime FechaFacturacion { get; set; }
        public DateTime FechaCobro { get; set; }
        public double DiasCobro { get; set; }
        public decimal Total { get; set; }
        public decimal AlCorriente { get; set; }
        public decimal Dias30 { get; set; }
        public decimal Dias60 { get; set; }
        public decimal Dias90 { get; set; }
        public decimal PorcentajeCarteraVencida { get; set; }
        public decimal ProcentajeCreditoUsuado { get; set; }


# region antes de la prueba
        /*
        public string Cliente { get; set; }
        public string Folio_Factura { get; set; }
        public int DiasDePago { get; set; }
        public DateTime FechaDeFacturacion { get; set; }
        [JsonIgnore]
        public string FechaDeFacturacion_Text { get; set; }
        public DateTime FechaCobro { get; set; }
        public double DiasCobro { get; set; }
        public decimal Total { get; set; }
        public decimal AlCorriente { get; set; }
        public decimal Días30 { get; set; }
        public decimal Días60 { get; set; }
        public decimal Menos90Días { get; set; }
        public decimal CarteraVencida { get; set; }
        public decimal UsadoCredito { get; set; }
        [JsonIgnore]
        public decimal ExchangeRate { get; set; }
        [JsonIgnore]
        public decimal TotalO { get; set; }
        [JsonIgnore]
        public decimal AmountER { get; set; }
        [JsonIgnore]
        public int BankTranId { get; set; }
        [JsonIgnore]
        public decimal CreditLimit { get; set; }

        public AccountStatusVM() { }
        public AccountStatusVM(CFDI_Invoice p)
        {
            string Prefix = p.Cat_TypeInvoiceId_FK == 1 || p.Cat_TypeInvoiceId_FK == 4 || p.Cat_TypeInvoiceId_FK == 5 ? p.Company.CompanyStartFolio.PrefixInvoice : p.Company.CompanyStartFolio.PrefixCreditNote;
            if (p.Cat_TypeInvoiceId_FK == 6)
                Prefix = "CP";

            if (p.Cat_TypeInvoiceId_FK == 8)
                Prefix = "FC";

            if (p.Cat_TypeInvoiceId_FK == 7)
                Prefix = "TAS";
            this.Cliente = string.Format("{0} | {1}  ", p.Customer.Code, p.Customer.Name); ;
            this.Folio_Factura = string.Format("{0}{1}", Prefix, p.Folio.ToString("#####"));
            this.DiasDePago = p.CFDI_InvoiceItem.Any(a => a.SaleItem != null) ? p.CFDI_InvoiceItem.FirstOrDefault().SaleItem.Sale.PaymentTerms.Days : p.Customer.PaymentTerms.Days;
            if (p.Cat_TypeInvoiceId_FK == 1 && p.Company.CompanySystemAlteration.StartDateCanBeModifiedForCreditDays && p.StartDateForCreditDays != null)//Factura
            {
                this.FechaDeFacturacion = p.StartDateForCreditDays.Value;
                this.FechaDeFacturacion_Text = p.StartDateForCreditDays.Value.ToShortDateString();

            }
            else
            {
                this.FechaDeFacturacion = p.Created_Date;
                this.FechaDeFacturacion_Text = p.Created_Date.ToShortDateString();

            }
            this.FechaCobro = FechaDeFacturacion.AddDays(this.DiasDePago);
            this.DiasCobro = Math.Ceiling((FechaCobro - DateTime.Now).TotalDays);
            if (Prefix != "CP")
            {
                this.TotalO = p.Total;
                this.Total = p.ToPay;
                this.ExchangeRate = p.ExchangeRate;
                this.AmountER = Total * ExchangeRate;
            }
            else
            {
                if (p.BankTransaction != null && p.BankTransaction.Count > 0)
                {
                    this.BankTranId = p.BankTransaction.FirstOrDefault().Id;
                    this.TotalO = p.BankTransaction.FirstOrDefault().Deposit;
                    this.Total = p.BankTransaction.FirstOrDefault().Deposit;
                    this.ExchangeRate = p.BankTransaction.FirstOrDefault().Bank.Currency.ExchangeRate;
                    this.AmountER = Total * ExchangeRate;
                }

            }
            if (DiasCobro >= 0)
            {
                this.AlCorriente = Total * ExchangeRate;
            }
            else
            {
                this.AlCorriente = 0;
            }
            if (DiasCobro < 0 && DiasCobro >= -30)
            {
                this.Días30 = Total * ExchangeRate;
            }
            else
            {
                this.Días30 = 0;
            }
            if (DiasCobro < -30 && DiasCobro >= -60)
            {
                this.Días60 = Total * ExchangeRate;
            }
            else
            {
                this.Días60 = 0;
            }
            if (DiasCobro < -60)
            {
                this.Menos90Días = Total * ExchangeRate;
            }
            else
            {
                this.Menos90Días = 0;
            }

            this.CreditLimit = p.Customer.CreditLimitValue;

            //como se llena este campo
            this.CarteraVencida = 0;

            if (p != null)
            {
                if (p.Customer.CreditLimit)
                {

                    if (this.UsadoCredito > 1)
                        this.UsadoCredito = p.Customer.CreditUsed / p.Customer.CreditLimitValue;
                    else
                        this.UsadoCredito = 0;
                }
                else
                {
                    this.UsadoCredito = 0;
                }
            }
        }
        */
        #endregion
    }
}
