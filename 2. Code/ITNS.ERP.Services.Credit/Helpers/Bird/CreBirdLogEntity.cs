using ITNS.ERP.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Services.Credit.Helpers.Bird
{
    public static class CreBirdLogEntity
    {
        public static void AddBirLog(this Cre_BirdLog BirdLog, string Json, int CurrentID)
        {
            BirdLog.Fecha = DateTime.Now;
            BirdLog.Info = Json;
            BirdLog.Created_Date = DateTime.Now;
            BirdLog.Created_User = CurrentID;
        }
    }
}
