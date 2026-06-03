
using ITNS.ERP.Data;
using ITNS.ERP.Model;
using ITNS.ERP.Services.Credit.Helpers;
using ITNS.ERP.Services.Credit.Info;
using ITNS.ERP.Services.Credit.ViewModels;
using ITNS.ERP.Services.Credit.Services;


using System;
using System.Linq;
using System.Threading.Tasks;
using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Data.Infrastructure;
using System.Transactions;

namespace ITNS.ERP.Services.Credit.Pago
{
    public interface IPagoServices
    {
        string GetError();
        bool RegistrarPago(int CreditoId, decimal MontoPago, int CanalPago, int? UserId = 1, DateTime? FechaPago = null);
        bool RegistrarPago(int CreditoId, decimal MontoPago, CanalPago CanalPago, int? UserId = 1, DateTime? FechaPago = null);
        int RegistrarPago(int CreditoId, decimal MontoPago, CanalPago CanalPago, int? UserId = 1);
        int RegistrarPagoManual(int CreditoId, decimal MontoPago, int CanalPago, int? UserId = 1, DateTime? FechaPago = null);
        int RegistrarPagoSTP(int CreditoId, decimal MontoPago, CanalPago CanalPago, int? UserId = 1, DateTime? FechaPago = null);

        Task<bool> RunSTPOperationPayments(ERPContext _Contxt, int CreditoId, decimal Monto);
        Task<bool> RunSTPOperationPayments(ERPContext _Context, int AmortizacionId, CanalPago CanalPago, decimal Monto);

    }

    public class PagoService : IPagoServices
    {
        #region Properties
        private readonly IEntityBaseRepository<CreCredito> _CreCreditoRepository;
        private readonly IEntityBaseRepository<CreDispositivo> _CreDispositivoRepository;
        private readonly IEntityBaseRepository<CrePagos> _CrePagosRepository;
        private readonly IEntityBaseRepository<CreAmortizacion> _CreAmortizacionRepository;
        private readonly IEntityBaseRepository<CrePagoAmortizacion> _CrePagoAmortizacionRepository;
        private readonly IEntityBaseRepository<CreBuroInternoCelular> _CreBuroInternoCelularRepository;
        private readonly IEntityBaseRepository<CreCliente> _CreClienteRepository;
        private readonly IEntityBaseRepository<CreBuroInternoPersona> _CreBuroInternoPersonaRepository;
        private readonly ICreditInfoService _CreditInfoService;
        private readonly IMultiCandadoService _MultiCandadoService;
        private readonly ICalificacionService _CalificacionService;
        private readonly ICreditInvoiceService _CreditInvoiceService;
        protected readonly IUnitOfWork _unitOfWork;
        #endregion

        #region Constructor
        public PagoService(
              IEntityBaseRepository<CreCredito> CreCreditoRepository
            , IEntityBaseRepository<CrePagos> CrePagosRepository
            , IEntityBaseRepository<CreDispositivo> CreDispositivoRepository
            , IEntityBaseRepository<CreAmortizacion> CreAmortizacionRepository
            , IEntityBaseRepository<CrePagoAmortizacion> CrePagoAmortizacionRepository
            , IEntityBaseRepository<CreBuroInternoCelular> CreBuroInternoCelularRepository
            , IEntityBaseRepository<CreCliente> CreClienteRepository
            , IEntityBaseRepository<CreBuroInternoPersona> CreBuroInternoPersonaRepository
            , ICreditInfoService CreditInfoService
            , IMultiCandadoService MultiCandadoService
            , ICalificacionService CalificacionService
            , ICreditInvoiceService CreditInvoiceService
            , IUnitOfWork unitOfWork)
        {
            _CreCreditoRepository = CreCreditoRepository;
            _CrePagosRepository = CrePagosRepository;
            _CreAmortizacionRepository = CreAmortizacionRepository;
            _CrePagoAmortizacionRepository = CrePagoAmortizacionRepository;
            _CreBuroInternoCelularRepository = CreBuroInternoCelularRepository;
            _CreClienteRepository = CreClienteRepository;
            _CreBuroInternoPersonaRepository = CreBuroInternoPersonaRepository;
            _CreditInfoService = CreditInfoService;
            _MultiCandadoService = MultiCandadoService;
            _CreDispositivoRepository = CreDispositivoRepository;
            _unitOfWork = unitOfWork;
            _CalificacionService = CalificacionService;
            _CreditInvoiceService = CreditInvoiceService;
        }
        #endregion

        private string _error { get; set; } = string.Empty;

        public string GetError()
        {
            return _error;
        }

        public bool RegistrarPago(int CreditoId, decimal MontoPago, int CanalPago, int? UserId = 1, DateTime? FechaPago = null)
        {
            return RegistrarPago(CreditoId, MontoPago, ((CanalPago)Enum.ToObject(typeof(CanalPago), CanalPago)), UserId, FechaPago);
        }

