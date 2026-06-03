using ITNS.ERP.Model.Credit.apis.OXXOPay;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Services.Credit.Helpers.OXXOPay
{
    public static class CreOXXOPayLogEntity
    {
        public static void AddOXXOPayLog(this Cre_OXXOPayLog ConektaLog, string body, int UserId)
        {
            ConektaLog.Fecha = DateTime.Now;
            ConektaLog.Info = body;

            ConektaLog.Created_Date = DateTime.Now;
            ConektaLog.Created_User = UserId;
        }
    }
}
