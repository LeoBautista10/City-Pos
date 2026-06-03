using ITNS.ERP.Web.ViewModels.Catalog;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.ViewModels.Sales.POS
{
    public class POSInvoiceDataVM: POSProspectsDataVM
    {
        
        


        public int? SAT_UseOfCfdiId { get; set; }
        public int? SAT_TaxRegimeId { get; set; }
        public int? SAT_PaymentMethodId { get; set; }
        public int? SAT_WayToPayId { get; set; }
        public CustomerBillToVM CustomerBillToVM { get; set; }


        public POSInvoiceDataVM(Model.Customer c) {
            this.ProspectName = c.Name;
            this.Email = c.Email;
            this.PhoneNumber = c.PhoneNumber;
            this.PostalCode = c.PostalCode;
            this.SAT_UseOfCfdiId = c.Cat_SAT_UseCFDIId_FK;
            this.SAT_TaxRegimeId = c.SAT_TaxRegime_FK;
            this.SAT_PaymentMethodId = c.Cat_SAT_PaymentMethodId_FK;
            this.SAT_WayToPayId = c.Cat_SAT_WayToPayId_FK;

            this.CustomerBillToVM = c.CustomerBillTo != null ? new CustomerBillToVM(c.CustomerBillTo) : null; 
        }


        public POSInvoiceDataVM() { }

    }
}