        public bool RegistrarPago(int CreditoId, decimal MontoPago, CanalPago CanalPago, int? UserId = 1, DateTime? FechaPago = null)
        {

            bool result = true;
            CreCredito Credito = null;
            int CreditoClienteId_FK = 0;
            int CurrentCompanyId_FK = 0;
            string CreditoClienteTelefono = string.Empty;
            EstatusCredito estatusCredito = EstatusCredito.ActivoEnTiempo;

            if (MontoPago <= 0) return false;

            using (TransactionScope scope = new TransactionScope(TransactionScopeOption.RequiresNew))
            {
                try
                {
                    Credito = _CreCreditoRepository.GetSingle(a => a.Id == CreditoId && a.Activo && (a.Estatus == EstatusCredito.ActivoEnTiempo || a.Estatus == EstatusCredito.ActivoRetraso));
                    if (Credito == null)
                        return false;

                    CurrentCompanyId_FK = Credito.CompanyId_FK;
                    CreditoClienteId_FK = Credito.ClienteId_FK;
                    CreditoClienteTelefono = Credito.Cliente.Telefono;

                    #region Pago

                    DateTime dt = FechaPago == null ? DateTime.Now : Convert.ToDateTime(FechaPago);

                    CrePagos TablaPago = new CrePagos();
                    TablaPago.CanalPago = (CanalPago)Enum.ToObject(typeof(Model.CanalPago), CanalPago);
                    TablaPago.Created_Date = DateTime.Now;
                    TablaPago.Created_User = UserId.Value;
                    TablaPago.CreditoId_FK = CreditoId;
                    TablaPago.FechaPago = dt;
                    TablaPago.MontoPago = MontoPago;

                    _CrePagosRepository.Add(TablaPago);
                    _unitOfWork.Commit();

                    decimal SaldoRemanente = MontoPago;
                    decimal AmortizacionSaldoPendienteCapital = 0;
                    decimal AmortizacionSaldoPendienteIntereses = 0;
                    CrePagoAmortizacion PagoAmortizacion;

                    int AmortizacionIdx = 0;
                    bool AmortizacionVencida = false;


                    var PrimeraAmortizacionPendiente = _CreAmortizacionRepository.All.Where(a => a.Activo && a.CreditoId_FK == CreditoId && (a.SaldoPendienteCapital > 0 || a.SaldoPendienteIntereses > 0)).OrderBy(a => a.FechaVencim).FirstOrDefault();
                    if (PrimeraAmortizacionPendiente != null)
                    {
                        AmortizacionIdx = Convert.ToInt32(PrimeraAmortizacionPendiente.Idx);
                        AmortizacionVencida = dt > PrimeraAmortizacionPendiente.FechaVencim;
                    }

                    while (SaldoRemanente > 0)
                    {
                        var amortizacion = _CreAmortizacionRepository.All.Where(a => a.Activo && a.CreditoId_FK == CreditoId && (a.SaldoPendienteCapital > 0 || a.SaldoPendienteIntereses > 0)).OrderBy(a => a.FechaVencim).FirstOrDefault();

                        if (amortizacion == null)
                        {
                            break;
                        }
                        else
                        {
                            AmortizacionSaldoPendienteCapital = amortizacion.SaldoPendienteCapital;
                            AmortizacionSaldoPendienteIntereses = amortizacion.SaldoPendienteIntereses;

                            decimal InteresPagado = 0;
                            decimal CapitalPagado = 0;
                            decimal CapitalAPagar = AmortizacionSaldoPendienteCapital;
                            decimal InteresAPagar = AmortizacionSaldoPendienteIntereses;

                            CreDatosPagoVM Pago;

                            //  Pago Interés

                            if (InteresAPagar > 0 && SaldoRemanente > 0)
                            {
                                if (SaldoRemanente >= InteresAPagar)
                                {
                                    InteresPagado = InteresAPagar;
                                }
                                else
                                {
                                    InteresPagado = SaldoRemanente;
                                }

                                Pago = new CreDatosPagoVM
                                {
                                    AmortizacionId = amortizacion.Id,
                                    FechaPago = dt,
                                    MontoPago = InteresPagado,
                                    CanalPago = (int)CanalPago,
                                    UserId = UserId.Value,
                                    TablaPagosId_FK = TablaPago.Id,
                                    CoberturaPago = 2 // Intereses                                    
                                };

                                PagoAmortizacion = new CrePagoAmortizacion();
                                PagoAmortizacion.AddCrePagoAmortizacion(Pago);
                                _CrePagoAmortizacionRepository.Add(PagoAmortizacion);

                                Credito.InteresPagado = Credito.InteresPagado + InteresPagado;
                                amortizacion.SaldoPendienteIntereses = amortizacion.SaldoPendienteIntereses - InteresPagado;
                                amortizacion.Modified_User = UserId;
                                amortizacion.Modified_Date = DateTime.Now;
                                amortizacion.FechaPago = DateTime.Now;

                                if (amortizacion.SaldoPendienteIntereses == 0 && amortizacion.SaldoPendienteCapital == 0)
                                {
                                    amortizacion.Activo = false;
                                    amortizacion.Modified_Date = DateTime.Now;
                                    amortizacion.Modified_User = UserId.Value;
                                }

                                _unitOfWork.Commit();

                                SaldoRemanente = (SaldoRemanente - InteresPagado);

                            }

                            //  Pago Capital

                            if (amortizacion.SaldoPendienteCapital > 0 && SaldoRemanente > 0)
                            {
                                if (SaldoRemanente > CapitalAPagar)
                                {
                                    CapitalPagado = CapitalAPagar;
                                }
                                else
                                {
                                    CapitalPagado = SaldoRemanente;
                                }
                                Pago = new CreDatosPagoVM
                                {
                                    AmortizacionId = amortizacion.Id,
                                    FechaPago = dt,
                                    MontoPago = CapitalPagado,
                                    CanalPago = (int)CanalPago,
                                    UserId = UserId.Value,
                                    TablaPagosId_FK = TablaPago.Id,
                                    CoberturaPago = 1 // Capital
                                };

                                PagoAmortizacion = new CrePagoAmortizacion();
                                PagoAmortizacion.AddCrePagoAmortizacion(Pago);
                                _CrePagoAmortizacionRepository.Add(PagoAmortizacion);

                                Credito.CapitalPagado = Credito.CapitalPagado + CapitalPagado;
                                Credito.Modified_Date = DateTime.Now;
                                Credito.Modified_User = UserId.Value;

                                amortizacion.SaldoPendienteCapital = amortizacion.SaldoPendienteCapital - CapitalPagado;
                                amortizacion.Modified_Date = DateTime.Now;
                                amortizacion.Modified_User = UserId.Value;
                                amortizacion.FechaPago = DateTime.Now;

                                if (amortizacion.SaldoPendienteIntereses == 0 && amortizacion.SaldoPendienteCapital == 0)
                                {
                                    amortizacion.Activo = false;
                                    amortizacion.Modified_Date = DateTime.Now;
                                    amortizacion.Modified_User = UserId.Value;
                                }

                                _unitOfWork.Commit();

                                SaldoRemanente = (SaldoRemanente - CapitalPagado);

                            }

                        }

                    }

                    // Actualizar capital pagado
                    if (SaldoRemanente > 0)
                    {
                        Credito.CapitalPagado = Credito.CapitalPagado + SaldoRemanente;
                        Credito.Modified_Date = DateTime.Now;
                        Credito.Modified_User = UserId.Value;
                        //_unitOfWork.Commit();

                    }

                    //  Actualizar fecha de última modificación
                    if (Credito.InteresPagado >= Credito.TotalIntereses && Credito.CapitalPagado >= Credito.TotalCapital)
                    {
                        Credito.Modified_Date = DateTime.Now;
                        Credito.Modified_User = UserId.Value;
                        //_unitOfWork.Commit();
                    }



                    #endregion

                    #region Reestructura

                    ReestructurarPagosV2(CreditoId, AmortizacionIdx, AmortizacionVencida, dt);

                    #endregion

                    #region Estatus

                    //  Actualizar estatus del crédito ? A tiempo / Con retraso
                    //  Se usa la siguiente amortización pendiente como referencia

                    var SiguienteAmortizacion = SiguienteAmortizacionPendiente(CreditoId);

                    if (SiguienteAmortizacion != null)
                    {
                        //  Establecer estatus A Tiempo / Con Retraso
                        if (DateTime.Now > SiguienteAmortizacion.FechaVencim)
                        {
                            Credito.Estatus = EstatusCredito.ActivoRetraso;
                        }
                        else
                        {
                            Credito.Estatus = EstatusCredito.ActivoEnTiempo;
                        }
                        _unitOfWork.Commit();
                    }
                    else
                    {
                        //  Si no hay siguiente amortización se considera que ya no hay pagos pendientes.
                        //  Establecer estatus utilizando como validación los montos de capital e interés pagados.
                        if (Credito.CapitalPagado >= Credito.TotalCapital && Credito.InteresPagado >= Credito.TotalIntereses)
                        {
                            Credito.Activo = false;
                            Credito.Estatus = EstatusCredito.TerminadoCorrecto;
                            Credito.Modified_Date = DateTime.Now;
                            Credito.Modified_User = UserId.Value;
                            _unitOfWork.Commit();
                        }
                        else
                        {
                            Utilities.LogError($"PagoService.RegistrarPago: El estatus del crédito {CreditoId} no pudo ser establecido.", UserId.Value, CurrentCompanyId_FK);
                        }
                    }

                    estatusCredito = Credito.Estatus;

                    #endregion

                    _unitOfWork.Commit();

                    scope.Complete();


                }
                catch (Exception ex) { _error = ex.Message; Utilities.LogError(ex, UserId.Value, CurrentCompanyId_FK); result = false; }


            }


            #region BloqueoLiberacion
            if (result)
            {
                BloqueoLiberacion(CreditoId, CreditoClienteId_FK, CreditoClienteTelefono, estatusCredito, UserId.Value);
                EvaluacionCredito(Credito.SocioId.Value, Credito.ConvenioId.Value, Credito.Id);
            }

            #endregion

            return result;

        }

