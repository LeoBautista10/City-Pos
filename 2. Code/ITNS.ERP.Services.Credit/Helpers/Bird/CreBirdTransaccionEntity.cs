using ITNS.ERP.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Services.Credit.Helpers.Bird
{
    public static class CreBirdTransaccionEntity
    {
        public static void AddBirdransaccion(this Cre_BirdTransacciones BirdTransacciones,
            string Referencia1,
            string Referencia2,
            string Referencia3,
            string Referencia4,
            bool Exitoso,
            int CurrentId,
            Cre_TransaccionesBird Tipo)
        {
            BirdTransacciones.Tipo = Tipo;
            BirdTransacciones.Fecha = DateTime.Now;
            BirdTransacciones.Exitoso = Exitoso;
            BirdTransacciones.Created_User = CurrentId;
            BirdTransacciones.Created_Date = DateTime.Now;
            BirdTransacciones.Referencia1 = Referencia1;
            BirdTransacciones.Referencia2 = Referencia2;
            BirdTransacciones.Referencia3 = Referencia3;
            BirdTransacciones.Referencia4 = Referencia4;
        }
    }

}
