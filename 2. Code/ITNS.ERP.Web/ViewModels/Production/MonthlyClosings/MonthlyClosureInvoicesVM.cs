using ITNS.ERP.Model;
using System;

namespace ITNS.ERP.Web.ViewModels.Production.MonthlyClosings
{
    public class MonthlyClosureInvoicesVM
    {
        public string Invoice { get; set; }
        public DateTime Date { get; set; }
        public decimal StandardCost { get; set; }
        public decimal RealCost { get; set; }
        public decimal Difference { get; set; }


        public MonthlyClosureInvoicesVM(MonthlyClosureInvoices mci)
        {
            if (mci.CFDI_Invoice.Cat_SAT_TypeDocumentId_FK == 2 && mci.CFDI_Invoice.Cat_TypeInvoiceId_FK == 3)
            {
                this.Invoice = string.Format("{0}{1}"
                    ,mci.CFDI_Invoice.Company.CompanyStartFolio.PrefixCreditNote
                    ,mci.CFDI_Invoice.Folio
                );
            }
            else
            {
                this.Invoice = string.Format("{0}{1}"
                    ,mci.CFDI_Invoice.Company.CompanyStartFolio.PrefixInvoice
                    ,mci.CFDI_Invoice.Folio
                );
            }

            this.Date = mci.CFDI_Invoice.Created_Date;
            this.StandardCost = mci.StandardCost;
            this.RealCost = mci.RealCost;
            this.Difference = mci.Difference;
        }

        public MonthlyClosureInvoicesVM() { }
    }
}