        public int RegistrarPago(int CreditoId, decimal MontoPago, CanalPago CanalPago, int? UserId = 1)
        {

            int result = 0;
            CreCredito Credito = null;
            int CreditoClienteId_FK = 0;
            int CurrentCompanyId_FK = 0;
            string CreditoClienteTelefono = string.Empty;
            EstatusCredito estatusCredito = EstatusCredito.ActivoEnTiempo;

            if (MontoPago <= 0) return 0;

            using (TransactionScope scope = new TransactionScope(TransactionScopeOption.RequiresNew))
            {
                try
                {
                    Credito = _CreCreditoRepository.GetSingle(a => a.Id == CreditoId && a.Activo && (a.Estatus == EstatusCredito.ActivoEnTiempo || a.Estatus == EstatusCredito.ActivoRetraso));
                    if (Credito == null)
                        return 0;

                    CurrentCompanyId_FK = Credito.CompanyId_FK;
                    CreditoClienteId_FK = Credito.ClienteId_FK;
                    CreditoClienteTelefono = Credito.Cliente.Telefono;

                    #region Pago

                    DateTime dt = DateTime.Now;

                    CrePagos TablaPago = new CrePagos();
                    TablaPago.CanalPago = (CanalPago)Enum.ToObject(typeof(Model.CanalPago), CanalPago);
                    TablaPago.Created_Date = DateTime.Now;
                    TablaPago.Created_User = UserId.Value;
                    TablaPago.CreditoId_FK = CreditoId;
                    TablaPago.FechaPago = dt;
                    TablaPago.MontoPago = MontoPago;

                    _CrePagosRepository.Add(TablaPago);
                    _unitOfWork.Commit();

                    decimal SaldoRemanente = MontoPago;
                    decimal AmortizacionSaldoPendienteCapital = 0;
                    decimal AmortizacionSaldoPendienteIntereses = 0;
                    CrePagoAmortizacion PagoAmortizacion;

                    int AmortizacionIdx = 0;
                    bool AmortizacionVencida = false;


                    var PrimeraAmortizacionPendiente = _CreAmortizacionRepository.All.Where(a => a.Activo && a.CreditoId_FK == CreditoId && (a.SaldoPendienteCapital > 0 || a.SaldoPendienteIntereses > 0)).OrderBy(a => a.FechaVencim).FirstOrDefault();
                    if (PrimeraAmortizacionPendiente != null)
                    {
                        AmortizacionIdx = Convert.ToInt32(PrimeraAmortizacionPendiente.Idx);
                        AmortizacionVencida = dt > PrimeraAmortizacionPendiente.FechaVencim;
                    }

                    while (SaldoRemanente > 0)
                    {
                        var amortizacion = _CreAmortizacionRepository.All.Where(a => a.Activo && a.CreditoId_FK == CreditoId && (a.SaldoPendienteCapital > 0 || a.SaldoPendienteIntereses > 0)).OrderBy(a => a.FechaVencim).FirstOrDefault();

                        if (amortizacion == null)
                        {
                            break;
                        }
                        else
                        {
                            AmortizacionSaldoPendienteCapital = amortizacion.SaldoPendienteCapital;
                            AmortizacionSaldoPendienteIntereses = amortizacion.SaldoPendienteIntereses;

                            decimal InteresPagado = 0;
                            decimal CapitalPagado = 0;
                            decimal CapitalAPagar = AmortizacionSaldoPendienteCapital;
                            decimal InteresAPagar = AmortizacionSaldoPendienteIntereses;

                            CreDatosPagoVM Pago;

                            //  Pago Interés

                            if (InteresAPagar > 0 && SaldoRemanente > 0)
                            {
                                if (SaldoRemanente >= InteresAPagar)
                                {
                                    InteresPagado = InteresAPagar;
                                }
                                else
                                {
                                    InteresPagado = SaldoRemanente;
                                }

                                Pago = new CreDatosPagoVM
                                {
                                    AmortizacionId = amortizacion.Id,
                                    FechaPago = dt,
                                    MontoPago = InteresPagado,
                                    CanalPago = (int)CanalPago,
                                    UserId = UserId.Value,
                                    TablaPagosId_FK = TablaPago.Id,
                                    CoberturaPago = 2 // Intereses                                    
                                };

                                PagoAmortizacion = new CrePagoAmortizacion();
                                PagoAmortizacion.AddCrePagoAmortizacion(Pago);
                                _CrePagoAmortizacionRepository.Add(PagoAmortizacion);

                                Credito.InteresPagado = Credito.InteresPagado + InteresPagado;
                                amortizacion.SaldoPendienteIntereses = amortizacion.SaldoPendienteIntereses - InteresPagado;
                                amortizacion.Modified_User = UserId;
                                amortizacion.Modified_Date = DateTime.Now;
                                amortizacion.FechaPago = DateTime.Now;

                                if (amortizacion.SaldoPendienteIntereses == 0 && amortizacion.SaldoPendienteCapital == 0)
                                {
                                    amortizacion.Activo = false;
                                    amortizacion.Modified_Date = DateTime.Now;
                                    amortizacion.Modified_User = UserId.Value;
                                }

                                _unitOfWork.Commit();

                                SaldoRemanente = (SaldoRemanente - InteresPagado);

                            }

                            //  Pago Capital

                            if (amortizacion.SaldoPendienteCapital > 0 && SaldoRemanente > 0)
                            {
                                if (SaldoRemanente > CapitalAPagar)
                                {
                                    CapitalPagado = CapitalAPagar;
                                }
                                else
                                {
                                    CapitalPagado = SaldoRemanente;
                                }
                                Pago = new CreDatosPagoVM
                                {
                                    AmortizacionId = amortizacion.Id,
                                    FechaPago = dt,
                                    MontoPago = CapitalPagado,
                                    CanalPago = (int)CanalPago,
                                    UserId = UserId.Value,
                                    TablaPagosId_FK = TablaPago.Id,
                                    CoberturaPago = 1 // Capital
                                };

                                PagoAmortizacion = new CrePagoAmortizacion();
                                PagoAmortizacion.AddCrePagoAmortizacion(Pago);
                                _CrePagoAmortizacionRepository.Add(PagoAmortizacion);

                                Credito.CapitalPagado = Credito.CapitalPagado + CapitalPagado;
                                Credito.Modified_Date = DateTime.Now;
                                Credito.Modified_User = UserId.Value;

                                amortizacion.SaldoPendienteCapital = amortizacion.SaldoPendienteCapital - CapitalPagado;
                                amortizacion.Modified_Date = DateTime.Now;
                                amortizacion.Modified_User = UserId.Value;
                                amortizacion.FechaPago = DateTime.Now;

                                if (amortizacion.SaldoPendienteIntereses == 0 && amortizacion.SaldoPendienteCapital == 0)
                                {
                                    amortizacion.Activo = false;
                                    amortizacion.Modified_Date = DateTime.Now;
                                    amortizacion.Modified_User = UserId.Value;
                                }

                                _unitOfWork.Commit();

                                SaldoRemanente = (SaldoRemanente - CapitalPagado);

                            }

                        }

                    }

                    // Actualizar capital pagado
                    if (SaldoRemanente > 0)
                    {
                        Credito.CapitalPagado = Credito.CapitalPagado + SaldoRemanente;
                        Credito.Modified_Date = DateTime.Now;
                        Credito.Modified_User = UserId.Value;
                        //_unitOfWork.Commit();

                    }

                    //  Actualizar fecha de última modificación
                    if (Credito.InteresPagado >= Credito.TotalIntereses && Credito.CapitalPagado >= Credito.TotalCapital)
                    {
                        Credito.Modified_Date = DateTime.Now;
                        Credito.Modified_User = UserId.Value;
                        //_unitOfWork.Commit();
                    }



                    #endregion

                    #region Reestructura

                    ReestructurarPagosV2(CreditoId, AmortizacionIdx, AmortizacionVencida, dt);

                    #endregion

                    #region Estatus

                    //  Actualizar estatus del crédito ? A tiempo / Con retraso
                    //  Se usa la siguiente amortización pendiente como referencia

                    var SiguienteAmortizacion = SiguienteAmortizacionPendiente(CreditoId);

                    if (SiguienteAmortizacion != null)
                    {
                        //  Establecer estatus A Tiempo / Con Retraso
                        if (DateTime.Now > SiguienteAmortizacion.FechaVencim)
                        {
                            Credito.Estatus = EstatusCredito.ActivoRetraso;
                        }
                        else
                        {
                            Credito.Estatus = EstatusCredito.ActivoEnTiempo;
                        }
                        _unitOfWork.Commit();
                    }
                    else
                    {
                        //  Si no hay siguiente amortización se considera que ya no hay pagos pendientes.
                        //  Establecer estatus utilizando como validación los montos de capital e interés pagados.
                        if (Credito.CapitalPagado >= Credito.TotalCapital && Credito.InteresPagado >= Credito.TotalIntereses)
                        {
                            Credito.Activo = false;
                            Credito.Estatus = EstatusCredito.TerminadoCorrecto;
                            Credito.Modified_Date = DateTime.Now;
                            Credito.Modified_User = UserId.Value;
                            _unitOfWork.Commit();
                        }
                        else
                        {
                            Utilities.LogError($"PagoService.RegistrarPago: El estatus del crédito {CreditoId} no pudo ser establecido.", UserId.Value, CurrentCompanyId_FK);
                        }
                    }

                    estatusCredito = Credito.Estatus;

                    #endregion

                    _unitOfWork.Commit();

                    scope.Complete();

                    result = TablaPago.Id;

                }
                catch (Exception ex) { _error = ex.Message; Utilities.LogError(ex, UserId.Value, CurrentCompanyId_FK); result = 0; }


            }


            #region BloqueoLiberacion
            if (result != 0)
            {
                BloqueoLiberacion(CreditoId, CreditoClienteId_FK, CreditoClienteTelefono, estatusCredito, UserId.Value);
                EvaluacionCredito(Credito.SocioId.Value, Credito.ConvenioId.Value, Credito.Id);
            }

            #endregion

            return result;

        }

