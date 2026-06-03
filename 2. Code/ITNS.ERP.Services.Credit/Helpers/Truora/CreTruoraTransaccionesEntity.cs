using ITNS.ERP.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Services.Credit.Helpers.Truora
{
    public static class CreTruoraTransaccionesEntity
    {
        public static void AddTruoraTransaccion(this Cre_TruoraTransacciones TruoraTransacciones, string Referencia1, string Referencia2 , 
                                               string Referencia3 ,string Referencia4, int CurrentId, int tipo, bool exitoso,DateTime createdDate)
        {
            TruoraTransacciones.Tipo = tipo;
            TruoraTransacciones.Fecha = DateTime.Now;
            TruoraTransacciones.Referencia1 = Referencia1;
            TruoraTransacciones.Referencia2 = Referencia2;
            TruoraTransacciones.Referencia3 = Referencia3;
            TruoraTransacciones.Referencia4 = Referencia4;
            TruoraTransacciones.Exitoso = exitoso;
            TruoraTransacciones.Created_User = CurrentId;
            TruoraTransacciones.Created_Date = createdDate;
        }
    }
}
