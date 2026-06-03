using System;
using System.Collections.Generic;

namespace ITNS.ERP.Model
{
    public class Contract_Series : CommonTableTrackingWithId
    {
        public Contract_Series() {
            this.Contract_File = new HashSet<Contract_File>();
            this.Folios = new HashSet<Folios>();
        }
        public int ContractIf_Fk { get; set; }

        public int WarehouseLotItemId_FK { get; set; }

        public virtual Contract Contract { get; set; }
        public virtual Warehouse_LotItem Warehouse_LotItem { get; set; }
        public virtual ICollection<Folios> Folios { get; set; }
        public virtual ICollection<Contract_File> Contract_File { get; set; }

    }
}
