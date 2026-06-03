using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Services.Credit.ViewModels.STP
{
    public class STPResponseSaldoCuentaVM
    {
        public STPRespuestaData respuesta { get; set; }

    }
    public class STPRespuestaData
    {
        public decimal? cargosPendientes { get; set; }
        public decimal? saldo { get; set; }
        public string fecha { get; set; } = null;
    }
}
