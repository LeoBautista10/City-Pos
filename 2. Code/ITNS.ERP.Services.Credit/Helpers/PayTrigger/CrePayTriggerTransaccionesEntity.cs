using ITNS.ERP.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Services.Credit.Helpers.PayTrigger
{
    public static class CrePayTriggerTransaccionesEntity
    {
        public static void AddPayTriggerTransaccion(this Cre_PayTriggerTransacciones PayTriggerTransacciones, string Referencia1, string Referencia2,
                                       string Referencia3, string Referencia4, int CurrentId, int tipo, bool exitoso, DateTime createdDate)
        {
            PayTriggerTransacciones.Tipo = tipo;
            PayTriggerTransacciones.Fecha = DateTime.Now;
            PayTriggerTransacciones.Referencia1 = Referencia1;
            PayTriggerTransacciones.Referencia2 = Referencia2;
            PayTriggerTransacciones.Referencia3 = Referencia3;
            PayTriggerTransacciones.Referencia4 = Referencia4;
            PayTriggerTransacciones.Exitoso = exitoso;
            PayTriggerTransacciones.Created_User = CurrentId;
            PayTriggerTransacciones.Created_Date = createdDate;
        }
    }
}
