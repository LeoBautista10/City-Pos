using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ITNS.ERP.Model;

namespace ITNS.ERP.Services.Credit.ViewModels.Reestructura
{
    public class CreSolicitudReestructuraVM
    {

        // TipoReestructuraCredito

        TipoReestructuraCredito TipoReestructura { get; set; }

        public string Error { get; set; } = string.Empty;

        // Datos actuales del crédito
        public string EstatusCredito { get; set; }
        public int SemanasPagadas { get; set; }
        public int SemanasPendientes { get; set; }
        public double MontoPendientePago { get; set; }
        public double PagoSemanal { get; set; }
        public int Plazos { get; set; }
        public double TotalCapitalPendiente { get; set; }
        public double TotalInteresesPendientes { get; set; }
        public string FechaCredito { get; set; }
        public string FechaActivacionCredito { get; set; }
        public string FechaUltimoPago { get; set; }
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
         * MinimoIncrementoSemanas
         * 
         */
        public int MinimoIncrementoSemanas { get; set; } = 1;

        /*
         * PlazoMaximoIncremento
         * Se pueden agregar semanalidades máximo el #total de semanas pagadas.
         */
        public int PlazoMaximoIncremento { get; set; }

        /*
         * PlazoMaximoDecremento
         * Se pueden reducir las semanalidades hasta #total de Semanas pendientes de pago -1
         */
        public int PlazoMaximoDecremento { get; set; }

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
            Error = string.Empty;
            FolioAutorizacionId_FK = 0;
            Pagos = new List<CreResultadoReestructuraVM>();
        }

    }

}
