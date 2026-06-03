using ITNS.ERP.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Services.Credit.Helpers.DataCultr
{
    public static class CreDataCultrTabletTransaccionesEntity
    {
        public static void AddDataCultrTabletTransaccion(this Cre_DataCultrTabletTransacciones DataCultrTabletTransacciones, string Referencia1, string Referencia2, int CurrentId, int tipo, bool exitoso)
        {
            DataCultrTabletTransacciones.Tipo = tipo;
            DataCultrTabletTransacciones.Fecha = DateTime.Now;
            DataCultrTabletTransacciones.Referencia1 = Referencia1;
            DataCultrTabletTransacciones.Referencia2 = Referencia2;
            DataCultrTabletTransacciones.Referencia3 = null;
            DataCultrTabletTransacciones.Referencia4 = null;
            DataCultrTabletTransacciones.Exitoso = exitoso;
            DataCultrTabletTransacciones.Created_User = CurrentId;
            DataCultrTabletTransacciones.Created_Date = DateTime.Now;
        }
    }
}
