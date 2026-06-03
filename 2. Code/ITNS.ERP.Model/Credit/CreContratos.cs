using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Model
{
    public class CreContratos : CommonTableTrackingWithId
    {
        public string Nombre { get; set; }
        public string FilePath { get; set; }
        public bool Activo { get; set; }
    }

}
