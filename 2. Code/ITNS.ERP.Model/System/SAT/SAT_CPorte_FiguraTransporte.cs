using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Model
{
    public class SAT_CPorte_FiguraTransporte : CommonTableTrackingWithId
    {
        public SAT_CPorte_FiguraTransporte()
        {

        }

        public string Code { get; set; }
        public string Description { get; set; }
        public bool Active { get; set; }

    }
}
