using ITNS.ERP.Data;
using ITNS.ERP.Data.Infrastructure;
using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Localization;
using ITNS.ERP.Model;
using ITNS.ERP.Model.Credit;
using ITNS.ERP.Services.Credit.Helpers;
using ITNS.ERP.Services.Credit.Info;
using ITNS.ERP.Services.Credit.ViewModels;
using ITNS.ERP.Services.Credit.ViewModels.ReportsCredits;
using ITNS.ERP.Services.Notification;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net.Mail;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using static ITNS.ERP.Services.Credit.Services.ReportsCreditsService;

namespace ITNS.ERP.Services.Credit.Services
{
    public interface IReportsCreditsService
    {
        // Obtiene una lista de pagos recibidos en una sucursal específica para una fecha determinada.
        // Parametros:
        //   WarehouseId: El identificador único de la sucursal.
        //   Fecha: La fecha en la que se buscan los pagos recibidos.
        List<RPaymentReceivedVM> ReportPaymentReceived(int WarehouseId, DateTime Fecha);

        PaginateVM<RPaymentReceivedVM> ReportPaymentReceived(int WarehouseId, DateTime Fecha, int PageNumber = 1);

        // Obtiene una lista de créditos correspondientes a una sucursal en una fecha específica y opcionalmente filtra por estatus de crédito.
        // Parámetros:
        //   - WarehouseId: El identificador único de la sucursal.
        //   - Fecha: La fecha específica en la que se desean obtener los créditos.
        //   - EstatusCredito: (Opcional) Un filtro por estatus de crédito, si se proporciona.       
        List<RCreditsWareHouseVM> ReportCreditsWareHouse(int WarehouseId, DateTime Fecha, int CompanyId, EstatusCredito? EstatusCredito = null);

        PaginateVM<RCreditsWareHouseVM> ReportCreditsWareHouse(int WarehouseId, DateTime Fecha, int CompanyId, int PageNumber = 1);

        // Obtiene una lista de créditos correspondientes a una sucursal.
        // Control de Cambios No. 0022
        // Parámetros:
        //   - WarehouseId: El identificador único de la sucursal.
        //   - CompanyId: El identificador único de la empresa.
        List<RCreditsWareHouseVM> ReportCreditsWareHouse(int WarehouseId, int CompanyId);
        PaginateVM<RCreditsWareHouseVM> ReportCreditsWareHouse(int WarehouseId, int CompanyId, int PageNumber = 1);

        // Obtiene una lista de pagas recibidos por un periodo determinado.
        //Parametros:
        //   - FechaInicial: La fecha de inicio del periodo.
        //   - FechaFin: La fecha de fin del periodo.
        List<RPaymentReceivedAdminByPeriodVM> ReportPaymentReceivedAdminByPeriod(DateTime FechaInicial, DateTime FechaFin, int? CreditoId);
        PaginateVM<RPaymentReceivedAdminByPeriodVM> ReportPaymentReceivedAdminByPeriod(DateTime FechaInicial, DateTime FechaFin, int? CreditoId, int PageNumber = 1);

        // Obtine una lista de estados de amortizacion por un periodo determinado.
        //Parametros:
        //   - FechaInicial: La fecha de inicio del periodo.
        //   - FechaFin: La fecha de fin del periodo.
        List<RAmortizationStatementByPeriodVM> ReportAmortizationStatementByPeriod(DateTime FechaInicial, DateTime FechaFin);
        PaginateVM<RAmortizationStatementByPeriodVM> ReportAmortizationStatementByPeriod(DateTime FechaInicial, DateTime FechaFin, int PageNumber = 1);

        //Obtiene una lista de detalle de cartera por un periodo determinado y opcionalmente filtrado por una Division,Zona,Estado,
        //Ciudad,Plaza,Sucursal,Vendedor y Estatus del credito.
        //Parametros:
        //   - FechaInicial: La fecha de inicio del periodo.
        //   - FechaFin: La fecha de fin del periodo.
        //   - DivisionId: (Opcional) Id de la Division.
        //   - ZoneId: (Opcional) Id de la Zona.
        //   - StateId: (Opcional) Id del Estado.
        //   - CityId: (Opcional) Id de la Ciudad.
        //   - PlazaId: (Opcional) Id de la Plaza.
        //   - WarehouseId: (Opcional) Id de la Sucursal.
        //   - VendedorId: (Opcional) Id del Vendedor.
        //   - EstatusCredito: (Opcional) EstatusCredito.
        List<RPortafolioDetailsVM> ReportPortafolioDetails(
               DateTime FechaInicial,
               DateTime FechaFin,
               int CompanyId,
               int? DivisionId = null,
               int? ZoneId = null,
               int? StateId = null,
               int? CityId = null,
               int? PlazaId = null,
               int? WarehouseId = null,
               int? VendedorId = null,
               List<EstatusCredito> EstatusCredito = null);
        PaginateVM<RPortafolioDetailsVM> ReportPortafolioDetailsPaginate(
            DateTime FechaInicial,
            DateTime FechaFin,
            int CompanyId,
            int? DivisionId = null,
            int? ZoneId = null,
            int? StateId = null,
            int? CityId = null,
            int? PlazaId = null,
            int? WarehouseId = null,
            int? VendedorId = null,
            List<EstatusCredito> EstatusCredito = null,
            int PageNumber = 1);

        //object ReportMorosidad();
        RMorosidadesByTypeVM ReportMorosidad(TipoMorosidad? Tipo);
        RMorosidadesByTypeVM ReportMorosidad(TipoMorosidad? Tipo, int PageNumber = 1);
        // Obtiene una lista de sucursales con el numero de creditos Activados,Otorgados el mismo dia,creditos activados el mismo dia y creados diferente dia
        // Numero de evaluaciones exitosas de buro de credito y metamap.
        //Parametros:
        //   - Fecha: En la que se buscan las sucursales.
        List<RSaleProcessCtVM> ReportSalesProccessCT(DateTime Fecha);

        // Obtienes una lista de cobranza activas con retraso.
        List<RCollectionVM> ReportCollectionActivateWithDelay();
        DataTable DataTableReportCollectionActivateWithDelay();
        DataTable DataTableReportCollectionActivate();
        void ProcessSendReportCollection();
        IEnumerable<RWarehouseVM> ReportWarehouse(
            int? DivisionId = null,
            int? ZoneId = null,
            int? StateId = null,
            int? CityId = null,
            int? PlazaId = null,
            int? TypeWarehouseId = null,
            int? ConvenioId = null,
            int? SocioId = null,
            int? TemplateCreditoId = null);
        IEnumerable<RCirculoCreditoClientsVM> ReportCirculoCreditoClients();

        IEnumerable<FRInvoicedRequestsVM> ReportInvoicedRequests(DateTime DateStart, DateTime DateEnd, int? SatTypeDocument, int? Origen);
        FinancialPortfolioDashboardSummaryVM FinancialPortfolioDashboard(DateTime DateStartSale, DateTime DateEndSale, DateTime DateStartPayment, DateTime DateEndPayment);
    }
    public class ReportsCreditsService : IReportsCreditsService
    {
        #region Properties
        private readonly IEntityBaseRepository<CrePagos> _CrePagosRepository;
        private readonly IEntityBaseRepository<CreCredito> _CreCreditoRepository;
        private readonly IEntityBaseRepository<CreAmortizacion> _CreAmortizacionRepository;
        private readonly IEntityBaseRepository<CreParametros> _CreParametrosRepository;
        private readonly IEntityBaseRepository<Warehouse> _WarehouseRepository;
        private readonly IEntityBaseRepository<CreFacturacionSolicitud> _CreFacturacionSolicitudRepository;

        private readonly IBuroCreditoInfoService _IBuroCreditoInfoService;
        private readonly IMetaMapService _IMetaMapService;
        private readonly INotificationServices _NotificationServices;
        private readonly IWorkFlowService _WorkFlowService;


        protected readonly IUnitOfWork _UnitOfWork;

        private static string Vacio = "N/A";
        #endregion

        public ReportsCreditsService(
              IEntityBaseRepository<CrePagos> CrePagosRepository
            , IEntityBaseRepository<CreCredito> CreCreditoRepository
            , IEntityBaseRepository<CreAmortizacion> CreAmortizacionRepository
            , IEntityBaseRepository<CreParametros> CreParametrosRepository
            , IEntityBaseRepository<Warehouse> WarehouseRepository
            , IEntityBaseRepository<CreFacturacionSolicitud> CreFacturacionSolicitudRepository
            , IBuroCreditoInfoService IBuroCreditoInfoService
            , IMetaMapService IMetaMapService
            , INotificationServices NotificationServices
            , IWorkFlowService WorkFlowService
            , IUnitOfWork unitOfWork)
        {
            _CrePagosRepository = CrePagosRepository;
            _CreCreditoRepository = CreCreditoRepository;
            _CreAmortizacionRepository = CreAmortizacionRepository;
            _CreParametrosRepository = CreParametrosRepository;
            _WarehouseRepository = WarehouseRepository;
            _UnitOfWork = unitOfWork;
            _IBuroCreditoInfoService = IBuroCreditoInfoService;
            _IMetaMapService = IMetaMapService;
            _NotificationServices = NotificationServices;
            _WorkFlowService = WorkFlowService;
            _CreFacturacionSolicitudRepository = CreFacturacionSolicitudRepository;
        }

        #region Actions
        public List<RPaymentReceivedVM> ReportPaymentReceived(int WarehouseId, DateTime Fecha)
        {
            try
            {
                List<RPaymentReceivedVM> ListRPaymentReceivedsVM = new List<RPaymentReceivedVM>();

                var CrePagosData = _CrePagosRepository
                    .FindBy(x => x.Credito.WarehouseId_FK == WarehouseId &&
                                DbFunctions.TruncateTime(x.FechaPago) >= Fecha.Date)
                    .AsNoTracking()
                    .ToList();

                foreach (var Pago in CrePagosData)
                {
                    RPaymentReceivedVM RPamentReceived = new RPaymentReceivedVM()
                    {
                        Cre_CreditoId = Pago.Credito.Id,
                        FechaActivacionCredito = Pago.Credito.FechaActivacionCredito != null ? FormatearFecha(Pago.Credito.FechaActivacionCredito.Value) : "",
                        NombreVendedor = Pago.Credito.Vendedor.FullName ?? "",
                        NombreCliente = Pago.Credito.Cliente.NombreCompleto ?? "",
                        FechaPago = Pago.FechaPago != null ? FormatearFecha(Pago.FechaPago) : Vacio,
                        AmortizacionId = Pago.PagosAmortizacion.FirstOrDefault()?.AmortizacionId_FK ?? 0,
                        MontoPago = Pago.MontoPago.ToString("C") ?? "",
                        Cre_PagosId = Pago.Id,
                        CanalPago = Pago.CanalPago.ToString() ?? ""
                    };
                    ListRPaymentReceivedsVM.Add(RPamentReceived);

                }
                return ListRPaymentReceivedsVM;
            }
            catch (Exception ex)
            {

                throw new Exception(ex.Message);
            }


        }

        public PaginateVM<RPaymentReceivedVM> ReportPaymentReceived(int WarehouseId, DateTime Fecha, int PageNumber = 1)
        {
            int pageSize = 1000;
            int ToTalPages = 0;

            if (PageNumber < 1)
                PageNumber = 1;


            try
            {
                List<RPaymentReceivedVM> ListRPaymentReceivedsVM = new List<RPaymentReceivedVM>();

                var CrePagosData = _CrePagosRepository
                    .FindBy(x => x.Credito.WarehouseId_FK == WarehouseId &&
                                DbFunctions.TruncateTime(x.FechaPago) >= Fecha.Date)
                    .OrderBy(x => x.Created_Date)
                    .Skip((PageNumber - 1) * pageSize)
                    .Take(pageSize)
                    .AsNoTracking()
                    .ToList();

                foreach (var Pago in CrePagosData)
                {
                    RPaymentReceivedVM RPamentReceived = new RPaymentReceivedVM()
                    {
                        Cre_CreditoId = Pago.Credito.Id,
                        FechaActivacionCredito = Pago.Credito.FechaActivacionCredito != null ? FormatearFecha(Pago.Credito.FechaActivacionCredito.Value) : "",
                        NombreVendedor = Pago.Credito.Vendedor.FullName ?? "",
                        NombreCliente = Pago.Credito.Cliente.NombreCompleto ?? "",
                        FechaPago = Pago.FechaPago != null ? FormatearFecha(Pago.FechaPago) : Vacio,
                        AmortizacionId = Pago.PagosAmortizacion.FirstOrDefault()?.AmortizacionId_FK ?? 0,
                        MontoPago = Pago.MontoPago.ToString("C") ?? "",
                        Cre_PagosId = Pago.Id,
                        CanalPago = Pago.CanalPago.ToString() ?? ""
                    };
                    ListRPaymentReceivedsVM.Add(RPamentReceived);

                }
                return new PaginateVM<RPaymentReceivedVM>(ListRPaymentReceivedsVM, PageNumber, ToTalPages, pageSize);


            }
            catch (Exception ex)
            {

                throw new Exception(ex.Message);
            }


        }

