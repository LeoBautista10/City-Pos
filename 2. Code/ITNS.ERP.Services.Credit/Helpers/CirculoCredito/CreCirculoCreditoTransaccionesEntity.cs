using ITNS.ERP.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Services.Credit.Helpers.CirculoCredito
{
    public static class CreCirculoCreditoTransaccionesEntity
    {
        public static void AddCirculoCreditoTransaccion(this Cre_CirculoCreditoTransacciones BuroTransacciones,
            int Referencia1, string Referencia2, string Referencia3, string Referencia4,bool Exitoso, CreTransaccionesCirculoCredito Tipo, int CurrentId)
        {
            BuroTransacciones.Tipo = (int)Tipo;
            BuroTransacciones.Fecha = DateTime.Now;
            BuroTransacciones.Referencia1 = Referencia1.ToString();
            BuroTransacciones.Referencia2 = Referencia2;
            BuroTransacciones.Referencia3 = Referencia3;
            BuroTransacciones.Referencia4 = Referencia4;
            BuroTransacciones.Exitoso = Exitoso;
            BuroTransacciones.Created_User = CurrentId;
            BuroTransacciones.Created_Date = DateTime.Now;
        }
    }
    public enum CreTransaccionesCirculoCredito
    {
        SolicitarScore = 1,
        SolicitarScoreExistent=2,
        SolicitarReporteCrediticio =3,
        SolicitarReporteConsolidadoFicoPLDCheckScore =04,
        SolicitarReporteConsolidadoFicoPLDCheck = 05,
        SolicitarFIS = 06,
        SolicitarFISExistent = 07,
        SolicitarGuardIAnScore = 08,
        SolicitarLoanAmountEstimator = 09,
        SolicitarFicoExtended = 10,
        SolicitarPLDCheck = 11,

    }
}
