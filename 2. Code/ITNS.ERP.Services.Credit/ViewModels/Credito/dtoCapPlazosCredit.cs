using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Services.Credit.ViewModels.Credito
{
    public class dtoCapPlazosCredit
    {
        public dtoCapPlazosCredit()
        {
            this.Error = new List<string>();
            this.Plazos = new List<dtoCapPlazosSemanas>();
        }
        public decimal MontoPreAutorizado { get; set; }
        public decimal MontoAFinanciar { get; set; }
        public decimal Enganche { get; set; }
        public decimal EngancheTotal { get; set; }
        public decimal EngancheAdicional { get; set; }
        public List<dtoCapPlazosSemanas> Plazos { get; set; }
        public List<string> Error { get; set; }
        public decimal MontoPagoComisiones { get; set; }
        public decimal MontoPagoDiferencial { get; set; }
        public decimal MontoTotalCompra { get; set; }
        public decimal PorcentajeEnganche { get; set; }
    }
    public class dtoCapPlazosSemanas
    {
        public dtoCapPlazosSemanas() { }
        public int SemanasPlazos { get; set; }
        public decimal TotalSemanal { get; set; }
        public decimal TotalInteresPlazo { get; set; }
        public decimal TotalCredito { get; set; }

        public decimal MontoPreAutorizado { get; set; }
        public decimal MontoAFinanciar { get; set; }
        public decimal Enganche { get; set; }
        public decimal EngancheTotal { get; set; }
        public decimal EngancheAdicional { get; set; }
        public decimal PagoInicial { get; set; }
        public decimal MontoTotalCompra { get; set; }

        public decimal MontoPagoComisiones { get; set; }
        public decimal MontoPagoDiferencial { get; set; }

        public decimal PorcentajeEnganche { get; set; }

        public decimal InteresOrdinarioAnual { get; set; }

        public bool Selected { get; set; }
    }

}
