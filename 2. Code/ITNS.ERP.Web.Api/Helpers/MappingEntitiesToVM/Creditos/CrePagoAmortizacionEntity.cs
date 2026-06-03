using ITNS.ERP.Model;
using ITNS.ERP.Web.Api.ViewModels.Creditos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.Api.Helpers.MappingEntitiesToVM.Creditos
{
    public static class CrePagoAmortizacionEntity
    {
        public static void AddCrePagoAmortizacion(this CrePagoAmortizacion PagoAmortizacion, long FechaPago, decimal Pago, int AmortizacionId, int CurrentId)
        {
            PagoAmortizacion.FechaPago = UnixTimeStampToDateTime(FechaPago);
            PagoAmortizacion.MontoPago = Pago;
            PagoAmortizacion.CanalPago = CanalPago.Oxxo;
            PagoAmortizacion.AmortizacionId_FK = AmortizacionId;
            PagoAmortizacion.Created_Date = DateTime.Now;
            PagoAmortizacion.Created_User = CurrentId;
            PagoAmortizacion.PagoId_FK = CurrentId;
        }
        private static DateTime UnixTimeStampToDateTime(long unixTimeStamp)
        {
            DateTime unixBaseTime = new DateTime(1970, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc);
            return unixBaseTime.AddSeconds(unixTimeStamp).ToLocalTime();
        }
        public static void AddCrePagoAmortizacion(this CrePagoAmortizacion PagoAmortizacion, Models.CreDatosPago Pago)
        {
            PagoAmortizacion.FechaPago = Pago.FechaPago;
            PagoAmortizacion.MontoPago = Pago.MontoPago;
            PagoAmortizacion.CanalPago = (CanalPago)Enum.ToObject(typeof(CanalPago), Pago.CanalPago);
            PagoAmortizacion.AmortizacionId_FK = Pago.AmortizacionId;
            PagoAmortizacion.Created_Date = DateTime.Now;
            PagoAmortizacion.Created_User = Pago.UserId;
            PagoAmortizacion.PagoId_FK = Pago.TablaPagosId_FK;
        }
    }
}