using ITNS.ERP.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Services.Credit.Helpers.SMSMasivos
{
    public static class CreSMSMasivosLogEntity
    {
        public static void AddSMSLog(this Cre_SMSMasivosLog SMSMasivosLog, string Json, int CurrentID)
        {
            SMSMasivosLog.Fecha = DateTime.Now;
            SMSMasivosLog.Info = Json;
            SMSMasivosLog.Created_Date = DateTime.Now;
            SMSMasivosLog.Created_User = CurrentID;
        }
    }
}
