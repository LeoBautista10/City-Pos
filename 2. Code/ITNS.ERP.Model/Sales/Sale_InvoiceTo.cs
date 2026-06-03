using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Model
{
   public class Sale_InvoiceTo:CommonTableTracking
    {
        public Sale_InvoiceTo() { }

        public int SA_SaleId_FK { get; set; }

        public string RFC { get; set; }
        public int? SAT_PaymentMethodId_FK { get; set; }
        public int? SAT_UseCfdiId_FK { get; set; }
        public string LegalName { get; set; }
        public string Phone { get; set; }
        public string PostalCode { get; set; }
        

        public string Street { get; set; }
        public string OutdoorNumber { get; set; }
        public string InteriorNumber { get; set; }
        public string Colony { get; set; }
        public string Address4 { get; set; }

        public string ReferenceStreet { get; set; }

        
        public string City { get; set; }
        public int? Cat_CityId_FK { get; set; }
        public string State { get; set; }
        public int? SAT_WayToPayId_FK { get; set; }
        public int? SAT_TaxRegime_FK { get; set; }


        public virtual Sale Sale { get; set; }
        public virtual SAT_PaymentMethod SAT_PaymentMethod { get; set; }
        public virtual SAT_UseCFDI SAT_UseCFDI { get; set; }
        public virtual City CityM { get; set; }
        public virtual SAT_WayToPay SAT_WayToPay { get; set; }
        public virtual SAT_TaxRegime SAT_TaxRegime { get; set; }
        

       
    }
}
