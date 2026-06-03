using ITNS.ERP.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Services.Credit.Helpers.DataCultr
{
    public static class CreDataCultrTabletLogEntity
    {
        public static void AddDataCultrTabletLog(this Cre_DataCultrTabletLog DataCultrTabletLog, string Json, int CurrentID)
        {
            DataCultrTabletLog.Fecha = DateTime.Now;
            DataCultrTabletLog.Info = Json;
            DataCultrTabletLog.Created_Date = DateTime.Now;
            DataCultrTabletLog.Created_User = CurrentID;
        }
    }
}
