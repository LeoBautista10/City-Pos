using ITNS.ERP.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Services.Credit.Helpers.DataCultr
{
    public static class CreDataCultrLogEntity
    {
        public static void AddDataCultrLog(this Cre_DataCultrLog DataCultrLog, string Json, int CurrentID)
        {
            DataCultrLog.Fecha = DateTime.Now;
            DataCultrLog.Info = Json;
            DataCultrLog.Created_Date = DateTime.Now;
            DataCultrLog.Created_User = CurrentID;
        }
    }
}
