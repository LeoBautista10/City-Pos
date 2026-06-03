using ITNS.ERP.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Services.Credit.Helpers.CreditReactivation
{
    public static class CreReactivacionCreditoLogEnity
    {
        public static void AddreReactivacionCreditoLog(this CreReactivacionCreditoLog reactivacionCreditoLog,
                                               decimal montoTotalCapital, decimal montoTotalInteres, decimal montoTotalPagado,
                                               DateTime? fechaUltimoPago, DateTime fechaSiguente, int? creditId, int userId)
        {
            reactivacionCreditoLog.MontoTotalCapital = montoTotalCapital;
            reactivacionCreditoLog.MontoTotalInteres = montoTotalInteres;
            reactivacionCreditoLog.MontoTotalPagado = montoTotalPagado;
            reactivacionCreditoLog.FechaUltimoPago = fechaUltimoPago;
            reactivacionCreditoLog.FechaSiguente = fechaSiguente;
            reactivacionCreditoLog.Cre_CreditoId_FK = creditId;
            reactivacionCreditoLog.Created_User = userId;
            reactivacionCreditoLog.Created_Date = DateTime.Now;
        }
    }
}
