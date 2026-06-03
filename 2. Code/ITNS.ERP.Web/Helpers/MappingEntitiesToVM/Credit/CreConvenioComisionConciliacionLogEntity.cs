using ITNS.ERP.Model.Credit;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.Helpers.MappingEntitiesToVM.Credit
{
    public static class CreConvenioComisionConciliacionLogEntity
    {
        public static void AddCreConvenioComisionConciliacionLog(this CreConvenioComisionConciliacionLog ConvenioComisionConciliacionLog,
            string Info,
            int UserId)
        {
            ConvenioComisionConciliacionLog.Info = Info;
            ConvenioComisionConciliacionLog.Fecha = DateTime.Now;

            ConvenioComisionConciliacionLog.Created_Date = DateTime.Now;
            ConvenioComisionConciliacionLog.Created_User = UserId;
        }
    }
}