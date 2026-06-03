using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Model
{
    public class FiscalAddress : CommonTableTrackingWithId
    {
        public FiscalAddress()
        {
            this.Warehouse = new HashSet<Warehouse>();
        }
        public int Cat_CompanyId_FK { get; set; }
        public string RFC { get; set; }
        public string LegalName { get; set; }
        public int? Cat_CityId_FK { get; set; }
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
                return string.Format("{0} {1} {2}, {3} {4}, {5}", this.Street, this.OutdoorNumber, this.Colony, this.City.Name, this.City.State.Abbreviated, this.PostalCode);
            }
        }
        public virtual City City { get; set; }
        public virtual Company Company { get; set; }
        public virtual ICollection<Warehouse> Warehouse { get; set; }
    }
}
