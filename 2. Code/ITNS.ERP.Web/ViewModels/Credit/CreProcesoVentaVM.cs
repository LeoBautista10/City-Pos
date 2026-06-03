using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.ViewModels.Credit
{
    public class CreProcesoVentaVM
    {

        public string CURP { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public string Credit { get; set; } = string.Empty;
        public string Articulo { get; set; } = string.Empty;
        public decimal Precio { get; set; } = 0;
        public string IMEI { get; set; } = string.Empty;
        public string NombreCliente { get; set; } = string.Empty;
        public int CreditoId { get; set; } = 0;

//        public string ClienteNombreCompleto { get; set; }

        public decimal PagoAdicional { get; set; } = 0;
        public string ArticuloDescripcion { get; set; } = string.Empty;
        public int DiaPago { get; set; }

        public decimal MontoPreautorizado { get; set; } = 0;
        public decimal PorcentajeEnganche { get; set; } = 0;
        public decimal Enganche { get; set; } = 0;
        public int SemanasPlazo { get; set; } = 0;
        public decimal MontoPreAutorizado { get; set; } = 0;
        public string ProductoCredito { get; set; } = string.Empty;

        public string sqid { get; set; } = string.Empty;


        public CreProcesoVentaVM(Services.Credit.Info.CreditoPreautorizado m)
        {
            Credit = m.CreditoId.ToString();
            Precio = m.ArticuloPrecio;
            PagoAdicional = 0;
            Articulo = m.Articulo;
            IMEI = m.IMEI;
            sqid = m.sqid;

        }
        public CreProcesoVentaVM() { }

    }

}