using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Model
{
    public class SAT_CE_MotivoTraslado:CommonTableTrackingWithId
    {
        public SAT_CE_MotivoTraslado()
        {

        }
        public string Code { get; set; }
        public string Description { get; set; }
        public int Active { get; set; }

    }
}
