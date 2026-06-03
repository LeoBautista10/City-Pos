using System;
using System.Collections.Generic;

namespace ITNS.ERP.Model
{
    public class HistoricalTypeMovement
    {
        public HistoricalTypeMovement()
        {
            this.Warehouse_Historical = new HashSet<Warehouse_Historical>();
            this.Warehouse_Reserved_Historical = new HashSet<Warehouse_Reserved_Historical>();
        }

        public int Id { get; set; }
        public string Code { get; set; }
        public string Name { get; set; }
        public int Created_User { get; set; }
        public DateTime Created_Date { get; set; }


        public virtual ICollection<Warehouse_Historical> Warehouse_Historical { get; set; }
        public virtual ICollection<Warehouse_Reserved_Historical> Warehouse_Reserved_Historical { get; set; }
    }
}
