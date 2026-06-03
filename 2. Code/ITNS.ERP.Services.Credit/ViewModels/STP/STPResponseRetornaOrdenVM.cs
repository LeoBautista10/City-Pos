using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Services.Credit.ViewModels.STP
{
    public class STPResponseRetornaOrdenVM
    {
        public STPResponseRetornaOrdenResultadoVM resultado { get; set; }
    }
    public class STPResponseRetornaOrdenResultadoVM
    {
        public string descripcionError { get; set; }
        public int id { get; set; }
    }
}
