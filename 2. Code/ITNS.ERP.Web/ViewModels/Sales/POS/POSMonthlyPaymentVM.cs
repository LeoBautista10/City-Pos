using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.ViewModels.Sales.POS
{
    public class POSMonthlyPaymentVM
    {
     public string Tag { get; set; }
     public string PhoneNumber { get; set; }
        public int? Cat_TagPayReferenceId { get; set; }
        public POSMonthlyPaymentVM(Model.SA_POSMonthlyPayment p)
        {
            this.Tag = p.Tag;
            this.PhoneNumber = p.PhoneNumber;
           this.Cat_TagPayReferenceId = p.Cat_TagPayReferenceId_FK;
        }

        public POSMonthlyPaymentVM()
        {

        }
    }
}