        public int RegistrarPagoManual(int CreditoId, decimal MontoPago, int CanalPago, int? UserId = 1, DateTime? FechaPago = null)
        {

            int result = 0;
            CreCredito Credito = null;
            int CreditoClienteId_FK = 0;
            int CurrentCompanyId_FK = 0;
            string CreditoClienteTelefono = string.Empty;
            EstatusCredito estatusCredito = EstatusCredito.ActivoEnTiempo;

            if (MontoPago <= 0) return 0;

            using (TransactionScope scope = new TransactionScope(TransactionScopeOption.RequiresNew))
            {
                try
                {
                    Credito = _CreCreditoRepository.GetSingle(a => a.Id == CreditoId && a.Activo && (a.Estatus == EstatusCredito.ActivoEnTiempo || a.Estatus == EstatusCredito.ActivoRetraso));
                    if (Credito == null)
                        return 0;

                    CurrentCompanyId_FK = Credito.CompanyId_FK;
                    CreditoClienteId_FK = Credito.ClienteId_FK;
                    CreditoClienteTelefono = Credito.Cliente.Telefono;

                    #region Pago

                    DateTime dt = DateTime.Now;

                    CrePagos TablaPago = new CrePagos();
                    TablaPago.CanalPago = (CanalPago)Enum.ToObject(typeof(Model.CanalPago), CanalPago);
                    TablaPago.Created_Date = DateTime.Now;
                    TablaPago.Created_User = UserId.Value;
                    TablaPago.CreditoId_FK = CreditoId;
                    TablaPago.FechaPago = dt;
                    TablaPago.MontoPago = MontoPago;

                    _CrePagosRepository.Add(TablaPago);
                    _unitOfWork.Commit();

                    decimal SaldoRemanente = MontoPago;
                    decimal AmortizacionSaldoPendienteCapital = 0;
                    decimal AmortizacionSaldoPendienteIntereses = 0;
                    CrePagoAmortizacion PagoAmortizacion;

                    int AmortizacionIdx = 0;
                    bool AmortizacionVencida = false;


                    var PrimeraAmortizacionPendiente = _CreAmortizacionRepository.All.Where(a => a.Activo && a.CreditoId_FK == CreditoId && (a.SaldoPendienteCapital > 0 || a.SaldoPendienteIntereses > 0)).OrderBy(a => a.FechaVencim).FirstOrDefault();
                    if (PrimeraAmortizacionPendiente != null)
                    {
                        AmortizacionIdx = Convert.ToInt32(PrimeraAmortizacionPendiente.Idx);
                        AmortizacionVencida = dt > PrimeraAmortizacionPendiente.FechaVencim;
                    }

                    while (SaldoRemanente > 0)
                    {
                        var amortizacion = _CreAmortizacionRepository.All.Where(a => a.Activo && a.CreditoId_FK == CreditoId && (a.SaldoPendienteCapital > 0 || a.SaldoPendienteIntereses > 0)).OrderBy(a => a.FechaVencim).FirstOrDefault();

                        if (amortizacion == null)
                        {
                            break;
                        }
                        else
                        {
                            AmortizacionSaldoPendienteCapital = amortizacion.SaldoPendienteCapital;
                            AmortizacionSaldoPendienteIntereses = amortizacion.SaldoPendienteIntereses;

                            decimal InteresPagado = 0;
                            decimal CapitalPagado = 0;
                            decimal CapitalAPagar = AmortizacionSaldoPendienteCapital;
                            decimal InteresAPagar = AmortizacionSaldoPendienteIntereses;

                            CreDatosPagoVM Pago;

                            //  Pago Interés

                            if (InteresAPagar > 0 && SaldoRemanente > 0)
                            {
                                if (SaldoRemanente >= InteresAPagar)
                                {
                                    InteresPagado = InteresAPagar;
                                }
                                else
                                {
                                    InteresPagado = SaldoRemanente;
                                }

                                Pago = new CreDatosPagoVM
                                {
                                    AmortizacionId = amortizacion.Id,
                                    FechaPago = dt,
                                    MontoPago = InteresPagado,
                                    CanalPago = (int)CanalPago,
                                    UserId = UserId.Value,
                                    TablaPagosId_FK = TablaPago.Id,
                                    CoberturaPago = 2 // Intereses                                    
                                };

                                PagoAmortizacion = new CrePagoAmortizacion();
                                PagoAmortizacion.AddCrePagoAmortizacion(Pago);
                                _CrePagoAmortizacionRepository.Add(PagoAmortizacion);

                                Credito.InteresPagado = Credito.InteresPagado + InteresPagado;
                                amortizacion.SaldoPendienteIntereses = amortizacion.SaldoPendienteIntereses - InteresPagado;
                                amortizacion.Modified_User = UserId;
                                amortizacion.Modified_Date = DateTime.Now;
                                amortizacion.FechaPago = DateTime.Now;

                                if (amortizacion.SaldoPendienteIntereses == 0 && amortizacion.SaldoPendienteCapital == 0)
                                {
                                    amortizacion.Activo = false;
                                    amortizacion.Modified_Date = DateTime.Now;
                                    amortizacion.Modified_User = UserId.Value;
                                }

                                _unitOfWork.Commit();

                                SaldoRemanente = (SaldoRemanente - InteresPagado);

                            }

                            //  Pago Capital

                            if (amortizacion.SaldoPendienteCapital > 0 && SaldoRemanente > 0)
                            {
                                if (SaldoRemanente > CapitalAPagar)
                                {
                                    CapitalPagado = CapitalAPagar;
                                }
                                else
                                {
                                    CapitalPagado = SaldoRemanente;
                                }
                                Pago = new CreDatosPagoVM
                                {
                                    AmortizacionId = amortizacion.Id,
                                    FechaPago = dt,
                                    MontoPago = CapitalPagado,
                                    CanalPago = (int)CanalPago,
                                    UserId = UserId.Value,
                                    TablaPagosId_FK = TablaPago.Id,
                                    CoberturaPago = 1 // Capital
                                };

                                PagoAmortizacion = new CrePagoAmortizacion();
                                PagoAmortizacion.AddCrePagoAmortizacion(Pago);
                                _CrePagoAmortizacionRepository.Add(PagoAmortizacion);

                                Credito.CapitalPagado = Credito.CapitalPagado + CapitalPagado;
                                Credito.Modified_Date = DateTime.Now;
                                Credito.Modified_User = UserId.Value;

                                amortizacion.SaldoPendienteCapital = amortizacion.SaldoPendienteCapital - CapitalPagado;
                                amortizacion.Modified_Date = DateTime.Now;
                                amortizacion.Modified_User = UserId.Value;
                                amortizacion.FechaPago = DateTime.Now;

                                if (amortizacion.SaldoPendienteIntereses == 0 && amortizacion.SaldoPendienteCapital == 0)
                                {
                                    amortizacion.Activo = false;
                                    amortizacion.Modified_Date = DateTime.Now;
                                    amortizacion.Modified_User = UserId.Value;
                                }

                                _unitOfWork.Commit();

                                SaldoRemanente = (SaldoRemanente - CapitalPagado);

                            }

                        }

                    }

                    // Actualizar capital pagado
                    if (SaldoRemanente > 0)
                    {
                        Credito.CapitalPagado = Credito.CapitalPagado + SaldoRemanente;
                        Credito.Modified_Date = DateTime.Now;
                        Credito.Modified_User = UserId.Value;
                        //_unitOfWork.Commit();

                    }

                    //  Actualizar fecha de última modificación
                    if (Credito.InteresPagado >= Credito.TotalIntereses && Credito.CapitalPagado >= Credito.TotalCapital)
                    {
                        Credito.Modified_Date = DateTime.Now;
                        Credito.Modified_User = UserId.Value;
                        //_unitOfWork.Commit();
                    }



                    #endregion

                    #region Reestructura

                    ReestructurarPagosV2(CreditoId, AmortizacionIdx, AmortizacionVencida, dt);

                    #endregion

                    #region Estatus

                    //  Actualizar estatus del crédito ? A tiempo / Con retraso
                    //  Se usa la siguiente amortización pendiente como referencia

                    var SiguienteAmortizacion = SiguienteAmortizacionPendiente(CreditoId);

                    if (SiguienteAmortizacion != null)
                    {
                        //  Establecer estatus A Tiempo / Con Retraso
                        if (DateTime.Now > SiguienteAmortizacion.FechaVencim)
                        {
                            Credito.Estatus = EstatusCredito.ActivoRetraso;
                        }
                        else
                        {
                            Credito.Estatus = EstatusCredito.ActivoEnTiempo;
                        }
                        _unitOfWork.Commit();
                    }
                    else
                    {
                        //  Si no hay siguiente amortización se considera que ya no hay pagos pendientes.
                        //  Establecer estatus utilizando como validación los montos de capital e interés pagados.
                        if (Credito.CapitalPagado >= Credito.TotalCapital && Credito.InteresPagado >= Credito.TotalIntereses)
                        {
                            Credito.Activo = false;
                            Credito.Estatus = EstatusCredito.TerminadoCorrecto;
                            Credito.Modified_Date = DateTime.Now;
                            Credito.Modified_User = UserId.Value;
                            _unitOfWork.Commit();
                        }
                        else
                        {
                            Utilities.LogError($"PagoService.RegistrarPago: El estatus del crédito {CreditoId} no pudo ser establecido.", UserId.Value, CurrentCompanyId_FK);
                        }
                    }

                    estatusCredito = Credito.Estatus;

                    #endregion

                    _unitOfWork.Commit();

                    scope.Complete();

                    result = TablaPago.Id;

                }
                catch (Exception ex) { _error = ex.Message; Utilities.LogError(ex, UserId.Value, CurrentCompanyId_FK); result = 0; }


            }


            #region BloqueoLiberacion
            if (result != 0)
            {
                BloqueoLiberacion(CreditoId, CreditoClienteId_FK, CreditoClienteTelefono, estatusCredito, UserId.Value);
                EvaluacionCredito(Credito.SocioId.Value, Credito.ConvenioId.Value, Credito.Id);
            }

            #endregion

            return result;

        }

