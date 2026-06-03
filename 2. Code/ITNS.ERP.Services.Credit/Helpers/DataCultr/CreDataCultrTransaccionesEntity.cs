using ITNS.ERP.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Services.Credit.Helpers.DataCultr
{
    public static class CreDataCultrTransaccionesEntity
    {
        public static void AddDataCultrTransaccion(this Cre_DataCultrTransacciones DataCultrTransacciones, string Referencia1, string Referencia2, int CurrentId, int tipo, bool exitoso)
        {
            DataCultrTransacciones.Tipo = tipo;
            DataCultrTransacciones.Fecha = DateTime.Now;
            DataCultrTransacciones.Referencia1 = Referencia1;
            DataCultrTransacciones.Referencia2 = Referencia2;
            DataCultrTransacciones.Referencia3 = null;
            DataCultrTransacciones.Referencia4 = null;
            DataCultrTransacciones.Exitoso = exitoso;
            DataCultrTransacciones.Created_User = CurrentId;
            DataCultrTransacciones.Created_Date = DateTime.Now;
        }

    }
}
