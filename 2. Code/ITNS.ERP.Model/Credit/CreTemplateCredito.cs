using System.Collections.Generic;

namespace ITNS.ERP.Model
{
    public class CreTemplateCredito : CommonTableTrackingWithId
    {
        public CreTemplateCredito()
        {
            this.Warehouse = new HashSet<Warehouse>();
            this.PlazosTemplate = new HashSet<CrePlazosTemplateCredito>();
        }
        public string Code { get; set; }
        public string Name { get; set; }
        public bool Active { get; set; }
        public int? Enganche { get; set; }
        public int? Interes { get; set; }

        public int CompanyId_FK { get; set; }
        public virtual Company Company { get; set; }

        public virtual ICollection<Warehouse> Warehouse { get; set; }
        public virtual ICollection<CrePlazosTemplateCredito> PlazosTemplate { get; set; }
    }

}
