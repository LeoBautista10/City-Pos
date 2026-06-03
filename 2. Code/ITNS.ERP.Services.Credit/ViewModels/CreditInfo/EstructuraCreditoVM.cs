using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Services.Credit.ViewModels.CreditInfo
{
    public class EstructuraCreditoVM
    {

        public double MontoPreAutorizado { get; set; }
        public double MontoTotalCompra { get; set; }
        public double PorcentajeEnganche { get; set; }

        public double MontoPagoInicial { get; set; }
        public double MontoPagoInicialRounded { get; set; }
        public double MontoPagoEnganche { get; set; }
        public double MontoPagoDiferencial { get; set; }
        public double MontoPagoComisiones { get; set; }
        public double PagoAdicional { get; set; }

        public double MontoCapitalSemanal { get; set; }
        public double MontoInteresSemanal { get; set; }
        public double MontoSemanalidad { get; set; }
        public double CapitalSemanalRounded { get; set; }
        public double InteresSemanalRounded { get; set; }
        public double SemanalidadRounded { get; set; }

        public double TotalCapitalDelCredito { get; set; }
        public double TotalInteresesDelCredito { get; set; }
        public double TotalCredito { get; set; }

        public double CapitalAFinanciar { get; set; }
        public double CapitalAFinanciarRounded { get; set; }

        public List<PlazosCreditoVM> Plazos { get; set; }

        public EstructuraCreditoVM()
        {

            MontoPreAutorizado = 0;
            MontoTotalCompra = 0;
            PorcentajeEnganche = 0;

            MontoPagoInicial = 0;
            MontoPagoEnganche = 0;
            MontoPagoDiferencial = 0;
            MontoPagoComisiones = 0;
            PagoAdicional = 0;

            MontoCapitalSemanal = 0;
            MontoInteresSemanal = 0;
            MontoSemanalidad = 0;
            CapitalSemanalRounded = 0;
            InteresSemanalRounded = 0;
            SemanalidadRounded = 0;

            TotalCapitalDelCredito = 0;
            TotalInteresesDelCredito = 0;
            TotalCredito = 0;

            Plazos = new List<PlazosCreditoVM>();
        }

    }
}
