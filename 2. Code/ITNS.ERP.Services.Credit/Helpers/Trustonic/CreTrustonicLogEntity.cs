using ITNS.ERP.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Services.Credit.Helpers.Trustonic
{
    public static class CreTrustonicLogEntity
    {
        public static void AddTrustonicLog(this Cre_TrustonicLog TrustonicLog, string Json, int CurrentID)
        {
            TrustonicLog.Fecha = DateTime.Now;
            TrustonicLog.Info = Json;
            TrustonicLog.Created_Date = DateTime.Now;
            TrustonicLog.Created_User = CurrentID;
        }
    }
}
