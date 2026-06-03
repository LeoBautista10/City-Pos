using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.ViewModels.Credit.Report
{
    public class ReportDetCarteraVM
    {

        public ReportDetCarteraVM() { }
        public ReportDetCarteraVM(Model.CreCredito c)
        {
            this.Division = c.Warehouse.Division.Name;
            this.Zona = c.Warehouse.Zone.Name;
            this.Estado = c.Warehouse.City.State.Name;
            this.Ciudad = c.Warehouse.City.Name;
            this.Plaza = c.Warehouse.Plaza.Name;
            this.Sucursal = c.Warehouse.Name;
            this.Vendedor = c.Vendedor.FullName;
            this.Estatus = c.Estatus.ToString();
            this.Credito = c.Id.ToString("D8");

            this.Monto_Credito = c.Amortizaciones.Sum(s => s.MontoTotal);
            this.Monto_Pagado = c.Amortizaciones.Where(w => w.PagosAmortizacion.Count != 0).Sum(s => s.PagosAmortizacion.Sum(p => p.MontoPago));
            this.Monto_Pendiente = this.Monto_Credito - this.Monto_Pagado;

        }
        public string Division { get; set; }
        public string Zona { get; set; }
        public string Estado { get; set; }
        public string Ciudad { get; set; }
        public string Plaza { get; set; }
        public string Sucursal { get; set; }
        public string Vendedor { get; set; }
        public string Estatus { get; set; }
        public string Credito { get; set; }

        public decimal Monto_Credito { get; set; }
        public decimal Monto_Pagado { get; set; }
        public decimal Monto_Pendiente { get; set; }
    }

    public class ReportCarteraConVM
    {
        public ReportCarteraConVM() { }

        public string Estatus { get; set; }
        public int Cantidad { get; set; } 

        public decimal Monto_Credito { get; set; }
        public decimal Monto_Pagado { get; set; }
        public decimal Monto_Pendiente { get; set; } 

        public decimal Capital_Total { get; set; }
        public decimal Capital_Pagado { get; set; }
        public decimal Capital_Pendiente { get; set; }
         
        public decimal Interes_Pagado { get; set; }
        public decimal Interes_Pendiente { get; set; }
        public decimal Comisiones { get; set; }


        public decimal Por_Monto_Credito { get; set; }
        public decimal Por_Monto_Pagado { get; set; }
        public decimal Por_Monto_Pendiente { get; set; }

        public decimal Por_Capital_Total { get; set; }
        public decimal Por_Capital_Pagado { get; set; }
        public decimal Por_Capital_Pendiente { get; set; }

        public decimal Por_Interes_Pagado { get; set; }
        public decimal Por_Interes_Pendiente { get; set; }
        public decimal Por_Comisiones { get; set; }
    }

}