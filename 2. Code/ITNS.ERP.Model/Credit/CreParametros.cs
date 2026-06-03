using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Model
{
    public class CreParametros : CommonTableTrackingWithId
    {
        public string Categoria { get; set; } = "General";
        public string Nombre { get; set; }
        public string Descripcion { get; set; }
        public string Tipo { get; set; } = "string";
        public int CantidadDecimales { get; set; } = 0;
        public string Valor { get; set; }
        public bool Activo { get; set; }
        public string ValorMinimo { get; set; }
        public string ValorMaximo { get; set; }
    }

}
