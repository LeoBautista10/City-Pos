using ITNS.ERP.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Services.Credit.Helpers.SuperCreditos
{
    public static class CreSuperCreditosLogEntity
    {
        public static void AddSuperCreditosLog(this Cre_SuperCreditosLog SuperCreditosMLog, string Json, int CurrentID)
        {
            SuperCreditosMLog.Fecha = DateTime.Now;
            SuperCreditosMLog.Info = Json;
            SuperCreditosMLog.Created_Date = DateTime.Now;
            SuperCreditosMLog.Created_User = CurrentID;
        }
    }

}
