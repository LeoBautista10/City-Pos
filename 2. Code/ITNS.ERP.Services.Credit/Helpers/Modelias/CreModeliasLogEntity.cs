using ITNS.ERP.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Services.Credit.Helpers.Modelias
{
    public static class CreModeliasLogEntity
    {
        public static void AddModeliasLog(this Cre_ModeliasLog ModeliasLog, string Json, DateTime createdDate, int CurrentIdUser)
        {
            ModeliasLog.Fecha = DateTime.Now;
            ModeliasLog.Info = Json;
            ModeliasLog.Created_Date = createdDate;
            ModeliasLog.Created_User = CurrentIdUser;
        }
    }
}