        public int RegistrarPagoSTP(int CreditoId, decimal MontoPago, CanalPago CanalPago, int? UserId = 1, DateTime? FechaPago = null)
        {
            int result = 0;
            int CreditoClienteId_FK = 0;
            int CurrentCompanyId_FK = 0;
            string CreditoClienteTelefono = string.Empty;

            if (MontoPago <= 0) return 0;


                try
                {
                    var Credito = _CreCreditoRepository.GetSingle(a => a.Id == CreditoId && a.Activo && (a.Estatus == EstatusCredito.ActivoEnTiempo || a.Estatus == EstatusCredito.ActivoRetraso));
                    if (Credito == null)
                        return 0;

                    CurrentCompanyId_FK = Credito.CompanyId_FK;
                    CreditoClienteId_FK = Credito.ClienteId_FK;
                    CreditoClienteTelefono = Credito.Cliente.Telefono;

                    #region Pago

                    DateTime dt = FechaPago == null ? DateTime.Now : Convert.ToDateTime(FechaPago);

                    CrePagos TablaPago = new CrePagos();
                    TablaPago.CanalPago = (CanalPago)Enum.ToObject(typeof(Model.CanalPago), CanalPago);
                    TablaPago.Created_Date = DateTime.Now;
                    TablaPago.Created_User = UserId.Value;
                    TablaPago.CreditoId_FK = CreditoId;
                    TablaPago.FechaPago = dt;
                    TablaPago.MontoPago = MontoPago;

                    _CrePagosRepository.Add(TablaPago);
                    _unitOfWork.Commit();

                    decimal SaldoRemanente = MontoPago;
                    decimal AmortizacionSaldoPendienteCapital = 0;
                    decimal AmortizacionSaldoPendienteIntereses = 0;
                    CrePagoAmortizacion PagoAmortizacion;

                    var PrimeraAmortizacionPendiente = _CreAmortizacionRepository.All.Where(a => a.Activo && a.CreditoId_FK == CreditoId && (a.SaldoPendienteCapital > 0 || a.SaldoPendienteIntereses > 0)).OrderBy(a => a.FechaVencim).FirstOrDefault();
                    if (PrimeraAmortizacionPendiente != null)
                    {
                        result = PrimeraAmortizacionPendiente.Id;
                    }


                    while (SaldoRemanente > 0)
                    {
                        var amortizacion = _CreAmortizacionRepository.All.Where(a => a.Activo && a.CreditoId_FK == CreditoId && (a.SaldoPendienteCapital > 0 || a.SaldoPendienteIntereses > 0)).OrderBy(a => a.FechaVencim).FirstOrDefault();

                        if (amortizacion == null)
                        {
                            break;
                        }
                        else
                        {
                            AmortizacionSaldoPendienteCapital = amortizacion.SaldoPendienteCapital;
                            AmortizacionSaldoPendienteIntereses = amortizacion.SaldoPendienteIntereses;

                            decimal InteresPagado = 0;
                            decimal CapitalPagado = 0;
                            decimal CapitalAPagar = AmortizacionSaldoPendienteCapital;
                            decimal InteresAPagar = AmortizacionSaldoPendienteIntereses;

                            CreDatosPagoVM Pago;

                            //  Pago Interés

                            if (InteresAPagar > 0 && SaldoRemanente > 0)
                            {
                                if (SaldoRemanente >= InteresAPagar)
                                {
                                    InteresPagado = InteresAPagar;
                                }
                                else
                                {
                                    InteresPagado = SaldoRemanente;
                                }

                                Pago = new CreDatosPagoVM
                                {
                                    AmortizacionId = amortizacion.Id,
                                    FechaPago = dt,
                                    MontoPago = InteresPagado,
                                    CanalPago = (int)CanalPago,
                                    UserId = UserId.Value,
                                    TablaPagosId_FK = TablaPago.Id,
                                    CoberturaPago = 2 // Intereses                                    
                                };

                                PagoAmortizacion = new CrePagoAmortizacion();
                                PagoAmortizacion.AddCrePagoAmortizacion(Pago);
                                _CrePagoAmortizacionRepository.Add(PagoAmortizacion);
                                _unitOfWork.Commit();

                                Credito.InteresPagado = Credito.InteresPagado + InteresPagado;
                                Credito.Modified_Date = DateTime.Now;
                                Credito.Modified_User = UserId.Value;
                                _unitOfWork.Commit();

                                amortizacion.SaldoPendienteIntereses = amortizacion.SaldoPendienteIntereses - InteresPagado;
                                amortizacion.Modified_User = UserId;
                                amortizacion.Modified_Date = DateTime.Now;
                                amortizacion.FechaPago = DateTime.Now;

                                if (amortizacion.SaldoPendienteIntereses == 0 && amortizacion.SaldoPendienteCapital == 0)
                                {
                                    amortizacion.Activo = false;
                                    amortizacion.Modified_Date = DateTime.Now;
                                    amortizacion.Modified_User = UserId.Value;
                                }
                                _unitOfWork.Commit();

                                SaldoRemanente = (SaldoRemanente - InteresPagado);

                            }

                            //  Pago Capital

                            if (amortizacion.SaldoPendienteCapital > 0 && SaldoRemanente > 0)
                            {
                                if (SaldoRemanente > CapitalAPagar)
                                {
                                    CapitalPagado = CapitalAPagar;
                                }
                                else
                                {
                                    CapitalPagado = SaldoRemanente;
                                }
                                Pago = new CreDatosPagoVM
                                {
                                    AmortizacionId = amortizacion.Id,
                                    FechaPago = dt,
                                    MontoPago = CapitalPagado,
                                    CanalPago = (int)CanalPago,
                                    UserId = UserId.Value,
                                    TablaPagosId_FK = TablaPago.Id,
                                    CoberturaPago = 1 // Capital
                                };

                                PagoAmortizacion = new CrePagoAmortizacion();
                                PagoAmortizacion.AddCrePagoAmortizacion(Pago);
                                _CrePagoAmortizacionRepository.Add(PagoAmortizacion);
                                _unitOfWork.Commit();

                                Credito.CapitalPagado = Credito.CapitalPagado + CapitalPagado;
                                Credito.Modified_Date = DateTime.Now;
                                Credito.Modified_User = UserId.Value;
                                _unitOfWork.Commit();

                                amortizacion.SaldoPendienteCapital = amortizacion.SaldoPendienteCapital - CapitalPagado;
                                amortizacion.Modified_Date = DateTime.Now;
                                amortizacion.Modified_User = UserId.Value;
                                amortizacion.FechaPago = DateTime.Now;

                                if (amortizacion.SaldoPendienteIntereses == 0 && amortizacion.SaldoPendienteCapital == 0)
                                {
                                    amortizacion.Activo = false;
                                    amortizacion.Modified_Date = DateTime.Now;
                                    amortizacion.Modified_User = UserId.Value;
                                }
                                _unitOfWork.Commit();

                                SaldoRemanente = (SaldoRemanente - CapitalPagado);

                            }

                        }

                    }

                    // Actualizar capital pagado
                    if (SaldoRemanente > 0)
                    {
                        Credito.CapitalPagado = Credito.CapitalPagado + SaldoRemanente;
                        Credito.Modified_Date = DateTime.Now;
                        Credito.Modified_User = UserId.Value;
                    }

                    //  Actualizar fecha de última modificación
                    if (Credito.InteresPagado >= Credito.TotalIntereses && Credito.CapitalPagado >= Credito.TotalCapital)
                    {
                        Credito.Modified_Date = DateTime.Now;
                        Credito.Modified_User = UserId.Value;
                    }

                    _unitOfWork.Commit();

                    #endregion

                }
                catch (Exception ex) { _error = ex.Message; Utilities.LogError(ex, UserId.Value, CurrentCompanyId_FK); result = 0; }


            return result;

        }

        public async Task<bool> RunSTPOperationPayments(ERPContext _Context, int AmortizacionId, decimal Monto)
        {
            bool result = true;
            CreCredito credito = null;
            int CurrentCompanyId_FK = 0;
            try
            {
                int CreditoId = 0;
                int AmortizacionIdx = 0;
                bool AmortizacionVencida = false;

                //  Amortización que invoca el proceso de reestructuración
                var amortizacionOrigen = _Context.CreAmortizacion.Where(a => a.Id == AmortizacionId).FirstOrDefault();

                if (amortizacionOrigen != null)
                {
                    CreditoId = amortizacionOrigen.CreditoId_FK;
                    AmortizacionIdx = Convert.ToInt32(amortizacionOrigen.Idx);
                    CurrentCompanyId_FK = amortizacionOrigen.Credito.CompanyId_FK;
                    DateTime dtFechaPago = Convert.ToDateTime(amortizacionOrigen.FechaPago);
                    AmortizacionVencida = amortizacionOrigen.FechaPago > amortizacionOrigen.FechaVencim;

                    if (AmortizacionVencida)
                    {
                        // Si amortización está pagada
                        if (amortizacionOrigen.Activo == false)
                        {
                            int idx = 0;
                            foreach (var am in _Context.CreAmortizacion.OrderBy(a => a.Idx).Where(a => a.CreditoId_FK == CreditoId && a.Idx > amortizacionOrigen.Idx).ToList())
                            {
                                idx++;
                                var dtNuevaFechaVencimiento = dtFechaPago.AddDays(7 * idx);
                                am.FechaVencim = dtNuevaFechaVencimiento;
                            }
                            _Context.SaveChanges();
                        }

                    }

                }
                credito = _Context.CreCredito.Where(a => a.Id == CreditoId).FirstOrDefault();
                if (credito != null)
                {

                    var SiguienteAmortizacion = _Context.CreAmortizacion.OrderBy(a => a.FechaVencim).Where(a => a.CreditoId_FK == CreditoId && a.Activo && (a.SaldoPendienteCapital > 0 || a.SaldoPendienteIntereses > 0)).FirstOrDefault();


                    if (SiguienteAmortizacion != null)
                    {
                        //  Establecer estatus A Tiempo / Con Retraso
                        if (DateTime.Now > SiguienteAmortizacion.FechaVencim)
                        {
                            credito.Estatus = EstatusCredito.ActivoRetraso;
                        }
                        else
                        {
                            credito.Estatus = EstatusCredito.ActivoEnTiempo;
                        }
                        credito.Modified_Date = DateTime.Now;
                        credito.Modified_User = 1;
                        _Context.SaveChanges();
                    }
                    else
                    {
                        //  Si no hay siguiente amortización se considera que ya no hay pagos pendientes.
                        //  Establecer estatus utilizando como validación los montos de capital e interés pagados.
                        if (credito.CapitalPagado >= credito.TotalCapital && credito.InteresPagado >= credito.TotalIntereses)
                        {
                            credito.Activo = false;
                            credito.Estatus = EstatusCredito.TerminadoCorrecto;
                            credito.Modified_Date = DateTime.Now;
                            credito.Modified_User = 1;
                            _Context.SaveChanges();
                        }
                        else
                        {
                            Utilities.LogError("PagoService.RegistrarPago: El estatus del crédito no pudo ser establecido.",1, 0);
                        }
                    }

                    var cliente = _Context.CreCliente.Where(a => a.Id == credito.ClienteId_FK).FirstOrDefault();
                    if (cliente != null)
                    {
                        string IMEI = string.Empty;
                        var device = _Context.CreDispositivo.Where(a => a.CreditoId_FK == CreditoId && a.Estatus != EstatusDispositivo.Inactivo).OrderByDescending(a => a.Created_Date).FirstOrDefault();
                        if (device != null)
                        {
                            IMEI = device.IMEI1.Trim();
                            if (IMEI.Contains(','))
                            {
                                IMEI = IMEI.Split(',')[0].Trim();
                            }
                            await BloqueoLiberacion(_Context, CreditoId, cliente.Id, cliente.Telefono, credito.Estatus, 1, IMEI);
                        }
                    }
                }

            }
            catch (Exception ex) { _error = ex.Message; Utilities.LogError(ex, 1, CurrentCompanyId_FK); result = false; }

            if (result)
            {
                EvaluacionCredito(credito.SocioId.Value, credito.ConvenioId.Value, credito.Id, _Context);
                RegistrarTransaccionDePago(credito.Id, credito.SA_POSId_FK.Value, CurrentCompanyId_FK, Monto, _Context);
            }

            return result;
        }

