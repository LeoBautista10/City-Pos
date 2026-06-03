using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Model
{
    public class CrePlazosArticuloTemplateCredito : CommonTableTrackingWithId
    {
        public int Semanas { get; set; }
        public decimal Enganche { get; set; }
        public decimal Interes { get; set; }

        public int? ArticuloId_FK {get; set;}
        public int? TemplateCreditoId_FK { get; set; }

        public int ArticuloTemplateCreditoId_FK { get; set; }
        public virtual CreArticuloTemplateCredito ArticuloTemplateCredito { get; set; }

    }
}
