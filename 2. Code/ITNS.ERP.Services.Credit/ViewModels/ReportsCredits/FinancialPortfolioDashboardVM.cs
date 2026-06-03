using ITNS.ERP.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Services.Credit.ViewModels.ReportsCredits
{
    public class FinancialPortfolioDashboardVM
    {
        // Nuevo
        public decimal CapitalPagado { get; set; }
        //

        public decimal TotalCredito { get; set; }
        public List<FinancialPortfolioDashboardAmortizacionVM> Amortizaciones { get; set; }

    }

    public class FinancialPortfolioDashboardAmortizacionVM
    {
        public int Id { get; set; }
        public int? Idx { get; set; }
        public DateTime? FechaVencimientoOriginal { get; set; }
        public DateTime FechaVencim { get; set; }
        public decimal MontoTotal { get; set; }
        public decimal Capital { get; set; }
        public decimal Intereses { get; set; }
        public bool Activo { get; set; }
        public DateTime? FechaPago { get; set; }
        public decimal SaldoPendienteCapital { get; set; }
        public decimal SaldoPendienteIntereses { get; set; }

        public int CreditoId_FK { get; set; }
        public bool Retraso { get; set; }
        public bool Recuperable { get; set; }
    }

    public class FinancialPortfolioDashboardSummaryVM
    {
        public decimal CapitalCreditosPeriodo { get; set; }

        public int CantidadCreditosPeriodo { get; set; }

        public decimal DeudaExigible { get; set; }
        public decimal DeudaExigibleIntereses { get; set; }
        public decimal PagosRecibidos { get; set; }
        public decimal PagosRecibidosIntereses { get; set; }

        public decimal PagosVencidos { get; set; }
        public decimal TotalIncobrable { get; set; }
        public FinancialPortfolioDashboardSummaryVM(){ }
        public FinancialPortfolioDashboardSummaryVM(
        decimal capitalCreditosPeriodo,
        int cantidadCreditosPeriodo,
        decimal deudaExigible,
        decimal deudaExigibleIntereses,
        decimal pagosRecibidos,
        decimal pagosRecibidosIntereses,
        decimal pagosVencidos,
        decimal totalIncobrable)
        {
            CapitalCreditosPeriodo = capitalCreditosPeriodo;
            CantidadCreditosPeriodo = cantidadCreditosPeriodo;
            DeudaExigible = deudaExigible;
            DeudaExigibleIntereses = deudaExigibleIntereses;
            PagosRecibidos = pagosRecibidos;
            PagosRecibidosIntereses = pagosRecibidosIntereses;
            PagosVencidos = pagosVencidos;
            TotalIncobrable = totalIncobrable;
        }
    }


}
