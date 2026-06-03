using ITNS.ERP.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.Api.Helpers.MappingEntitiesToVM.Creditos.AppMovil
{
    public static class CreAppLogEntity
    {
        public static void AddAppLog(this CreAppLog AppLog, AppLogTipo appLogTipo,string telefono, int CurrentIdUser, bool Create, int? CreditId_Fk = null)
        {
            if (Create)
            {
                AppLog.Tipo = appLogTipo;
                AppLog.Telefono = telefono;
                AppLog.CreditoId_FK = CreditId_Fk;
                AppLog.Fecha = DateTime.Now;
                AppLog.Created_Date = DateTime.Now;
                AppLog.Created_User = CurrentIdUser;
            }
            else
            {
                AppLog.Modified_Date = DateTime.Now;
                AppLog.Modified_User = CurrentIdUser;
            }

        }
    }
}