using ITNS.ERP.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Services.Credit.Helpers.SMSMasivos
{
    public static class CreSMSMasivosTransaccionesEntity
    {
        public static void AddSMSMasivosTransaccion(this Cre_SMSMasivosTransacciones SMSMasivosTransaccion,
            string Referencia1,
            string Referencia2,
            string Referencia3,
            string Referencia4,
            bool Exitoso,
            int CurrentId,
            Cre_SMSMasivosEnums Tipo)
        {
            SMSMasivosTransaccion.Tipo = Tipo;
            SMSMasivosTransaccion.Fecha = DateTime.Now;
            SMSMasivosTransaccion.Exitoso = Exitoso;
            SMSMasivosTransaccion.Created_User = CurrentId;
            SMSMasivosTransaccion.Created_Date = DateTime.Now;
            SMSMasivosTransaccion.Referencia1 = Referencia1;
            SMSMasivosTransaccion.Referencia2 = Referencia2;
            SMSMasivosTransaccion.Referencia3 = Referencia3;
            SMSMasivosTransaccion.Referencia4 = Referencia4;
        }
    }
}
