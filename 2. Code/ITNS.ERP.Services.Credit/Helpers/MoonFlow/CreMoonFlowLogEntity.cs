using ITNS.ERP.Model.Credit.apis.MoonFlow;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Services.Credit.Helpers.MoonFlow
{
    public static class CreMoonFlowLogEntity
    {
        public static void AddMoonFlowLogEntity(this Cre_MoonFlowLog MoonFlowLog, string Json, int CurrentID)
        {
            MoonFlowLog.Fecha = DateTime.Now;
            MoonFlowLog.Info = Json;
            MoonFlowLog.Created_Date = DateTime.Now;
            MoonFlowLog.Created_User = CurrentID;
        }
    }
}
