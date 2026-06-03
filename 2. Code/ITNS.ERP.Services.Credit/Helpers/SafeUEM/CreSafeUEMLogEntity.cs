using ITNS.ERP.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Services.Credit.Helpers.SafeUEM
{
    public static class CreSafeUEMLogEntity
    {
        public static void AddSafeUEMLog(this Cre_SafeUEMLog SafeUEMLog, string Json, int CurrentID)
        {
            SafeUEMLog.Fecha = DateTime.Now;
            SafeUEMLog.Info = Json;
            SafeUEMLog.Created_Date = DateTime.Now;
            SafeUEMLog.Created_User = CurrentID;
        }
    }
}
