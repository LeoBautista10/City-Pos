using System;
using ITNS.ERP.Model;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Services.Credit.Helpers.Moffin
{
    public static class CreMoffinTransaccionesEntity
    {
        public static void AddMoffinTransaccion(this Cre_MoffinTransacciones MoffinTransacciones, string Referencia1, string Referencia2,
        string Referencia3, string Referencia4,bool Exitoso, Cre_MoffinEnums Tipo, int CurrentId)
        {
            MoffinTransacciones.Tipo = Tipo;
            MoffinTransacciones.Fecha = DateTime.Now;
            MoffinTransacciones.Referencia1 = Referencia1;
            MoffinTransacciones.Referencia2 = Referencia2;
            MoffinTransacciones.Referencia3 = Referencia3;
            MoffinTransacciones.Referencia4 = Referencia4;
            MoffinTransacciones.Exitoso = Exitoso;
            MoffinTransacciones.Created_User = CurrentId;
            MoffinTransacciones.Created_Date = DateTime.Now;
        }
    }
}
