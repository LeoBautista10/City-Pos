using ITNSPDF;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.Helpers.Credit
{

    public class CreditPlantillaContratoEquipoVM
    {
        public string ClienteNombre { get; set; }
        public string ClienteDireccion { get; set; }
        public string ClienteTelefono { get; set; }
        public string ClienteCorreo { get; set; }
        public string ClienteCURP { get; set; }
        public string CreditoId { get; set; }
        public string FechaCompra { get; set; }
        public string VendedorNombre { get; set; }
        public string PrecioCompra { get; set; }
        public string Enganche { get; set; }
        public string PagoInicial { get; set; }
        public string MontoFinanciado { get; set; }
        public string Plazos { get; set; }
        public string PrecioTotal { get; set; }
        public string Equipo { get; set; }
        public string IMEI { get; set; }
        public string FechaPrimerPago { get; set; }
        public string FechaUltimoPago { get; set; }
        public string MontoPrimerPago { get; set; }
        public string Sucursal { get; set; }
        public string CantidadTotal { get; set; }
        public string CantidadTotalConLetra { get; set; }
        public string PagoSemanal { get; set; }
        public string PagoSemanalConLetra { get; set; }
        public string FechaActual { get; set; }
        public string DiaActual { get; set; }
        public string MesActual { get; set; }
        public string AnioActual { get; set; }
        public string DiaFinal { get; set; }
        public string MesFinal { get; set; }
        public string AnioFinal { get; set; }
        public string Subtotal { get; set; }
        public string Total { get; set; }
        public string IVA { get; set; }
        public string InteresOrdinario { get; set; }
        public string PagoSemanalSinIVA { get; set; }
        public string PagoTotalCredito { get; set; } // 2025-10-28

    }



}