using ITNSPDF;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.Helpers.Credit
{

    public class CreditPlantillaReciboCompraVM
    {
        public string Logo { get; set; }
        public string ClienteNombre { get; set; }
        public string ClienteTelefono { get; set; }
        public string CreditoId { get; set; }
        public string FechaCompra { get; set; }
        public string VendedorNombre { get; set; }
        public string PrecioCompra { get; set; }
        public string Enganche { get; set; }
        public string MontoPagoInicial { get; set; }
        //public string MontoFinanciado { get; set; }
        public string PagoSemanal { get; set; }
        public string Plazos { get; set; }
        //public string PrecioTotal { get; set; }
        public string TotalCredito { get; set; }
        public string Equipo { get; set; }
        public string CURP { get; set; }
        public string IMEI { get; set; }
        public string FechaPrimerPago { get; set; }
        public string MontoPrimerPago { get; set; }
        public string Sucursal { get; set; }
    }



}