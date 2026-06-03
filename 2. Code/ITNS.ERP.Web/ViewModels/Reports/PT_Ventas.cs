using System;

namespace ITNS.ERP.Web.ViewModels.Reports
{
    public class PT_Ventas
    {
        public string Pedido { get; set; }
        public DateTime Pedido_Fecha { get; set; }
        public DateTime Pedido_Fecha_Requerido { get; set; }
        public string PIL { get; set; }
        public DateTime PIL_Fecha { get; set; }
        public DateTime PIL_Fecha_Aut { get; set; }
        public decimal Divider { get; set; }
        public decimal Dividend { get; set; }
        public decimal Quantity { get; set; }
        public decimal TipoCambio { get; set; }
        public decimal PrecioUnitario { get; set; }
        public decimal Precio { get; set; }
        public decimal Percentage { get; set; }
    }
}