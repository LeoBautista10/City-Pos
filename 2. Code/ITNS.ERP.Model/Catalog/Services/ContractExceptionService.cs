using System.Collections.Generic;

namespace ITNS.ERP.Model
{
    public class ContractExceptionService : CommonCat
    {
        public ContractExceptionService() 
        {
            this.TravelExpenses = new HashSet<TravelExpenses>();
        }
        public virtual Company Company { get; set; }
        public virtual ICollection<TravelExpenses> TravelExpenses { get; set; }
    }
}
