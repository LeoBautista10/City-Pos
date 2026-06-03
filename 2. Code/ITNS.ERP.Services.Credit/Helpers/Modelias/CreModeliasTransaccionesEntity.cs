using ITNS.ERP.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Services.Credit.Helpers.Modelias
{
    public static class CreModeliasTransaccionesEntity
    {
        public static void AddMoffinTransaccion(this Cre_ModeliasTransacciones ModeliasTransacciones, string Referencia1, string Referencia2,
                                                string Referencia3, string Referencia4, bool Exitoso, int Tipo, int CurrentId)
        {
            ModeliasTransacciones.Tipo = Tipo;
            ModeliasTransacciones.Fecha = DateTime.Now;
            ModeliasTransacciones.Referencia1 = Referencia1;
            ModeliasTransacciones.Referencia2 = Referencia2;
            ModeliasTransacciones.Referencia3 = Referencia3;
            ModeliasTransacciones.Referencia4 = Referencia4;
            ModeliasTransacciones.Exitoso = Exitoso;
            ModeliasTransacciones.Created_User = CurrentId;
            ModeliasTransacciones.Created_Date = DateTime.Now;
        }
    }
}
