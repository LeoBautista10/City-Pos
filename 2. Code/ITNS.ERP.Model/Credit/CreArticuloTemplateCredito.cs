using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Model
{
    public class CreArticuloTemplateCredito : CommonTableTrackingWithId
    {

        public CreArticuloTemplateCredito()
        {
            this.Plazos = new HashSet<CrePlazosArticuloTemplateCredito>();
        }

        public int ArticuloId_FK { get; set; }
        public int TemplateCreditoId_FK { get; set; }

        public virtual ICollection<CrePlazosArticuloTemplateCredito> Plazos { get; set; }


    }

}