        public List<RCreditsWareHouseVM> ReportCreditsWareHouse(int WarehouseId, DateTime Fecha, int CompanyId, EstatusCredito? EstatusCreditos)
        {
            try
            {
                // Mostrar solo registros con estatus ActivoEnTiempo, ActivoRetraso, PreAutorizado
                EstatusCredito[] _status = new[] { EstatusCredito.ActivoEnTiempo, EstatusCredito.ActivoRetraso, EstatusCredito.PreAutorizado };
                var Creditos = _CreCreditoRepository
                    .FindBy(x => x.WarehouseId_FK == WarehouseId
                                && x.CompanyId_FK == CompanyId
                                && (DbFunctions.TruncateTime(x.FechaActivacionCredito) >= Fecha.Date
                                || DbFunctions.TruncateTime(x.Created_Date) >= Fecha.Date)
                                && _status.Contains(x.Estatus))
                    .AsNoTracking()
                    .ToList();

                List<RCreditsWareHouseVM> ListRCreditsWareHouseVM = new List<RCreditsWareHouseVM>();
                ICreditInfoService CreditInfo = new CreditInfoService();
                foreach (var Credito in Creditos)
                {
                    RCreditsWareHouseVM RCreditWareHouse = new RCreditsWareHouseVM()
                    {
                        CreditoId = Credito.Id,
                        FechaActivacionCredito = Credito.FechaActivacionCredito != null ? FormatearFecha(Credito.FechaActivacionCredito.Value) : "",
                        NombreProducto = Credito.Producto.NombreProducto ?? "",
                        TipoCredito = Credito.Producto.DescripcionProducto ?? "",
                        NombreCliente = Credito.Cliente.NombreCompleto ?? "",
                        MontoCredito = Credito.TotalCredito.ToString("C") ?? "",
                        MontoPendiente = $"{Credito.TotalCredito - (Credito.CapitalPagado + Credito.InteresPagado):C}" ?? "",
                        PagoInicial = Credito.MontoPagoInicial?.ToString("C") ?? "",
                        PagoSemanal = Credito.Amortizaciones?.FirstOrDefault()?.MontoTotal.ToString("C") ?? "",
                        SiguientePago = Credito.Amortizaciones.Any(x => x.Activo) ? FormatearFecha(Credito.Amortizaciones.Where(x => x.Activo).OrderBy(x => x.FechaVencim).FirstOrDefault()?.FechaVencim ?? default(DateTime)) : "",
                        Estatus = Regex.Replace(Credito.Estatus.ToString() ?? "", "([A-Z])", " $1").Trim(),
                        NombreVendedor = Credito.Vendedor.FullName ?? "",
                        Equipo = CreditInfo.DescripcionEquipoCredito(Credito.Id),
                        IMEI = CreditInfo.IMEIByCredit(Credito.Id),
                        CURP = Credito.Cliente?.CURP ?? Vacio,

                    };

                    ListRCreditsWareHouseVM.Add(RCreditWareHouse);
                }

                return ListRCreditsWareHouseVM;

            }
            catch (Exception ex)
            {

                throw new Exception(ex.Message);
            }
        }

        public PaginateVM<RCreditsWareHouseVM> ReportCreditsWareHouse(int WarehouseId, DateTime Fecha, int CompanyId, int PageNumber = 1)
        {
            try
            {
                int pageSize = 1000;
                int ToTalPages = 0;

                if (PageNumber < 1)
                    PageNumber = 1;

                // Mostrar solo registros con estatus ActivoEnTiempo, ActivoRetraso, PreAutorizado
                EstatusCredito[] _status = new[] { EstatusCredito.ActivoEnTiempo, EstatusCredito.ActivoRetraso, EstatusCredito.PreAutorizado };
                var Creditos = _CreCreditoRepository
                    .FindBy(x => x.WarehouseId_FK == WarehouseId
                                && x.CompanyId_FK == CompanyId
                                && (DbFunctions.TruncateTime(x.FechaActivacionCredito) >= Fecha.Date
                                || DbFunctions.TruncateTime(x.Created_Date) >= Fecha.Date)
                                && _status.Contains(x.Estatus))
                    .OrderBy(x => x.Created_Date)
                    .Skip((PageNumber - 1) * pageSize)
                    .Take(pageSize)
                    .AsNoTracking()
                    .ToList();

                List<RCreditsWareHouseVM> ListRCreditsWareHouseVM = new List<RCreditsWareHouseVM>();
                ICreditInfoService CreditInfo = new CreditInfoService();
                foreach (var Credito in Creditos)
                {
                    RCreditsWareHouseVM RCreditWareHouse = new RCreditsWareHouseVM()
                    {
                        CreditoId = Credito.Id,
                        FechaActivacionCredito = Credito.FechaActivacionCredito != null ? FormatearFecha(Credito.FechaActivacionCredito.Value) : "",
                        NombreProducto = Credito.Producto.NombreProducto ?? "",
                        TipoCredito = Credito.Producto.DescripcionProducto ?? "",
                        NombreCliente = Credito.Cliente.NombreCompleto ?? "",
                        MontoCredito = Credito.TotalCredito.ToString("C") ?? "",
                        MontoPendiente = $"{Credito.TotalCredito - (Credito.CapitalPagado + Credito.InteresPagado):C}" ?? "",
                        PagoInicial = Credito.MontoPagoInicial?.ToString("C") ?? "",
                        PagoSemanal = Credito.Amortizaciones?.FirstOrDefault()?.MontoTotal.ToString("C") ?? "",
                        SiguientePago = Credito.Amortizaciones.Any(x => x.Activo) ? FormatearFecha(Credito.Amortizaciones.Where(x => x.Activo).OrderBy(x => x.FechaVencim).FirstOrDefault()?.FechaVencim ?? default(DateTime)) : "",
                        Estatus = Regex.Replace(Credito.Estatus.ToString() ?? "", "([A-Z])", " $1").Trim(),
                        NombreVendedor = Credito.Vendedor.FullName ?? "",
                        Equipo = CreditInfo.DescripcionEquipoCredito(Credito.Id),
                        IMEI = CreditInfo.IMEIByCredit(Credito.Id),
                        CURP = Credito.Cliente?.CURP ?? Vacio,

                    };

                    ListRCreditsWareHouseVM.Add(RCreditWareHouse);
                }

                return new PaginateVM<RCreditsWareHouseVM>(ListRCreditsWareHouseVM, PageNumber, ToTalPages, pageSize);

            }
            catch (Exception ex)
            {

                throw new Exception(ex.Message);
            }
        }


        public List<RCreditsWareHouseVM> ReportCreditsWareHouse(int WarehouseId, int CompanyId)
        {
            // Control de Cambios No. 0022
            try
            {
                // Mostrar solo registros con estatus ActivoEnTiempo, ActivoRetraso, PreAutorizado
                EstatusCredito[] _status = new[] { EstatusCredito.ActivoEnTiempo, EstatusCredito.ActivoRetraso, EstatusCredito.PreAutorizado };
                var Creditos = _CreCreditoRepository.All
                    .Where(x => x.WarehouseId_FK == WarehouseId
                                && x.CompanyId_FK == CompanyId
                                && _status.Contains(x.Estatus)).OrderByDescending(x => x.Created_Date)
                    .ToList();

                List<RCreditsWareHouseVM> ListRCreditsWareHouseVM = new List<RCreditsWareHouseVM>();
                ICreditInfoService CreditInfo = new CreditInfoService();
                foreach (var Credito in Creditos)
                {
                    RCreditsWareHouseVM RCreditWareHouse = new RCreditsWareHouseVM()
                    {
                        CreditoId = Credito.Id,
                        FechaActivacionCredito = Credito.FechaActivacionCredito != null ? FormatearFecha(Credito.FechaActivacionCredito.Value) : "",
                        NombreProducto = Credito.Producto.NombreProducto ?? "",
                        TipoCredito = Credito.Producto.DescripcionProducto ?? "",
                        NombreCliente = Credito.Cliente.NombreCompleto ?? "",
                        MontoCredito = Credito.TotalCredito.ToString("C") ?? "",
                        MontoPendiente = $"{Credito.TotalCredito - (Credito.CapitalPagado + Credito.InteresPagado):C}" ?? "",
                        PagoInicial = Credito.MontoPagoInicial?.ToString("C") ?? "",
                        PagoSemanal = Credito.Amortizaciones?.FirstOrDefault()?.MontoTotal.ToString("C") ?? "",
                        SiguientePago = Credito.Amortizaciones.Any(x => x.Activo) ? FormatearFecha(Credito.Amortizaciones.Where(x => x.Activo).OrderBy(x => x.FechaVencim).FirstOrDefault()?.FechaVencim ?? default(DateTime)) : "",
                        Estatus = Regex.Replace(Credito.Estatus.ToString() ?? "", "([A-Z])", " $1").Trim(),
                        NombreVendedor = Credito.Vendedor.FullName ?? "",
                        Equipo = CreditInfo.DescripcionEquipoCredito(Credito.Id),
                        IMEI = CreditInfo.IMEIByCredit(Credito.Id),
                        CURP = Credito.Cliente?.CURP ?? Vacio,
                        TelefonoCliente = Credito.Cliente?.Telefono,
                        CorreoCliente = Credito.Cliente?.Email
                    };

                    ListRCreditsWareHouseVM.Add(RCreditWareHouse);
                }

                return ListRCreditsWareHouseVM;

            }
            catch (Exception ex)
            {

                throw new Exception(ex.Message);
            }
        }
        public PaginateVM<RCreditsWareHouseVM> ReportCreditsWareHouse(int WarehouseId, int CompanyId, int PageNumber = 1)
        {
            // Control de Cambios No. 0022
            try
            {
                int pageSize = 1000;
                int ToTalPages = 0;

                if (PageNumber < 1)
                    PageNumber = 1;

                // Mostrar solo registros con estatus ActivoEnTiempo, ActivoRetraso, PreAutorizado
                EstatusCredito[] _status = new[] { EstatusCredito.ActivoEnTiempo, EstatusCredito.ActivoRetraso, EstatusCredito.PreAutorizado };
                var Creditos = _CreCreditoRepository
                    .FindBy(x => x.WarehouseId_FK == WarehouseId
                                && x.CompanyId_FK == CompanyId
                                && _status.Contains(x.Estatus)).OrderByDescending(x => x.Created_Date)
                    .OrderBy(x => x.Created_Date)
                    .Skip((PageNumber - 1) * pageSize)
                    .Take(pageSize)
                    .AsNoTracking()
                    .ToList();

                List<RCreditsWareHouseVM> ListRCreditsWareHouseVM = new List<RCreditsWareHouseVM>();
                ICreditInfoService CreditInfo = new CreditInfoService();
                foreach (var Credito in Creditos)
                {
                    RCreditsWareHouseVM RCreditWareHouse = new RCreditsWareHouseVM()
                    {
                        CreditoId = Credito.Id,
                        FechaActivacionCredito = Credito.FechaActivacionCredito != null ? FormatearFecha(Credito.FechaActivacionCredito.Value) : "",
                        NombreProducto = Credito.Producto.NombreProducto ?? "",
                        TipoCredito = Credito.Producto.DescripcionProducto ?? "",
                        NombreCliente = Credito.Cliente.NombreCompleto ?? "",
                        MontoCredito = Credito.TotalCredito.ToString("C") ?? "",
                        MontoPendiente = $"{Credito.TotalCredito - (Credito.CapitalPagado + Credito.InteresPagado):C}" ?? "",
                        PagoInicial = Credito.MontoPagoInicial?.ToString("C") ?? "",
                        PagoSemanal = Credito.Amortizaciones?.FirstOrDefault()?.MontoTotal.ToString("C") ?? "",
                        SiguientePago = Credito.Amortizaciones.Any(x => x.Activo) ? FormatearFecha(Credito.Amortizaciones.Where(x => x.Activo).OrderBy(x => x.FechaVencim).FirstOrDefault()?.FechaVencim ?? default(DateTime)) : "",
                        Estatus = Regex.Replace(Credito.Estatus.ToString() ?? "", "([A-Z])", " $1").Trim(),
                        NombreVendedor = Credito.Vendedor.FullName ?? "",
                        Equipo = CreditInfo.DescripcionEquipoCredito(Credito.Id),
                        IMEI = CreditInfo.IMEIByCredit(Credito.Id),
                        CURP = Credito.Cliente?.CURP ?? Vacio,
                        TelefonoCliente = Credito.Cliente?.Telefono,
                        CorreoCliente = Credito.Cliente?.Email
                    };

                    ListRCreditsWareHouseVM.Add(RCreditWareHouse);
                }

                return new PaginateVM<RCreditsWareHouseVM>(ListRCreditsWareHouseVM, PageNumber, ToTalPages, pageSize);

            }
            catch (Exception ex)
            {

                throw new Exception(ex.Message);
            }
        }


