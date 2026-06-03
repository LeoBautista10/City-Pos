using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Model
{
   public class PackingBox_ShipTo : CommonTableTrackingWithId
    {
        public PackingBox_ShipTo()
        { 
        } 
        public int PB_PackingBoxId_FK { get; set; }
        public string Name { get; set; }
        public int? Cat_CityId_FK { get; set; }
         
        public string Txt_Country { get; set; }
        public string Txt_State { get; set; }
        public string Txt_City { get; set; }

        public string Street { get; set; }
        public string OutdoorNumber { get; set; }
        public string InteriorNumber { get; set; }
        public string ReferenceStreet { get; set; }
        public string Colony { get; set; }
        public string PostalCode { get; set; }
        public string PhoneNumber { get; set; } 

        public string FullAddres
        {
            get
            {
                return string.Format("{0} {1} {2}, {3} {4}, {5}", this.Street, this.OutdoorNumber, this.Colony, this.City?.Name, this.City?.State.Abbreviated, this.PostalCode);
            }
        }

        public string FullAddres2
        {
            get
            {
                return string.Format("{0} {1} {2}, {3} {4}, {5}", this.Street, this.OutdoorNumber, this.Colony, this.Txt_City, this.Txt_State, this.PostalCode);
            }
        }



        public virtual PackingBox PackingBox { get; set; }
        public virtual City City { get; set; } 
    }
}