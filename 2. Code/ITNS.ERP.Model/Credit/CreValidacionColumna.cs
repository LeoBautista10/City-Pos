using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Model
{
    public class CreValidacionColumna : CommonTableTrackingWithId
    {
        public string Columna { get; set; }
        public string Contexto { get; set; }
        public ValidacionTipoColumna TipoValidacion { get; set; }
    }

    public enum ValidacionTipoColumna
    {
        NoVacio = 01,
        Entero = 02,
        Decimal = 03,
        Fecha = 04
    }
}
