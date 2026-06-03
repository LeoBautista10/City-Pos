using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Model
{
    public class SpecialOffer : CommonTableTrackingWithId
    {
        public SpecialOffer()
        {
            this.SpecialOfferDays = new HashSet<SpecialOfferDays>();
            this.SpecialOfferItems = new HashSet<SpecialOfferItems>();
            this.SpecialOfferSpecificCustomers = new HashSet<SpecialOfferSpecificCustomers>();
            this.SpecialOfferSpecificWarehouses = new HashSet<SpecialOfferSpecificWarehouses>();
        }
        public int Cat_CompanyId_FK { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public DateTime DateStart { get; set; }
        public DateTime DateEnd { get; set; }
        public bool Active { get; set; }

        public virtual ICollection<SpecialOfferDays> SpecialOfferDays { get; set; }
        public virtual ICollection <SpecialOfferItems> SpecialOfferItems { get; set; }
        public virtual ICollection<SpecialOfferSpecificCustomers> SpecialOfferSpecificCustomers { get; set; }
        public virtual ICollection<SpecialOfferSpecificWarehouses> SpecialOfferSpecificWarehouses { get; set; }
        public virtual Company Company { get; set; }
    }
}
