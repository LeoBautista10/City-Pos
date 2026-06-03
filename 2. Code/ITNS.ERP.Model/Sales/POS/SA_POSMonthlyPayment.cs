using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Model
{
   public class SA_POSMonthlyPayment:CommonTableTracking
    {
        public int SA_POSId_FK { get; set; }
        public int? Cat_RetailCustomerTagId_FK { get; set; }///si este es diferente a null, se pago directo
        public int? Cat_TagPayReferenceId_FK { get; set; }//si este no esta null, es por que se pago mediante una referencia
        public string Tag { get; set; }//se anulara en v2,se debe de acceder al catalogo
        public string PhoneNumber { get; set; }

        public virtual SA_POS SA_POS { get; set; }
        public virtual Model.RetailCustomerTag_PaymentRenference Tag_PaymentRenference { get; set; }
        public virtual Model.RetailCustomerTags RetailCustomerTags { get; set; }
    }
}
