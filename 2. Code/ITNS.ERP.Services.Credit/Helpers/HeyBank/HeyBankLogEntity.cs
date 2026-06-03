using ITNS.ERP.Model.HeyBank.CAAS;
using ITNS.ERP.Model.HeyBank.DAAS;
using ITNS.ERP.Model.HeyBank.DATR;
using ITNS.ERP.Model.HeyBank.TAAS;
using ITNS.ERP.Model.HeyBank.VAAS;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Services.Credit.Helpers.HeyBank
{
    public static class HeyBankLogEntity
    {
        public static void AddDATRLog(this HeyBankDATRLog DATRLog, string Json, int UserId)
        {
            DATRLog.Fecha = DateTime.Now;
            DATRLog.Info = Json;
            DATRLog.Created_Date = DateTime.Now;
            DATRLog.Created_User = UserId;
        }
        public static void AddTAASLog(this HeyBankTAASLog TAASLog, string Json, int UserId)
        {
            TAASLog.Fecha = DateTime.Now;
            TAASLog.Info = Json;
            TAASLog.Created_Date = DateTime.Now;
            TAASLog.Created_User = UserId;
        }
        public static void AddVAASLog(this HeyBankVAASLog VAASLog, string Json, int UserId)
        {
            VAASLog.Fecha = DateTime.Now;
            VAASLog.Info = Json;
            VAASLog.Created_Date = DateTime.Now;
            VAASLog.Created_User = UserId;
        }
        public static void AddDAASLog(this HeyBankDAASLog DAASLog, string Json, int UserId)
        {
            DAASLog.Fecha = DateTime.Now;
            DAASLog.Info = Json;
            DAASLog.Created_Date = DateTime.Now;
            DAASLog.Created_User = UserId;
        }
        public static void AddCAASLog(this HeyBankCAASLog CAASLog, string Json, int UserId)
        {
            CAASLog.Fecha = DateTime.Now;
            CAASLog.Info = Json;
            CAASLog.Created_Date = DateTime.Now;
            CAASLog.Created_User = UserId;
        }
    }
}