        public async Task<bool> RunSTPOperationPayments(ERPContext _Context, int AmortizacionId, CanalPago CanalPago, decimal Monto)
        {

            bool result = true;
            CreCredito credito = null;
            int CurrentCompanyId_FK = 0;
            try
            {
                int CreditoId = 0;
                int AmortizacionIdx = 0;
                bool AmortizacionVencida = false;

                //  Amortización que invoca el proceso de reestructuración
                var amortizacionOrigen = _Context.CreAmortizacion.Where(a => a.Id == AmortizacionId).FirstOrDefault();

                if (amortizacionOrigen != null)
                {
                    CreditoId = amortizacionOrigen.CreditoId_FK;
                    AmortizacionIdx = Convert.ToInt32(amortizacionOrigen.Idx);
                    CurrentCompanyId_FK = amortizacionOrigen.Credito.CompanyId_FK;
                    DateTime dtFechaPago = Convert.ToDateTime(amortizacionOrigen.FechaPago);
                    AmortizacionVencida = amortizacionOrigen.FechaPago > amortizacionOrigen.FechaVencim;

                    if (AmortizacionVencida)
                    {
                        // Si amortización está pagada
                        if (amortizacionOrigen.Activo == false)
                        {
                            int idx = 0;
                            foreach (var am in _Context.CreAmortizacion.OrderBy(a => a.Idx).Where(a => a.CreditoId_FK == CreditoId && a.Idx > amortizacionOrigen.Idx).ToList())
                            {
                                idx++;
                                var dtNuevaFechaVencimiento = dtFechaPago.AddDays(7 * idx);
                                am.FechaVencim = dtNuevaFechaVencimiento;
                            }
                            _Context.SaveChanges();
                        }

                    }

                }
                credito = _Context.CreCredito.Where(a => a.Id == CreditoId).FirstOrDefault();
                if (credito != null)
                {

                    var SiguienteAmortizacion = _Context.CreAmortizacion.OrderBy(a => a.FechaVencim).Where(a => a.CreditoId_FK == CreditoId && a.Activo && (a.SaldoPendienteCapital > 0 || a.SaldoPendienteIntereses > 0)).FirstOrDefault();


                    if (SiguienteAmortizacion != null)
                    {
                        //  Establecer estatus A Tiempo / Con Retraso
                        if (DateTime.Now > SiguienteAmortizacion.FechaVencim)
                        {
                            credito.Estatus = EstatusCredito.ActivoRetraso;
                        }
                        else
                        {
                            credito.Estatus = EstatusCredito.ActivoEnTiempo;
                        }
                        credito.Modified_Date = DateTime.Now;
                        credito.Modified_User = 1;
                        _Context.SaveChanges();
                    }
                    else
                    {
                        //  Si no hay siguiente amortización se considera que ya no hay pagos pendientes.
                        //  Establecer estatus utilizando como validación los montos de capital e interés pagados.
                        if (credito.CapitalPagado >= credito.TotalCapital && credito.InteresPagado >= credito.TotalIntereses)
                        {
                            credito.Activo = false;
                            credito.Estatus = EstatusCredito.TerminadoCorrecto;
                            credito.Modified_Date = DateTime.Now;
                            credito.Modified_User = 1;
                            _Context.SaveChanges();
                        }
                        else
                        {
                            Utilities.LogError("PagoService.RegistrarPago: El estatus del crédito no pudo ser establecido.", 1, 0);
                        }
                    }

                    var cliente = _Context.CreCliente.Where(a => a.Id == credito.ClienteId_FK).FirstOrDefault();
                    if (cliente != null)
                    {
                        string IMEI = string.Empty;
                        var device = _Context.CreDispositivo.Where(a => a.CreditoId_FK == CreditoId && a.Estatus != EstatusDispositivo.Inactivo).OrderByDescending(a => a.Created_Date).FirstOrDefault();
                        if (device != null)
                        {
                            IMEI = device.IMEI1.Trim();
                            if (IMEI.Contains(','))
                            {
                                IMEI = IMEI.Split(',')[0].Trim();
                            }
                            await BloqueoLiberacion(_Context, CreditoId, cliente.Id, cliente.Telefono, credito.Estatus, 1, IMEI);
                        }
                    }
                }

            }
            catch (Exception ex) { _error = ex.Message; Utilities.LogError(ex, 1, CurrentCompanyId_FK); result = false; }

            if (result)
            {
                EvaluacionCredito(credito.SocioId.Value, credito.ConvenioId.Value, credito.Id, _Context);
                RegistrarTransaccionDePago(credito.Id, credito.SA_POSId_FK.Value, CurrentCompanyId_FK, Monto, CanalPago, _Context);
            }

            return result;

        }

        private bool RegistrarTransaccionDePago(int CreditId_FK, int SA_POSId_FK, int CurrentCompanyId, decimal Monto)
        {
            bool result = true;
            try
            {
                var ServiceResponse = _CreditInvoiceService.GenerarTransaccionPagoPorSTP(CreditId_FK, SA_POSId_FK, Monto, 1, CurrentCompanyId);
                result = ServiceResponse.Success;
                if (!result)
                {
                    Utilities.LogError(ServiceResponse.Message, 1, CurrentCompanyId);
                }
            }
            catch (Exception ex) { _error = ex.Message; Utilities.LogError(ex, 1, CurrentCompanyId); result = false; }
            return result;
        }

        private bool RegistrarTransaccionDePago(int CreditId_FK, int SA_POSId_FK, int CurrentCompanyId, decimal Monto, ERPContext _Context)
        {
            bool result = true;
            try
            {
                var ServiceResponse = _CreditInvoiceService.GenerarTransaccionPagoPorSTP(_Context, CreditId_FK, SA_POSId_FK, Monto, 1, CurrentCompanyId);
                result = ServiceResponse.Success;
                if (!result)
                {
                    Utilities.LogError(ServiceResponse.Message, 1, CurrentCompanyId);
                }
            }
            catch (Exception ex) { _error = ex.Message; Utilities.LogError(ex, 1, CurrentCompanyId); result = false; }
            return result;
        }

        private bool RegistrarTransaccionDePago(int CreditId_FK, int SA_POSId_FK, int CurrentCompanyId, decimal Monto, CanalPago CanalPago)
        {
            bool result = true;
            try
            {
                var ServiceResponse = _CreditInvoiceService.GenerarTransaccionPagoPorSTP(CreditId_FK, SA_POSId_FK, Monto, 1, CurrentCompanyId, CanalPago);
                result = ServiceResponse.Success;
                if (!result)
                {
                    Utilities.LogError(ServiceResponse.Message, 1, CurrentCompanyId);
                }
            }
            catch (Exception ex) { _error = ex.Message; Utilities.LogError(ex, 1, CurrentCompanyId); result = false; }
            return result;
        }

        private bool RegistrarTransaccionDePago(int CreditId_FK, int SA_POSId_FK, int CurrentCompanyId, decimal Monto, CanalPago CanalPago, ERPContext _Context)
        {
            bool result = true;
            try
            {
                var ServiceResponse = _CreditInvoiceService.GenerarTransaccionPagoPorSTP(_Context, CreditId_FK, SA_POSId_FK, Monto, 1, CurrentCompanyId, CanalPago);
                result = ServiceResponse.Success;
                if (!result)
                {
                    Utilities.LogError(ServiceResponse.Message, 1, CurrentCompanyId);
                }
            }
            catch (Exception ex) { _error = ex.Message; Utilities.LogError(ex, 1, CurrentCompanyId); result = false; }
            return result;
        }

        private void EvaluacionCredito(int SocioId_FK, int ConvenidoId_FK, int CreditoId_FK)
        {
            try
            {
                _CalificacionService.EvaluateCredit(SocioId_FK, ConvenidoId_FK, CreditoId_FK);
            }
            catch { }

        }

        private void EvaluacionCredito(int SocioId_FK, int ConvenidoId_FK, int CreditoId_FK, ERPContext _Context)
        {
            try
            {
                _CalificacionService.EvaluateCredit(_Context, SocioId_FK, ConvenidoId_FK, CreditoId_FK);
            }
            catch { }

        }

        private void BloqueoLiberacion(int CreditoId, int CreditoClienteId_FK, string CreditoClienteTelefono, EstatusCredito CreditoEstatus, int UserId)
        {
            try
            {
                switch (CreditoEstatus)
                {
                    case EstatusCredito.ActivoEnTiempo:

                        _MultiCandadoService.Unlock(_CreditInfoService.IMEIByCredit(CreditoId), CreditoId);
                        liberaPersonaBuroInterno(TipoBloqueoPersona.Automatico, CreditoClienteId_FK, CreditoEstatus.ToString());
                        liberaCelBuroInterno(TipoBloqueoCelular.Automatico, CreditoClienteTelefono, CreditoEstatus.ToString());
                        break;

                    case EstatusCredito.TerminadoCorrecto:

                        _MultiCandadoService.Unlock(_CreditInfoService.IMEIByCredit(CreditoId), CreditoId);
                        _MultiCandadoService.Unenroll(_CreditInfoService.IMEIByCredit(CreditoId), CreditoId);
                        liberaPersonaBuroInterno(TipoBloqueoPersona.Automatico, CreditoClienteId_FK, CreditoEstatus.ToString());
                        liberaCelBuroInterno(TipoBloqueoCelular.Automatico, CreditoClienteTelefono, CreditoEstatus.ToString());
                        break;

                    case EstatusCredito.ActivoRetraso:

                        _MultiCandadoService.Lock(_CreditInfoService.IMEIByCredit(CreditoId), CreditoId);
                        IngesoPersonaBuroInterno(TipoBloqueoPersona.Automatico, CreditoClienteId_FK, CreditoEstatus.ToString());
                        IngesaCelBuroInterno(TipoBloqueoCelular.Automatico, CreditoClienteTelefono, CreditoEstatus.ToString());
                        break;
                }

            }
            catch (Exception ex) { Utilities.LogError(ex, UserId, 0); }

        }

