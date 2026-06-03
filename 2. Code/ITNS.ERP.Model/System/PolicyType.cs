using System;
using System.Collections.Generic;

namespace ITNS.ERP.Model
{
    public class PolicyType : CommonTableTrackingWithId
    {

        public PolicyType()
        {
            this.SyncPOL = new HashSet<SyncPOL>();
            this.ManualPolicy = new HashSet<ManualPolicy>();
        }


        public string Code { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public bool Active { get; set; }

        public virtual ICollection<SyncPOL> SyncPOL { get; set; }
        public virtual ICollection<ManualPolicy> ManualPolicy { get; set; }

    }


    public enum AccountingPolicyType
    {
        Ingresos = 1,
        Egresos = 2,
        Diario = 3,
        Orden = 4,
        Estadisticas = 5
    }

}
