using ITNS.ERP.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Services.Credit.Helpers.KnoxGuard
{
    public static class CreKnoxGuardLogEntity
    {
        public static void AddKnoxGuardLog(this Cre_KnoxGuardLog KnoxGuardLog, string Json, DateTime createdDate, int CurrentIdUser)
        {
            KnoxGuardLog.Fecha = DateTime.Now;
            KnoxGuardLog.Info = Json;
            KnoxGuardLog.Created_Date = createdDate;
            KnoxGuardLog.Created_User = CurrentIdUser;
        }
    }
}
