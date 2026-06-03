using ITNS.ERP.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Services.Credit.Helpers.PayTrigger
{
    public static class CrePayTriggerLogEntity
    {
        public static void AddPayTriggerLog(this Cre_PayTriggerLog PayTriggerLog, string Json, DateTime createdDate, int CurrentIdUser)
        {
            PayTriggerLog.Fecha = DateTime.Now;
            PayTriggerLog.Info = Json;
            PayTriggerLog.Created_Date = createdDate;
            PayTriggerLog.Created_User = CurrentIdUser;
        }
    }
}
