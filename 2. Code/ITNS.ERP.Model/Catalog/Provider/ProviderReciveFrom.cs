using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Model
{
    public class ProviderReciveFrom : CommonTableTrackingWithId
    {
        public ProviderReciveFrom()
        {
            this.PurchaseOrder = new HashSet<PurchaseOrder>();
        }
        public int Cat_ProviderId_FK { get; set; }
        public int Cat_CityId_FK { get; set; }
        public string Street { get; set; }
        public string OutdoorNumber { get; set; }
        public string InteriorNumber { get; set; }
        public string ReferenceStreet { get; set; }
        public string Colony { get; set; }
        public string PostalCode { get; set; }
        public bool Active { get; set; }
        public string FullAddres
        {
            get
            {
                return string.Format("{0} {1} {2}, {3} {4}, {5}", this.Street, this.OutdoorNumber, this.Colony, this.City?.Name, this.City?.State.Abbreviated, this.PostalCode);
            }
        }
        public virtual City City { get; set; }
        public virtual Provider Provider { get; set; }

        public virtual ICollection<PurchaseOrder> PurchaseOrder { get; set; }
    }
}
