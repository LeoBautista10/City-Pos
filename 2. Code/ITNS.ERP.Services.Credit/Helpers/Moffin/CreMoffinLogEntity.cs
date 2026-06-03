using System;
using ITNS.ERP.Model;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Services.Credit.Helpers.Moffin
{
    public static class CreMoffinLogEntity
    {
        public static void AddMoffinLog(this  Cre_MoffinLog MoffinLog, string Json, int CurrentID)
        {
            MoffinLog.Fecha = DateTime.Now;
            MoffinLog.Info = Json;
            MoffinLog.Created_Date = DateTime.Now;
            MoffinLog.Created_User = CurrentID;
        }
    }
}
