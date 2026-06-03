using System.Collections.Generic;

namespace ITNS.ERP.Model
{
    public class TypeMassTransfer : CommonTableTrackingWithId
    {
        public TypeMassTransfer()
        {
            this.MassTransfer = new HashSet<MassTransfer>(); 
        }

        public string Name { get; set; }
        public bool Active { get; set; } 



        public virtual ICollection<MassTransfer> MassTransfer { get; set; } 
    }
}
