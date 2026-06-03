using ITNS.ERP.Model.Credit.apis.OXXOPay;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Services.Credit.Helpers.OXXOPay
{
    public static class Cre_OXXOPayReferenciasEntity
    {
        public static void AddOXXOPayReferencia(this Cre_OXXOPayReferencias OXXOPayReferencia, 
            int CreditoId,string Referencia,DateTime FechaVecim,string CustomerId, int UserId)
        {
            OXXOPayReferencia.CreditoId_FK = CreditoId;
            OXXOPayReferencia.Referencia = Referencia;
            OXXOPayReferencia.FechaVencim = FechaVecim;
            OXXOPayReferencia.OxxoPayCustomerId = CustomerId;
            OXXOPayReferencia.Activa = true;

            OXXOPayReferencia.Created_Date = DateTime.Now;
            OXXOPayReferencia.Created_User = UserId;
        }
    }
}
