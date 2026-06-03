using ITNS.ERP.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Services.Credit.Helpers.Truora
{
    public static class CreTruoraReferenciaEntity
    {
        public static void AddTruoraReferencia(this Cre_TruoraReferencia TruoraReferencia, string processId,string processStatus, DateTime createdDate, int CurrentIdUser,bool Create,string processDetail = null)
        {

            TruoraReferencia.ProcessStatus = processStatus.ToLower();
            if (Create)
            {
                TruoraReferencia.Created_Date = createdDate;
                TruoraReferencia.Created_User = CurrentIdUser;
                TruoraReferencia.ProcessId = processId;
            }
            else
            {
                TruoraReferencia.Modified_Date = createdDate;
                TruoraReferencia.Modified_User = CurrentIdUser;
                TruoraReferencia.ProcessDetail = processDetail;
            }

        }
    }
}
