using ITNS.ERP.Model.Credit.apis.MoonFlow;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Services.Credit.Helpers.MoonFlow
{
    public static class CreMoonFlowTransaccionesEntity
    {
        public static void AddMoonFlowTransaccionesEntity(this Cre_MoonFlowTransacciones MoonFlowTransaccionesEntity, string Referencia1, string Referencia2,
        string Referencia3, string Referencia4, bool Exitoso, Cre_MoonFlowEnums Tipo, int CurrentId)
        {
            MoonFlowTransaccionesEntity.Tipo = Tipo;
            MoonFlowTransaccionesEntity.Fecha = DateTime.Now;
            MoonFlowTransaccionesEntity.Referencia1 = Referencia1;
            MoonFlowTransaccionesEntity.Referencia2 = Referencia2;
            MoonFlowTransaccionesEntity.Referencia3 = Referencia3;
            MoonFlowTransaccionesEntity.Referencia4 = Referencia4;
            MoonFlowTransaccionesEntity.Exitoso = Exitoso;
            MoonFlowTransaccionesEntity.Created_User = CurrentId;
            MoonFlowTransaccionesEntity.Created_Date = DateTime.Now;
        }
    }
}
