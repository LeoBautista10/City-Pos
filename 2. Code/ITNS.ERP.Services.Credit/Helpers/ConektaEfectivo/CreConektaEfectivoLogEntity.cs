using ITNS.ERP.Model.Credit.apis.ConektaEfectivo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Services.Credit.Helpers.ConektaEfectivo
{
    public static class CreConektaEfectivoLogEntity
    {
        public static void AddLog(this Cre_ConektaEfectivoLog Log, string Json, int UserId)
        {
            Log.Fecha = DateTime.Now;
            Log.Info = Json;
            Log.Created_Date = DateTime.Now;
            Log.Created_User = UserId;
        }
    }
}