        public List<RPaymentReceivedAdminByPeriodVM> ReportPaymentReceivedAdminByPeriod(DateTime FechaInicial, DateTime FechaFin, int? CreditoId)
        {
            try
            {

                List<RPaymentReceivedAdminByPeriodVM> ListRPaymentReceivedsAdminVM = new List<RPaymentReceivedAdminByPeriodVM>();
                var CrePagos = _CrePagosRepository
                    .FindBy(x => DbFunctions.TruncateTime(x.FechaPago) >= FechaInicial.Date &&
                                DbFunctions.TruncateTime(x.FechaPago) <= FechaFin.Date &&
                                (!CreditoId.HasValue || x.CreditoId_FK == CreditoId))
                                .OrderBy(x => x.FechaPago)
                                .AsNoTracking()
                                .ToList();

                if (CrePagos == null)
                    return ListRPaymentReceivedsAdminVM;

                foreach (var CrePago in CrePagos)
                {
                    var DataDevice = DataDeviceByCredit(CrePago.Credito);
                    RPaymentReceivedAdminByPeriodVM RPamentReceived = new RPaymentReceivedAdminByPeriodVM()
                    {
                        Division = CrePago.Credito.Warehouse?.Division?.Name,
                        Zona = CrePago.Credito.Warehouse?.Zone?.Name,
                        Estado = CrePago.Credito.Warehouse?.City?.State?.Name,
                        Ciudad = CrePago.Credito.Warehouse?.City?.Name,
                        Plaza = CrePago.Credito.Warehouse?.Plaza?.Name,
                        Sucursal = CrePago.Credito.Warehouse?.Name,
                        NombreVendedor = CrePago.Credito.Vendedor?.FullName,
                        NumCredito = CrePago.Credito.Id,
                        Marca = DataDevice.Marca,
                        Modelo = DataDevice.Modelo,
                        IMEI = DataDevice.IMEI,
                        NombreCliente = CrePago.Credito.Cliente?.NombreCompleto,
                        Fecha_Pago = CrePago.FechaPago,
                        Monto_Pago = CrePago.MontoPago,
                        Canal_Pago = CrePago.CanalPago.ToString() ?? null,
                    };
                    ListRPaymentReceivedsAdminVM.Add(RPamentReceived);
                }
                return ListRPaymentReceivedsAdminVM;
            }


            catch (Exception ex)
            {

                throw new Exception(ex.Message);
            }
        }
        public PaginateVM<RPaymentReceivedAdminByPeriodVM> ReportPaymentReceivedAdminByPeriod(DateTime FechaInicial, DateTime FechaFin, int? CreditoId, int PageNumber = 1)
        {
            try
            {
                int pageSize = 1000;
                int ToTalPages = 0;

                if (PageNumber < 1)
                    PageNumber = 1;


                List<RPaymentReceivedAdminByPeriodVM> ListRPaymentReceivedsAdminVM = new List<RPaymentReceivedAdminByPeriodVM>();
                var CrePagos = _CrePagosRepository
                    .FindBy(x => DbFunctions.TruncateTime(x.FechaPago) >= FechaInicial.Date &&
                                DbFunctions.TruncateTime(x.FechaPago) <= FechaFin.Date)
                    .OrderBy(x => x.FechaPago)
                    .Skip((PageNumber - 1) * pageSize)
                    .Take(pageSize)
                    .AsNoTracking()
                    .ToList();

                if (CrePagos == null)
                    return new PaginateVM<RPaymentReceivedAdminByPeriodVM>(ListRPaymentReceivedsAdminVM, PageNumber, ToTalPages, pageSize);

                foreach (var CrePago in CrePagos)
                {
                    RPaymentReceivedAdminByPeriodVM RPamentReceived = new RPaymentReceivedAdminByPeriodVM()
                    {
                        Division = CrePago.Credito.Warehouse.Division.Name ?? Vacio,
                        Zona = CrePago.Credito.Warehouse.Zone.Name ?? Vacio,
                        Estado = CrePago.Credito.Warehouse.City.State.Name ?? Vacio,
                        Ciudad = CrePago.Credito.Warehouse.City.Name ?? Vacio,
                        Plaza = CrePago.Credito.Warehouse.Plaza.Name ?? Vacio,
                        Sucursal = CrePago.Credito.Warehouse.Name ?? Vacio,
                        NombreVendedor = CrePago.Credito.Vendedor.FullName ?? Vacio,
                        NumCredito = CrePago.Credito.Id,
                        NombreCliente = CrePago.Credito.Cliente.NombreCompleto ?? Vacio,
                        Fecha_Pago = CrePago.FechaPago,
                        Monto_Pago = CrePago.MontoPago,
                        Canal_Pago = CrePago.CanalPago.ToString() ?? Vacio,
                    };
                    ListRPaymentReceivedsAdminVM.Add(RPamentReceived);
                }
                return new PaginateVM<RPaymentReceivedAdminByPeriodVM>(ListRPaymentReceivedsAdminVM, PageNumber, ToTalPages, pageSize);
            }


            catch (Exception ex)
            {

                throw new Exception(ex.Message);
            }
        }


        public List<RAmortizationStatementByPeriodVM> ReportAmortizationStatementByPeriod(DateTime FechaInicial, DateTime FechaFin)
        {
            try
            {
                List<RAmortizationStatementByPeriodVM> ListRAmortizationStatementByPeriodVM = new List<RAmortizationStatementByPeriodVM>();

                var Amortizaciones = _CreAmortizacionRepository.All
                    .Where(x => DbFunctions.TruncateTime(x.FechaVencim) >= FechaInicial.Date &&
                                DbFunctions.TruncateTime(x.FechaVencim) <= FechaFin.Date &&
                                (
                                x.Credito.Estatus == EstatusCredito.ActivoEnTiempo || x.Credito.Estatus == EstatusCredito.ActivoRetraso
                                ))
                                .OrderBy(x => x.FechaVencim)
                                .ToList();

                if (Amortizaciones == null)
                    return ListRAmortizationStatementByPeriodVM;

                foreach (var Amortizacion in Amortizaciones)
                {
                    RAmortizationStatementByPeriodVM RAmortizaciones = new RAmortizationStatementByPeriodVM()
                    {
                        Division = Amortizacion.Credito.Warehouse.Division.Name ?? Vacio,
                        Zona = Amortizacion.Credito.Warehouse.Zone.Name ?? Vacio,
                        Estado = Amortizacion.Credito.Warehouse.City.State.Name ?? Vacio,
                        Ciudad = Amortizacion.Credito.Warehouse.City.Name ?? Vacio,
                        Plaza = Amortizacion.Credito.Warehouse.Plaza.Name ?? Vacio,
                        Sucursal = Amortizacion.Credito.Warehouse.Name ?? Vacio,
                        NombreVendedor = Amortizacion.Credito.Vendedor.FullName ?? Vacio,
                        NumCredito = Amortizacion.Credito.Id,
                        NombreCliente = Amortizacion.Credito.Cliente.NombreCompleto ?? Vacio,
                        NumAmortizacion = Amortizacion.Id,
                        Fecha_Vencimiento = Amortizacion.FechaVencim != null ? FormatearFecha(Amortizacion.FechaVencim) : "",
                        Monto_Amortizacion = Amortizacion.MontoTotal.ToString("C") ?? Vacio,
                        Capital_Amortizacion = Amortizacion.Capital.ToString("C") ?? Vacio,
                        Interes_Amortizacion = Amortizacion.Intereses.ToString("C") ?? "",
                        Fecha_Pago = Amortizacion.FechaPago != null ? FormatearFecha(Amortizacion.FechaPago.Value) : "",
                        Estatus = EstatusAmortizacion(Amortizacion.Activo) ?? Vacio
                    };
                    ListRAmortizationStatementByPeriodVM.Add(RAmortizaciones);
                }
                return ListRAmortizationStatementByPeriodVM;
            }
            catch (Exception ex)
            {

                throw new Exception(ex.Message);
            }
        }
        public PaginateVM<RAmortizationStatementByPeriodVM> ReportAmortizationStatementByPeriod(DateTime FechaInicial, DateTime FechaFin, int PageNumber = 1)
        {
            try
            {
                int pageSize = 1000;
                int ToTalPages = 0;

                if (PageNumber < 1)
                    PageNumber = 1;

                List<RAmortizationStatementByPeriodVM> ListRAmortizationStatementByPeriodVM = new List<RAmortizationStatementByPeriodVM>();

                var Amortizaciones = _CreAmortizacionRepository
                    .FindBy(x => DbFunctions.TruncateTime(x.FechaVencim) >= FechaInicial.Date &&
                                DbFunctions.TruncateTime(x.FechaVencim) <= FechaFin.Date &&
                                x.Credito.Estatus == EstatusCredito.ActivoEnTiempo || x.Credito.Estatus == EstatusCredito.ActivoRetraso)
                                .OrderBy(x => x.FechaVencim)
                                .Skip((PageNumber - 1) * pageSize)
                                .Take(pageSize)
                                .AsNoTracking()
                                .ToList();

                if (Amortizaciones == null)
                    return new PaginateVM<RAmortizationStatementByPeriodVM>(ListRAmortizationStatementByPeriodVM, PageNumber, ToTalPages, pageSize);

                foreach (var Amortizacion in Amortizaciones)
                {
                    RAmortizationStatementByPeriodVM RAmortizaciones = new RAmortizationStatementByPeriodVM()
                    {
                        Division = Amortizacion.Credito.Warehouse.Division.Name ?? Vacio,
                        Zona = Amortizacion.Credito.Warehouse.Zone.Name ?? Vacio,
                        Estado = Amortizacion.Credito.Warehouse.City.State.Name ?? Vacio,
                        Ciudad = Amortizacion.Credito.Warehouse.City.Name ?? Vacio,
                        Plaza = Amortizacion.Credito.Warehouse.Plaza.Name ?? Vacio,
                        Sucursal = Amortizacion.Credito.Warehouse.Name ?? Vacio,
                        NombreVendedor = Amortizacion.Credito.Vendedor.FullName ?? Vacio,
                        NumCredito = Amortizacion.Credito.Id,
                        NombreCliente = Amortizacion.Credito.Cliente.NombreCompleto ?? Vacio,
                        NumAmortizacion = Amortizacion.Id,
                        Fecha_Vencimiento = Amortizacion.FechaVencim != null ? FormatearFecha(Amortizacion.FechaVencim) : "",
                        Monto_Amortizacion = Amortizacion.MontoTotal.ToString("C") ?? Vacio,
                        Capital_Amortizacion = Amortizacion.Capital.ToString("C") ?? Vacio,
                        Interes_Amortizacion = Amortizacion.Intereses.ToString("C") ?? "",
                        Fecha_Pago = Amortizacion.FechaPago != null ? FormatearFecha(Amortizacion.FechaPago.Value) : "",
                        Estatus = EstatusAmortizacion(Amortizacion.Activo) ?? Vacio
                    };
                    ListRAmortizationStatementByPeriodVM.Add(RAmortizaciones);
                }
                return new PaginateVM<RAmortizationStatementByPeriodVM>(ListRAmortizationStatementByPeriodVM, PageNumber, ToTalPages, pageSize);
            }
            catch (Exception ex)
            {

                throw new Exception(ex.Message);
            }
        }

