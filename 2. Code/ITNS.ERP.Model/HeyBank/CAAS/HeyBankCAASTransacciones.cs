using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Model.HeyBank.CAAS
{
    public class HeyBankCAASTransacciones : CommonTableTrackingWithId
    {
        public HeyBankTransaccionesCAAS Tipo { get; set; }
        public DateTime Fecha { get; set; }
        public string Referencia1 { get; set; }
        public string Referencia2 { get; set; }
        public string Referencia3 { get; set; }
        public string Referencia4 { get; set; }
        public bool Exitoso { get; set; }

        public HeyBankCAASTransacciones() { }
    }
}
