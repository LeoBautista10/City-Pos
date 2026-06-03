using ITNS.ERP.Localization;
using ITNS.ERP.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Services.ReportsServices.Entities.Invoices
{
    public class _InvoiceReportVM
    {

        public string Factura { get; set; }
        public DateTime? Fecha { get; set; }
        public string Pedido { get; set; }
        public string OrdenCompra { get; set; }
        public string Proveedor { get; set; }
        public string FacturaProveedor { get; set; }
        public decimal TotalMXN { get; set; }
        public DateTime? FechaRequerido { get; set; }
        public string Vendedor { get; set; }
        public string Cliente { get; set; }
        public string ConsignadoA { get; set; }
        public string Codigo { get; set; }
        public string Articulo { get; set; }
        public string Nombre { get; set; }
        public string MarcaCodigo { get; set; }
        public string Marca { get; set; }
        public string GrupoCodigo { get; set; }
        public string Grupo { get; set; }
        public string SubgrupoCodigo { get; set; }
        public string Subgrupo { get; set; }
        public string ClaseCodigo { get; set; }
        public string Clase { get; set; }
        public string Comprador { get; set; }
        public string Almacen { get; set; }
        public string Lote { get; set; }
        public decimal Cantidad { get; set; }
        public string Moneda { get; set; }
        public decimal TipoDeCambio { get; set; }
        public decimal PrecioUnitario { get; set; }
        public decimal Subtotal { get; set; }
        public decimal Iva { get; set; }
        public decimal Total { get; set; }
        public decimal Subtotal_USD { get; set; }
        public decimal SUbtotal_MXN { get; set; }
        public decimal IVA_MXN { get; set; }
        public decimal PrecioUnitario_MXN { get; set; }
        public decimal CostoEspecifico { get; set; }
        public decimal GastosAdicionales_KG_MXN { get; set; }
        public decimal CostoTotal_KG_MXN { get; set; }
        public decimal CostoUnitarioPromedio { get; set; }
        public decimal CostoEspecifico_KG_MXN_Total { get; set; }
        public decimal GastosAdicionales_KG_MXN_Total { get; set; }
        public decimal CostoTotal { get; set; }
        public decimal Utilidad { get; set; }
        public decimal PorcentajeUtilidad { get; set; }
        public decimal UtilidadTotal { get; set; }
        public string Comentarios { get; set; }
        public DateTime? FechaPagoPO { get; set; }
        public DateTime? FechaCobroOV { get; set; }
        public int DiasTranscurridosPagoPO_CobroOV { get; set; }
        public string FacturasRelacionadas { get; set; }
        public DateTime? FechaVencimiento { get; set; }
    }
       
}
