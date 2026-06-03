using ITNS.ERP.Model.Credit.apis.STP;
using ITNS.ERP.Web.Api.ViewModels.Creditos.STP;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.Api.Helpers.MappingEntitiesToVM.Creditos.STP
{
    public static class CreSTPSolicitudesEntity
    {
        public static void AddsSTPSolicitudes(this Cre_STPSolicitudes Solicitudes, STPResponseWebHookVM request,int CurrentId)
        {
            Solicitudes.ClaveRastreo = request.ClaveRastreo;// request.ClaveRastreo
            Solicitudes.FechaOperacion = ConvertirAFecha(request.FechaOperacion.Value);
            Solicitudes.ClabeSTP = request.CuentaBeneficiario;
            Solicitudes.Monto = request.Monto;
            Solicitudes.IdSTP = request.Id;

            Solicitudes.Created_Date = DateTime.Now;
            Solicitudes.Created_User = CurrentId;
        }
        public static DateTime ConvertirAFecha(long FechaInt)
        {
            string fechaString = FechaInt.ToString();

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