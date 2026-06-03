using System.Collections.Generic;

namespace ITNS.ERP.Model
{
    public class TypeOfTransport : CommonCat
    {
        public TypeOfTransport() 
        {
            this.TravelExpenses = new HashSet<TravelExpenses>();
        }
        public bool ReservationRequired { get; set; }
        public virtual Company Company { get; set; }
        public virtual ICollection<TravelExpenses> TravelExpenses { get; set; }
    }
    
}
