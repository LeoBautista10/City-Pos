using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Model
{
    public class Sale_ShippingTo:CommonTableTracking
    {
        public int SA_SaleId_FK { get; set; }
        public string Name { get; set; }
        public string Phone { get; set; }
        public string Address1 { get; set; }
        public string Address2 { get; set; }
        public string Address3 { get; set; }
        public string Address4 { get; set; }
        public string Address5 { get; set; }
        public string Address6 { get; set; }
        public string PostalCode { get; set; }
        public string City { get; set; }
        public int? Cat_CityId_FK { get; set; }
        public string State { get; set; }
        public string Country { get; set; }


        public virtual Sale Sale { get; set; }
        public virtual City CityM { get; set; }
    }
}
