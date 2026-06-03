using ITNS.ERP.Model.Credit.apis.MetaMap;
using ITNS.ERP.Services.Credit.ViewModels.MetaMap;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Services.Credit.Helpers.MetaMap
{
    public static class CreMetaMapLogEntity
    {
        public static void AddMetaMapLog(this Cre_MetaMapLog CreMetaMapLog, string Json, int CurrentID)
        {
            CreMetaMapLog.Fecha = DateTime.Now;
            CreMetaMapLog.Info = Json;
            CreMetaMapLog.Created_Date = DateTime.Now;
            CreMetaMapLog.Created_User = CurrentID;
        }

        public static void AddMetaMapLog(this Cre_MetaMapLog CreMetaMapLog, string Json, int CurrentID, ResultVerificationsVM resultVerifications)
        {
            CreMetaMapLog.Fecha = DateTime.Now;
            CreMetaMapLog.Info = Json;
            CreMetaMapLog.Created_Date = DateTime.Now;
            CreMetaMapLog.Created_User = CurrentID;

            if (resultVerifications != null)
            {
                CreMetaMapLog.VerificationId = resultVerifications?.id;
                CreMetaMapLog.VerificationStatus = resultVerifications?.identity?.status;
                CreMetaMapLog.MetaMapIdReferencia = resultVerifications?.metadata?.Id;
                CreMetaMapLog.MetaMapReferencia = resultVerifications?.metadata?.Referencia;
                CreMetaMapLog.IdentityId = resultVerifications?.identity?.id;
                CreMetaMapLog.WorkFlowId = resultVerifications?.Flow?.Id;

            }
        }


    }
}
