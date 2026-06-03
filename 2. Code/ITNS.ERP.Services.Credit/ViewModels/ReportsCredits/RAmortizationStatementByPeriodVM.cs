using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Services.Credit.ViewModels.ReportsCredits
{
    public class RAmortizationStatementByPeriodVM
    {
        public string Division { get;set; }
        public string Zona { get; set; }
        public string Estado { get; set; }
        public string Ciudad { get; set; }
        public string Plaza { get; set; }
        public string Sucursal { get; set; }
        public string NombreVendedor { get; set; }
        public int NumCredito { get; set; }
        public string NombreCliente { get; set; }
        public int NumAmortizacion { get; set; }
        public string Fecha_Vencimiento { get; set; }
        public string Monto_Amortizacion { get; set; }
        public string Capital_Amortizacion { get; set; }
        public string Interes_Amortizacion { get; set; }
        public string Fecha_Pago { get; set; }
        public string Estatus { get; set; }
        public RAmortizationStatementByPeriodVM() { }
        public RAmortizationStatementByPeriodVM(RAmortizationStatementByPeriodVM statementByPeriod)
        {
            this.Division = statementByPeriod.Division;
            this.Zona = statementByPeriod.Zona;
            this.Estado = statementByPeriod.Estado;
            this.Ciudad = statementByPeriod.Ciudad;
            this.Plaza = statementByPeriod.Plaza;
            this.Sucursal = statementByPeriod.Sucursal;
            this.NombreVendedor = statementByPeriod.NombreVendedor;
            this.NumCredito = statementByPeriod.NumCredito;
            this.NombreCliente = statementByPeriod.NombreCliente;
            this.NumAmortizacion = statementByPeriod.NumAmortizacion;
            this.Fecha_Vencimiento = statementByPeriod.Fecha_Vencimiento;
            this.Monto_Amortizacion = statementByPeriod.Monto_Amortizacion;
            this.Capital_Amortizacion = statementByPeriod.Capital_Amortizacion;
            this.Interes_Amortizacion = statementByPeriod.Interes_Amortizacion;
            this.Fecha_Pago = statementByPeriod.Fecha_Pago;
            this.Estatus = statementByPeriod.Estatus;
        }
    }
}