        public List<RPortafolioDetailsVM> ReportPortafolioDetails(
            DateTime FechaInicial,
            DateTime FechaFin,
            int CompanyId,
            int? DivisionId = null,
            int? ZoneId = null,
            int? StateId = null,
            int? CityId = null,
            int? PlazaId = null,
            int? WarehouseId = null,
            int? VendedorId = null,
            List<EstatusCredito> EstatusCredito = null)
        {
            try
            {

                List<RPortafolioDetailsVM> ListRPortafolioDetailsVM = new List<RPortafolioDetailsVM>();
                ICreditInfoService CreditInfo = new CreditInfoService();

                if (EstatusCredito == null)
                    EstatusCredito = new List<EstatusCredito>();
                var Creditos = _CreCreditoRepository.FindBy
                                (x => DbFunctions.TruncateTime(x.FechaActivacionCredito) >= FechaInicial &&
                                DbFunctions.TruncateTime(x.FechaActivacionCredito) <= FechaFin &&
                                x.CompanyId_FK == CompanyId &&
                                (DivisionId == null || x.Warehouse.Cat_DivisionId_FK == DivisionId) &&
                                (ZoneId == null || x.Warehouse.Cat_ZoneId_FK == ZoneId) &&
                                (StateId == null || x.Warehouse.City.Cat_StateId_FK == StateId) &&
                                (CityId == null || x.Warehouse.Cat_CityId_FK == CityId) &&
                                (PlazaId == null || x.Warehouse.Cat_PlazaId_FK == PlazaId) &&
                                (WarehouseId == null || x.WarehouseId_FK == WarehouseId) &&
                                (VendedorId == null || x.VendedorId_FK == VendedorId) &&
                                (EstatusCredito.Count == 0 || EstatusCredito.Contains(x.Estatus)))
                                .AsNoTracking()
                                .OrderBy(x => x.FechaActivacionCredito)
                                .ToList();

                if (Creditos == null)
                    return ListRPortafolioDetailsVM;

                foreach (var Credito in Creditos)
                {
                    DateTime? Fecha_Planeada_TerminacionCredito = Credito.Amortizaciones?.OrderByDescending(x => x.FechaVencim).FirstOrDefault()?.FechaVencim;
                    var CapitalPendiente = Credito.TotalCapital - Credito.CapitalPagado;
                    var InteresesPendientes = Credito.TotalIntereses - Credito.InteresPagado;
                    var PlazosAtrasados = Credito.Amortizaciones?.Where(x => x.Activo && x.FechaVencim.Date < DateTime.Today);
                    var CapitalVencido = PlazosAtrasados.Sum(x => x.SaldoPendienteCapital);
                    var InteresVencidos = PlazosAtrasados.Sum(x => x.SaldoPendienteIntereses);
                    var TotalImporteVencido = CapitalVencido + InteresVencidos;
                    //var DispositivoActivo = Credito.Dispositivos?.LastOrDefault();
                    var DispositivoOriginal = Credito.Dispositivos?.FirstOrDefault();
                    var clienteReferencias = Credito.Cliente?.Referencias?.OrderByDescending(x => x.Created_Date);
                    CreReferencias clientePrimeraReferencia = clienteReferencias.FirstOrDefault();
                    CreReferencias clienteSegundaReferencia = clienteReferencias.Skip(1).FirstOrDefault();
                    CreAmortizacion creSigAmortizacion = CreditInfo.SiguienteAmortizacionPendiente(Credito.Id);
                    DateTime? ultimaFechaPago = Credito.Amortizaciones?.Where(x => !x.Activo).Max(x => x.FechaPago);
                    CreLogLlamadas creLogLamadaReciente = Credito.LogLLamadas?.OrderByDescending(x => x.Created_Date).FirstOrDefault();
                    User vendedor = CreditInfo.GetUser(Credito.Created_User);
                    var Comprobante = Credito.Cliente.Comprobantes.OrderByDescending(x => x.Created_Date).FirstOrDefault();


                    string PrecioVenta = Vacio;
                    if (Credito.PrecioOriginalEquipo != null)
                    {
                        PrecioVenta = Credito.PrecioOriginalEquipo.Value.ToString("C");
                    }
                    else if (DispositivoOriginal != null)
                    {
                        PrecioVenta = DispositivoOriginal.PrecioOriginal.ToString("C");
                    }

                    string MarcaDispositivo = Vacio;
                    string ModeloDispositivo = Vacio;
                    if (DispositivoOriginal != null)
                    {
                        MarcaDispositivo = string.IsNullOrEmpty(DispositivoOriginal.CelMarca) ? Vacio : DispositivoOriginal.CelMarca;
                        ModeloDispositivo = string.IsNullOrEmpty(DispositivoOriginal.CelModelo) ? Vacio : DispositivoOriginal.CelModelo;
                    }

                    decimal totalPendiente = CapitalPendiente + InteresesPendientes;
                    decimal totalPorVencer = totalPendiente - TotalImporteVencido;
                    decimal capitalPorVencer = CapitalPendiente - CapitalVencido;
                    decimal interesesPorVencer = InteresesPendientes - InteresVencidos;

                    RPortafolioDetailsVM RPortafolioDetails = new RPortafolioDetailsVM()
                    {
                        Division = Credito.Warehouse.Division.Name ?? Vacio,
                        Zona = Credito.Warehouse.Zone.Name ?? Vacio,
                        Estado = Credito.Warehouse.City.State.Name ?? Vacio,
                        Ciudad = Credito.Warehouse.City.Name ?? Vacio,
                        Plaza = Credito.Warehouse.Plaza.Name ?? Vacio,
                        Sucursal = Credito.Warehouse.Name ?? Vacio,
                        NombreVendedor = vendedor != null ? vendedor.FullName : string.Empty,
                        Estatus_Credito = FormatearEstatusCredito(Credito.Estatus),
                        //Precio_Venta = DispositivoActivo?.PrecioOriginal.ToString("C") ?? Vacio,
                        Precio_Venta = PrecioVenta,
                        Producto_Credito = Credito.Producto.DescripcionProducto ?? Vacio,
                        Tipo_Credito = Credito.TipoCredito.ToString() ?? Vacio,
                        NumCredito = Credito.Id,
                        Fecha_Activacion_Credito = Credito.FechaActivacionCredito != null ? FormatearFecha(Credito.FechaActivacionCredito.Value) : Vacio,
                        Fecha_Planeada_TerminacionCredito = Fecha_Planeada_TerminacionCredito != null ? FormatearFecha(Fecha_Planeada_TerminacionCredito.Value) : Vacio,
                        Monto_Autorizado = Credito.MontoMaximoCredito.ToString("C") ?? Vacio,//?????
                        Monto_PreAutorizado = Credito.MontoPreAutorizado.ToString("C") ?? Vacio,
                        TotalCredito = Credito.TotalCredito.ToString("C") ?? Vacio,
                        //Plazo = Credito.SemanasPlazo, //
                        Plazo = Credito.Amortizaciones.Count(),//??????
                        Pago_Semanal = Credito.Amortizaciones?.FirstOrDefault()?.MontoTotal.ToString("C") ?? Vacio,
                        Pago_Inicial = Credito.MontoPagoInicial != null ? Credito.MontoPagoInicial.Value.ToString("C") : Vacio,
                        Interes_Anual = (Convert.ToDecimal(Credito.InteresOrdinarioAnual) / 100).ToString("P"),
                        Total_Capital = Credito.TotalCapital.ToString("C") ?? Vacio,
                        Total_Interes = Credito.TotalIntereses.ToString("C") ?? Vacio,
                        Pago_Enganche = Credito.MontoPagoEnganche != null ? Credito.MontoPagoEnganche.Value.ToString("C") : Vacio,
                        PorcentajeEnganche = Credito.Enagnche,
                        Pago_Comisiones = Credito.MontoPagoComisiones != null ? Credito.MontoPagoComisiones.Value.ToString("C") : Vacio,
                        Pago_Diferencial = Credito.MontoPagoDiferencial != null ? Credito.MontoPagoDiferencial.Value.ToString("C") : Vacio,
                        Pago_Adicional = Credito.PagoAdicional != null ? Credito.PagoAdicional.Value.ToString("C") : Vacio,
                        TotalPagado = Credito.Pagos?.Sum(x => x.MontoPago).ToString("C") ?? Vacio,
                        Capital_Pagado = Credito.CapitalPagado.ToString("C") ?? Vacio,
                        Intereses_Pagados = Credito.InteresPagado.ToString("C") ?? Vacio,
                        Capital_Pendiente = CapitalPendiente,
                        Intereses_Pendientes = InteresesPendientes,
                        Total_Importe_Vencido = TotalImporteVencido != null ? TotalImporteVencido.ToString("C") : Vacio,
                        Capital_Vencido = CapitalVencido != null ? CapitalVencido.ToString("C") : Vacio,
                        Intereses_Vencidos = InteresVencidos != null ? InteresVencidos.ToString("C") : Vacio,
                        PLazos_Pagados = Credito.Amortizaciones.Where(x => !x.Activo).Count(),
                        Plazos_Pendientes = Credito.Amortizaciones.Where(x => x.Activo).Count(),
                        CalifBuroCredito = Credito.CalifBuroCredito.ToString("F2"),
                        CalifCirculoCredito = Credito.CalifiCirculoCredito != null ? Credito.CalifiCirculoCredito.Value.ToString("F2") : Vacio,
                        CalifBuro = Credito.CalifBuro != null ? Credito.CalifBuro.Value.ToString("F2") : Vacio,
                        //MarcaDispositivo = Credito.Dispositivos.Any() ? string.Join(", ", Credito.Dispositivos.Select(d => d.CelMarca)) : Vacio,
                        //ModeloDispositivo = Credito.Dispositivos.Any() ? string.Join(", ", Credito.Dispositivos.Select(d => d.CelModelo)) : Vacio,
                        MarcaDispositivo = MarcaDispositivo,
                        ModeloDispositivo = ModeloDispositivo,
                        NombreCliente = Credito.Cliente.NombreCompleto,
                        IMEI = DispositivoOriginal?.IMEI1.Split(',').FirstOrDefault() ?? Vacio,
                        GeneroCliente = Credito?.Cliente?.Genero ?? Vacio,
                        ArticuloDispositivo = DispositivoOriginal?.CelArticulo ?? Vacio,
                        CandadoDispositivo = DispositivoOriginal?.Candado?.Nombre ?? Vacio,
                        TelefonoCliente = Credito.Cliente.Telefono ?? string.Empty,
                        DireccionCliente = Credito.Cliente.DireccionCompleta ?? string.Empty,
                        Edad = (DateTime.Today.Year - Credito.Cliente.FechaNacimiento.Year) - (DateTime.Today < Credito.Cliente.FechaNacimiento.AddYears(DateTime.Today.Year - Credito.Cliente.FechaNacimiento.Year) ? 1 : 0),
                        IMEI2 = DispositivoOriginal?.IMEI1.Split(',').Skip(1).FirstOrDefault() ?? string.Empty,
                        ClientePrimeraReferenciaNombre = string.Format("{0} {1} {2}", clientePrimeraReferencia?.Nombre, clientePrimeraReferencia?.ApPaterno, clientePrimeraReferencia?.ApMaterno) ?? string.Empty,
                        ClientePrimeraReferenciaTelefono = clientePrimeraReferencia?.Telefono ?? string.Empty,
                        ClientePrimeraReferenciaDireccion = string.Format("{0} {1} {2} {3} {4} {5} {6} {7}", clientePrimeraReferencia?.Calle, clientePrimeraReferencia?.Colonia
                                                                                                       , clientePrimeraReferencia?.NumeroExterior, clientePrimeraReferencia?.NumeroInterior
                                                                                                       , clientePrimeraReferencia?.CalleReferencia, clientePrimeraReferencia?.CodigoPostal
                                                                                                       , clientePrimeraReferencia?.City?.State?.Name, clientePrimeraReferencia?.City?.Name),
                        ClienteSegundaReferenciaNombre = string.Format("{0} {1} {2}", clienteSegundaReferencia?.Nombre, clienteSegundaReferencia?.ApPaterno, clienteSegundaReferencia?.ApMaterno) ?? string.Empty,
                        ClienteSegundaReferenciaTelefono = clienteSegundaReferencia?.Telefono ?? string.Empty,
                        ClienteSegundaReferenciaDireccion = string.Format("{0} {1} {2} {3} {4} {5} {6} {7}", clienteSegundaReferencia?.Calle, clienteSegundaReferencia?.Colonia
                                                                                                       , clienteSegundaReferencia?.NumeroExterior, clienteSegundaReferencia?.NumeroInterior
                                                                                                       , clienteSegundaReferencia?.CalleReferencia, clienteSegundaReferencia?.CodigoPostal
                                                                                                       , clienteSegundaReferencia?.City?.State?.Name, clienteSegundaReferencia?.City?.Name) ?? string.Empty,
                        FechaSiguentePago = creSigAmortizacion != null ? FormatearFecha(creSigAmortizacion.FechaVencim) : string.Empty,
                        FechaUltimoPago = ultimaFechaPago.HasValue ? FormatearFecha(ultimaFechaPago.Value) : string.Empty,
                        UltimoComentarioCobranza = creLogLamadaReciente?.Comentarios ?? string.Empty,
                        NombreVendedorVenta = Credito.Vendedor.FullName ?? Vacio,
                        PlazosAtrasados = PlazosAtrasados.Count(),
                        CURPCliente = Credito?.Cliente?.CURP ?? string.Empty,
                        TotalPendiente = totalPendiente,
                        OrigenCredito = FormatearOrigenCredito(Credito.OrigenCredito),
                        CantidadRetrasosCredito = Credito.CreEstatusCreditoLogs == null ? 0 : Credito.CreEstatusCreditoLogs.Count(x => x.EstatusCredito == (int)Model.EstatusCredito.ActivoRetraso),
                        TotalPorVencer = totalPorVencer,
                        CapitalPorVencer = capitalPorVencer,
                        InteresesPorVencer = interesesPorVencer,
                        EntregoComprabante = Comprobante == null || Comprobante.Tipo == TipoComprobante.INE ? Resource.No : Comprobante.Tipo.ToString(),
                        VendedorCreditoActivo = Credito.Vendedor.Locked ? $"{Resource.No} {Resource.Active}" : Resource.Active,
                        VendedorEquipoActivo = Credito.Vendedor.Locked ? $"{Resource.No} {Resource.Active}" : Resource.Active,
                        DispositivoRAM = DispositivoOriginal.CelRAM,
                        DispositivoProcesador = DispositivoOriginal.CelProcesador,
                        DispositivoPantalla = DispositivoOriginal.CelPantalla,
                        TipoScoring = Credito.TipoScoring.HasValue ? Utilities.GetDisplayName(Credito.TipoScoring): string.Empty,
                    };
                    ListRPortafolioDetailsVM.Add(RPortafolioDetails);
                }

                return ListRPortafolioDetailsVM;

            }
            catch (Exception ex)
            {

                throw new Exception(ex.Message);
            }
        }

