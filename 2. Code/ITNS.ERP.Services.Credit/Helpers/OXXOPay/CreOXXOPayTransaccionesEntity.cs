using ITNS.ERP.Model.Credit.apis.OXXOPay;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Services.Credit.Helpers.OXXOPay
{
    public static class CreOXXOPayTransaccionesEntity
    {
        public static void AddOXXOPayTransaccion(this Cre_OXXOPayTransacciones OXXOPay, Cre_TipoTransaccionesOXXOPay Tipo,int?CreditoId, string Referencia1, string Referencia2,
            string Referencia3, string Referencia4,decimal? Monto, Cre_EstatusTransaccionesOXXOPay Estatus,
            Cre_ActivoTransaccionesOXXOPay Activo, int UserId)
        {
            OXXOPay.Tipo = Tipo;
            OXXOPay.CreditoId_FK = CreditoId;

            OXXOPay.Referencia1 = Referencia1;
            OXXOPay.Referencia2 = Referencia2;
            OXXOPay.Referencia3 = Referencia3;
            OXXOPay.Referencia4 = Referencia4;

            OXXOPay.Monto = Monto;
            OXXOPay.Estatus = Estatus;
            OXXOPay.Activo = Activo;


            OXXOPay.Created_User = UserId;
            OXXOPay.Created_Date = DateTime.Now;
        }
    }
}
