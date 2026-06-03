using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Web;
using ITNS.ERP.Model;
namespace ITNS.ERP.Web.Api.Helpers.MappingEntitiesToVM.Creditos.STP
{
    public static class CreSTPPagoAmortizacionEntity
    {
        public static void AddSTPPagoAmortizacion(this CrePagoAmortizacion PagoAmortizacion,int FechaPago,decimal Monto, int AmortizacionId,int CurrentId)
        {
            PagoAmortizacion.FechaPago = ConvertirAFecha(FechaPago);
            PagoAmortizacion.MontoPago = Monto;
            PagoAmortizacion.CanalPago = CanalPago.SPEI;
            PagoAmortizacion.AmortizacionId_FK = AmortizacionId;
            PagoAmortizacion.Created_Date = DateTime.Now;
            PagoAmortizacion.Created_User = CurrentId;
            
        }
        public static DateTime ConvertirAFecha(int fechaInt)
        {
            string fechaString = fechaInt.ToString();

            DateTime fecha;
            if (DateTime.TryParseExact(fechaString, "yyyyMMdd", CultureInfo.InvariantCulture, DateTimeStyles.None, out fecha))
            {
                return fecha;
            }
            else
            {
                throw new ArgumentException("La cadena de fecha no está en el formato correcto.");
            }
        }
    }
}