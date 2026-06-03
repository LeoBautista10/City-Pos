using ITNS.ERP.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Services.Credit.Helpers.SuperCreditos
{
    public static class CreSuperCreditosTransaccionesEnity
    {
        public static void AddSuperCreditosTransaccion(this Cre_SuperCreditosTransacciones SuperCreditosTransacciones, string Referencia1, string Referencia2, int CurrentId, int tipo, bool exitoso)
        {
            SuperCreditosTransacciones.Tipo = tipo;
            SuperCreditosTransacciones.Fecha = DateTime.Now;
            SuperCreditosTransacciones.Referencia1 = Referencia1;
            SuperCreditosTransacciones.Referencia2 = Referencia2;
            SuperCreditosTransacciones.Referencia3 = null;
            SuperCreditosTransacciones.Referencia4 = null;
            SuperCreditosTransacciones.Exitoso = exitoso;
            SuperCreditosTransacciones.Created_User = CurrentId;
            SuperCreditosTransacciones.Created_Date = DateTime.Now;
        }
    }

}
