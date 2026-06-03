using ITNS.ERP.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Services.Credit.Helpers.Truora
{
    public static class CreTruoraLogEntity
    {
        public static void AddTruoraLog(this Cre_TruoraLog TruoraLog,string Json,DateTime createdDate,int CurrentIdUser)
        {
            TruoraLog.Fecha = DateTime.Now;
            TruoraLog.Info = Json;
            TruoraLog.Created_Date = createdDate;
            TruoraLog.Created_User = CurrentIdUser;
        }
    }
}
