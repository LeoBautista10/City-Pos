using ITNS.ERP.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Services.Credit.Helpers.BuroCredito
{
    public static class CreBuroCreditoLogEntity
    {
        public static void AddBuroCreditoLog(this Cre_BuroCreditoLog BuroLog, string Json, int CurrentID)
        {
            BuroLog.Fecha = DateTime.Now;
            BuroLog.Info = Json;
            BuroLog.Created_Date = DateTime.Now;
            BuroLog.Created_User = CurrentID;
        }
    }
}
