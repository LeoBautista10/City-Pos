using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using ITNS.ERP.Model;

namespace ITNS.ERP.Web.Api.Helpers.MappingEntitiesToVM.Creditos.STP
{
    public static class CreSTPLogEntity
    {
        public static void AddSTPLog(this Cre_STPLog STPLog,string CuentaClave,int CurrentID)
        {
            STPLog.Fecha = DateTime.Now;
            STPLog.Info = CuentaClave;
            STPLog.Created_Date = DateTime.Now;
            STPLog.Created_User = CurrentID;
        }
    }
}