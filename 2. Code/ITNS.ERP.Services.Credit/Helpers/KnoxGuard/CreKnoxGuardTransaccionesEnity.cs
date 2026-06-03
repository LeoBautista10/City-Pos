using ITNS.ERP.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Services.Credit.Helpers.KnoxGuard
{
    public static class CreKnoxGuardTransaccionesEnity
    {
        public static void AddKnoxGuardTransaccion(this Cre_KnoxGuardTransacciones KnoxGuardTransacciones, string Referencia1, string Referencia2,
                                       string Referencia3, string Referencia4, int CurrentId, int tipo, bool exitoso, DateTime createdDate)
        {
            KnoxGuardTransacciones.Tipo = tipo;
            KnoxGuardTransacciones.Fecha = DateTime.Now;
            KnoxGuardTransacciones.Referencia1 = Referencia1;
            KnoxGuardTransacciones.Referencia2 = Referencia2;
            KnoxGuardTransacciones.Referencia3 = Referencia3;
            KnoxGuardTransacciones.Referencia4 = Referencia4;
            KnoxGuardTransacciones.Exitoso = exitoso;
            KnoxGuardTransacciones.Created_User = CurrentId;
            KnoxGuardTransacciones.Created_Date = createdDate;
        }
    }
}
