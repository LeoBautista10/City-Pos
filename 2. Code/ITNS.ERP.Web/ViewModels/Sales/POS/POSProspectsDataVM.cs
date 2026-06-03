using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.ViewModels.Sales.POS
{
    public class POSProspectsDataVM
    {
        public string ProspectName { get; set; }
        public string Email { get; set; }

        public bool DisabledEmail { get; set; }
        public string PhoneNumber { get; set; }
        public bool DisabledPhone { get; set; }
        public string PostalCode { get; set; }
        public string LastName { get; set; }

        public string MothersLastName { get; set; }
        public string Street { get; set; }
        public string Outdoor { get; set; }
        public string Colony { get; set; }
        public int? Cat_StateId { get; set; }
        public int? Cat_CityId { get; set; }
        

        public POSProspectsDataVM()
        {
            //this.DisabledEmail = true;
            //this.DisabledPhone = true;
        }


    }
}