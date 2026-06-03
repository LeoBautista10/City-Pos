using ITNS.ERP.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Services.Credit.Helpers.SafeUEM
{
    public static class CreSafeUEMTransaccionesEntity
    {
        public static void AddSafeUEMTransaccion(this Cre_SafeUEMTransacciones SafeUEMTransacciones, string Referencia1, string Referencia2, int CurrentId, int tipo)
        {
            SafeUEMTransacciones.Tipo = tipo;
            SafeUEMTransacciones.Fecha = DateTime.Now;
            SafeUEMTransacciones.Referencia1 = Referencia1;
            SafeUEMTransacciones.Referencia2 = Referencia2;
            SafeUEMTransacciones.Referencia3 = null;
            SafeUEMTransacciones.Referencia4 = null;
            SafeUEMTransacciones.Exitoso = true;
            SafeUEMTransacciones.Created_User = CurrentId;
            SafeUEMTransacciones.Created_Date = DateTime.Now;
        }
    }
}
