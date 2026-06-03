using ITNS.ERP.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Services.Credit.Helpers.Trustonic
{
    public static class CreTrustonicTransaccionesEnity
    {
        public static void AddTrustonicTransaccion(this Cre_TrustonicTransacciones TrustonicTransacciones, string Referencia1, string Referencia2, int CurrentId, int tipo, bool exitoso)
        {
            TrustonicTransacciones.Tipo = tipo;
            TrustonicTransacciones.Fecha = DateTime.Now;
            TrustonicTransacciones.Referencia1 = Referencia1;
            TrustonicTransacciones.Referencia2 = Referencia2;
            TrustonicTransacciones.Referencia3 = null;
            TrustonicTransacciones.Referencia4 = null;
            TrustonicTransacciones.Exitoso = exitoso;
            TrustonicTransacciones.Created_User = CurrentId;
            TrustonicTransacciones.Created_Date = DateTime.Now;
        }
    }
}