        public List<RCollectionVM> ReportCollectionActivateWithDelay()
        {
            try
            {
                var CreditosCollection = _CreCreditoRepository.FindBy(x => x.Estatus == EstatusCredito.ActivoRetraso)
                                .AsNoTracking()
                                .OrderBy(x => x.FechaActivacionCredito)
                                .ToList()
                                .Select(x => new RCollectionVM(x))
                                .ToList();

                return CreditosCollection;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
        public List<RCollectionVM> ReportCollectionActivate()
        {
            try
            {
                var CreditosCollection = _CreCreditoRepository.FindBy(x => x.Estatus == EstatusCredito.ActivoEnTiempo)
                                .AsNoTracking()
                                .OrderBy(x => x.FechaActivacionCredito)
                                .ToList()
                                .Select(x => new RCollectionVM(x))
                                .ToList();

                return CreditosCollection;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
        public DataTable DataTableReportCollectionActivateWithDelay()
        {
            try
            {
                var CreditosCollection = _CreCreditoRepository.FindBy(x => x.Estatus == EstatusCredito.ActivoRetraso)
                                .AsNoTracking()
                                .OrderBy(x => x.FechaActivacionCredito)
                                .ToList()
                                .Select(x => new RCollectionVM(x))
                                .ToList();

                DataTable dt = new DataTable();

                dt.Columns.Add(Resource.City, typeof(string));
                dt.Columns.Add(Resource.BranchOffice, typeof(string));
                dt.Columns.Add(string.Format("{0} {1}", Resource.Name, Resource.Client), typeof(string));
                dt.Columns.Add(string.Format("{0} {1}", Resource.CURP, Resource.Client), typeof(string));

                dt.Columns.Add(Resource.Gender, typeof(string));
                dt.Columns.Add(Resource.Age, typeof(int));
                dt.Columns.Add(string.Format("{0} {1}", "Telefono", Resource.Client), typeof(string));
                dt.Columns.Add(string.Format("{0} {1}", Resource.Address, Resource.Client), typeof(string));

                dt.Columns.Add("Ref1 " + Resource.Name, typeof(string));
                dt.Columns.Add($"Ref1 {Resource.Phone}", typeof(string));
                dt.Columns.Add("Ref1 " + Resource.Address, typeof(string));

                dt.Columns.Add("Ref2 " + Resource.Name, typeof(string));
                dt.Columns.Add($"Ref2 {Resource.Phone}", typeof(string));
                dt.Columns.Add("Ref2 " + Resource.Address, typeof(string));

                dt.Columns.Add("#" + Resource.Credit, typeof(string));
                dt.Columns.Add(Resource.ClabeSTP, typeof(string));
                dt.Columns.Add(Resource.ActivationDate, typeof(string));
                dt.Columns.Add(Resource.Status, typeof(string));
                dt.Columns.Add(Resource.Term, typeof(string));

                dt.Columns.Add(Resource.Brand, typeof(string));
                dt.Columns.Add(Resource.Model, typeof(string));
                dt.Columns.Add(Resource.Article, typeof(string));

                dt.Columns.Add(string.Format("{0} {1}", Resource.Payment, Resource.Initial), typeof(decimal));
                dt.Columns.Add(string.Format("{0} {1}", Resource.Total, Resource.Credit), typeof(decimal));
                dt.Columns.Add(Resource.WeeklyPayment, typeof(decimal));
                dt.Columns.Add($"{Resource.Total} {Resource.Paidout}", typeof(decimal));
                dt.Columns.Add($"{Resource.Total} {Resource.Pending2}", typeof(decimal));

                dt.Columns.Add(Resource.TotalOverdueAmount, typeof(decimal));
                dt.Columns.Add($"{Resource.Deadlines} {Resource.Paidout}s", typeof(int));
                dt.Columns.Add($"{Resource.Deadlines} {Resource.Pending}", typeof(int));
                dt.Columns.Add(string.Format("{0} {1}", Resource.Deadlines, "Atrasados"), typeof(string));
                dt.Columns.Add(string.Format("{0} {1} {2}", Resource.Last2, Resource.Date, Resource.Payment), typeof(string));
                dt.Columns.Add(string.Format("{0} {1} {2} {3}", Resource.Next, Resource.Date, Resource.Of2.ToLower(), Resource.Payment), typeof(string));


                for (int i = 0; i < dt.Columns.Count; i++)
                    dt.Columns[i].AllowDBNull = true;

                foreach (var item in CreditosCollection)
                {

                    dt.Rows.Add(
                        item.Ciudad,
                        item.Sucursal,
                        item.NombreCliente,
                        item.CURPCliente,
                        item.GeneroCliente,
                        item.EdadCliente,
                        item.TelefonoCliente,
                        item.DireccionCliente,
                        item.ClientePrimeraReferenciaNombre,
                        item.ClientePrimeraReferenciaTelefono,
                        item.ClientePrimeraReferenciaDireccion,
                        item.ClienteSegundaReferenciaNombre,
                        item.ClienteSegundaReferenciaTelefono,
                        item.ClienteSegundaReferenciaDireccion,
                        item.NumCredito,
                        item.ClabeSTP,
                        item.Fecha_Activacion_Credito,
                        item.Estatus_Credito,
                        item.Plazo,
                        item.MarcaDispositivo,
                        item.ModeloDispositivo,
                        item.ArticuloDispositivo,
                        item.Pago_Inicial == string.Empty ? 0 : decimal.Parse(item.Pago_Inicial.TrimStart('$')),
                        item.TotalCredito == string.Empty ? 0 : decimal.Parse(item.TotalCredito.TrimStart('$')),
                        item.Pago_Semanal == string.Empty ? 0 : decimal.Parse(item.Pago_Semanal.TrimStart('$')),
                        item.TotalPagado == string.Empty ? 0 : decimal.Parse(item.TotalPagado.TrimStart('$')),
                        item.TotalPendiente,
                        item.Total_Importe_Vencido == string.Empty ? 0 : decimal.Parse(item.Total_Importe_Vencido.TrimStart('$')),
                        item.PLazos_Pagados,
                        item.Plazos_Pendientes,
                        item.PlazosAtrasados,
                        item.FechaUltimoPago,
                        item.FechaSiguentePago
                     );
                }

                return dt;

            }
            catch (Exception ex)
            {
                return null;
            }
        }
        public DataTable DataTableReportCollectionActivate()
        {
            try
            {
                var CreditosCollection = _CreCreditoRepository.FindBy(x => x.Estatus == EstatusCredito.ActivoEnTiempo)
                                .AsNoTracking()
                                .OrderBy(x => x.FechaActivacionCredito)
                                .ToList()
                                .Select(x => new RCollectionVM(x))
                                .ToList();

                DataTable dt = new DataTable();

                dt.Columns.Add(Resource.City, typeof(string));
                dt.Columns.Add(Resource.BranchOffice, typeof(string));
                dt.Columns.Add(string.Format("{0} {1}", Resource.Name, Resource.Client), typeof(string));
                dt.Columns.Add(string.Format("{0} {1}", Resource.CURP, Resource.Client), typeof(string));

                dt.Columns.Add(Resource.Gender, typeof(string));
                dt.Columns.Add(Resource.Age, typeof(int));
                dt.Columns.Add(string.Format("{0} {1}", "Telefono", Resource.Client), typeof(string));
                dt.Columns.Add(string.Format("{0} {1}", Resource.Address, Resource.Client), typeof(string));

                dt.Columns.Add("Ref1 " + Resource.Name, typeof(string));
                dt.Columns.Add($"Ref1 {Resource.Phone}", typeof(string));
                dt.Columns.Add("Ref1 " + Resource.Address, typeof(string));

                dt.Columns.Add("Ref2 " + Resource.Name, typeof(string));
                dt.Columns.Add($"Ref2 {Resource.Phone}", typeof(string));
                dt.Columns.Add("Ref2 " + Resource.Address, typeof(string));

                dt.Columns.Add("#" + Resource.Credit, typeof(string));
                dt.Columns.Add(Resource.ClabeSTP, typeof(string));
                dt.Columns.Add(Resource.ActivationDate, typeof(string));
                dt.Columns.Add(Resource.Status, typeof(string));
                dt.Columns.Add(Resource.Term, typeof(string));

                dt.Columns.Add(Resource.Brand, typeof(string));
                dt.Columns.Add(Resource.Model, typeof(string));
                dt.Columns.Add(Resource.Article, typeof(string));

                dt.Columns.Add(string.Format("{0} {1}", Resource.Payment, Resource.Initial), typeof(decimal));
                dt.Columns.Add(string.Format("{0} {1}", Resource.Total, Resource.Credit), typeof(decimal));
                dt.Columns.Add(Resource.WeeklyPayment, typeof(decimal));
                dt.Columns.Add($"{Resource.Total} {Resource.Paidout}", typeof(decimal));
                dt.Columns.Add($"{Resource.Total} {Resource.Pending2}", typeof(decimal));

                dt.Columns.Add(Resource.TotalOverdueAmount, typeof(decimal));
                dt.Columns.Add($"{Resource.Deadlines} {Resource.Paidout}s", typeof(int));
                dt.Columns.Add($"{Resource.Deadlines} {Resource.Pending}", typeof(int));
                dt.Columns.Add(string.Format("{0} {1}", Resource.Deadlines, "Atrasados"), typeof(string));
                dt.Columns.Add(string.Format("{0} {1} {2}", Resource.Last2, Resource.Date, Resource.Payment), typeof(string));
                dt.Columns.Add(string.Format("{0} {1} {2} {3}", Resource.Next, Resource.Date, Resource.Of2.ToLower(), Resource.Payment), typeof(string));


                for (int i = 0; i < dt.Columns.Count; i++)
                    dt.Columns[i].AllowDBNull = true;

                foreach (var item in CreditosCollection)
                {

                    dt.Rows.Add(
                        item.Ciudad,
                        item.Sucursal,
                        item.NombreCliente,
                        item.CURPCliente,
                        item.GeneroCliente,
                        item.EdadCliente,
                        item.TelefonoCliente,
                        item.DireccionCliente,
                        item.ClientePrimeraReferenciaNombre,
                        item.ClientePrimeraReferenciaTelefono,
                        item.ClientePrimeraReferenciaDireccion,
                        item.ClienteSegundaReferenciaNombre,
                        item.ClienteSegundaReferenciaTelefono,
                        item.ClienteSegundaReferenciaDireccion,
                        item.NumCredito,
                        item.ClabeSTP,
                        item.Fecha_Activacion_Credito,
                        item.Estatus_Credito,
                        item.Plazo,
                        item.MarcaDispositivo,
                        item.ModeloDispositivo,
                        item.ArticuloDispositivo,
                        item.Pago_Inicial == string.Empty ? 0 : decimal.Parse(item.Pago_Inicial.TrimStart('$')),
                        item.TotalCredito == string.Empty ? 0 : decimal.Parse(item.TotalCredito.TrimStart('$')),
                        item.Pago_Semanal == string.Empty ? 0 : decimal.Parse(item.Pago_Semanal.TrimStart('$')),
                        item.TotalPagado == string.Empty ? 0 : decimal.Parse(item.TotalPagado.TrimStart('$')),
                        item.TotalPendiente,
                        item.Total_Importe_Vencido == string.Empty ? 0 : decimal.Parse(item.Total_Importe_Vencido.TrimStart('$')),
                        item.PLazos_Pagados,
                        item.Plazos_Pendientes,
                        item.PlazosAtrasados,
                        item.FechaUltimoPago,
                        item.FechaSiguentePago
                     );
                }

                return dt;
            }
            catch (Exception ex)
            {
                return null;
            }
        }
        public void ProcessSendReportCollection()
        {
            try
            {
                var WorkFlowMeasurement = _WorkFlowService.WorkFlowMeasurementStart(7, 1);
                var WorkFlowEventMeasurement = _WorkFlowService.WorkFlowEventMeasurementStart(WorkFlowMeasurement.Value.WorkFlowMeasurementId, 16, 1);

                var KeyZip = _CreParametrosRepository.GetSingle(x => x.Nombre == "PasswordZipCollection").Valor;

                string fileNameExcelActivate = $"{Resource.Report}{Resource.Collection}_{Resource.Credit}s{Resource.Active}s_{DateTime.Now.ToString("yyyy_MM_dd")}";
                string fileNameExcelActivateWithDelay = $"{Resource.Report}{Resource.Collection}_{Resource.Credit}s{Resource.Active}s{Resource.With}{Resource.Delay}_{DateTime.Now.ToString("yyyy_MM_dd")}";

                var DtCollectionActivate = DataTableReportCollectionActivate();
                var DtCollectionActivateWithDelay = DataTableReportCollectionActivateWithDelay();

                var fileBytesExcelActivate = Utilities.DataTableToExcel(DtCollectionActivate, fileNameExcelActivate + ".xlsx", true);
                var fileBytesZipActivate = Utilities.ConvertToZip(fileBytesExcelActivate, fileNameExcelActivate + ".xlsx", KeyZip);

                var fileBytesExcelActivateWithDelay = Utilities.DataTableToExcel(DtCollectionActivateWithDelay, fileNameExcelActivateWithDelay + ".xlsx", true);
                var fileBytesZipActivateWithDelay = Utilities.ConvertToZip(fileBytesExcelActivateWithDelay, fileNameExcelActivateWithDelay + ".xlsx", KeyZip);

                var attachment1 = new Attachment(new MemoryStream(fileBytesZipActivate), fileNameExcelActivate + ".zip", "application/zip");
                var attachment2 = new Attachment(new MemoryStream(fileBytesZipActivateWithDelay), fileNameExcelActivateWithDelay + ".zip", "application/zip");

                var attachments = new List<Attachment> { attachment1, attachment2 };

                var Emails = _CreParametrosRepository.GetSingle(x => x.Nombre == "SendEmailsCollection").Valor;
                var EmailList = Emails.Split(',').Select(e => e.Trim()).ToList();


                var SendEmail = _NotificationServices.SendCreditReports(EmailList,
                    $"{Resource.Reports} {Resource.Collection}",
                    $"{Resource.Attach} {Resource.Archives} {Resource.Reports} {Resource.Collection}",
                    attachments);

                _WorkFlowService.WorkFlowMeasurementFinish(WorkFlowMeasurement.Value.WorkFlowMeasurementId, 1);
                _WorkFlowService.WorkFlowEventMeasurementFinish(WorkFlowEventMeasurement.Value.WorkFlowEventMeasurementId, 1);


            }
            catch (Exception)
            {

                return;
            }

        }
        public PaginateVM<RPortafolioDetailsVM> ReportPortafolioDetailsPaginate(
            DateTime FechaInicial,
            DateTime FechaFin,
            int CompanyId,
            int? DivisionId = null,
            int? ZoneId = null,
            int? StateId = null,
            int? CityId = null,
            int? PlazaId = null,
            int? WarehouseId = null,
            int? VendedorId = null,
            List<EstatusCredito> EstatusCredito = null,
            int PageNumber = 1)
        {
            try
            {
                int pageSize = 1000;
                int ToTalPages = 0;

                if (PageNumber < 1)
                    PageNumber = 1;

                List<RPortafolioDetailsVM> ListRPortafolioDetailsVM = new List<RPortafolioDetailsVM>();
                ICreditInfoService CreditInfo = new CreditInfoService();

                if (EstatusCredito == null)
                    EstatusCredito = new List<EstatusCredito>();
                var Creditos = _CreCreditoRepository
                    .FindBy(x => DbFunctions.TruncateTime(x.FechaActivacionCredito) >= FechaInicial &&
                                DbFunctions.TruncateTime(x.FechaActivacionCredito) <= FechaFin &&
                                x.CompanyId_FK == CompanyId &&
                                (DivisionId == null || x.Warehouse.Cat_DivisionId_FK == DivisionId) &&
                                (ZoneId == null || x.Warehouse.Cat_ZoneId_FK == ZoneId) &&
                                (StateId == null || x.Warehouse.City.Cat_StateId_FK == StateId) &&
                                (CityId == null || x.Warehouse.Cat_CityId_FK == CityId) &&
                                (PlazaId == null || x.Warehouse.Cat_PlazaId_FK == PlazaId) &&
                                (WarehouseId == null || x.WarehouseId_FK == WarehouseId) &&
                                (VendedorId == null || x.VendedorId_FK == VendedorId) &&
                                (EstatusCredito.Count == 0 || EstatusCredito.Contains(x.Estatus)))
                                .OrderBy(x => x.FechaActivacionCredito)
                                .Skip((PageNumber - 1) * pageSize)
                                .Take(pageSize)
                                .AsNoTracking()
                                .ToList();

                if (Creditos == null)
                    return new PaginateVM<RPortafolioDetailsVM>(ListRPortafolioDetailsVM, PageNumber, ToTalPages, pageSize);


                foreach (var Credito in Creditos)
                {
                    DateTime? Fecha_Planeada_TerminacionCredito = Credito.Amortizaciones?.OrderByDescending(x => x.FechaVencim).FirstOrDefault()?.FechaVencim;
                    var CapitalPendiente = Credito.TotalCapital - Credito.CapitalPagado;
                    var InteresesPendientes = Credito.TotalIntereses - Credito.InteresPagado;
                    var PlazosAtrasados = Credito.Amortizaciones?.Where(x => x.Activo && x.FechaVencim.Date < DateTime.Today);
                    var CapitalVencido = PlazosAtrasados.Sum(x => x.SaldoPendienteCapital);
                    var InteresVencidos = PlazosAtrasados.Sum(x => x.SaldoPendienteIntereses);
                    var TotalImporteVencido = CapitalVencido + InteresVencidos;
                    //var DispositivoActivo = Credito.Dispositivos?.LastOrDefault();
                    var DispositivoOriginal = Credito.Dispositivos?.FirstOrDefault();
                    var clienteReferencias = Credito.Cliente?.Referencias?.OrderByDescending(x => x.Created_Date);
                    CreReferencias clientePrimeraReferencia = clienteReferencias.FirstOrDefault();
                    CreReferencias clienteSegundaReferencia = clienteReferencias.Skip(1).FirstOrDefault();
                    CreAmortizacion creSigAmortizacion = CreditInfo.SiguienteAmortizacionPendiente(Credito.Id);
                    DateTime? ultimaFechaPago = Credito.Amortizaciones?.Where(x => !x.Activo).Max(x => x.FechaPago);
                    CreLogLlamadas creLogLamadaReciente = Credito.LogLLamadas?.OrderByDescending(x => x.Created_Date).FirstOrDefault();
                    User vendedor = CreditInfo.GetUser(Credito.Created_User);

                    string PrecioVenta = Vacio;
                    if (Credito.PrecioOriginalEquipo != null)
                    {
                        PrecioVenta = Credito.PrecioOriginalEquipo.Value.ToString("C");
                    }
                    else if (DispositivoOriginal != null)
                    {
                        PrecioVenta = DispositivoOriginal.PrecioOriginal.ToString("C");
                    }

                    string MarcaDispositivo = Vacio;
                    string ModeloDispositivo = Vacio;
                    if (DispositivoOriginal != null)
                    {
                        MarcaDispositivo = string.IsNullOrEmpty(DispositivoOriginal.CelMarca) ? Vacio : DispositivoOriginal.CelMarca;
                        ModeloDispositivo = string.IsNullOrEmpty(DispositivoOriginal.CelModelo) ? Vacio : DispositivoOriginal.CelModelo;
                    }

                    decimal totalPendiente = CapitalPendiente + InteresesPendientes;
                    decimal totalPorVencer = totalPendiente - TotalImporteVencido;
                    decimal capitalPorVencer = CapitalPendiente - CapitalVencido;
                    decimal interesesPorVencer = InteresesPendientes - InteresVencidos;

                    RPortafolioDetailsVM RPortafolioDetails = new RPortafolioDetailsVM()
                    {
                        Division = Credito.Warehouse.Division.Name ?? Vacio,
                        Zona = Credito.Warehouse.Zone.Name ?? Vacio,
                        Estado = Credito.Warehouse.City.State.Name ?? Vacio,
                        Ciudad = Credito.Warehouse.City.Name ?? Vacio,
                        Plaza = Credito.Warehouse.Plaza.Name ?? Vacio,
                        Sucursal = Credito.Warehouse.Name ?? Vacio,
                        NombreVendedor = vendedor != null ? vendedor.FullName : string.Empty,
                        Estatus_Credito = FormatearEstatusCredito(Credito.Estatus),
                        //Precio_Venta = DispositivoActivo?.PrecioOriginal.ToString("C") ?? Vacio,
                        Precio_Venta = PrecioVenta,
                        Producto_Credito = Credito.Producto.DescripcionProducto ?? Vacio,
                        Tipo_Credito = Credito.TipoCredito.ToString() ?? Vacio,
                        NumCredito = Credito.Id,
                        Fecha_Activacion_Credito = Credito.FechaActivacionCredito != null ? FormatearFecha(Credito.FechaActivacionCredito.Value) : Vacio,
                        Fecha_Planeada_TerminacionCredito = Fecha_Planeada_TerminacionCredito != null ? FormatearFecha(Fecha_Planeada_TerminacionCredito.Value) : Vacio,
                        Monto_Autorizado = Credito.MontoMaximoCredito.ToString("C") ?? Vacio,//?????
                        Monto_PreAutorizado = Credito.MontoPreAutorizado.ToString("C") ?? Vacio,
                        TotalCredito = Credito.TotalCredito.ToString("C") ?? Vacio,
                        //Plazo = Credito.SemanasPlazo, //
                        Plazo = Credito.Amortizaciones.Count(),//??????
                        Pago_Semanal = Credito.Amortizaciones?.FirstOrDefault()?.MontoTotal.ToString("C") ?? Vacio,
                        Pago_Inicial = Credito.MontoPagoInicial != null ? Credito.MontoPagoInicial.Value.ToString("C") : Vacio,
                        Interes_Anual = (Convert.ToDecimal(Credito.InteresOrdinarioAnual) / 100).ToString("P"),
                        Total_Capital = Credito.TotalCapital.ToString("C") ?? Vacio,
                        Total_Interes = Credito.TotalIntereses.ToString("C") ?? Vacio,
                        Pago_Enganche = Credito.MontoPagoEnganche != null ? Credito.MontoPagoEnganche.Value.ToString("C") : Vacio,
                        Pago_Comisiones = Credito.MontoPagoComisiones != null ? Credito.MontoPagoComisiones.Value.ToString("C") : Vacio,
                        Pago_Diferencial = Credito.MontoPagoDiferencial != null ? Credito.MontoPagoDiferencial.Value.ToString("C") : Vacio,
                        Pago_Adicional = Credito.PagoAdicional != null ? Credito.PagoAdicional.Value.ToString("C") : Vacio,
                        TotalPagado = Credito.Pagos?.Sum(x => x.MontoPago).ToString("C") ?? Vacio,
                        Capital_Pagado = Credito.CapitalPagado.ToString("C") ?? Vacio,
                        Intereses_Pagados = Credito.InteresPagado.ToString("C") ?? Vacio,
                        Capital_Pendiente = CapitalPendiente,
                        Intereses_Pendientes = InteresesPendientes,
                        Total_Importe_Vencido = TotalImporteVencido != null ? TotalImporteVencido.ToString("C") : Vacio,
                        Capital_Vencido = CapitalVencido != null ? CapitalVencido.ToString("C") : Vacio,
                        Intereses_Vencidos = InteresVencidos != null ? InteresVencidos.ToString("C") : Vacio,
                        PLazos_Pagados = Credito.Amortizaciones.Where(x => !x.Activo).Count(),
                        Plazos_Pendientes = Credito.Amortizaciones.Where(x => x.Activo).Count(),
                        CalifBuroCredito = Credito.CalifBuroCredito.ToString("F2"),
                        CalifCirculoCredito = Credito.CalifiCirculoCredito != null ? Credito.CalifiCirculoCredito.Value.ToString("F2") : Vacio,
                        CalifBuro = Credito.CalifBuro != null ? Credito.CalifBuro.Value.ToString("F2") : Vacio,
                        //MarcaDispositivo = Credito.Dispositivos.Any() ? string.Join(", ", Credito.Dispositivos.Select(d => d.CelMarca)) : Vacio,
                        //ModeloDispositivo = Credito.Dispositivos.Any() ? string.Join(", ", Credito.Dispositivos.Select(d => d.CelModelo)) : Vacio,
                        MarcaDispositivo = MarcaDispositivo,
                        ModeloDispositivo = ModeloDispositivo,
                        NombreCliente = Credito.Cliente.NombreCompleto,
                        IMEI = DispositivoOriginal?.IMEI1.Split(',').FirstOrDefault() ?? Vacio,
                        GeneroCliente = Credito?.Cliente?.Genero ?? Vacio,
                        ArticuloDispositivo = DispositivoOriginal?.CelArticulo ?? Vacio,
                        CandadoDispositivo = DispositivoOriginal?.Candado?.Nombre ?? Vacio,
                        TelefonoCliente = Credito.Cliente.Telefono ?? string.Empty,
                        DireccionCliente = Credito.Cliente.DireccionCompleta ?? string.Empty,
                        Edad = (DateTime.Today.Year - Credito.Cliente.FechaNacimiento.Year) - (DateTime.Today < Credito.Cliente.FechaNacimiento.AddYears(DateTime.Today.Year - Credito.Cliente.FechaNacimiento.Year) ? 1 : 0),
                        IMEI2 = DispositivoOriginal?.IMEI1.Split(',').Skip(1).FirstOrDefault() ?? string.Empty,
                        ClientePrimeraReferenciaNombre = string.Format("{0} {1} {2}", clientePrimeraReferencia?.Nombre, clientePrimeraReferencia?.ApPaterno, clientePrimeraReferencia?.ApMaterno) ?? string.Empty,
                        ClientePrimeraReferenciaTelefono = clientePrimeraReferencia?.Telefono ?? string.Empty,
                        ClientePrimeraReferenciaDireccion = string.Format("{0} {1} {2} {3} {4} {5} {6} {7}", clientePrimeraReferencia?.Calle, clientePrimeraReferencia?.Colonia
                                                                                                       , clientePrimeraReferencia?.NumeroExterior, clientePrimeraReferencia?.NumeroInterior
                                                                                                       , clientePrimeraReferencia?.CalleReferencia, clientePrimeraReferencia?.CodigoPostal
                                                                                                       , clientePrimeraReferencia?.City?.State?.Name, clientePrimeraReferencia?.City?.Name),
                        ClienteSegundaReferenciaNombre = string.Format("{0} {1} {2}", clienteSegundaReferencia?.Nombre, clienteSegundaReferencia?.ApPaterno, clienteSegundaReferencia?.ApMaterno) ?? string.Empty,
                        ClienteSegundaReferenciaTelefono = clienteSegundaReferencia?.Telefono ?? string.Empty,
                        ClienteSegundaReferenciaDireccion = string.Format("{0} {1} {2} {3} {4} {5} {6} {7}", clienteSegundaReferencia?.Calle, clienteSegundaReferencia?.Colonia
                                                                                                       , clienteSegundaReferencia?.NumeroExterior, clienteSegundaReferencia?.NumeroInterior
                                                                                                       , clienteSegundaReferencia?.CalleReferencia, clienteSegundaReferencia?.CodigoPostal
                                                                                                       , clienteSegundaReferencia?.City?.State?.Name, clienteSegundaReferencia?.City?.Name) ?? string.Empty,
                        FechaSiguentePago = creSigAmortizacion != null ? FormatearFecha(creSigAmortizacion.FechaVencim) : string.Empty,
                        FechaUltimoPago = ultimaFechaPago.HasValue ? FormatearFecha(ultimaFechaPago.Value) : string.Empty,
                        UltimoComentarioCobranza = creLogLamadaReciente?.Comentarios ?? string.Empty,
                        NombreVendedorVenta = Credito.Vendedor.FullName ?? Vacio,
                        PlazosAtrasados = PlazosAtrasados.Count(),
                        CURPCliente = Credito?.Cliente?.CURP ?? string.Empty,
                        TotalPendiente = totalPendiente,
                        OrigenCredito = FormatearOrigenCredito(Credito.OrigenCredito),
                        CantidadRetrasosCredito = Credito.CreEstatusCreditoLogs == null ? 0 : Credito.CreEstatusCreditoLogs.Count(x => x.EstatusCredito == (int)Model.EstatusCredito.ActivoRetraso),
                        TotalPorVencer = totalPorVencer,
                        CapitalPorVencer = capitalPorVencer,
                        InteresesPorVencer = interesesPorVencer
                    };
                    ListRPortafolioDetailsVM.Add(RPortafolioDetails);
                }

                return new PaginateVM<RPortafolioDetailsVM>(ListRPortafolioDetailsVM, PageNumber, ToTalPages, pageSize);

            }
            catch (Exception ex)
            {

                throw new Exception(ex.Message);
            }
        }


        public RMorosidadesByTypeVM ReportMorosidad(TipoMorosidad? Tipo)
        {
            if (Tipo == null)
                return new RMorosidadesByTypeVM();

            RMorosidadesByTypeVM Morosidades = new RMorosidadesByTypeVM
            {
                NombreTipo = Tipo.ToString()
            };

            switch (Tipo)
            {
                case TipoMorosidad.Sucursal:
                    #region Sucursal
                    var CreCreditos = _CreCreditoRepository.FindBy(credito =>
                            credito.Estatus == EstatusCredito.ActivoRetraso &&
                            credito.Amortizaciones.Any(a => a.Idx == 1 && a.Activo && a.FechaVencim < DateTime.Now) &&
                            credito.Amortizaciones.Any(a => a.Idx == 2 && a.Activo && a.FechaVencim < DateTime.Now)
                        )
                        .AsNoTracking()
                        .GroupBy(credito => credito.WarehouseId_FK)
                        .ToList();

                    var totalCreditos = CreCreditos.Sum(group => group.Count());
                    Morosidades.CantidadTotalCreditos = totalCreditos;

                    Morosidades.CantidadTotalTipo = CreCreditos.Count();
                    Morosidades.Morosidad = CreCreditos
                        .Select(group => new RMorosidadByTypeVM
                        {
                            Nombre = group.FirstOrDefault().Warehouse.Name,
                            Cantidad = group.Count(),
                            MorosidadDetail = group.Select(credito => new RMorosidadByTypeDetailVM
                            {
                                Zona = credito.Warehouse.Zone.Name,
                                Estado = credito.Warehouse.City.State.Name,
                                Ciudad = credito.Warehouse.City.Name,
                                Plaza = credito.Warehouse.Plaza.Name,
                                Sucursal = credito.Warehouse.Name,
                                Vendedor = credito.Vendedor.FullName,
                                CreditoId = credito.Id,
                            }).ToList()
                        })
                        .OrderByDescending(x => x.Cantidad)
                        .ToList();
                    #endregion
                    break;
                case TipoMorosidad.Vendedor:
                    #region Vendedor
                    var CreCreditosVendedor = _CreCreditoRepository.FindBy(credito =>
                            credito.Estatus == EstatusCredito.ActivoRetraso &&
                            credito.Amortizaciones.Any(a => a.Idx == 1 && a.Activo && a.FechaVencim < DateTime.Now) &&
                            credito.Amortizaciones.Any(a => a.Idx == 2 && a.Activo && a.FechaVencim < DateTime.Now)
                        )
                        .AsNoTracking()
                        .GroupBy(credito => credito.VendedorId_FK)
                        .ToList();

                    var totalCreditos2 = CreCreditosVendedor.Sum(group => group.Count());
                    Morosidades.CantidadTotalCreditos = totalCreditos2;

                    Morosidades.CantidadTotalTipo = CreCreditosVendedor.Count();
                    Morosidades.Morosidad = CreCreditosVendedor
                        .Select(group => new RMorosidadByTypeVM
                        {
                            Nombre = group.FirstOrDefault().Vendedor.FullName,
                            Cantidad = group.Count(),
                            MorosidadDetail = group.Select(credito => new RMorosidadByTypeDetailVM
                            {
                                Zona = credito.Warehouse.Zone.Name,
                                Estado = credito.Warehouse.City.State.Name,
                                Ciudad = credito.Warehouse.City.Name,
                                Plaza = credito.Warehouse.Plaza.Name,
                                Sucursal = credito.Warehouse.Name,
                                Vendedor = credito.Vendedor.FullName,
                                CreditoId = credito.Id,

                            }).ToList()
                        })
                        .OrderByDescending(x => x.Cantidad)
                        .ToList();
                    #endregion
                    break;
                case TipoMorosidad.Candado:
                    #region Candado
                    var CreCreditosCandado = _CreCreditoRepository.FindBy(credito =>
                            credito.Estatus == EstatusCredito.ActivoRetraso &&
                            credito.Amortizaciones.Any(a => a.Idx == 1 && a.Activo && a.FechaVencim < DateTime.Now) &&
                            credito.Amortizaciones.Any(a => a.Idx == 2 && a.Activo && a.FechaVencim < DateTime.Now)
                        )
                        .AsNoTracking()
                        .GroupBy(credito => credito.Dispositivos.OrderByDescending(d => d.Id).FirstOrDefault().CandadoId_FK)
                        .ToList();

                    var totalCreditos3 = CreCreditosCandado.Sum(group => group.Count());
                    Morosidades.CantidadTotalCreditos = totalCreditos3;

                    Morosidades.CantidadTotalTipo = CreCreditosCandado.Count();
                    Morosidades.Morosidad = CreCreditosCandado
                        .Select(group => new RMorosidadByTypeVM
                        {
                            Nombre = group.FirstOrDefault().Dispositivos.OrderByDescending(d => d.Id).FirstOrDefault().Candado.Descripcion,
                            Cantidad = group.Count(),
                            MorosidadDetail = group.Select(credito => new RMorosidadByTypeDetailVM
                            {
                                Zona = credito.Warehouse.Zone.Name,
                                Estado = credito.Warehouse.City.State.Name,
                                Ciudad = credito.Warehouse.City.Name,
                                Plaza = credito.Warehouse.Plaza.Name,
                                Sucursal = credito.Warehouse.Name,
                                Vendedor = credito.Vendedor.FullName,
                                CreditoId = credito.Id,

                            }).ToList()
                        })
                        .OrderByDescending(x => x.Cantidad)
                        .ToList();
                    #endregion
                    break;
                case TipoMorosidad.ModeloCelular:
                    #region ModeloCelular
                    var CreCreditosModeloCelular = _CreCreditoRepository.FindBy(credito =>
                            credito.Estatus == EstatusCredito.ActivoRetraso &&
                            credito.Amortizaciones.Any(a => a.Idx == 1 && a.Activo && a.FechaVencim < DateTime.Now) &&
                            credito.Amortizaciones.Any(a => a.Idx == 2 && a.Activo && a.FechaVencim < DateTime.Now)
                        )
                        .AsNoTracking()
                        .GroupBy(credito => credito.Dispositivos.OrderByDescending(d => d.Id).FirstOrDefault().CelModelo)
                        .ToList();

                    var totalCreditos4 = CreCreditosModeloCelular.Sum(group => group.Count());
                    Morosidades.CantidadTotalCreditos = totalCreditos4;

                    Morosidades.CantidadTotalTipo = CreCreditosModeloCelular.Count();
                    Morosidades.Morosidad = CreCreditosModeloCelular
                        .Select(group => new RMorosidadByTypeVM
                        {
                            Nombre = group.FirstOrDefault().Dispositivos.OrderByDescending(d => d.Id).FirstOrDefault().CelModelo,
                            Cantidad = group.Count(),
                            MorosidadDetail = group.Select(credito => new RMorosidadByTypeDetailVM
                            {
                                Zona = credito.Warehouse.Zone.Name,
                                Estado = credito.Warehouse.City.State.Name,
                                Ciudad = credito.Warehouse.City.Name,
                                Plaza = credito.Warehouse.Plaza.Name,
                                Sucursal = credito.Warehouse.Name,
                                Vendedor = credito.Vendedor.FullName,
                                CreditoId = credito.Id,

                            }).ToList()
                        })
                        .OrderByDescending(x => x.Cantidad)
                        .ToList();
                    #endregion
                    break;
            }
            return Morosidades;
        }

        public RMorosidadesByTypeVM ReportMorosidad(TipoMorosidad? Tipo, int PageNumber = 1)
        {
            if (Tipo == null)
                return new RMorosidadesByTypeVM();

            RMorosidadesByTypeVM Morosidades = new RMorosidadesByTypeVM
            {
                NombreTipo = Tipo.ToString()
            };
            int pageSize = 1000;
            int ToTalPages = 0;

            if (PageNumber < 1)
                PageNumber = 1;

            switch (Tipo)
            {
                case TipoMorosidad.Sucursal:
                    #region Sucursal
                    var CreCreditos = _CreCreditoRepository.FindBy(credito =>
                            credito.Estatus == EstatusCredito.ActivoRetraso &&
                            credito.Amortizaciones.Any(a => a.Idx == 1 && a.Activo && a.FechaVencim < DateTime.Now) &&
                            credito.Amortizaciones.Any(a => a.Idx == 2 && a.Activo && a.FechaVencim < DateTime.Now)
                        )
                        .OrderBy(x => x.Created_Date)
                        .Skip((PageNumber - 1) * pageSize)
                        .Take(pageSize)
                        .AsNoTracking()
                        .GroupBy(credito => credito.WarehouseId_FK)
                        .ToList();

                    var totalCreditos = CreCreditos.Sum(group => group.Count());
                    Morosidades.CantidadTotalCreditos = totalCreditos;

                    Morosidades.CantidadTotalTipo = CreCreditos.Count();
                    Morosidades.Morosidad = CreCreditos
                        .Select(group => new RMorosidadByTypeVM
                        {
                            Nombre = group.FirstOrDefault().Warehouse.Name,
                            Cantidad = group.Count(),
                            MorosidadDetail = group.Select(credito => new RMorosidadByTypeDetailVM
                            {
                                Zona = credito.Warehouse.Zone.Name,
                                Estado = credito.Warehouse.City.State.Name,
                                Ciudad = credito.Warehouse.City.Name,
                                Plaza = credito.Warehouse.Plaza.Name,
                                Sucursal = credito.Warehouse.Name,
                                Vendedor = credito.Vendedor.FullName,
                                CreditoId = credito.Id,
                            }).ToList()
                        })
                        .OrderByDescending(x => x.Cantidad)
                        .ToList();
                    #endregion
                    break;
                case TipoMorosidad.Vendedor:
                    #region Vendedor
                    var CreCreditosVendedor = _CreCreditoRepository.FindBy(credito =>
                            credito.Estatus == EstatusCredito.ActivoRetraso &&
                            credito.Amortizaciones.Any(a => a.Idx == 1 && a.Activo && a.FechaVencim < DateTime.Now) &&
                            credito.Amortizaciones.Any(a => a.Idx == 2 && a.Activo && a.FechaVencim < DateTime.Now)
                        )
                        .OrderBy(x => x.Created_Date)
                        .Skip((PageNumber - 1) * pageSize)
                        .Take(pageSize)
                        .AsNoTracking()
                        .GroupBy(credito => credito.VendedorId_FK)
                        .ToList();

                    var totalCreditos2 = CreCreditosVendedor.Sum(group => group.Count());
                    Morosidades.CantidadTotalCreditos = totalCreditos2;

                    Morosidades.CantidadTotalTipo = CreCreditosVendedor.Count();
                    Morosidades.Morosidad = CreCreditosVendedor
                        .Select(group => new RMorosidadByTypeVM
                        {
                            Nombre = group.FirstOrDefault().Vendedor.FullName,
                            Cantidad = group.Count(),
                            MorosidadDetail = group.Select(credito => new RMorosidadByTypeDetailVM
                            {
                                Zona = credito.Warehouse.Zone.Name,
                                Estado = credito.Warehouse.City.State.Name,
                                Ciudad = credito.Warehouse.City.Name,
                                Plaza = credito.Warehouse.Plaza.Name,
                                Sucursal = credito.Warehouse.Name,
                                Vendedor = credito.Vendedor.FullName,
                                CreditoId = credito.Id,

                            }).ToList()
                        })
                        .OrderByDescending(x => x.Cantidad)
                        .ToList();
                    #endregion
                    break;
                case TipoMorosidad.Candado:
                    #region Candado
                    var CreCreditosCandado = _CreCreditoRepository.FindBy(credito =>
                            credito.Estatus == EstatusCredito.ActivoRetraso &&
                            credito.Amortizaciones.Any(a => a.Idx == 1 && a.Activo && a.FechaVencim < DateTime.Now) &&
                            credito.Amortizaciones.Any(a => a.Idx == 2 && a.Activo && a.FechaVencim < DateTime.Now)
                        )
                        .OrderBy(x => x.Created_Date)
                        .Skip((PageNumber - 1) * pageSize)
                        .Take(pageSize)
                        .AsNoTracking()
                        .GroupBy(credito => credito.Dispositivos.OrderByDescending(d => d.Id).FirstOrDefault().CandadoId_FK)
                        .ToList();

                    var totalCreditos3 = CreCreditosCandado.Sum(group => group.Count());
                    Morosidades.CantidadTotalCreditos = totalCreditos3;

                    Morosidades.CantidadTotalTipo = CreCreditosCandado.Count();
                    Morosidades.Morosidad = CreCreditosCandado
                        .Select(group => new RMorosidadByTypeVM
                        {
                            Nombre = group.FirstOrDefault().Dispositivos.OrderByDescending(d => d.Id).FirstOrDefault().Candado.Descripcion,
                            Cantidad = group.Count(),
                            MorosidadDetail = group.Select(credito => new RMorosidadByTypeDetailVM
                            {
                                Zona = credito.Warehouse.Zone.Name,
                                Estado = credito.Warehouse.City.State.Name,
                                Ciudad = credito.Warehouse.City.Name,
                                Plaza = credito.Warehouse.Plaza.Name,
                                Sucursal = credito.Warehouse.Name,
                                Vendedor = credito.Vendedor.FullName,
                                CreditoId = credito.Id,

                            }).ToList()
                        })
                        .OrderByDescending(x => x.Cantidad)
                        .ToList();
                    #endregion
                    break;
                case TipoMorosidad.ModeloCelular:
                    #region ModeloCelular
                    var CreCreditosModeloCelular = _CreCreditoRepository.FindBy(credito =>
                            credito.Estatus == EstatusCredito.ActivoRetraso &&
                            credito.Amortizaciones.Any(a => a.Idx == 1 && a.Activo && a.FechaVencim < DateTime.Now) &&
                            credito.Amortizaciones.Any(a => a.Idx == 2 && a.Activo && a.FechaVencim < DateTime.Now)
                        )
                        .OrderBy(x => x.Created_Date)
                        .Skip((PageNumber - 1) * pageSize)
                        .Take(pageSize)
                        .AsNoTracking()
                        .GroupBy(credito => credito.Dispositivos.OrderByDescending(d => d.Id).FirstOrDefault().CelModelo)
                        .ToList();

                    var totalCreditos4 = CreCreditosModeloCelular.Sum(group => group.Count());
                    Morosidades.CantidadTotalCreditos = totalCreditos4;

                    Morosidades.CantidadTotalTipo = CreCreditosModeloCelular.Count();
                    Morosidades.Morosidad = CreCreditosModeloCelular
                        .Select(group => new RMorosidadByTypeVM
                        {
                            Nombre = group.FirstOrDefault().Dispositivos.OrderByDescending(d => d.Id).FirstOrDefault().CelModelo,
                            Cantidad = group.Count(),
                            MorosidadDetail = group.Select(credito => new RMorosidadByTypeDetailVM
                            {
                                Zona = credito.Warehouse.Zone.Name,
                                Estado = credito.Warehouse.City.State.Name,
                                Ciudad = credito.Warehouse.City.Name,
                                Plaza = credito.Warehouse.Plaza.Name,
                                Sucursal = credito.Warehouse.Name,
                                Vendedor = credito.Vendedor.FullName,
                                CreditoId = credito.Id,

                            }).ToList()
                        })
                        .OrderByDescending(x => x.Cantidad)
                        .ToList();
                    #endregion
                    break;
            }
            return Morosidades;
        }

        public List<RSaleProcessCtVM> ReportSalesProccessCT(DateTime Fecha)
        {
            List<RSaleProcessCtVM> lstRSalesProccessCtVMs = new List<RSaleProcessCtVM>();
            var creditWareHouses = _CreCreditoRepository.FindBy(x => DbFunctions.TruncateTime(x.FechaActivacionCredito) == Fecha.Date
                                                            || DbFunctions.TruncateTime(x.Created_Date) == Fecha.Date)
                                                  .GroupBy(x => x.Warehouse.Name)
                                                  .AsNoTracking()
                                                  .ToList();
            if (creditWareHouses == null)
            {
                return null;
            }

            var requestMetaMap = _IMetaMapService.GetVerifiedMetamapLogsByDate(Fecha);
            var requestsMoffin = _IBuroCreditoInfoService.GetMoffinRequestsByDate(Fecha);

            foreach (var creditWarehouse in creditWareHouses)
            {
                RSaleProcessCtVM rSalesProccessCtVM = new RSaleProcessCtVM();
                int wareHouseId = creditWarehouse.FirstOrDefault().WarehouseId_FK;

                rSalesProccessCtVM.WarehouseName = creditWarehouse.Key;
                rSalesProccessCtVM.Fecha = Fecha.Date;
                rSalesProccessCtVM.TotalFotos = requestMetaMap.Count(x => x.WarehouseId == wareHouseId);
                rSalesProccessCtVM.FotosExitosas = requestMetaMap.Count(x => x.WarehouseId == wareHouseId && x.VerificationStatus == "verified");
                rSalesProccessCtVM.CreditosPreautorizados = creditWarehouse.Count(x => x.Created_Date.Date == Fecha.Date);
                rSalesProccessCtVM.CreditosActivadosMismoDiaCreadosMismoDia = creditWarehouse.Count(x => x.FechaActivacionCredito?.Date == Fecha.Date
                                                                                       && x.Created_Date.Date == Fecha.Date);
                rSalesProccessCtVM.CreditosActivadosMismoDiaCreadosDiferenteDia = creditWarehouse.Count(x => x.FechaActivacionCredito?.Date == Fecha.Date
                                                                                                          && x.Created_Date.Date != Fecha.Date);

                lstRSalesProccessCtVMs.Add(rSalesProccessCtVM);
            }

            return lstRSalesProccessCtVMs;

        }


        public IEnumerable<RWarehouseVM> ReportWarehouse(
            int? DivisionId = null,
            int? ZoneId = null,
            int? StateId = null,
            int? CityId = null,
            int? PlazaId = null,
            int? TypeWarehouseId = null,
            int? ConvenioId = null,
            int? SocioId = null,
            int? TemplateCreditoId = null)
        {

            var Warehouses = _WarehouseRepository.FindBy(x =>
                    (DivisionId == null || x.Cat_DivisionId_FK == DivisionId) &&
                    (ZoneId == null || x.Cat_ZoneId_FK == ZoneId) &&
                    (StateId == null || x.City.Cat_StateId_FK == StateId) &&
                    (CityId == null || x.Cat_CityId_FK == CityId) &&
                    (PlazaId == null || x.Cat_PlazaId_FK == PlazaId) &&
                    (TypeWarehouseId == null || x.Cat_BranchTypeId_FK == TypeWarehouseId) &&
                    (ConvenioId == null
                    || (ConvenioId == 0 && x.Cat_Cre_ConvenioId_FK == null)
                    || (ConvenioId > 0 && x.Cat_Cre_ConvenioId_FK == ConvenioId)
                    ) &&
                    (SocioId == null
                    || (SocioId == 0 && x.Cre_SocioId_FK == null)
                    || (SocioId > 0 && x.Cre_SocioId_FK == SocioId)
                    ) &&
                    (TemplateCreditoId == null
                    || (TemplateCreditoId == 0 && x.Cre_TemplateCredito_FK == null)
                    || (TemplateCreditoId > 0 && x.Cre_TemplateCredito_FK == TemplateCreditoId)
                    )

                )
                .OrderBy(x => x.Code)
                .AsNoTracking()
                .ToList()
                .Select(x => new RWarehouseVM(x));

            return Warehouses;
        }

        public IEnumerable<RCirculoCreditoClientsVM> ReportCirculoCreditoClients()
        {

            var Creditos = _CreCreditoRepository.FindBy(X=>X.CalifiCirculoCredito != null &&
            (X.Estatus == EstatusCredito.ActivoEnTiempo|| 
            X.Estatus == EstatusCredito.ActivoRetraso || 
            X.Estatus == EstatusCredito.Fraude ||
            X.Estatus == EstatusCredito.TerminadoFraude||
            X.Estatus == EstatusCredito.TerminadoCorrecto||
            X.Estatus == EstatusCredito.Cancelado||
            X.Estatus == EstatusCredito.TerminadoCastigado))
                .OrderBy(x => x.Id)
                .AsNoTracking()
                .ToList()
                .Select(x => new RCirculoCreditoClientsVM(x));

            return Creditos;
        }
        public IEnumerable<FRInvoicedRequestsVM> ReportInvoicedRequests(DateTime DateStart, DateTime DateEnd,int? SatTypeDocument, int? Origen)
        {
            var InvoicedRequests = _CreFacturacionSolicitudRepository
                .FindBy(x=> x.Estatus == CreFacturacionEstatus.Generado 
                && DbFunctions.TruncateTime(x.Created_Date) >= DateStart.Date 
                && DbFunctions.TruncateTime(x.Created_Date) <= DateEnd.Date
                && (SatTypeDocument == null || x.SAT_TypeDocumentId_FK == SatTypeDocument)
                && (Origen == null ||
                (Origen == 1 && x.CargaId_FK == null) ||
                (Origen == 2 && x.CargaId_FK != null)))
                .OrderByDescending(x => x.Created_Date)
                .AsNoTracking()
                .ToList()
                .Select(x => new FRInvoicedRequestsVM(x));

            return InvoicedRequests;
        }

        public FinancialPortfolioDashboardSummaryVM FinancialPortfolioDashboard(DateTime DateStartSale, DateTime DateEndSale,DateTime DateStartPayment, DateTime DateEndPayment)
        {


            var Creditos = _CreCreditoRepository
                .FindBy(x =>
                    DbFunctions.TruncateTime(x.FechaActivacionCredito) >= DateStartSale.Date &&
                    DbFunctions.TruncateTime(x.FechaActivacionCredito) <= DateEndSale.Date)
                .AsNoTracking()
                .Select(x => new FinancialPortfolioDashboardVM
                {
                    CapitalPagado = x.CapitalPagado,
                    TotalCredito = x.TotalCredito,
                    Amortizaciones = x.Amortizaciones
                        .Select(a => new FinancialPortfolioDashboardAmortizacionVM
                        {
                            Id = a.Id,
                            Idx = a.Idx,
                            FechaVencimientoOriginal = a.FechaVencimientoOriginal,
                            FechaVencim = a.FechaVencim,
                            MontoTotal = a.MontoTotal,
                            Capital = a.Capital,
                            Intereses = a.Intereses,
                            Activo = a.Activo,
                            FechaPago = a.FechaPago,
                            SaldoPendienteCapital = a.SaldoPendienteCapital,
                            SaldoPendienteIntereses = a.SaldoPendienteIntereses,
                            CreditoId_FK = a.CreditoId_FK,
                        })
                        .ToList()
                })
                .ToList();

            var AmortizacionesPorPeriodo = Creditos
                .SelectMany(x => x.Amortizaciones)
                .Where(x => x.FechaVencim.Date >= DateStartSale.Date && x.FechaVencim.Date <= DateEndPayment.Date)
                .ToList();

            var Amortizaciones = Creditos.SelectMany(x => x.Amortizaciones);

            decimal CapitalCreditosPeriodo = Creditos.Sum(x => x.CapitalPagado);
            int CantidadCreditos = Creditos.Count();
            
            decimal AmortizacionesPorPeriodoCapitalPendiente = AmortizacionesPorPeriodo.Sum(x=>x.SaldoPendienteCapital);
            decimal AmortizacionesPorPeriodoInteresesPendiente = AmortizacionesPorPeriodo.Sum(x => x.SaldoPendienteIntereses);

            decimal DeudaExigible = AmortizacionesPorPeriodoCapitalPendiente + AmortizacionesPorPeriodoInteresesPendiente;

            decimal AmortizacionCapital = Amortizaciones.Sum(x=>x.Capital);
            decimal AmortizacionCapitalPendiente = Amortizaciones.Sum(x => x.SaldoPendienteCapital);
            decimal AmortizacionlIntereses = Amortizaciones.Sum(x => x.Intereses);
            decimal AmortizacionlInteresesPendientes = Amortizaciones.Sum(x => x.SaldoPendienteIntereses);

            decimal PagosRecibidos = (AmortizacionCapital - AmortizacionCapitalPendiente) + (AmortizacionlIntereses - AmortizacionlInteresesPendientes);

            var AmortizacionesPorPeriodoVencidas = AmortizacionesPorPeriodo.Where(x => x.Activo && x.FechaVencim.Date < DateEndPayment.Date);

            decimal AmortizacionesPorPeriodoVencidasCapitalPendiente = AmortizacionesPorPeriodoVencidas.Sum(x=>x.SaldoPendienteCapital);
            decimal AmortizacionesPorPeriodoVencidasInteresesPendiente = AmortizacionesPorPeriodoVencidas.Sum(x => x.SaldoPendienteIntereses);

            decimal PagosVencidos = AmortizacionesPorPeriodoVencidasCapitalPendiente + AmortizacionesPorPeriodoVencidasInteresesPendiente;


            int DiasIncobrable = int.Parse(_CreParametrosRepository.GetSingle(x => x.Categoria == "ParametrosGenerales" && x.Nombre == "DiasIncobrable").Valor);
            var AmortizacionesIncobrables = AmortizacionesPorPeriodo
            .Where(x =>
                x.Activo &&
                x.FechaVencim.Date < DateEndPayment.Date &&
                (DateEndPayment.Date - x.FechaVencim.Date).Days > DiasIncobrable
            )
            .ToList();

            decimal TotalIncobrable = AmortizacionesIncobrables
            .Sum(x => x.SaldoPendienteCapital + x.SaldoPendienteIntereses);


            return new FinancialPortfolioDashboardSummaryVM(CapitalCreditosPeriodo, CantidadCreditos,DeudaExigible, AmortizacionesPorPeriodoInteresesPendiente,
                PagosRecibidos, (AmortizacionlIntereses - AmortizacionlInteresesPendientes), PagosVencidos,TotalIncobrable);

        }
        #endregion

        #region Privates
        private string FormatearFecha(DateTime Fecha)
        {
            CultureInfo culturaMX = new CultureInfo("es-MX");
            string FechaFormateada = Fecha.ToString("yyyy-MM-dd", culturaMX);
            FechaFormateada = FechaFormateada.Replace(".", "");
            return FechaFormateada;
        }
        private string EstatusAmortizacion(bool Estatus)
        {
            if (Estatus)
                return "Pendiente";

            return "Pagada";
        }
        private string FormatearEstatusCredito(EstatusCredito estatus)
        {
            var EstatusString = Regex.Replace(estatus.ToString() ?? "", "([A-Z])", " $1").Trim();

            return EstatusString;
        }

        private string FormatearOrigenCredito(OrigenCredito? origen)
        {
            var OrigenString = Regex.Replace(origen.ToString() ?? "", "([A-Z])", "$1").Trim();

            return OrigenString;
        }


        private DataDeviceVM DataDeviceByCredit(CreCredito Credito)
        {
            string Marca = null;
            string Modelo = null;
            string IMEI = null;
            try
            {
                var device = Credito.Dispositivos.Where(x => x.Estatus != EstatusDispositivo.Inactivo)
                    .OrderByDescending(a => a.Created_Date)
                    .FirstOrDefault();


                if (device != null)
                {
                    Marca = device.CelMarca;
                    Modelo = device.CelModelo;
                    IMEI = device.IMEI1.Trim();
                    if (IMEI.Contains(','))
                    {
                        IMEI = IMEI.Split(',')[0].Trim();
                    }
                }

            }
            catch (Exception ex) { return null; }
            return new DataDeviceVM { Marca = Marca, Modelo = Modelo, IMEI = IMEI };
        }
        #endregion

        #region Class
        public class DataDeviceVM
        {
            public string Marca { get; set; }
            public string Modelo { get; set; }
            public string IMEI { get; set; }
        }
        #endregion
        #region Enums
        public enum TipoMorosidad
        {
            Sucursal = 01,
            Vendedor = 02,
            Candado = 03,
            ModeloCelular = 04,
        }
        #endregion
    }

}
