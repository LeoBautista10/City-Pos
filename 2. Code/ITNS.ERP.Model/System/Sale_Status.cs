using System;
using System.Collections.Generic;

namespace ITNS.ERP.Model
{
    public class Sale_Status
    {
        public Sale_Status()
        {
            this.Sale = new HashSet<Sale>();
            this.PickingList = new HashSet<PickingList>();
        }

        public int Id { get; set; }
        public string Name { get; set; }
        public int Group { get; set; }
        public int Created_User { get; set; }
        public DateTime Created_Date { get; set; }


        public virtual ICollection<Sale> Sale { get; set; }
        public virtual ICollection<PickingList> PickingList { get; set; }
    }
}