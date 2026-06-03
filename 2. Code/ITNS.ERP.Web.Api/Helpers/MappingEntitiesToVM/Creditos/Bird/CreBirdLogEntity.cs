using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using ITNS.ERP.Model;


namespace ITNS.ERP.Web.Api.Helpers.MappingEntitiesToVM.Creditos.Bird
{
    public static class CreBirdLogEntity
    {
        public static void AddBirLog(this Cre_BirdLog BirdLog, string Json, int CurrentID)
        {
            BirdLog.Fecha = DateTime.Now;
            BirdLog.Info = Json;
            BirdLog.Created_Date = DateTime.Now;
            BirdLog.Created_User = CurrentID;
        }
    }
}