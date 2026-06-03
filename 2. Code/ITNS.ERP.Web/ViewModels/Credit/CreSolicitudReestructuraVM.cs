using System;
using ITNS.ERP.Model;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.ViewModels.Credit
{
    public class CreSolicitudReestructuraVM
    {

        // Datos actuales del crédito
        public int SemanasPagadas { get; set; }
        public int SemanasPendientes { get; set; }
        public double MontoPendientePago { get; set; }
        public double PagoSemanal { get; set; }
        public int Plazos { get; set; }
        public double TotalCapitalPendiente { get; set; }
        public double TotalInteresesPendientes { get; set; }
        public DateTime FechaCredito { get; set; }
        public DateTime? FechaActivacionCredito { get; set; }
        public EstatusCredito Estatus { get; set; }
        public DateTime? FechaUltimoPago { get; set; }
        public double InteresAnual { get; set; }
        public double CapitalSemanal { get; set; }
        public double InteresSemanal { get; set; }
        public double TotalPendiente { get; set; }
        public double InteresPendiente { get; set; }
        public double CapitalPendiente { get; set; }
        public double AmortizacionMontoTotal { get; set; }
        public double AmortizacionCapital { get; set; }
        public double AmortizacionIntereses { get; set; }



        // Reglas de negocio
        public bool PuedeModificarPlazos { get; set; }
        public bool PuedeAumentarPlazo { get; set; }
        public bool PuedeReducirPlazo { get; set; }

        public bool PuedeAumentarMonto { get; set; }
        public bool PuedeReducirMonto { get; set; }


        /*
         * MontoMinimoIncremento
         * Debe ser elpago semanal + 1
         */
        public double MontoMinimoIncremento { get; set; }

        /*
         * MontoMaximoIncremento
         * Debe ser el monto pendiente de pago del crédito ( capital + intereses)
         */
        public double MontoMaximoIncremento { get; set; }

        /*
         * MontoMinimoDecremento
         * Debe ser NuevoPagoSemanal > al interés semanal
         */
        public double MontoMinimoDecremento { get; set; }

        /*
         * MontoMaximoDecremento
         * Debe ser < PagoSemanalActual y >= al PagoSemanal* 50% (ósea como máximo se podrá reducir el pago semanal al 50%)
         */
        public double MontoMaximoDecremento { get; set; }


        // Cálculo
        public TipoReestructuraCredito TipoReestructura { get; set; }
        public int PlazoOriginal { get; set; }
        public double MontoOriginal { get; set; }
        public double CapitalOriginal { get; set; }
        public double InteresOriginal { get; set; }

        public int NuevoPlazo { get; set; }
        public double NuevoMonto { get; set; }
        public double NuevoCapital { get; set; }
        public double NuevoInteres { get; set; }

        public int NuevasSemanasPendientes { get; set; }
        public double AhorroCosto { get; set; }

        public int ClienteId_FK { get; set; }
        public string Cliente_Nombre { get; set; }

        public List<CreResultadoReestructuraVM> Pagos { get; set; }

        public string FotoCliente { get; set; }
        public bool AprobacionFolio { get; set; }
        public DateTime? FechaRestructura { get; set; } // null al crear el registro. Se guarda fecha solo en caso de aprobarse.

        public string Created_User_Name { get; set; }
        public string Modified_User_Name { get; set; }

        public int Created_User { get; set; }
        public int? Modified_User { get; set; }

        public DateTime Created_Date { get; set; }
        public DateTime? Modified_Date { get; set; }

        // Llaves foráneas
        public int? CreditoId_FK { get; set; }
        public int WarehouseId_FK { get; set; }
        public int FolioAutorizacionId_FK { get; set; }

        public CreSolicitudReestructuraVM()
        {
            Pagos = new List<CreResultadoReestructuraVM>();
        }

    }

    public class CreResultadoReestructuraVM
    {
        public int Semana { get; set; }
        public string PagoActual { get; set; }
        public double PagoNuevo { get; set; }

        public double TotalPago { get; set; }
        public double Capital { get; set; }
        public double Intereses { get; set; }
        public double CapitalPendiente { get; set; }
        public double InteresesPendientes { get; set; }
        public double AhorroDelCliente { get; set; }
    }
}