using System.Collections.Generic;

namespace ITNS.ERP.Model
{
    public class State : CommonTableTrackingWithId
    {
        public State()
        {
            this.City = new HashSet<City>();
            
        }

        public int Cat_CountryId_FK { get; set; }
        public string Code { get; set; }
        public string Name { get; set; }
        public string Abbreviated { get; set; }
        public bool Active { get; set; }
        public string CustomCode { get; set; }

        public virtual Country Country { get; set; }
        public virtual ICollection<City> City { get; set; }
        
    }
}