        private async Task<bool> BloqueoLiberacion(ERPContext _Context, int CreditoId, int CreditoClienteId_FK, string CreditoClienteTelefono, EstatusCredito CreditoEstatus, int UserId, string IMEI)
        {
            try
            {
                switch (CreditoEstatus)
                {
                    case EstatusCredito.ActivoEnTiempo:

                        await _MultiCandadoService.Unlock(_Context, IMEI, CreditoId);
                        liberaPersonaBuroInterno(_Context, TipoBloqueoPersona.Automatico, CreditoClienteId_FK, CreditoEstatus.ToString());
                        liberaCelBuroInterno(TipoBloqueoCelular.Automatico, CreditoClienteTelefono, CreditoEstatus.ToString());
                        break;

                    case EstatusCredito.TerminadoCorrecto:

                        await _MultiCandadoService.Unlock(_Context, IMEI, CreditoId);
                        await _MultiCandadoService.Unenroll(_Context, IMEI, CreditoId);
                        liberaPersonaBuroInterno(_Context, TipoBloqueoPersona.Automatico, CreditoClienteId_FK, CreditoEstatus.ToString());
                        liberaCelBuroInterno(_Context, TipoBloqueoCelular.Automatico, CreditoClienteTelefono, CreditoEstatus.ToString());
                        break;

                    case EstatusCredito.ActivoRetraso:

                        await _MultiCandadoService.Lock(_Context, IMEI, CreditoId);
                        IngesoPersonaBuroInterno(_Context, TipoBloqueoPersona.Automatico, CreditoClienteId_FK, CreditoEstatus.ToString());
                        IngesaCelBuroInterno(_Context, TipoBloqueoCelular.Automatico, CreditoClienteTelefono, CreditoEstatus.ToString());
                        break;
                }

            }
            catch (Exception ex) { Utilities.LogError(ex, UserId, 0); }

            return true;
        }

        private CreAmortizacion SiguienteAmortizacionPendiente(int CreditoId)
        {
            return _CreditInfoService.SiguienteAmortizacionPendiente(CreditoId);

        }

        private void ReestructurarPagos(int CreditoId, int AmortizacionIdx, bool ConRetraso, DateTime dtFechaPago)
        {

            if (!ConRetraso) return;

            using (ERPContext _context = new ERPContext())
            {

                try
                {
                    //  Amortización que invoca el proceso de reestructuración
                    var amortizacionOrigen = _context.CreAmortizacion.Where(a => a.CreditoId_FK == CreditoId && a.Idx == AmortizacionIdx).FirstOrDefault();

                    if (amortizacionOrigen != null)
                    {
                        // Si amortización está pagada
                        if (amortizacionOrigen.Activo == false)
                        {
                            // Obtener siguiente amortización pendiente de pago
                            var amortizacion = _context.CreAmortizacion.OrderBy(a => a.Idx).Where(a => a.CreditoId_FK == CreditoId && a.Activo && a.Idx > AmortizacionIdx).FirstOrDefault();
                            if (amortizacion != null)
                            {
                                //Si esta siguiente amortización está vencida
                                if (dtFechaPago > amortizacion.FechaVencim)
                                {
                                    int idx = 1;
                                    // Reestructurar las fechas de vencimiento de esta amortización y de las amortizaciones restantes
                                    var dtNuevaFechaVencimiento = dtFechaPago.AddDays(7 * idx);
                                    amortizacion.FechaVencim = dtNuevaFechaVencimiento;
                                    foreach (var am in _context.CreAmortizacion.OrderBy(a => a.Idx).Where(a => a.CreditoId_FK == CreditoId && a.Idx > amortizacion.Idx))
                                    {
                                        idx++;
                                        dtNuevaFechaVencimiento = dtFechaPago.AddDays(7 * idx);
                                        am.FechaVencim = dtNuevaFechaVencimiento;
                                    }
                                }
                                _context.SaveChanges();
                            }
                        }
                    }

                }
                catch (Exception ex) { _error = ex.Message; Utilities.LogError(ex, 1, 0); }
            }
        }

        private void ReestructurarPagosV2(int CreditoId, int AmortizacionIdx, bool ConRetraso, DateTime dtFechaPago)
        {

            if (!ConRetraso) return;

            try
            {
                //  Amortización que invoca el proceso de reestructuración
                var amortizacionOrigen = _CreAmortizacionRepository.All.Where(a => a.CreditoId_FK == CreditoId && a.Idx == AmortizacionIdx).FirstOrDefault();

                if (amortizacionOrigen != null)
                {
                    // Si amortización está pagada
                    if (amortizacionOrigen.Activo == false)
                    {

                        int idx = 0;
                        foreach (var am in _CreAmortizacionRepository.All.OrderBy(a => a.Idx).Where(a => a.CreditoId_FK == CreditoId && a.Idx > amortizacionOrigen.Idx).ToList())
                        {
                            idx++;
                            var dtNuevaFechaVencimiento = dtFechaPago.AddDays(7 * idx);
                            am.FechaVencim = dtNuevaFechaVencimiento;
                        }
                        _unitOfWork.Commit();
                    }
                }

            }
            catch (Exception ex) { _error = ex.Message; Utilities.LogError(ex, 1, 0); }

        }

        #region BuroInterno

        private void IngesaCelBuroInterno(TipoBloqueoCelular tipoIngreso, string NumCelular, string causa)
        {
            try
            {
                if (_CreBuroInternoCelularRepository.All.Any(a => a.NumCelular == NumCelular
                && a.EstatusBuro == TipoEstatusBuroCelular.EnBuro))
                {
                    if (tipoIngreso == TipoBloqueoCelular.Administrativo)
                    {
                        var BuroCel = _CreBuroInternoCelularRepository.GetSingle(a => a.NumCelular == NumCelular
                    && a.EstatusBuro == TipoEstatusBuroCelular.EnBuro
                    && a.TipoBloqueo == TipoBloqueoCelular.Automatico);
                        if (BuroCel != null)
                        {
                            BuroCel.TipoBloqueo = TipoBloqueoCelular.Administrativo;
                            BuroCel.Modified_Date = DateTime.Now;
                            BuroCel.Modified_User = 1;
                            _unitOfWork.Commit();
                        }
                    }
                }
                else
                {
                    CreBuroInternoCelular celular = new CreBuroInternoCelular();
                    var cliente = _CreClienteRepository.GetSingle(a => a.Telefono == NumCelular);
                    if (cliente != null)
                    {
                        celular.NumCelular = NumCelular;
                        celular.ComentarioIngreso = causa;
                        celular.EstatusBuro = TipoEstatusBuroCelular.EnBuro;
                        celular.TipoBloqueo = tipoIngreso;
                        celular.IMEI1 = ""; //form["IMEI1"].ToString();
                        celular.IMEI2 = ""; //form["IMEI2"].ToString();
                        celular.Marca = ""; //form["Marca"].ToString();
                        celular.Modelo = ""; // form["Modelo"].ToString();
                        celular.Tipo = ""; // form["TipoCelular"].ToString();
                        celular.ClienteId_FK = cliente.Id;
                        celular.Cliente = cliente;
                        celular.Ingreso = DateTime.Now;
                        celular.UserIngreso = 1;
                        celular.Created_Date = DateTime.Now;
                        celular.Created_User = 1;
                        _CreBuroInternoCelularRepository.Add(celular);
                        _unitOfWork.Commit();
                    }
                }

            }
            catch (Exception ex) { _error = ex.Message; Utilities.LogError(ex, 1, 0); }

        }

        private void liberaCelBuroInterno(TipoBloqueoCelular tipoIngreso, string NumCelular, string causa)
        {
            try
            {
                bool Liberar = false;
                var B = _CreBuroInternoCelularRepository.GetSingle(s => s.NumCelular == NumCelular && s.EstatusBuro == TipoEstatusBuroCelular.EnBuro);

                if (B != null)
                {
                    if (tipoIngreso == TipoBloqueoCelular.Administrativo)
                    {
                        Liberar = true;
                    }
                    else if (tipoIngreso == TipoBloqueoCelular.Automatico && B.TipoBloqueo == TipoBloqueoCelular.Automatico)
                    {
                        Liberar = true;
                    }
                }

                if (Liberar)
                {
                    B.UserLiberacion = 1;
                    B.EstatusBuro = TipoEstatusBuroCelular.Liberado;
                    B.ComentarioLiberacion = causa;
                    B.Liberacion = DateTime.Now;
                }

                _unitOfWork.Commit();

            }
            catch (Exception ex) { _error = ex.Message; Utilities.LogError(ex, 1, 0); }

        }

