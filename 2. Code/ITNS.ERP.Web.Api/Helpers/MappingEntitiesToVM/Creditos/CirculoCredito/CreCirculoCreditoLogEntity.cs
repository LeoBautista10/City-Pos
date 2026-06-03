using ITNS.ERP.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.Api.Helpers.MappingEntitiesToVM.Creditos.CirculoCredito
{
    public static class CreCirculoCreditoLogEntity
    {
        public static void AddCiruculoCreditoLog(this Cre_CirculoCreditoLog CirculoLog, string Json, int CurrentID)
        {
            CirculoLog.Fecha = DateTime.Now;
            CirculoLog.Info = Json;
            CirculoLog.Created_Date = DateTime.Now;
            CirculoLog.Created_User = CurrentID;
        }
    }
}