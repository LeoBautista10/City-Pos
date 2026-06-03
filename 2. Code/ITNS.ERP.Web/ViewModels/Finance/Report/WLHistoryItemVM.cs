using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.ViewModels.Finance.Report
{
    public class WLHistoryItemVM
    {
        public int Id { get; set; }
        public string Custumer { get; set; }
        public string Folio { get; set; }
        public string Observation { get; set; }
        public DateTime BillDate { get; set; }
        public string Currency { get; set; }
        public decimal Total { get; set; }
        public decimal ExchangeRate { get; set; }
        public decimal ExchangeRateToDay { get; set; }
        public decimal TotalMXN { get; set; }
        public decimal TotalMXNToDay { get; set; }
        public decimal Win { get; set; }
        public decimal Lost { get; set; }
        public decimal Diff { get; set; }

        public int Type { get; set; }

        public WLHistoryItemVM() { }

        public WLHistoryItemVM(Model.WinLostHistoryItem Pin )
        {
            if (Pin.CFDI_Invoice != null)
            {
                string Prefix = Pin.CFDI_Invoice.Cat_TypeInvoiceId_FK == 1 || Pin.CFDI_Invoice.Cat_TypeInvoiceId_FK == 4 || Pin.CFDI_Invoice.Cat_TypeInvoiceId_FK == 5 ?
                    Pin.CFDI_Invoice.Company.CompanyStartFolio.PrefixInvoice : Pin.CFDI_Invoice.Company.CompanyStartFolio.PrefixCreditNote;
                 
                this.Custumer = string.Format("{0} | {1}  ", Pin.CFDI_Invoice.Customer.Code, Pin.CFDI_Invoice.Customer.Name);
                this.Folio = string.Format("{0}{1}", Prefix, Pin.CFDI_Invoice.Folio.ToString("#####"));
                this.Observation = Pin.CFDI_Invoice.Observations;
                this.BillDate = Pin.Created_Date;
                this.Currency = Pin.CFDI_Invoice.Currency.Code;

                this.Total = Pin.Amount_USD;
                this.ExchangeRate = Pin.ExchangeRate_OR;
                this.ExchangeRateToDay = Pin.ExchangeRate_New;
                this.TotalMXN = Total * ExchangeRate;
                this.TotalMXNToDay = Total * ExchangeRateToDay;

                if (Pin.CFDI_Invoice.Cat_TypeInvoiceId_FK == 2 || Pin.CFDI_Invoice.Cat_TypeInvoiceId_FK == 3)
                {
                    this.Diff = TotalMXN - TotalMXNToDay ;
                    if (Diff > 0)
                        Win = Diff;
                    else
                        Lost = Diff;
                }
                else
                {

                    this.Diff = TotalMXNToDay - TotalMXN;
                    if (Diff > 0)
                        Win = Diff;
                    else
                        Lost = Diff;
                }

                this.Type = 1;
            }

            if (Pin.PPInvoice != null)
            { 
                this.Custumer = string.Format("{0} | {1}  ", Pin.PPInvoice.Provider.Code, Pin.PPInvoice.Provider.Name);
                this.Folio = Pin.PPInvoice.InvoiceFolio;
                this.BillDate = Pin.Created_Date;
                this.Currency = Pin.PPInvoice.Currency.Code;

                this.Total = Pin.Amount_USD;
                this.ExchangeRate = Pin.ExchangeRate_OR;
                this.ExchangeRateToDay = Pin.ExchangeRate_New;
                this.TotalMXN = Total * ExchangeRate;
                this.TotalMXNToDay = Total * ExchangeRateToDay;

                if (Pin.PPInvoice.CreditNote)
                {
                    this.Diff = TotalMXNToDay- TotalMXN ;
                    if (Diff > 0)
                        Win = Diff;
                    else
                        Lost = Diff;
                }
                else
                {
                    this.Diff = TotalMXN - TotalMXNToDay;
                    if (Diff > 0)
                        Win = Diff;
                    else
                        Lost = Diff;
                }
                this.Type = 2;
            }

            if (Pin.Bank != null)
            { 
                this.Custumer = Pin.Bank.Name;
                this.Currency = Pin.Bank.Currency.Code;

                this.Total = Pin.Amount_USD;
                this.ExchangeRate = Pin.ExchangeRate_OR;
                this.ExchangeRateToDay = Pin.ExchangeRate_New;
                this.TotalMXN =Pin.Amount_MXN;
                this.TotalMXNToDay = Pin.Amount_COM;

                this.Diff = Pin.Amount_Dif;
                if (Diff > 0)
                    Win = Diff;
                else
                    Lost = Diff;

                this.Type = 3;
            } 

        }
    }
}