        private void IngesoPersonaBuroInterno(TipoBloqueoPersona tipoIngreso, int IdCliente, string causa)
        {
            try
            {
                if (_CreBuroInternoPersonaRepository.All.Any(a => a.ClienteId_FK == IdCliente
                && a.EstatusBuro == TipoEstatusBuroPersona.EnBuro))
                {
                    if (tipoIngreso == TipoBloqueoPersona.Administrativo)
                    {
                        var BuroCel = _CreBuroInternoPersonaRepository.GetSingle(a => a.ClienteId_FK == IdCliente
                    && a.EstatusBuro == TipoEstatusBuroPersona.EnBuro
                    && a.TipoBloqueo == TipoBloqueoPersona.Automatico);
                        if (BuroCel != null)
                        {
                            BuroCel.TipoBloqueo = TipoBloqueoPersona.Administrativo;
                            BuroCel.Modified_Date = DateTime.Now;
                            BuroCel.Modified_User = 1;
                            _unitOfWork.Commit();
                        }
                    }
                }
                else
                {
                    CreBuroInternoPersona celular = new CreBuroInternoPersona();
                    var cliente = _CreClienteRepository.GetSingle(a => a.Id == IdCliente);
                    if (cliente != null)
                    {
                        celular.ComentarioIngreso = causa;
                        celular.EstatusBuro = TipoEstatusBuroPersona.EnBuro;
                        celular.TipoBloqueo = tipoIngreso;
                        celular.ClienteId_FK = cliente.Id;
                        celular.Cliente = cliente;
                        celular.Ingreso = DateTime.Now;
                        celular.UserIngreso = 1;
                        celular.Created_Date = DateTime.Now;
                        celular.Created_User = 1;
                        _CreBuroInternoPersonaRepository.Add(celular);
                        _unitOfWork.Commit();
                    }
                }

            }
            catch (Exception ex) { _error = ex.Message; Utilities.LogError(ex, 1, 0); }
        }

        private void liberaPersonaBuroInterno(TipoBloqueoPersona tipoIngreso, int IdCliente, string causa)
        {

            try
            {
                bool Liberar = false;
                var B = _CreBuroInternoPersonaRepository.GetSingle(s => s.ClienteId_FK == IdCliente && s.EstatusBuro == TipoEstatusBuroPersona.EnBuro);

                if (B != null)
                {
                    if (tipoIngreso == TipoBloqueoPersona.Administrativo)
                    {
                        Liberar = true;
                    }
                    else if (tipoIngreso == TipoBloqueoPersona.Automatico && B.TipoBloqueo == TipoBloqueoPersona.Automatico)
                    {
                        Liberar = true;
                    }
                }

                if (Liberar)
                {
                    B.UserLiberacion = 1;
                    B.EstatusBuro = TipoEstatusBuroPersona.Liberado;
                    B.ComentarioLiberacion = causa;
                    B.Liberacion = DateTime.Now;
                }

                _unitOfWork.Commit();

            }
            catch (Exception ex) { _error = ex.Message; Utilities.LogError(ex, 1, 0); }

        }

        private void MarcarDispositivoComoActivo(int CreditoId)
        {
            var dispositivo = _CreDispositivoRepository.All.Where(a=>a.CreditoId_FK == CreditoId).OrderByDescending(a=>a.Created_Date).FirstOrDefault();
            if (dispositivo != null)
            {
                if (dispositivo.Estatus != EstatusDispositivo.BloqueadoAdmin)
                {
                    dispositivo.Estatus = EstatusDispositivo.Activo;
                    _unitOfWork.Commit();
                }
            }
        }

        #endregion

        #region BuroInternoContext

        private void IngesaCelBuroInterno(ERPContext _Context, TipoBloqueoCelular tipoIngreso, string NumCelular, string causa)
        {
            try
            {
                if (_Context.CreBuroInternoCelular.Any(a => a.NumCelular == NumCelular
                && a.EstatusBuro == TipoEstatusBuroCelular.EnBuro))
                {
                    if (tipoIngreso == TipoBloqueoCelular.Administrativo)
                    {
                        var BuroCel = _Context.CreBuroInternoCelular.Where(a => a.NumCelular == NumCelular
                    && a.EstatusBuro == TipoEstatusBuroCelular.EnBuro
                    && a.TipoBloqueo == TipoBloqueoCelular.Automatico).FirstOrDefault();
                        if (BuroCel != null)
                        {
                            BuroCel.TipoBloqueo = TipoBloqueoCelular.Administrativo;
                            BuroCel.Modified_Date = DateTime.Now;
                            BuroCel.Modified_User = 1;
                            _Context.SaveChanges();
                        }
                    }
                }
                else
                {
                    CreBuroInternoCelular celular = new CreBuroInternoCelular();
                    var cliente = _Context.CreCliente.Where(a => a.Telefono == NumCelular).FirstOrDefault();
                    if (cliente != null)
                    {
                        celular.NumCelular = NumCelular;
                        celular.ComentarioIngreso = causa;
                        celular.EstatusBuro = TipoEstatusBuroCelular.EnBuro;
                        celular.TipoBloqueo = tipoIngreso;
                        celular.IMEI1 = ""; //form["IMEI1"].ToString();
                        celular.IMEI2 = ""; //form["IMEI2"].ToString();
                        celular.Marca = ""; //form["Marca"].ToString();
                        celular.Modelo = ""; // form["Modelo"].ToString();
                        celular.Tipo = ""; // form["TipoCelular"].ToString();
                        celular.ClienteId_FK = cliente.Id;
                        celular.Cliente = cliente;
                        celular.Ingreso = DateTime.Now;
                        celular.UserIngreso = 1;
                        celular.Created_Date = DateTime.Now;
                        celular.Created_User = 1;
                        _Context.CreBuroInternoCelular.Add(celular);
                        _Context.SaveChanges();
                    }
                }

            }
            catch (Exception ex) { _error = ex.Message; Utilities.LogError(ex, 1, 0); }

        }

        private void liberaCelBuroInterno(ERPContext _Context, TipoBloqueoCelular tipoIngreso, string NumCelular, string causa)
        {
            try
            {
                bool Liberar = false;
                var B = _Context.CreBuroInternoCelular.Where(s => s.NumCelular == NumCelular && s.EstatusBuro == TipoEstatusBuroCelular.EnBuro).FirstOrDefault();

                if (B != null)
                {
                    if (tipoIngreso == TipoBloqueoCelular.Administrativo)
                    {
                        Liberar = true;
                    }
                    else if (tipoIngreso == TipoBloqueoCelular.Automatico && B.TipoBloqueo == TipoBloqueoCelular.Automatico)
                    {
                        Liberar = true;
                    }
                }

                if (Liberar)
                {
                    B.UserLiberacion = 1;
                    B.EstatusBuro = TipoEstatusBuroCelular.Liberado;
                    B.ComentarioLiberacion = causa;
                    B.Liberacion = DateTime.Now;
                    _Context.SaveChanges();
                }
            }
            catch (Exception ex) { _error = ex.Message; Utilities.LogError(ex, 1, 0); }

        }

        private void IngesoPersonaBuroInterno(ERPContext _Context, TipoBloqueoPersona tipoIngreso, int IdCliente, string causa)
        {
            try
            {
                if (_Context.CreBuroInternoPersona.Any(a => a.ClienteId_FK == IdCliente
                && a.EstatusBuro == TipoEstatusBuroPersona.EnBuro))
                {
                    if (tipoIngreso == TipoBloqueoPersona.Administrativo)
                    {
                        var BuroCel = _Context.CreBuroInternoPersona.Where(a => a.ClienteId_FK == IdCliente
                    && a.EstatusBuro == TipoEstatusBuroPersona.EnBuro
                    && a.TipoBloqueo == TipoBloqueoPersona.Automatico).FirstOrDefault();
                        if (BuroCel != null)
                        {
                            BuroCel.TipoBloqueo = TipoBloqueoPersona.Administrativo;
                            BuroCel.Modified_Date = DateTime.Now;
                            BuroCel.Modified_User = 1;
                            _Context.SaveChanges();
                        }
                    }
                }
                else
                {
                    CreBuroInternoPersona celular = new CreBuroInternoPersona();
                    var cliente = _Context.CreCliente.Where(a => a.Id == IdCliente).FirstOrDefault();
                    if (cliente != null)
                    {
                        celular.ComentarioIngreso = causa;
                        celular.EstatusBuro = TipoEstatusBuroPersona.EnBuro;
                        celular.TipoBloqueo = tipoIngreso;
                        celular.ClienteId_FK = cliente.Id;
                        celular.Cliente = cliente;
                        celular.Ingreso = DateTime.Now;
                        celular.UserIngreso = 1;
                        celular.Created_Date = DateTime.Now;
                        celular.Created_User = 1;
                        _Context.CreBuroInternoPersona.Add(celular);
                        _Context.SaveChanges();
                    }
                }

            }
            catch (Exception ex) { _error = ex.Message; Utilities.LogError(ex, 1, 0); }
        }

        private void liberaPersonaBuroInterno(ERPContext _Context, TipoBloqueoPersona tipoIngreso, int IdCliente, string causa)
        {

            try
            {
                bool Liberar = false;
                var B = _Context.CreBuroInternoPersona.Where(s => s.ClienteId_FK == IdCliente && s.EstatusBuro == TipoEstatusBuroPersona.EnBuro).FirstOrDefault();

                if (B != null)
                {
                    if (tipoIngreso == TipoBloqueoPersona.Administrativo)
                    {
                        Liberar = true;
                    }
                    else if (tipoIngreso == TipoBloqueoPersona.Automatico && B.TipoBloqueo == TipoBloqueoPersona.Automatico)
                    {
                        Liberar = true;
                    }
                }

                if (Liberar)
                {
                    B.UserLiberacion = 1;
                    B.EstatusBuro = TipoEstatusBuroPersona.Liberado;
                    B.ComentarioLiberacion = causa;
                    B.Liberacion = DateTime.Now;
                    _Context.SaveChanges();
                }

            }
            catch (Exception ex) { _error = ex.Message; Utilities.LogError(ex, 1, 0); }

        }

        #endregion

    }
}
