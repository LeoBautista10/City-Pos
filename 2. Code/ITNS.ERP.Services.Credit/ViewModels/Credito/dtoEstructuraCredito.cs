using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Services.Credit.ViewModels.Credito
{
    public class dtoEstructuraCredito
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

        public List<string> Errores { get; set; }
        public List<dtoPlazosCredito> Plazos { get; set; }

        public dtoEstructuraCredito()
        {
            Plazos = new List<dtoPlazosCredito>();
        }

    }

    public class dtoPlazosCredito
    {
        public int SemanasPlazo { get; set; }
        public double PagoSemanal { get; set; }
        public double Capital { get; set; }
        public double Interes { get; set; }
        public double TotalCredito { get; set; }

    }
}
