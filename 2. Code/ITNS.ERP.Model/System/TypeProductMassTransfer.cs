using System.Collections.Generic;

namespace ITNS.ERP.Model
{
    public class TypeProductMassTransfer : CommonTableTrackingWithId
    {
        public TypeProductMassTransfer()
        {
            this.MassTransferItem = new HashSet<MassTransferItem>();
            this.MassTransferItemSol = new HashSet<MassTransferItemSol>();
        }

        public string Name { get; set; }
        public bool Active { get; set; } 



        public virtual ICollection<MassTransferItem> MassTransferItem { get; set; }
        public virtual ICollection<MassTransferItemSol> MassTransferItemSol { get; set; }
    }
}
