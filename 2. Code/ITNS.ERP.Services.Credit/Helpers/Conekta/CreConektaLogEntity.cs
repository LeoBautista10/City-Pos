using ITNS.ERP.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Services.Credit.Helpers.Conekta
{
    public static class CreConektaLogEntity
    {
        public static void AddConektaLog(this Cre_ConektaLog ConektaLog, string body,int UserId)
        {
            ConektaLog.Fecha = DateTime.Now;
            ConektaLog.Info = body;
            ConektaLog.Created_Date = DateTime.Now;
            ConektaLog.Created_User = UserId;
        }
    }
}
