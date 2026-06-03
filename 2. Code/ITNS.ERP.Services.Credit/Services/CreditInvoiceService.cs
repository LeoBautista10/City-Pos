using ITNS.ERP.Data;
using ITNS.ERP.Data.Infrastructure;
using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Localization;
using ITNS.ERP.Model;
using ITNS.ERP.Model.Credit;
using ITNS.ERP.Services.Credit.Helpers;
using ITNS.ERP.Services.Credit.Info;
using ITNS.ERP.Services.Credit.Pago;
using ITNS.ERP.Services.Credit.ViewModels;
using ITNS.ERP.Services.Credit.ViewModels.CreditInvoice;
using ITNS.ERP.Services.Credit.ViewModels.Credito;
using ITNS.ERP.Services.Notification;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Data.Entity;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static ITNS.ERP.Services.Credit.Services.ConvenioComisionesService;

namespace ITNS.ERP.Services.Credit.Services
{
    public interface ICreditInvoiceService
    {
        ResponseServiceSuccessVM GenerarTransaccionSwapCT(int CreditoId_FK, int SA_POSId_FK, int CurrentUserId);
        ResponseServiceSuccessVM GenerarTransaccionDevolucionCTSinVentaAsociada(int CreditoId_FK, int CurrentUserId);
        ResponseServiceSuccessVM GenerarTransaccionDevolucionCTConVentaAsociada(int CreditoId_FK, int SA_POSId_FK, int CurrentUserId);
        ResponseServiceSuccessVM GenerarTransaccionCancelacionCTConVentaAsociada(int CreditoId_FK, int SA_POSId_FK, int CurrentUserId);
        ResponseServiceSuccessVM GenerarTransaccionCancelacionCTSinVentaAsociada(int CreditoId_FK, int CurrentUserId);
        ResponseServiceSuccessVM GenerarTransaccionPagoRecibidoEnSucursal(int CreditoId_FK, int SA_POSId_FK, int CurrentUserId);
        ResponseServiceSuccessVM GenerarTransaccionPagoRecibidoEnSucursal(int CreditoId_FK, int SA_POSId_FK, int CurrentUserId, int PagoId);
        ResponseServiceSuccessVM GenerarTransaccionPagoPorSTP(int CreditoId_FK, int SA_POSId_FK, decimal Monto, int CurrentUserId, int CurrentCompanyId_FK);
        ResponseServiceSuccessVM GenerarTransaccionPagoPorSTP(ERPContext _Context, int CreditoId_FK, int SA_POSId_FK, decimal Monto, int CurrentUserId, int CurrentCompanyId_FK);
        ResponseServiceSuccessVM GenerarTransaccionPagoPorSTP(int CreditoId_FK, int SA_POSId_FK, decimal Monto, int CurrentUserId, int CurrentCompanyId_FK, CanalPago CanalPago);
        ResponseServiceSuccessVM GenerarTransaccionPagoPorSTP(ERPContext _Context, int CreditoId_FK, int SA_POSId_FK, decimal Monto, int CurrentUserId, int CurrentCompanyId_FK, CanalPago CanalPago);
        ResponseServiceSuccessVM GenerarTransaccionPagoInicialCT(int CreditoId_FK, int SA_POSId_FK, int CurrentUserId);
        ResponseServiceSuccessVM GenerarTransaccionVentaCT(int CreditoId_FK, int CurrentUserId, bool UsarFechaActivacion = true);
        ResponseServiceSuccessVM GenerarTransaccionVentaCT(DateTime FechaInicial, DateTime FechaFinal, int CurrentUserId, bool UsarFechaActivacion = true);
        ResponseServiceSuccessVM GenerarSolicitudFacturaLesPago(int CargaId, int CurrentUserId);
        ResponseServiceSuccessVM ReprocesarSolicitudFacturaLesPago(List<int> ListaCargaDetalleId, int CurrentUserId);
        ResponseServiceSuccessVM GenerarSolicitudFacturaCT(int CreditoId, int CurrentUserId);
        ResponseServiceSuccessVM GenerarSolicitudFacturaCT(List<int> CreditosIds, int CurrentUserId);
        ResponseServiceSuccessVM GenerarCancelacionFacturaCT(List<int> TransaccionesIds, int CurrentUserId);
        ResponseServiceSuccessVM GenerarSolicitudFacturaPagoInicialCT(int CreditoId, int CurrentUserId);
        ResponseServiceSuccessVM ActualizarCanalPagoBanco(int CanalPagoId, int? BancoId_FK, int CurrentUserId);
        ResponseServiceSuccessVM EliminarCanalPagoBanco(int CanalPagoId);
        CreditInvoiceParams GetParamsFor(string InvoiceProcess);
        void ActualizarRegistros(List<string> UUIDs);
        void ActualizarRegistros();
        void ActualizarRegistro(int CargaDetalleId);
        List<string> FacturasGeneradas();
        ResponseServiceSuccessVM<List<DatosFacturaLesPago>> CFDIsLesPago(string NumeroPedido);
        ResponseServiceSuccessVM<List<CreCanalPagoBanco>> CanalPagoBanco(int Cat_CompanyId_FK);
        IEnumerable<GetAllInvoicesVM> GetInvoices(DateTime FechaIni, DateTime FechaFin, CreCompanyInvoice? Empresa = null, string CreditoId = null);
        IEnumerable<GetAllInvoicesVM> GetPaymentComplement(string UUIDRefFactura);
        GetAllInvoicesVM GetInvoice(CreCompanyInvoice Empresa, string CreditoId);
        IEnumerable<GetAllInvoicesVM> GetInvoiceAndPayments(CreCompanyInvoice Empresa, string CreditoId);
        ResponseServiceSuccessVM GenerarTransaccionPagoManual(int CreditoId_FK, int SA_POSId_FK, decimal Monto, CanalPago CanalPago, int CurrentUserId);
        ResponseServiceSuccessVM GenerarTransaccionPagoManual(int CreditoId_FK, int SA_POSId_FK, decimal Monto, CanalPago CanalPago, int CurrentUserId, int PagoId);
        ResponseServiceSuccessVM GenerarSolicitudFacturaPagoCT(DateTime FechaInicial, DateTime FechaFinal, int CurrentUserId, bool UsarFechaPagoOriginal = true);
        ResponseServiceSuccessVM GenerarSolicitudFacturaPagoCT(int PagoId, int CurrentUserId, bool UsarFechaPagoOriginal = true);
        ResponseServiceSuccessVM GenerarSolicitudFacturaVentaCT(DateTime FechaInicial, DateTime FechaFinal, int CurrentUserId, bool UsarFechaActivacion = true);
        ResponseServiceSuccessVM GenerarSolicitudVentaCT(int CreditoId, int CurrentUserId, bool UsarFechaActivacion = true);
        ResponseServiceSuccessVM GenerarTransaccionPagoCT(int CreditoId_FK, int CurrentUserId, bool UsarFechaPagoOriginal = true);
        ResponseServiceSuccessVM GenerarTransaccionPagoCT(DateTime FechaInicial, DateTime FechaFinal, int CurrentUserId, bool UsarFechaPagoOriginal = true);
        ResponseServiceSuccessVM GenerarTransaccionNotaCreditoCT(int CreditoId_FK, int CurrentWarehouseId, TipoOperacionConvenioComisiones TipoOperacion, int CurrentUserId);
    }

    public class CreditInvoiceService : ICreditInvoiceService
    {
        #region Properties
        protected readonly IUnitOfWork _unitOfWork;
        private readonly IEntityBaseRepository<Company> _CompanyRepository;
        private readonly IEntityBaseRepository<User> _UserRepository;
        private readonly IEntityBaseRepository<SA_POS> _SAP_POSRepository;
        private readonly IEntityBaseRepository<Article> _ArticleRepository;
        private readonly IEntityBaseRepository<CrePagos> _CrePagosRepository;
        private readonly IEntityBaseRepository<CreCredito> _CreCreditoRepository;
        private readonly IEntityBaseRepository<TypeInvoice> _TypeInvoiceRepository;
        private readonly IEntityBaseRepository<CreParametros> _CreParametrosRepository;
        private readonly IEntityBaseRepository<CreCanalPagoBanco> _CreCanalPagoBancoRepository;
        private readonly IEntityBaseRepository<CreLesPagoCarga> _CreLesPagoCargaRepository;
        private readonly IEntityBaseRepository<SAT_TypeDocument> _SAT_TypeDocumentRepository;
        private readonly IEntityBaseRepository<CreLesPagoCargaDetalle> _CreLesPagoCargaDetalleRepository;
        private readonly IEntityBaseRepository<CreFacturacionSolicitud> _CreFacturacionSolicitudRepository;
        private readonly IEntityBaseRepository<CreConvenioComisionTransacciones> _CreConvenioComisionTransaccionesRepository;

        #endregion

        #region Constructor

        public CreditInvoiceService(IUnitOfWork unitOfWork
            , IEntityBaseRepository<User> UserRepository
            , IEntityBaseRepository<Company> CompanyRepository
            , IEntityBaseRepository<SA_POS> SA_POSRepository
            , IEntityBaseRepository<Article> ArticleRepository
            , IEntityBaseRepository<CrePagos> CrePagosRepository
            , IEntityBaseRepository<CreCredito> CreCreditoRepository
            , IEntityBaseRepository<TypeInvoice> TypeInvoiceRepository
            , IEntityBaseRepository<CreParametros> CreParametrosRepository
            , IEntityBaseRepository<CreCanalPagoBanco> CreCanalPagoBancoRepository
            , IEntityBaseRepository<CreLesPagoCarga> CreLesPagoCargaRepository
            , IEntityBaseRepository<SAT_TypeDocument> SAT_TypeDocumentRepository
            , IEntityBaseRepository<CreLesPagoCargaDetalle> CreLesPagoCargaDetalleRepository
            , IEntityBaseRepository<CreFacturacionSolicitud> CreFacturacionSolicitudRepository
            , IEntityBaseRepository<CreConvenioComisionTransacciones> CreConvenioComisionTransaccionesRepository
            )
        {
            _unitOfWork = unitOfWork;
            //_BankRepository = BankRepository;
            _UserRepository = UserRepository;
            _SAP_POSRepository = SA_POSRepository;
            _ArticleRepository = ArticleRepository;
            _CrePagosRepository = CrePagosRepository;
            _CreCreditoRepository = CreCreditoRepository;
            _TypeInvoiceRepository = TypeInvoiceRepository;
            _CreParametrosRepository = CreParametrosRepository;
            _CreCanalPagoBancoRepository = CreCanalPagoBancoRepository;
            _CreLesPagoCargaRepository = CreLesPagoCargaRepository;
            _SAT_TypeDocumentRepository = SAT_TypeDocumentRepository;
            _CreLesPagoCargaDetalleRepository = CreLesPagoCargaDetalleRepository;
            _CreFacturacionSolicitudRepository = CreFacturacionSolicitudRepository;
            _CreConvenioComisionTransaccionesRepository = CreConvenioComisionTransaccionesRepository;

        }

        #endregion

        #region Actions

        public ResponseServiceSuccessVM GenerarTransaccionSwapCT(int CreditoId_FK, int SA_POSId_FK, int CurrentUserId)
        {
            ResponseServiceSuccessVM result = new ResponseServiceSuccessVM
            {
                Success = true
            };
            try
            {
                CreCredito credito = _CreCreditoRepository.GetSingle(a => a.Id == CreditoId_FK && a.SA_POSId_FK == null);
                if (credito != null)
                {
                    SA_POS VentaAsociada = _SAP_POSRepository.GetSingle(a => a.Id == credito.SA_POSId_FK.Value);
                    if (VentaAsociada != null)
                    {
                        DateTime dt = DateTime.Now;
                        DataDeviceVM dispositivo = DataDeviceByCredit(credito);
                        CreConvenioComisionTransacciones transaccion = new CreConvenioComisionTransacciones
                        {
                            Created_Date = dt,
                            Conciliado = false,
                            Created_User = CurrentUserId,
                            Cre_ConvenioId_FK = credito.ConvenioId.Value,
                            Cre_CreditoId_FK = credito.Id,
                            Cre_SocioId_FK = credito.SocioId.Value,
                            Descripcion = $"Swap de equipo {CreditoId_FK} con venta asociada. Folio POS {VentaAsociada.Folio}",
                            EntidadDestino = EntidadDestinoConvenioComisiones.Socio,
                            IMEI = dispositivo.IMEI,
                            Marca = dispositivo.Marca,
                            Modelo = dispositivo.Modelo,
                            Monto = credito.TotalCredito,
                            MontoOperado = credito.TotalCredito,
                            VendedorId_FK = credito.VendedorId_FK,
                            WarehouseId_FK = credito.WarehouseId_FK,
                            TipoEvento = TipoEventoConvenioComisiones.CreditoTotal,
                            TipoOperacion = TipoOperacionConvenioComisiones.DevolucionSwap,
                            TipoMonto = TipoMontoConvenioComisiones.Monto,
                            NombreVendedor = credito.Vendedor.FullName,
                            Semanalidades = credito.SemanasPlazo,
                            ProductoCredito = credito.DescripcionProducto
                        };
                        _CreConvenioComisionTransaccionesRepository.Add(transaccion);
                        _unitOfWork.Commit();

                    }
                }
            }
            catch (Exception ex) { result.Success = false; result.Message = ex.Message; Utilities.LogError(ex, CurrentUserId, 1); }

            return result;
        }
        public ResponseServiceSuccessVM GenerarTransaccionDevolucionCTSinVentaAsociada(int CreditoId_FK, int CurrentUserId)
        {
            ResponseServiceSuccessVM result = new ResponseServiceSuccessVM
            {
                Success = true
            };
            try
            {
                CreCredito credito = _CreCreditoRepository.GetSingle(a => a.Id == CreditoId_FK && a.SA_POSId_FK == null);
                if (credito != null)
                {
                    DateTime dt = DateTime.Now;
                    CreConvenioComisionTransacciones transaccion = new CreConvenioComisionTransacciones
                    {
                        Created_Date = dt,
                        Conciliado = false,
                        Created_User = CurrentUserId,
                        Cre_ConvenioId_FK = credito.ConvenioId.Value,
                        Cre_CreditoId_FK = credito.Id,
                        Cre_SocioId_FK = credito.SocioId.Value,
                        Descripcion = $"Devolución de crédito {CreditoId_FK} sin venta asociada. ",
                        EntidadDestino = EntidadDestinoConvenioComisiones.Socio,
                        //IMEI = dispositivo.IMEI,
                        //Marca = dispositivo.Marca,
                        //Modelo = dispositivo.Modelo,
                        Monto = credito.TotalCredito,
                        MontoOperado = credito.TotalCredito,
                        VendedorId_FK = credito.VendedorId_FK,
                        WarehouseId_FK = credito.WarehouseId_FK,
                        TipoEvento = TipoEventoConvenioComisiones.CreditoTotal,
                        TipoOperacion = TipoOperacionConvenioComisiones.DevolucionCreditoOtorgado,
                        TipoMonto = TipoMontoConvenioComisiones.Monto,
                        NombreVendedor = credito.Vendedor.FullName,
                        Semanalidades = credito.SemanasPlazo,
                        ProductoCredito = credito.DescripcionProducto
                    };
                    _CreConvenioComisionTransaccionesRepository.Add(transaccion);
                    _unitOfWork.Commit();
                }
            }
            catch (Exception ex) { result.Success = false; result.Message = ex.Message; Utilities.LogError(ex, CurrentUserId, 1); }


            return result;
        }
        public ResponseServiceSuccessVM GenerarTransaccionDevolucionCTConVentaAsociada(int CreditoId_FK, int SA_POSId_FK, int CurrentUserId)
        {
            ResponseServiceSuccessVM result = new ResponseServiceSuccessVM
            {
                Success = true
            };
            try
            {
                SA_POS VentaAsociada = _SAP_POSRepository.GetSingle(a => a.Id == SA_POSId_FK);
                CreCredito credito = _CreCreditoRepository.GetSingle(a => a.Id == CreditoId_FK && a.SA_POSId_FK == null);
                if (VentaAsociada != null && credito != null)
                {
                    DateTime dt = DateTime.Now;
                    DataDeviceVM dispositivo = DataDeviceByCredit(credito);
                    CreConvenioComisionTransacciones transaccion = new CreConvenioComisionTransacciones
                    {
                        Created_Date = dt,
                        Conciliado = false,
                        Created_User = CurrentUserId,
                        Cre_ConvenioId_FK = credito.ConvenioId.Value,
                        Cre_CreditoId_FK = credito.Id,
                        Cre_SocioId_FK = credito.SocioId.Value,
                        Descripcion = $"Devolución de crédito {CreditoId_FK} con venta asociada. Folio POS {VentaAsociada.Folio}",
                        EntidadDestino = EntidadDestinoConvenioComisiones.Socio,
                        IMEI = dispositivo.IMEI,
                        Marca = dispositivo.Marca,
                        Modelo = dispositivo.Modelo,
                        Monto = credito.TotalCredito,
                        MontoOperado = credito.TotalCredito,
                        VendedorId_FK = credito.VendedorId_FK,
                        WarehouseId_FK = credito.WarehouseId_FK,
                        TipoEvento = TipoEventoConvenioComisiones.CreditoTotal,
                        TipoOperacion = TipoOperacionConvenioComisiones.DevolucionDevolucion,
                        TipoMonto = TipoMontoConvenioComisiones.Monto,
                        NombreVendedor = credito.Vendedor.FullName,
                        Semanalidades = credito.SemanasPlazo,
                        ProductoCredito = credito.DescripcionProducto
                    };
                    _CreConvenioComisionTransaccionesRepository.Add(transaccion);
                    _unitOfWork.Commit();
                }
            }
            catch (Exception ex) { result.Success = false; result.Message = ex.Message; Utilities.LogError(ex, CurrentUserId, 1); }


            return result;
        }
        public ResponseServiceSuccessVM GenerarTransaccionCancelacionCTConVentaAsociada(int CreditoId_FK, int SA_POSId_FK, int CurrentUserId)
        {
            ResponseServiceSuccessVM result = new ResponseServiceSuccessVM
            {
                Success = true
            };
            try
            {
                SA_POS VentaAsociada = _SAP_POSRepository.GetSingle(a => a.Id == SA_POSId_FK);
                CreCredito credito = _CreCreditoRepository.GetSingle(a => a.Id == CreditoId_FK && a.SA_POSId_FK == null);
                if (VentaAsociada != null && credito != null)
                {
                    DateTime dt = DateTime.Now;
                    DataDeviceVM dispositivo = DataDeviceByCredit(credito);
                    CreConvenioComisionTransacciones transaccion = new CreConvenioComisionTransacciones
                    {
                        Created_Date = dt,
                        Conciliado = false,
                        Created_User = CurrentUserId,
                        Cre_ConvenioId_FK = credito.ConvenioId.Value,
                        Cre_CreditoId_FK = credito.Id,
                        Cre_SocioId_FK = credito.SocioId.Value,
                        Descripcion = $"Cancelación de crédito {CreditoId_FK} con venta asociada. Folio POS {VentaAsociada.Folio}",
                        EntidadDestino = EntidadDestinoConvenioComisiones.Socio,
                        IMEI = dispositivo.IMEI,
                        Marca = dispositivo.Marca,
                        Modelo = dispositivo.Modelo,
                        Monto = credito.TotalCredito,
                        MontoOperado = credito.TotalCredito,
                        VendedorId_FK = credito.VendedorId_FK,
                        WarehouseId_FK = credito.WarehouseId_FK,
                        TipoEvento = TipoEventoConvenioComisiones.CreditoTotal,
                        TipoOperacion = TipoOperacionConvenioComisiones.DevolucionCancelacion,
                        TipoMonto = TipoMontoConvenioComisiones.Monto,
                        NombreVendedor = credito.Vendedor.FullName,
                        Semanalidades = credito.SemanasPlazo,
                        ProductoCredito = credito.DescripcionProducto
                    };
                    _CreConvenioComisionTransaccionesRepository.Add(transaccion);
                    _unitOfWork.Commit();
                }
            }
            catch (Exception ex) { result.Success = false; result.Message = ex.Message; Utilities.LogError(ex, CurrentUserId, 1); }

            return result;
        }
        public ResponseServiceSuccessVM GenerarTransaccionCancelacionCTSinVentaAsociada(int CreditoId_FK, int CurrentUserId)
        {
            ResponseServiceSuccessVM result = new ResponseServiceSuccessVM
            {
                Success = true
            };
            try
            {
                CreCredito credito = _CreCreditoRepository.GetSingle(a => a.Id == CreditoId_FK && a.SA_POSId_FK == null);
                if (credito != null)
                {
                    DateTime dt = DateTime.Now;
                    CreConvenioComisionTransacciones transaccion = new CreConvenioComisionTransacciones
                    {
                        Created_Date = dt,
                        Conciliado = false,
                        Created_User = CurrentUserId,
                        Cre_ConvenioId_FK = credito.ConvenioId.Value,
                        Cre_CreditoId_FK = credito.Id,
                        Cre_SocioId_FK = credito.SocioId.Value,
                        Descripcion = $"Cancelación crédito sin venta",
                        EntidadDestino = EntidadDestinoConvenioComisiones.Socio,
                        //IMEI = dispositivo.IMEI,
                        //Marca = dispositivo.Marca,
                        //Modelo = dispositivo.Modelo,
                        Monto = credito.MontoPreAutorizado,
                        MontoOperado = credito.MontoPreAutorizado,
                        VendedorId_FK = credito.VendedorId_FK,
                        WarehouseId_FK = credito.WarehouseId_FK,
                        TipoEvento = TipoEventoConvenioComisiones.CreditoTotal,
                        TipoOperacion = TipoOperacionConvenioComisiones.DevolucionCancelacion,
                        TipoMonto = TipoMontoConvenioComisiones.Monto,
                        NombreVendedor = credito.Vendedor.FullName,
                        Semanalidades = credito.SemanasPlazo,
                        ProductoCredito = credito.DescripcionProducto
                    };
                    _CreConvenioComisionTransaccionesRepository.Add(transaccion);
                    _unitOfWork.Commit();
                }
            }
            catch (Exception ex) { result.Success = false; result.Message = ex.Message; Utilities.LogError(ex, CurrentUserId, 1); }

            return result;
        }
        public ResponseServiceSuccessVM GenerarTransaccionPagoRecibidoEnSucursal(int CreditoId_FK, int SA_POSId_FK, int CurrentUserId)
        {
            ResponseServiceSuccessVM result = new ResponseServiceSuccessVM
            {
                Success = true
            };
            try
            {
                SA_POS PagoSucursal = _SAP_POSRepository.GetSingle(a => a.Id == SA_POSId_FK);
                CreCredito credito = _CreCreditoRepository.GetSingle(a => a.Id == CreditoId_FK);
                if (PagoSucursal != null && credito != null)
                {
                    var CreatedUser = _UserRepository.GetSingle(a => a.Id == PagoSucursal.Created_User);

                    DateTime dt = DateTime.Now;
                    DataDeviceVM dispositivo = DataDeviceByCredit(credito);
                    CreConvenioComisionTransacciones transaccion = new CreConvenioComisionTransacciones
                    {
                        Created_Date = dt,
                        Conciliado = false,
                        Created_User = CurrentUserId,
                        Cre_ConvenioId_FK = credito.ConvenioId.Value,
                        Cre_CreditoId_FK = credito.Id,
                        Cre_SocioId_FK = credito.SocioId.Value,
                        Descripcion = $"Pago semanal {dispositivo.Marca} / {dispositivo.Modelo}",
                        EntidadDestino = EntidadDestinoConvenioComisiones.Socio,
                        IMEI = dispositivo.IMEI,
                        Marca = dispositivo.Marca,
                        Modelo = dispositivo.Modelo,
                        Monto = PagoSucursal.Total,
                        MontoOperado = PagoSucursal.Total,
                        VendedorId_FK = PagoSucursal.Created_User,
                        WarehouseId_FK = PagoSucursal.Warehouse.Id,
                        TipoEvento = TipoEventoConvenioComisiones.CreditoTotal,
                        TipoOperacion = TipoOperacionConvenioComisiones.RecepcionPagoSucursal,
                        TipoMonto = TipoMontoConvenioComisiones.Monto,
                        NombreVendedor = CreatedUser.FullName,
                        Semanalidades = credito.SemanasPlazo,
                        ProductoCredito = credito.DescripcionProducto,
                        CanalPago = CanalPago.POS
                    };
                    _CreConvenioComisionTransaccionesRepository.Add(transaccion);
                    _unitOfWork.Commit();
                }
            }
            catch (Exception ex) { result.Success = false; result.Message = ex.Message; Utilities.LogError(ex, CurrentUserId, 1); }

            return result;
        }
        public ResponseServiceSuccessVM GenerarTransaccionPagoRecibidoEnSucursal(int CreditoId_FK, int SA_POSId_FK, int CurrentUserId, int PagoId)
        {
            ResponseServiceSuccessVM result = new ResponseServiceSuccessVM
            {
                Success = true
            };
            try
            {
                SA_POS PagoSucursal = _SAP_POSRepository.GetSingle(a => a.Id == SA_POSId_FK);
                CreCredito credito = _CreCreditoRepository.GetSingle(a => a.Id == CreditoId_FK);
                if (PagoSucursal != null && credito != null)
                {
                    var CreatedUser = _UserRepository.GetSingle(a => a.Id == PagoSucursal.Created_User);

                    DateTime dt = DateTime.Now;
                    DataDeviceVM dispositivo = DataDeviceByCredit(credito);
                    CreConvenioComisionTransacciones transaccion = new CreConvenioComisionTransacciones
                    {
                        Created_Date = dt,
                        Conciliado = false,
                        Created_User = CurrentUserId,
                        Cre_ConvenioId_FK = credito.ConvenioId.Value,
                        Cre_CreditoId_FK = credito.Id,
                        Cre_SocioId_FK = credito.SocioId.Value,
                        Descripcion = $"Pago semanal {dispositivo.Marca} / {dispositivo.Modelo}",
                        EntidadDestino = EntidadDestinoConvenioComisiones.Socio,
                        IMEI = dispositivo.IMEI,
                        Marca = dispositivo.Marca,
                        Modelo = dispositivo.Modelo,
                        Monto = PagoSucursal.Total,
                        MontoOperado = PagoSucursal.Total,
                        VendedorId_FK = PagoSucursal.Created_User,
                        WarehouseId_FK = PagoSucursal.Warehouse.Id,
                        TipoEvento = TipoEventoConvenioComisiones.CreditoTotal,
                        TipoOperacion = TipoOperacionConvenioComisiones.RecepcionPagoSucursal,
                        TipoMonto = TipoMontoConvenioComisiones.Monto,
                        NombreVendedor = CreatedUser.FullName,
                        Semanalidades = credito.SemanasPlazo,
                        ProductoCredito = credito.DescripcionProducto,
                        CanalPago = CanalPago.POS,
                        PagoId = PagoId
                    };
                    _CreConvenioComisionTransaccionesRepository.Add(transaccion);
                    _unitOfWork.Commit();
                }
            }
            catch (Exception ex) { result.Success = false; result.Message = ex.Message; Utilities.LogError(ex, CurrentUserId, 1); }

            return result;
        }
        public ResponseServiceSuccessVM GenerarTransaccionPagoManual(int CreditoId_FK, int SA_POSId_FK, decimal Monto, CanalPago CanalPago, int CurrentUserId)
        {
            ResponseServiceSuccessVM result = new ResponseServiceSuccessVM
            {
                Success = true
            };
            try
            {
                SA_POS PagoSucursal = _SAP_POSRepository.GetSingle(a => a.Id == SA_POSId_FK);
                CreCredito credito = _CreCreditoRepository.GetSingle(a => a.Id == CreditoId_FK);
                if (PagoSucursal != null && credito != null)
                {
                    var CreatedUser = _UserRepository.GetSingle(a => a.Id == PagoSucursal.Created_User);

                    DateTime dt = DateTime.Now;
                    DataDeviceVM dispositivo = DataDeviceByCredit(credito);
                    CreConvenioComisionTransacciones transaccion = new CreConvenioComisionTransacciones
                    {
                        Created_Date = dt,
                        Conciliado = false,
                        Created_User = CurrentUserId,
                        Cre_ConvenioId_FK = credito.ConvenioId.Value,
                        Cre_CreditoId_FK = credito.Id,
                        Cre_SocioId_FK = credito.SocioId.Value,
                        Descripcion = $"Pago semanal {dispositivo.Marca} / {dispositivo.Modelo}",
                        EntidadDestino = EntidadDestinoConvenioComisiones.Socio,
                        IMEI = dispositivo.IMEI,
                        Marca = dispositivo.Marca,
                        Modelo = dispositivo.Modelo,
                        Monto = Monto,
                        MontoOperado = Monto,
                        VendedorId_FK = PagoSucursal.Created_User,
                        WarehouseId_FK = PagoSucursal.Warehouse.Id,
                        TipoEvento = TipoEventoConvenioComisiones.CreditoTotal,
                        TipoOperacion = TipoOperacionConvenioComisiones.RecepcionPagoSucursal,
                        TipoMonto = TipoMontoConvenioComisiones.Monto,
                        NombreVendedor = CreatedUser.FullName,
                        Semanalidades = credito.SemanasPlazo,
                        ProductoCredito = credito.DescripcionProducto,
                        CanalPago = CanalPago
                    };
                    _CreConvenioComisionTransaccionesRepository.Add(transaccion);
                    _unitOfWork.Commit();
                }
            }
            catch (Exception ex) { result.Success = false; result.Message = ex.Message; Utilities.LogError(ex, CurrentUserId, 1); }

            return result;
        }
        public ResponseServiceSuccessVM GenerarTransaccionPagoManual(int CreditoId_FK, int SA_POSId_FK, decimal Monto, CanalPago CanalPago, int CurrentUserId, int PagoId)
        {
            ResponseServiceSuccessVM result = new ResponseServiceSuccessVM
            {
                Success = true
            };
            try
            {
                SA_POS PagoSucursal = _SAP_POSRepository.GetSingle(a => a.Id == SA_POSId_FK);
                CreCredito credito = _CreCreditoRepository.GetSingle(a => a.Id == CreditoId_FK);
                if (PagoSucursal != null && credito != null)
                {
                    var CreatedUser = _UserRepository.GetSingle(a => a.Id == PagoSucursal.Created_User);

                    DateTime dt = DateTime.Now;
                    DataDeviceVM dispositivo = DataDeviceByCredit(credito);
                    CreConvenioComisionTransacciones transaccion = new CreConvenioComisionTransacciones
                    {
                        Created_Date = dt,
                        Conciliado = false,
                        Created_User = CurrentUserId,
                        Cre_ConvenioId_FK = credito.ConvenioId.Value,
                        Cre_CreditoId_FK = credito.Id,
                        Cre_SocioId_FK = credito.SocioId.Value,
                        Descripcion = $"Pago semanal {dispositivo.Marca} / {dispositivo.Modelo}",
                        EntidadDestino = EntidadDestinoConvenioComisiones.Socio,
                        IMEI = dispositivo.IMEI,
                        Marca = dispositivo.Marca,
                        Modelo = dispositivo.Modelo,
                        Monto = Monto,
                        MontoOperado = Monto,
                        VendedorId_FK = PagoSucursal.Created_User,
                        WarehouseId_FK = PagoSucursal.Warehouse.Id,
                        TipoEvento = TipoEventoConvenioComisiones.CreditoTotal,
                        TipoOperacion = TipoOperacionConvenioComisiones.RecepcionPagoSucursal,
                        TipoMonto = TipoMontoConvenioComisiones.Monto,
                        NombreVendedor = CreatedUser.FullName,
                        Semanalidades = credito.SemanasPlazo,
                        ProductoCredito = credito.DescripcionProducto,
                        CanalPago = CanalPago,
                        PagoId = PagoId
                    };
                    _CreConvenioComisionTransaccionesRepository.Add(transaccion);
                    _unitOfWork.Commit();
                }
            }
            catch (Exception ex) { result.Success = false; result.Message = ex.Message; Utilities.LogError(ex, CurrentUserId, 1); }

            return result;
        }
        public ResponseServiceSuccessVM GenerarTransaccionPagoPorSTP(int CreditoId_FK, int SA_POSId_FK, decimal Monto, int CurrentUserId, int CurrentCompanyId_FK)
        {
            ResponseServiceSuccessVM result = new ResponseServiceSuccessVM
            {
                Success = true
            };
            try
            {
                SA_POS PagoSucursal = _SAP_POSRepository.GetSingle(a => a.Id == SA_POSId_FK);
                CreCredito credito = _CreCreditoRepository.GetSingle(a => a.Id == CreditoId_FK);
                if (PagoSucursal != null && credito != null)
                {
                    var CreatedUser = _UserRepository.GetSingle(a => a.Id == PagoSucursal.Created_User);

                    DateTime dt = DateTime.Now;
                    DataDeviceVM dispositivo = DataDeviceByCredit(credito);
                    CreConvenioComisionTransacciones transaccion = new CreConvenioComisionTransacciones
                    {
                        Created_Date = dt,
                        Conciliado = false,
                        Created_User = CurrentUserId,
                        Cre_ConvenioId_FK = credito.ConvenioId.Value,
                        Cre_CreditoId_FK = credito.Id,
                        Cre_SocioId_FK = credito.SocioId.Value,
                        Descripcion = $"Pago semanal {dispositivo.Marca} / {dispositivo.Modelo}",
                        EntidadDestino = EntidadDestinoConvenioComisiones.Socio,
                        IMEI = dispositivo.IMEI,
                        Marca = dispositivo.Marca,
                        Modelo = dispositivo.Modelo,
                        Monto = Monto,
                        MontoOperado = Monto,
                        VendedorId_FK = PagoSucursal.Created_User,
                        WarehouseId_FK = PagoSucursal.Warehouse.Id,
                        TipoEvento = TipoEventoConvenioComisiones.CreditoTotal,
                        TipoOperacion = TipoOperacionConvenioComisiones.RecepcionPagoFinanciera,
                        TipoMonto = TipoMontoConvenioComisiones.Monto,
                        NombreVendedor = CreatedUser.FullName,
                        Semanalidades = credito.SemanasPlazo,
                        ProductoCredito = credito.DescripcionProducto,
                        CanalPago = VerifyPaymentChannel(credito.stpClabe),
                    };
                    _CreConvenioComisionTransaccionesRepository.Add(transaccion);
                    _unitOfWork.Commit();
                }
            }
            catch (Exception ex) { result.Success = false; result.Message = ex.Message; Utilities.LogError(ex, CurrentUserId, 1); }

            return result;
        }
        public ResponseServiceSuccessVM GenerarTransaccionPagoPorSTP(ERPContext _Context, int CreditoId_FK, int SA_POSId_FK, decimal Monto, int CurrentUserId, int CurrentCompanyId_FK)
        {
            ResponseServiceSuccessVM result = new ResponseServiceSuccessVM
            {
                Success = true
            };
            try
            {
                SA_POS PagoSucursal = _Context.SA_POS.FirstOrDefault(a => a.Id == SA_POSId_FK);
                CreCredito credito = _Context.CreCredito.FirstOrDefault(a => a.Id == CreditoId_FK);
                if (PagoSucursal != null && credito != null)
                {
                    var CreatedUser = _Context.User.FirstOrDefault(a => a.Id == PagoSucursal.Created_User);

                    DateTime dt = DateTime.Now;
                    DataDeviceVM dispositivo = DataDeviceByCredit(credito);
                    CreConvenioComisionTransacciones transaccion = new CreConvenioComisionTransacciones
                    {
                        Created_Date = dt,
                        Conciliado = false,
                        Created_User = CurrentUserId,
                        Cre_ConvenioId_FK = credito.ConvenioId.Value,
                        Cre_CreditoId_FK = credito.Id,
                        Cre_SocioId_FK = credito.SocioId.Value,
                        Descripcion = $"Pago semanal {dispositivo.Marca} / {dispositivo.Modelo}",
                        EntidadDestino = EntidadDestinoConvenioComisiones.Socio,
                        IMEI = dispositivo.IMEI,
                        Marca = dispositivo.Marca,
                        Modelo = dispositivo.Modelo,
                        Monto = Monto,
                        MontoOperado = Monto,
                        VendedorId_FK = PagoSucursal.Created_User,
                        WarehouseId_FK = PagoSucursal.Warehouse.Id,
                        TipoEvento = TipoEventoConvenioComisiones.CreditoTotal,
                        TipoOperacion = TipoOperacionConvenioComisiones.RecepcionPagoFinanciera,
                        TipoMonto = TipoMontoConvenioComisiones.Monto,
                        NombreVendedor = CreatedUser.FullName,
                        Semanalidades = credito.SemanasPlazo,
                        ProductoCredito = credito.DescripcionProducto,
                        CanalPago = VerifyPaymentChannel(credito.stpClabe),
                    };
                    _Context.Cre_ConvenioComisionTransacciones.Add(transaccion);
                    _Context.SaveChanges();
                }
            }
            catch (Exception ex) { result.Success = false; result.Message = ex.Message; Utilities.LogError(ex, CurrentUserId, 1); }

            return result;
        }
        public ResponseServiceSuccessVM GenerarTransaccionPagoPorSTP(int CreditoId_FK, int SA_POSId_FK, decimal Monto, int CurrentUserId, int CurrentCompanyId_FK, CanalPago CanalPago)
        {
            ResponseServiceSuccessVM result = new ResponseServiceSuccessVM
            {
                Success = true
            };
            try
            {
                SA_POS PagoSucursal = _SAP_POSRepository.GetSingle(a => a.Id == SA_POSId_FK);
                CreCredito credito = _CreCreditoRepository.GetSingle(a => a.Id == CreditoId_FK);
                if (PagoSucursal != null && credito != null)
                {
                    var CreatedUser = _UserRepository.GetSingle(a => a.Id == PagoSucursal.Created_User);

                    DateTime dt = DateTime.Now;
                    DataDeviceVM dispositivo = DataDeviceByCredit(credito);
                    CreConvenioComisionTransacciones transaccion = new CreConvenioComisionTransacciones
                    {
                        Created_Date = dt,
                        Conciliado = false,
                        Created_User = CurrentUserId,
                        Cre_ConvenioId_FK = credito.ConvenioId.Value,
                        Cre_CreditoId_FK = credito.Id,
                        Cre_SocioId_FK = credito.SocioId.Value,
                        Descripcion = $"Pago semanal {dispositivo.Marca} / {dispositivo.Modelo}",
                        EntidadDestino = EntidadDestinoConvenioComisiones.Socio,
                        IMEI = dispositivo.IMEI,
                        Marca = dispositivo.Marca,
                        Modelo = dispositivo.Modelo,
                        Monto = Monto,
                        MontoOperado = Monto,
                        VendedorId_FK = PagoSucursal.Created_User,
                        WarehouseId_FK = PagoSucursal.Warehouse.Id,
                        TipoEvento = TipoEventoConvenioComisiones.CreditoTotal,
                        TipoOperacion = TipoOperacionConvenioComisiones.RecepcionPagoFinanciera,
                        TipoMonto = TipoMontoConvenioComisiones.Monto,
                        NombreVendedor = CreatedUser.FullName,
                        Semanalidades = credito.SemanasPlazo,
                        ProductoCredito = credito.DescripcionProducto,
                        CanalPago = CanalPago,
                    };
                    _CreConvenioComisionTransaccionesRepository.Add(transaccion);
                    _unitOfWork.Commit();
                }
            }
            catch (Exception ex) { result.Success = false; result.Message = ex.Message; Utilities.LogError(ex, CurrentUserId, 1); }

            return result;
        }
        public ResponseServiceSuccessVM GenerarTransaccionPagoPorSTP(ERPContext _Context, int CreditoId_FK, int SA_POSId_FK, decimal Monto, int CurrentUserId, int CurrentCompanyId_FK, CanalPago CanalPago)
        {
            ResponseServiceSuccessVM result = new ResponseServiceSuccessVM
            {
                Success = true
            };
            try
            {
                SA_POS PagoSucursal =  _Context.SA_POS.FirstOrDefault(a => a.Id == SA_POSId_FK);
                CreCredito credito = _Context.CreCredito.FirstOrDefault(a => a.Id == CreditoId_FK);
                if (PagoSucursal != null && credito != null)
                {
                    var CreatedUser = _Context.User.FirstOrDefault(a => a.Id == PagoSucursal.Created_User);

                    DateTime dt = DateTime.Now;
                    DataDeviceVM dispositivo = DataDeviceByCredit(credito);
                    CreConvenioComisionTransacciones transaccion = new CreConvenioComisionTransacciones
                    {
                        Created_Date = dt,
                        Conciliado = false,
                        Created_User = CurrentUserId,
                        Cre_ConvenioId_FK = credito.ConvenioId.Value,
                        Cre_CreditoId_FK = credito.Id,
                        Cre_SocioId_FK = credito.SocioId.Value,
                        Descripcion = $"Pago semanal {dispositivo.Marca} / {dispositivo.Modelo}",
                        EntidadDestino = EntidadDestinoConvenioComisiones.Socio,
                        IMEI = dispositivo.IMEI,
                        Marca = dispositivo.Marca,
                        Modelo = dispositivo.Modelo,
                        Monto = Monto,
                        MontoOperado = Monto,
                        VendedorId_FK = PagoSucursal.Created_User,
                        WarehouseId_FK = PagoSucursal.Warehouse.Id,
                        TipoEvento = TipoEventoConvenioComisiones.CreditoTotal,
                        TipoOperacion = TipoOperacionConvenioComisiones.RecepcionPagoFinanciera,
                        TipoMonto = TipoMontoConvenioComisiones.Monto,
                        NombreVendedor = CreatedUser.FullName,
                        Semanalidades = credito.SemanasPlazo,
                        ProductoCredito = credito.DescripcionProducto,
                        CanalPago = CanalPago,
                    };
                    _Context.Cre_ConvenioComisionTransacciones.Add(transaccion);
                    _Context.SaveChanges();
                }
            }
            catch (Exception ex) { result.Success = false; result.Message = ex.Message; Utilities.LogError(ex, CurrentUserId, 1); }

            return result;
        }
        public ResponseServiceSuccessVM GenerarTransaccionPagoInicialCT(int CreditoId_FK, int SA_POSId_FK, int CurrentUserId)
        {
            ResponseServiceSuccessVM result = new ResponseServiceSuccessVM
            {
                Success = true
            };
            try
            {
                SA_POS PagoSucursal = _SAP_POSRepository.GetSingle(a => a.Id == SA_POSId_FK);
                CreCredito credito = _CreCreditoRepository.GetSingle(a => a.Id == CreditoId_FK);
                if (PagoSucursal != null && credito != null)
                {
                    var CreatedUser = _UserRepository.GetSingle(a => a.Id == PagoSucursal.Created_User);

                    DateTime dt = DateTime.Now;
                    DataDeviceVM dispositivo = DataDeviceByCredit(credito);
                    CreConvenioComisionTransacciones transaccion = new CreConvenioComisionTransacciones
                    {
                        Created_Date = dt,
                        Conciliado = false,
                        Created_User = CurrentUserId,
                        Cre_ConvenioId_FK = credito.ConvenioId.Value,
                        Cre_CreditoId_FK = credito.Id,
                        Cre_SocioId_FK = credito.SocioId.Value,
                        Descripcion = $"Pago inicial {dispositivo.Marca} / {dispositivo.Modelo}",
                        EntidadDestino = EntidadDestinoConvenioComisiones.Socio,
                        IMEI = dispositivo.IMEI,
                        Marca = dispositivo.Marca,
                        Modelo = dispositivo.Modelo,
                        Monto = credito.MontoPagoInicial.Value,
                        MontoOperado = credito.MontoPagoInicial.Value,
                        VendedorId_FK = PagoSucursal.Created_User,
                        WarehouseId_FK = PagoSucursal.Warehouse.Id,
                        TipoEvento = TipoEventoConvenioComisiones.CreditoTotal,
                        TipoOperacion = TipoOperacionConvenioComisiones.PagoDePagoInicial,
                        TipoMonto = TipoMontoConvenioComisiones.Monto,
                        NombreVendedor = CreatedUser.FullName,
                        Semanalidades = credito.SemanasPlazo,
                        ProductoCredito = credito.DescripcionProducto,
                        CanalPago = CanalPago.POS,
                    };
                    _CreConvenioComisionTransaccionesRepository.Add(transaccion);
                    _unitOfWork.Commit();
                }
            }
            catch (Exception ex) { result.Success = false; result.Message = ex.Message; Utilities.LogError(ex, CurrentUserId, 1); }

            return result;
        }
        public ResponseServiceSuccessVM GenerarTransaccionVentaCT(int CreditoId_FK, int CurrentUserId, bool UsarFechaActivacion = true)
        {
            ResponseServiceSuccessVM result = new ResponseServiceSuccessVM
            {
                Success = true
            };
            try
            {
                CreCredito credito = _CreCreditoRepository.All.AsNoTracking().Where(a => a.Id == CreditoId_FK).FirstOrDefault();
                if (credito != null)
                {
                    DateTime FechaCreacion = UsarFechaActivacion ? credito.FechaActivacionCredito.Value: DateTime.Now;
                    DataDeviceVM dispositivo = DataDeviceByCredit(credito);
                    CreConvenioComisionTransacciones transaccion = new CreConvenioComisionTransacciones
                    {
                        Created_Date = FechaCreacion,
                        Conciliado = false,
                        Created_User = CurrentUserId,
                        Cre_ConvenioId_FK = credito.ConvenioId.Value,
                        Cre_CreditoId_FK = credito.Id,
                        Cre_SocioId_FK = credito.SocioId.Value,
                        Descripcion = $"Venta {dispositivo.Marca} / {dispositivo.Modelo}",
                        EntidadDestino = EntidadDestinoConvenioComisiones.Socio,
                        IMEI = dispositivo.IMEI,
                        Marca = dispositivo.Marca,
                        Modelo = dispositivo.Modelo,
                        Monto = credito.TotalCredito,
                        MontoOperado = credito.TotalCredito,
                        VendedorId_FK = credito.VendedorId_FK,
                        WarehouseId_FK = credito.WarehouseId_FK,
                        TipoEvento = TipoEventoConvenioComisiones.CreditoTotal,
                        TipoOperacion = TipoOperacionConvenioComisiones.PorVentaEquipo,
                        TipoMonto = TipoMontoConvenioComisiones.Monto,
                        NombreVendedor = credito.Vendedor.FullName,
                        Semanalidades = credito.SemanasPlazo,
                        ProductoCredito = credito.DescripcionProducto
                    };
                    _CreConvenioComisionTransaccionesRepository.Add(transaccion);
                    _unitOfWork.Commit();
                }
            }
            catch (Exception ex) { result.Success = false; result.Message = ex.Message; Utilities.LogError(ex, CurrentUserId, 1); }

            return result;
        }
        public ResponseServiceSuccessVM GenerarTransaccionVentaCT(DateTime FechaInicial, DateTime FechaFinal, int CurrentUserId, bool UsarFechaActivacion = true)
        {
            ResponseServiceSuccessVM result = new ResponseServiceSuccessVM
            {
                Success = true,
                Message = string.Empty

            };
            try
            {
                DateTime dt = DateTime.Now;
                List<CreConvenioComisionTransacciones> transacciones = new List<CreConvenioComisionTransacciones>();

                List<int> Creditos = _CreCreditoRepository.All.AsNoTracking().Where(a => a.SA_POSId_FK != null && (a.FechaActivacionCredito >= FechaInicial && a.FechaActivacionCredito <= FechaFinal)).Select(a => a.Id).ToList();
                foreach (var credito in Creditos)
                {
                    var transaccion = _CreConvenioComisionTransaccionesRepository.All.AsNoTracking()
                        .Where(
                        a => a.Cre_CreditoId_FK == credito && a.TipoOperacion == TipoOperacionConvenioComisiones.PorVentaEquipo 
                        && a.TipoEvento == TipoEventoConvenioComisiones.CreditoTotal)
                        .FirstOrDefault();

                    if (transaccion == null)
                    {
                        var process = GenerarTransaccionVentaCT(credito, CurrentUserId, UsarFechaActivacion);
                        if (!process.Success)
                        {
                            result.Success = false;
                            result.Message += $"Error generando solicitud de factura para el crédito {credito} " + process.Message + " | ";
                        }

                    }

                }

            }
            catch (Exception ex) { result.Success = false; result.Message = ex.Message; Utilities.LogError(ex, CurrentUserId, 1); }

            return result;
        }
        public ResponseServiceSuccessVM GenerarTransaccionPagoCT(int PagoId_FK, int CurrentUserId, bool UsarFechaPagoOriginal = true)
        {
            ResponseServiceSuccessVM result = new ResponseServiceSuccessVM
            {
                Success = true
            };
            try
            {
                CrePagos Pago = _CrePagosRepository.All.AsNoTracking().Where(a => a.Id == PagoId_FK).FirstOrDefault();
                CreCredito credito = _CreCreditoRepository.All.AsNoTracking().Where(a => a.Id == Pago.CreditoId_FK).FirstOrDefault();
                if (Pago != null && credito != null)
                {
                    DataDeviceVM dispositivo = DataDeviceByCredit(credito);
                    DateTime FechaCreacion = UsarFechaPagoOriginal ? Pago.FechaPago : DateTime.Now;
                    User Vendedor = _UserRepository.All.AsNoTracking().Where(a => a.Id == Pago.Created_User).FirstOrDefault();
                    CreConvenioComisionTransacciones transaccion = new CreConvenioComisionTransacciones
                    {
                        Created_Date = FechaCreacion,
                        Conciliado = false,
                        Created_User = CurrentUserId,
                        Cre_ConvenioId_FK = credito.ConvenioId.Value,
                        Cre_CreditoId_FK = credito.Id,
                        Cre_SocioId_FK = credito.SocioId.Value,
                        Descripcion = $"Pago a crédito {credito.Id.ToString("D8")} / {dispositivo.Marca} / {dispositivo.Modelo}",
                        EntidadDestino = EntidadDestinoConvenioComisiones.Socio,
                        IMEI = dispositivo.IMEI,
                        Marca = dispositivo.Marca,
                        Modelo = dispositivo.Modelo,
                        Monto = Pago.MontoPago,
                        MontoOperado = Pago.MontoPago,
                        VendedorId_FK = Pago.Created_User,
                        WarehouseId_FK = Vendedor.WHS_WarehouseId_FK.Value,
                        TipoEvento = TipoEventoConvenioComisiones.CreditoTotal,
                        TipoOperacion = TipoOperacionConvenioComisiones.RecepcionPagoSucursal,
                        TipoMonto = TipoMontoConvenioComisiones.Monto,
                        NombreVendedor = Vendedor.FullName,
                        Semanalidades = credito.SemanasPlazo,
                        ProductoCredito = credito.DescripcionProducto,
                        CanalPago = CanalPago.POS,
                        PagoId = Pago.Id
                        
                    };
                    _CreConvenioComisionTransaccionesRepository.Add(transaccion);
                    _unitOfWork.Commit();
                } else
                {
                    result.Success = false;
                }
            }
            catch (Exception ex) { result.Success = false; result.Message = ex.Message; Utilities.LogError(ex, CurrentUserId, 1); }

            return result;
        }
        public ResponseServiceSuccessVM GenerarTransaccionPagoCT(DateTime FechaInicial, DateTime FechaFinal, int CurrentUserId, bool UsarFechaPagoOriginal = true)
        {
            ResponseServiceSuccessVM result = new ResponseServiceSuccessVM
            {
                Success = true,
                Message = string.Empty

            };
            try
            {
                DateTime dt = DateTime.Now;
                List<CreConvenioComisionTransacciones> transacciones = new List<CreConvenioComisionTransacciones>();

                var Pagos = _CrePagosRepository.All.AsNoTracking().Where(a => (a.FechaPago >= FechaInicial && a.FechaPago <= FechaFinal)).ToList();
                foreach (var pago in Pagos)
                {
                    var transaccion = _CreConvenioComisionTransaccionesRepository.All.AsNoTracking()
                        .Where(a => a.PagoId == pago.Id 
                        && a.TipoOperacion == TipoOperacionConvenioComisiones.RecepcionPagoSucursal 
                        && a.TipoEvento == TipoEventoConvenioComisiones.CreditoTotal)
                        .FirstOrDefault();
                    if (transaccion == null)
                    {
                        var process = GenerarTransaccionPagoCT(pago.Id, CurrentUserId, UsarFechaPagoOriginal);
                        if (!process.Success)
                        {
                            result.Success = false;
                            result.Message += $"Error generando solicitud de pago {pago.Id} al crédito {pago.CreditoId_FK.ToString("D8")} " + process.Message + " | ";
                        }
                    }

                }

            }
            catch (Exception ex) { result.Success = false; result.Message = ex.Message; Utilities.LogError(ex, CurrentUserId, 1); }

            return result;
        }
        public ResponseServiceSuccessVM GenerarSolicitudFacturaLesPago(int CargaId, int CurrentUserId)
        {
            ResponseServiceSuccessVM result = new ResponseServiceSuccessVM
            {
                Success = false
            };
            try
            {

                var Params = GetParamsFor("FacturacionLesPago");

                if (Params.Valid)
                {
                    int BankId_FK = Params.BankId_FK;
                    int ArticleId_FK = Params.ArticleId_FK;
                    int CustomerId_FK = Params.CustomerId_FK;
                    int WarehouseId_FK = Params.WarehouseId_FK;
                    int Cat_CompanyId_FK = Params.Cat_CompanyId_FK;
                    int TypeInvoiceId_FK = Params.TypeInvoiceId_FK;
                    string ArticleDescription = Params.ArticleDescription;
                    int SAT_TypeDocumentId_FK = Params.SAT_TypeDocumentId_FK;


                    var TypeInvoice = _TypeInvoiceRepository.All.AsNoTracking().ToList();
                    var SAT_TypeDocument = _SAT_TypeDocumentRepository.All.AsNoTracking().ToList();


                    CreLesPagoCarga creLesPagoCarga = _CreLesPagoCargaRepository.GetSingle(a => a.Id == CargaId);
                    switch (creLesPagoCarga.TipoOperacion)
                    {
                        case LesPagoTipoOperacion.Venta:
                            TypeInvoiceId_FK = TypeInvoice.FirstOrDefault(a => a.Code == "SE").Id;
                            SAT_TypeDocumentId_FK = SAT_TypeDocument.FirstOrDefault(a => a.Code == "I").Id;
                            break;
                        case LesPagoTipoOperacion.Pagos:
                            TypeInvoiceId_FK = TypeInvoice.FirstOrDefault(a => a.Code == "CP").Id;
                            SAT_TypeDocumentId_FK = SAT_TypeDocument.FirstOrDefault(a => a.Code == "P").Id;
                            break;
                    }

                    var Banco = _CreCanalPagoBancoRepository.All.AsNoTracking().Where(a => a.CanalPagoEnum == CanalPago.LesPago).FirstOrDefault();
                    if (Banco != null)
                        BankId_FK = Banco.BankId_FK;


                    List<CreFacturacionSolicitud> solicitudes = new List<CreFacturacionSolicitud>();
                    foreach (var carga in _CreLesPagoCargaDetalleRepository.All.AsNoTracking().Where(a => a.CreLesPagoCargaId_FK == CargaId))
                    {

                        DateTime dt = DateTime.Now;
                        CreFacturacionSolicitud solicitud = new CreFacturacionSolicitud();
                        solicitud.Created_Date = dt;
                        solicitud.Created_User = CurrentUserId;
                        solicitud.Estatus = CreFacturacionEstatus.Solicitado;
                        solicitud.Empresa = CreFacturacionEmpresa.SOSA;

                        solicitud.BankId_FK = BankId_FK;
                        solicitud.CustomerId_FK = CustomerId_FK;
                        solicitud.WarehouseId_FK = WarehouseId_FK;
                        solicitud.TypeInvoiceId_FK = TypeInvoiceId_FK;
                        solicitud.SAT_TypeDocumentId_FK = SAT_TypeDocumentId_FK;

                        decimal MontoAFacturar = 0;
                        var Observaciones = $"{carga.NombreCliente} / {carga.NumeroPedido} / {carga.Imei}";

                        switch (creLesPagoCarga.TipoOperacion)
                        {
                            case LesPagoTipoOperacion.Venta:
                                MontoAFacturar = carga.ImporteDeuda;
                                break;
                            case LesPagoTipoOperacion.Pagos:
                                MontoAFacturar = carga.MontoPagado;
                                break;
                        }

                        var SubTotalIVA = Utilities.CalculateInvoice(MontoAFacturar, 0.16m);

                        solicitud.Total = MontoAFacturar;
                        solicitud.IVA = SubTotalIVA.IVA;
                        solicitud.PorcentajeIVA = 0.16m;
                        solicitud.Subtotal = SubTotalIVA.Subtotal;
                        solicitud.Observaciones = Observaciones;
                        solicitud.CreditoId = carga.NumeroPedido;
                        solicitud.Cat_CompanyId_FK = Cat_CompanyId_FK;

                        solicitud.CargaId_FK = CargaId;
                        solicitud.SrcRef = carga.Id.ToString();

                        if (carga.LesPagoCarga.TipoOperacion == LesPagoTipoOperacion.Pagos)
                        {
                            solicitud.UUIDRefFactura = GetUUIDRef(carga.NumeroPedido);
                        }

                        CreFacturacionDetalleVenta detalle = new CreFacturacionDetalleVenta
                        {
                            Cantidad = 1,
                            Descripcion = Observaciones,
                            ValorUnitario = solicitud.Subtotal,
                            IVA = solicitud.IVA,
                            Importe = solicitud.Total,
                            CreFacturacionSolicitudId_FK = solicitud.Id,
                            Created_Date = dt,
                            Created_User = CurrentUserId,
                            ArticleId_FK = ArticleId_FK,
                        };
                        solicitud.DetalleVenta.Add(detalle);
                        solicitudes.Add(solicitud);
                    }
                    _CreFacturacionSolicitudRepository.AddRange(solicitudes);
                    _unitOfWork.Commit();

                    creLesPagoCarga.Estatus = LesPagoEstatus.SolicitudEnviada;
                    creLesPagoCarga.Modified_Date = DateTime.Now;
                    creLesPagoCarga.Modified_User = CurrentUserId;
                    _unitOfWork.Commit();

                    result.Success = true;

                } else
                {
                    result.Success = false; Utilities.LogError("Revisar parámetros de configuración para FacturacionLesPago.", CurrentUserId, 1);
                }


            }
            catch(Exception ex) { result.Success = false; Utilities.LogError(ex, CurrentUserId, 1); }

            return result;
        }
        public ResponseServiceSuccessVM ReprocesarSolicitudFacturaLesPago(List<int> ListaCargaDetalleId, int CurrentUserId)
        {
            List<int> procesados = new List<int>();

            ResponseServiceSuccessVM result = new ResponseServiceSuccessVM
            {
                Success = false,
            };
            try
            {

                foreach (int Id in ListaCargaDetalleId)
                {

                    string SrcRef = Id.ToString();

                    CreLesPagoCargaDetalle creLesPagoCargaDetalle = _CreLesPagoCargaDetalleRepository.GetSingle(a => a.Id == Id);

                    if (creLesPagoCargaDetalle == null)
                        continue;

                    if (creLesPagoCargaDetalle.PathFactura != "0")
                        continue;

                    var solicitud = _CreFacturacionSolicitudRepository.GetSingle(a => a.SrcRef == SrcRef);
                    if (solicitud != null)
                    {
                        solicitud.Modified_Date = DateTime.Now;
                        solicitud.Modified_User = CurrentUserId;
                        solicitud.Estatus = CreFacturacionEstatus.Solicitado;

                        creLesPagoCargaDetalle.Modified_Date = DateTime.Now;
                        creLesPagoCargaDetalle.Modified_User = CurrentUserId;
                        creLesPagoCargaDetalle.ResultadoProcesoFacturacion = null;
                    }

                    _CreFacturacionSolicitudRepository.Edit(solicitud);
                    _CreLesPagoCargaDetalleRepository.Edit(creLesPagoCargaDetalle);

                    _unitOfWork.Commit();

                    procesados.Add(Id);

                }



            }
            catch (Exception ex) { result.Success = false; Utilities.LogError(ex, CurrentUserId, 1); }

            result.Success = procesados.Count() == ListaCargaDetalleId.Count();

            return result;
        }
        public ResponseServiceSuccessVM GenerarSolicitudFacturaCT(int CreditoId, int CurrentUserId)
        {
            ResponseServiceSuccessVM result = new ResponseServiceSuccessVM
            {
                Success = false
            };
            try
            {

                var Params = GetParamsFor("FacturacionCT");

                if (Params.Valid)
                {
                    int BankId_FK = Params.BankId_FK;
                    int ArticleId_FK = Params.ArticleId_FK;
                    int CustomerId_FK = Params.CustomerId_FK;
                    int WarehouseId_FK = Params.WarehouseId_FK;
                    int Cat_CompanyId_FK = Params.Cat_CompanyId_FK;
                    int TypeInvoiceId_FK = Params.TypeInvoiceId_FK;
                    string ArticleDescription = Params.ArticleDescription;
                    int SAT_TypeDocumentId_FK = Params.SAT_TypeDocumentId_FK;

                    var Credito = _CreCreditoRepository.GetSingle(x => x.Id == CreditoId);

                    DateTime dt = DateTime.Now;
                    CreFacturacionSolicitud solicitud = new CreFacturacionSolicitud();
                    solicitud.Created_Date = dt;
                    solicitud.Created_User = CurrentUserId;
                    solicitud.Estatus = CreFacturacionEstatus.Solicitado;
                    solicitud.Empresa = CreFacturacionEmpresa.SOSA;

                    solicitud.BankId_FK = BankId_FK;
                    solicitud.CustomerId_FK = CustomerId_FK;
                    solicitud.WarehouseId_FK = WarehouseId_FK;
                    solicitud.TypeInvoiceId_FK = TypeInvoiceId_FK;
                    solicitud.SAT_TypeDocumentId_FK = SAT_TypeDocumentId_FK;
                    solicitud.Cat_CompanyId_FK = Cat_CompanyId_FK;

                    solicitud.Cat_CompanyId_FK = Cat_CompanyId_FK;

                    var PrecioConIVA = Credito.TotalCredito;

                    var IVA = Convert.ToDouble(PrecioConIVA) / 1.16;
                    var PrecioSinIVA = Convert.ToDouble(PrecioConIVA) - IVA;

                    solicitud.Total = Credito.TotalCredito;

                    solicitud.IVA = Convert.ToDecimal(IVA);
                    solicitud.PorcentajeIVA = Convert.ToDecimal(0.16);
                    solicitud.Subtotal = Convert.ToDecimal(PrecioSinIVA);
                    solicitud.Observaciones = $"{Credito.Cliente.NombreCompleto} / {Credito.Id.ToString("D8")}";


                    var Dispositivo = DataDeviceByCredit(Credito);

                    CreFacturacionDetalleVenta detalle = new CreFacturacionDetalleVenta
                    {
                        Cantidad = 1,
                        Descripcion = $"{Credito.Id.ToString("D8")} / {Dispositivo.Marca} / {Dispositivo.Modelo} / {Dispositivo.IMEI}",

                        ValorUnitario = solicitud.Subtotal,
                        IVA = solicitud.IVA,
                        Importe = solicitud.Total,
                        CreFacturacionSolicitudId_FK = solicitud.Id,
                        Created_Date = dt,
                        Created_User = CurrentUserId,
                        ArticleId_FK = ArticleId_FK,
                    };
                    solicitud.DetalleVenta.Add(detalle);

                    _CreFacturacionSolicitudRepository.Add(solicitud);

                    _unitOfWork.Commit();

                    result.Success = true;

                    GenerarSolicitudFacturaPagoInicialCT(CreditoId, CurrentUserId);
                }


            }
            catch (Exception ex) { result.Success = false; result.Message = ex.Message; Utilities.LogError(ex, CurrentUserId, 1); }

            return result;
        }
        public ResponseServiceSuccessVM GenerarSolicitudFacturaCT(List<int> TransaccionesIds, int CurrentUserId)
        {
            var result = new ResponseServiceSuccessVM { Success = false };

            try
            {
                var Params = GetParamsFor("FacturacionCT");
                var Transacciones = _CreConvenioComisionTransaccionesRepository
                                    .FindBy(x => TransaccionesIds.Contains(x.Id))
                                    .ToList();

                if (Params == null || !Params.Valid)
                {
                    result.Message = $"{Resource.Parameters} {Resource.TotalCredit} {Resource.NotFound}s";
                    return result;
                }

                var solicitudes = new List<CreFacturacionSolicitud>();
                int Cat_CompanyId_FK = Params.Cat_CompanyId_FK;

                var CanalesPago = _CreCanalPagoBancoRepository.All.AsNoTracking().ToList();
                var TypeInvoice = _TypeInvoiceRepository.All.AsNoTracking().ToList();
                var SAT_TypeDocument = _SAT_TypeDocumentRepository.All.AsNoTracking().ToList();

                var TypeInvoiceSaleId = TypeInvoice.FirstOrDefault(a => a.Code == "SE")?.Id ?? 0;
                var SAT_TypeDocumentSaleId = SAT_TypeDocument.FirstOrDefault(a => a.Code == "I")?.Id ?? 0;

                var TypeInvoicePaymentId = TypeInvoice.FirstOrDefault(a => a.Code == "CP")?.Id ?? 0;
                var SAT_TypeDocumentPaymentId = SAT_TypeDocument.FirstOrDefault(a => a.Code == "P")?.Id ?? 0;

                foreach (var Transaccion in Transacciones)
                {
                    if (Transaccion?.Cre_Credito?.Cliente == null)
                        continue;

                    DateTime now = DateTime.Now;

                    int TypeInvoiceId_FK = 0;
                    int SAT_TypeDocumentId_FK = 0;
                    int BankId = 0;
                    string UUIDRefFactura = null;
                    var Estatus = CreFacturacionEstatus.Solicitado;

                    switch (Transaccion.TipoOperacion)
                    {
                        case TipoOperacionConvenioComisiones.PorVentaEquipo:

                            TypeInvoiceId_FK = TypeInvoiceSaleId;
                            SAT_TypeDocumentId_FK = SAT_TypeDocumentSaleId;
                            BankId = Params.BankId_FK;
                            UUIDRefFactura = null;
                            Estatus = CreFacturacionEstatus.Solicitado;
                            break;

                        default:

                            TypeInvoiceId_FK = TypeInvoicePaymentId;
                            SAT_TypeDocumentId_FK = SAT_TypeDocumentPaymentId;

                            var CanalPago = CanalesPago
                                            .FirstOrDefault(x => x.CanalPagoEnum == Transaccion.CanalPago)
                                            ?.BankId_FK;

                            if (CanalPago == null)
                                result.Message = $"{Resource.PaymentChannelConfigNotFound} {Transaccion.CanalPago}.";

                            BankId = CanalPago ?? 0;

                            UUIDRefFactura = GetUUIDRef(
                                Transaccion.Cre_CreditoId_FK.ToString(),
                                TypeInvoiceSaleId,
                                SAT_TypeDocumentSaleId
                            );

                            Estatus = UUIDRefFactura != null
                                        ? CreFacturacionEstatus.Solicitado
                                        : CreFacturacionEstatus.ReferenciaFacturaPendiente;

                            break;
                    }

                    var solicitud = new CreFacturacionSolicitud
                    {
                        Created_Date = now,
                        Created_User = CurrentUserId,
                        Estatus = Estatus,
                        Empresa = CreFacturacionEmpresa.SOSA,
                        BankId_FK = BankId,
                        CustomerId_FK = Params.CustomerId_FK,
                        WarehouseId_FK = Params.WarehouseId_FK,
                        TypeInvoiceId_FK = TypeInvoiceId_FK,
                        SAT_TypeDocumentId_FK = SAT_TypeDocumentId_FK,
                        CreditoId = Transaccion.Cre_CreditoId_FK.ToString(),
                        UUIDRefFactura = UUIDRefFactura,
                        Cat_CompanyId_FK = Cat_CompanyId_FK,
                    };
                    decimal Total = Transaccion.Monto;
                    decimal PorcentajeIVA = 0.16m;

                    var CalculoFactura = Utilities.CalculateInvoice(Total, PorcentajeIVA);

                    solicitud.Total = Total;
                    solicitud.IVA = CalculoFactura.IVA;
                    solicitud.PorcentajeIVA = Convert.ToDecimal(0.16);
                    solicitud.Subtotal = CalculoFactura.Subtotal;

                    solicitud.Observaciones =
                        $"{Transaccion.Cre_Credito.Cliente.NombreCompleto} / {Transaccion.Cre_CreditoId_FK:D8} / {Transaccion?.Marca} {Transaccion?.Modelo} / {Transaccion?.IMEI}";


                    var detalle = new CreFacturacionDetalleVenta
                    {
                        Cantidad = 1,
                        Descripcion =
                            $"{Transaccion.Cre_Credito.Cliente.NombreCompleto} / {Transaccion.Cre_CreditoId_FK:D8} / {Transaccion?.Marca} {Transaccion?.Modelo} / {Transaccion?.IMEI}",
                        ValorUnitario = solicitud.Subtotal,
                        IVA = solicitud.IVA,
                        Importe = solicitud.Total,
                        Created_Date = now,
                        Created_User = CurrentUserId,
                        ArticleId_FK = Params.ArticleId_FK
                    };

                    solicitud.DetalleVenta.Add(detalle);

                    Transaccion.CreFacturacionSolicitud = solicitud;

                    solicitudes.Add(solicitud);
                }

                _CreFacturacionSolicitudRepository.AddRange(solicitudes);
                _unitOfWork.Commit();

                result.Success = true;
            }
            catch (Exception ex)
            {
                result.Success = false;
                result.Message = result.Message ?? Resource.AnUnexpectedError;
                Utilities.LogError(ex, CurrentUserId, 1);
            }

            return result;
        }
        public ResponseServiceSuccessVM GenerarCancelacionFacturaCT(List<int> TransaccionesIds, int CurrentUserId)
        {
            var result = new ResponseServiceSuccessVM { Success = false };

            try
            {
                var Transacciones = _CreConvenioComisionTransaccionesRepository
                    .FindBy(x => TransaccionesIds.Contains(x.Id))
                    .ToList();

                foreach (var trx in Transacciones)
                {
                    trx.Cancelada = true;
                    trx.Modified_Date = DateTime.Now;      
                    trx.Modified_User = CurrentUserId;    
                }

                _unitOfWork.Commit();

                result.Success = true;
            }
            catch (Exception ex)
            {
                result.Success = false;
                result.Message = result.Message ?? Resource.AnUnexpectedError;
                Utilities.LogError(ex, CurrentUserId, 1);
            }

            return result;
        }
        public ResponseServiceSuccessVM GenerarSolicitudFacturaPagoInicialCT(int CreditoId, int CurrentUserId)
        {
            ResponseServiceSuccessVM result = new ResponseServiceSuccessVM
            {
                Success = false
            };
            try
            {

                var Params = GetParamsFor("FacturacionCT");

                if (Params.Valid)
                {
                    int BankId_FK = Params.BankId_FK;
                    int ArticleId_FK = Params.ArticleId_FK;
                    int CustomerId_FK = Params.CustomerId_FK;
                    int WarehouseId_FK = Params.WarehouseId_FK;
                    int Cat_CompanyId_FK = Params.Cat_CompanyId_FK;
                    int TypeInvoiceId_FK = Params.TypeInvoiceId_FK;
                    string ArticleDescription = Params.ArticleDescription;
                    int SAT_TypeDocumentId_FK = Params.SAT_TypeDocumentId_FK;

                    var Credito = _CreCreditoRepository.GetSingle(x => x.Id == CreditoId);

                    DateTime dt = DateTime.Now;
                    CreFacturacionSolicitud solicitud = new CreFacturacionSolicitud();
                    solicitud.Created_Date = dt;
                    solicitud.Created_User = CurrentUserId;
                    solicitud.Estatus = CreFacturacionEstatus.Solicitado;
                    solicitud.Empresa = CreFacturacionEmpresa.SOSA;

                    var Banco = _CreCanalPagoBancoRepository.All.AsNoTracking().Where(a => a.CanalPagoEnum == CanalPago.POS).FirstOrDefault();
                    if (Banco != null)
                        BankId_FK = Banco.BankId_FK;

                    solicitud.BankId_FK = BankId_FK;
                    solicitud.CustomerId_FK = CustomerId_FK;
                    solicitud.WarehouseId_FK = WarehouseId_FK;
                    solicitud.TypeInvoiceId_FK = TypeInvoiceId_FK;
                    solicitud.SAT_TypeDocumentId_FK = SAT_TypeDocumentId_FK;
                    solicitud.Cat_CompanyId_FK = Cat_CompanyId_FK;

                    var PrecioConIVA = Credito.MontoPagoInicial.Value;

                    var IVA = Convert.ToDouble(PrecioConIVA) / 1.16;
                    var PrecioSinIVA = Convert.ToDouble(PrecioConIVA) - IVA;

                    solicitud.Total = PrecioConIVA;

                    solicitud.IVA = Convert.ToDecimal(IVA);
                    solicitud.PorcentajeIVA = Convert.ToDecimal(0.16);
                    solicitud.Subtotal = Convert.ToDecimal(PrecioSinIVA);
                    solicitud.Observaciones = $"{Credito.Cliente.NombreCompleto} / {Credito.Id.ToString("D8")}";

                    var Dispositivo = DataDeviceByCredit(Credito);
                    CreFacturacionDetalleVenta detalle = new CreFacturacionDetalleVenta
                    {
                        Cantidad = 1,
                        Descripcion = $"{Credito.Id.ToString("D8")} / {Dispositivo.Marca} / {Dispositivo.Modelo} / {Dispositivo.IMEI}",

                        ValorUnitario = solicitud.Subtotal,
                        IVA = solicitud.IVA,
                        Importe = solicitud.Total,
                        CreFacturacionSolicitudId_FK = solicitud.Id,
                        Created_Date = dt,
                        Created_User = CurrentUserId,
                        ArticleId_FK = ArticleId_FK,
                    };
                    solicitud.DetalleVenta.Add(detalle);

                    _CreFacturacionSolicitudRepository.Add(solicitud);

                    _unitOfWork.Commit();

                    result.Success = true;

                }


            }
            catch (Exception ex) { result.Success = false; result.Message = ex.Message; Utilities.LogError(ex, CurrentUserId, 1); }

            return result;
        }
        public ResponseServiceSuccessVM GenerarSolicitudFacturaPagoCT(DateTime FechaInicial, DateTime FechaFinal, int CurrentUserId, bool UsarFechaPagoOriginal = true)
        {
            ResponseServiceSuccessVM result = new ResponseServiceSuccessVM
            {
                Success = true,
                Message = string.Empty

            };
            try
            {
                DateTime dt = DateTime.Now;

                var sFechaInicial = FechaInicial.ToString("dd/MM/yyyy");
                var sFechaFinal = FechaFinal.ToString("dd/MM/yyyy");



                var Pagos = _CrePagosRepository.All.AsNoTracking().Where(a => (a.Created_Date >= FechaInicial && a.Created_Date <= FechaFinal)).ToList();
                if (Pagos == null)
                {
                    result.Success = true;
                    result.Message += $"No hay registros para el rango de fechas {sFechaInicial} a {sFechaFinal}.";
                    return result;
                }
                if (Pagos.Count() == 0)
                {
                    result.Success = true;
                    result.Message += $"No hay registros para el rango de fechas {sFechaInicial} a {sFechaFinal}.";
                    return result;
                }
                foreach (var pago in Pagos)
                {
                    var process = GenerarSolicitudFacturaPagoCT(pago.Id, CurrentUserId);
                    if (!process.Success)
                    {
                        result.Success = false;
                        result.Message += $"Error generando solicitud de pago {pago.Id} al crédito {pago.CreditoId_FK} " + process.Message + " | ";
                    }
                }

            }
            catch (Exception ex) { result.Success = false; result.Message = ex.Message; Utilities.LogError(ex, CurrentUserId, 1); }

            return result;

        }
        public ResponseServiceSuccessVM GenerarSolicitudFacturaPagoCT(int PagoId, int CurrentUserId, bool UsarFechaPagoOriginal = true)
        {
            ResponseServiceSuccessVM result = new ResponseServiceSuccessVM
            {
                Success = true,
                Message = string.Empty
            };
            try
            {

                var Pago = _CrePagosRepository.All.AsNoTracking().Where(a => a.Id == PagoId).FirstOrDefault();
                if (Pago == null)
                {
                    result.Success = false;
                    result.Message += $"Pago {PagoId} no existe | ";
                    return result;
                }

                var Banco = _CreCanalPagoBancoRepository.All.AsNoTracking().Where(a => a.CanalPagoEnum == Pago.CanalPago).FirstOrDefault();
                if (Banco == null)
                {
                    result.Success = false;
                    result.Message += $"El canal de pago {Pago.CanalPago.ToString()} no está asociado a una cuenta de banco | ";
                    return result;
                }

                var Params = GetParamsFor("FacturacionCT");
                if (!Params.Valid)
                {
                    result.Success = false;
                    result.Message += $"Verificar que los parámetros de configuración para el proceso FacturacionCT estén correctos | ";
                    return result;
                }

                int BankId_FK = Banco.BankId_FK;
                int ArticleId_FK = Params.ArticleId_FK;
                int CustomerId_FK = Params.CustomerId_FK;
                int WarehouseId_FK = Params.WarehouseId_FK;
                int Cat_CompanyId_FK = Params.Cat_CompanyId_FK;
                string ArticleDescription = Params.ArticleDescription;

                DateTime FechaCreacion = UsarFechaPagoOriginal ? Pago.Created_Date : DateTime.Now;
                var TypeInvoice = _TypeInvoiceRepository.All.AsNoTracking().ToList();
                var SAT_TypeDocument = _SAT_TypeDocumentRepository.All.AsNoTracking().ToList();

                int TypeInvoiceId_FK = TypeInvoice.FirstOrDefault(a => a.Code == "CP").Id;
                int SAT_TypeDocumentId_FK = SAT_TypeDocument.FirstOrDefault(a => a.Code == "P").Id;

                var Credito = _CreCreditoRepository.GetSingle(x => x.Id == Pago.CreditoId_FK);

                string Observaciones = $"{Credito.Cliente.NombreCompleto} / Pago a {Credito.Id.ToString("D8")}";


                // Verificar si ya hay un registro previo
                var SrcRef = $"CrePago{Pago.Id}";
                var PagoCreditoId_FK_ToString = Pago.CreditoId_FK.ToString();

                var SolicitudPrevia = _CreFacturacionSolicitudRepository.All.AsNoTracking()
                    .Where(a => a.SrcRef == SrcRef)
                    .FirstOrDefault();

                // Si no hay registro previo, agregarlo
                if (SolicitudPrevia == null)
                {



                    CreFacturacionSolicitud solicitud = new CreFacturacionSolicitud();
                    solicitud.Created_Date = FechaCreacion;
                    solicitud.Created_User = CurrentUserId;
                    solicitud.Estatus = CreFacturacionEstatus.Solicitado;
                    solicitud.Empresa = CreFacturacionEmpresa.SOSA;

                    solicitud.BankId_FK = BankId_FK;
                    solicitud.CustomerId_FK = CustomerId_FK;
                    solicitud.WarehouseId_FK = WarehouseId_FK;
                    solicitud.TypeInvoiceId_FK = TypeInvoiceId_FK;
                    solicitud.SAT_TypeDocumentId_FK = SAT_TypeDocumentId_FK;
                    solicitud.Cat_CompanyId_FK = Cat_CompanyId_FK;
                    solicitud.CreditoId = Pago.CreditoId_FK.ToString();
                    var SubTotalIVA = Utilities.CalculateInvoice(Pago.MontoPago, 0.16m);

                    solicitud.Total = Pago.MontoPago;
                    solicitud.IVA = SubTotalIVA.IVA;
                    solicitud.PorcentajeIVA = 0.16m;
                    solicitud.Subtotal = SubTotalIVA.Subtotal;

                    solicitud.Observaciones = Observaciones;
                    solicitud.SrcRef = SrcRef;

                    var Dispositivo = DataDeviceByCredit(Credito);
                    CreFacturacionDetalleVenta detalle = new CreFacturacionDetalleVenta
                    {
                        Cantidad = 1,
                        Descripcion = $"Pago a crédito {Credito.Id.ToString("D8")} / {Dispositivo.Marca} / {Dispositivo.Modelo} / {Dispositivo.IMEI}",

                        ValorUnitario = solicitud.Subtotal,
                        IVA = solicitud.IVA,
                        Importe = solicitud.Total,
                        CreFacturacionSolicitudId_FK = solicitud.Id,
                        Created_Date = FechaCreacion,
                        Created_User = CurrentUserId,
                        ArticleId_FK = ArticleId_FK,
                    };
                    solicitud.DetalleVenta.Add(detalle);

                    _CreFacturacionSolicitudRepository.Add(solicitud);

                    _unitOfWork.Commit();

                    result.Success = true;

                }


            }
            catch (Exception ex) { 
                result.Success = false; 
                result.Message = ex.Message;
                if (ex.InnerException != null)
                {
                    if (ex.InnerException.InnerException != null) {
                        result.Message = ex.InnerException.InnerException.Message + " | ";
                    }
                }
                Utilities.LogError(ex, CurrentUserId, 1); 
            }

            return result;

        }
        public ResponseServiceSuccessVM GenerarSolicitudFacturaVentaCT(DateTime FechaInicial, DateTime FechaFinal, int CurrentUserId, bool UsarFechaActivacion = true)
        {
            ResponseServiceSuccessVM result = new ResponseServiceSuccessVM
            {
                Success = true,
                Message = string.Empty

            };
            try
            {
                DateTime dt = DateTime.Now;

                var sFechaInicial = FechaInicial.ToString("dd/MM/yyyy");
                var sFechaFinal = FechaFinal.ToString("dd/MM/yyyy");

                var Creditos = _CreCreditoRepository.All.AsNoTracking().Where(a => (a.FechaActivacionCredito >= FechaInicial && a.FechaActivacionCredito <= FechaFinal)).ToList();
                if (Creditos == null)
                {
                    result.Success = true;
                    result.Message += $"No hay registros para el rango de fechas {sFechaInicial} a {sFechaFinal}.";
                    return result;
                }
                if (Creditos.Count() == 0)
                {
                    result.Success = true;
                    result.Message += $"No hay registros para el rango de fechas {sFechaInicial} a {sFechaFinal}.";
                    return result;
                }
                foreach (var credito in Creditos)
                {
                    var process = GenerarSolicitudVentaCT(credito.Id, CurrentUserId, UsarFechaActivacion);
                    if (!process.Success)
                    {
                        result.Success = false;
                        result.Message += $"Error generando solicitud de factura para el crédito {credito.Id} " + process.Message + " | ";
                    }
                }

            }
            catch (Exception ex) { result.Success = false; result.Message = ex.Message; Utilities.LogError(ex, CurrentUserId, 1); }

            return result;

        }
        public ResponseServiceSuccessVM GenerarSolicitudVentaCT(int CreditoId, int CurrentUserId, bool UsarFechaActivacion = true)
        {
            ResponseServiceSuccessVM result = new ResponseServiceSuccessVM
            {
                Success = true,
                Message = string.Empty
            };
            try
            {

                var Credito = _CreCreditoRepository.All.AsNoTracking().Where(x => x.Id == CreditoId).FirstOrDefault();

                if (Credito == null)
                {
                    result.Success = false;
                    result.Message += $"Crédito {CreditoId} no existe | ";
                    return result;
                }

                var Banco = _CreCanalPagoBancoRepository.All.AsNoTracking().Where(a => a.CanalPagoEnum == CanalPago.POS).FirstOrDefault();
                if (Banco == null)
                {
                    result.Success = false;
                    result.Message += $"El canal de pago {CanalPago.POS.ToString()} no está asociado a una cuenta de banco | ";
                    return result;
                }

                var Params = GetParamsFor("FacturacionCT");
                if (!Params.Valid)
                {
                    result.Success = false;
                    result.Message += $"Verificar que los parámetros de configuración para el proceso FacturacionCT estén correctos | ";
                    return result;
                }

                int BankId_FK = Banco.BankId_FK;
                int ArticleId_FK = Params.ArticleId_FK;
                int CustomerId_FK = Params.CustomerId_FK;
                int WarehouseId_FK = Params.WarehouseId_FK;
                int Cat_CompanyId_FK = Params.Cat_CompanyId_FK;
                string ArticleDescription = Params.ArticleDescription;

                DateTime FechaCreacion = UsarFechaActivacion ? Credito.FechaActivacionCredito.Value : DateTime.Now;
                var TypeInvoice = _TypeInvoiceRepository.All.AsNoTracking().ToList();
                var SAT_TypeDocument = _SAT_TypeDocumentRepository.All.AsNoTracking().ToList();

                int TypeInvoiceId_FK = TypeInvoice.FirstOrDefault(a => a.Code == "SE").Id;
                int SAT_TypeDocumentId_FK = SAT_TypeDocument.FirstOrDefault(a => a.Code == "I").Id;


                string Observaciones = $"{Credito.Cliente.NombreCompleto} / {Credito.Id.ToString("D8")}";


                // Verificar si ya hay un registro previo
                var SrcRef = $"CreVenta{Credito.Id}";
                var CreditoId_FK_ToString = CreditoId.ToString();

                var SolicitudPrevia = _CreFacturacionSolicitudRepository.All.AsNoTracking()
                    .Where(a => a.SrcRef == SrcRef)
                    .FirstOrDefault();

                // Si no hay registro previo, agregarlo
                if (SolicitudPrevia == null)
                {

                    CreFacturacionSolicitud solicitud = new CreFacturacionSolicitud();
                    solicitud.Created_Date = FechaCreacion;
                    solicitud.Created_User = CurrentUserId;
                    solicitud.Estatus = CreFacturacionEstatus.Solicitado;
                    solicitud.Empresa = CreFacturacionEmpresa.SOSA;

                    solicitud.BankId_FK = BankId_FK;
                    solicitud.CustomerId_FK = CustomerId_FK;
                    solicitud.WarehouseId_FK = WarehouseId_FK;
                    solicitud.TypeInvoiceId_FK = TypeInvoiceId_FK;
                    solicitud.SAT_TypeDocumentId_FK = SAT_TypeDocumentId_FK;
                    solicitud.Cat_CompanyId_FK = Cat_CompanyId_FK;
                    solicitud.CreditoId = CreditoId_FK_ToString;
                    var SubTotalIVA = Utilities.CalculateInvoice(Credito.TotalCredito, 0.16m);

                    solicitud.Total = Credito.TotalCredito;
                    solicitud.IVA = SubTotalIVA.IVA;
                    solicitud.PorcentajeIVA = 0.16m;
                    solicitud.Subtotal = SubTotalIVA.Subtotal;

                    solicitud.Observaciones = Observaciones;
                    solicitud.SrcRef = SrcRef;

                    var Dispositivo = DataDeviceByCredit(Credito);
                    CreFacturacionDetalleVenta detalle = new CreFacturacionDetalleVenta
                    {
                        Cantidad = 1,
                        Descripcion = $"Crédito {Credito.Id.ToString("D8")} / {Dispositivo.Marca} / {Dispositivo.Modelo} / {Dispositivo.IMEI}",

                        ValorUnitario = solicitud.Subtotal,
                        IVA = solicitud.IVA,
                        Importe = solicitud.Total,
                        CreFacturacionSolicitudId_FK = solicitud.Id,
                        Created_Date = FechaCreacion,
                        Created_User = CurrentUserId,
                        ArticleId_FK = ArticleId_FK,
                    };
                    solicitud.DetalleVenta.Add(detalle);

                    _CreFacturacionSolicitudRepository.Add(solicitud);

                    _unitOfWork.Commit();

                    result.Success = true;

                }


            }
            catch (Exception ex)
            {
                result.Success = false;
                result.Message = ex.Message;
                if (ex.InnerException != null)
                {
                    if (ex.InnerException.InnerException != null)
                    {
                        result.Message = ex.InnerException.InnerException.Message + " | ";
                    }
                }
                Utilities.LogError(ex, CurrentUserId, 1);
            }

            return result;

        }
        public ResponseServiceSuccessVM GenerarTransaccionNotaCreditoCT(int CreditoId_FK, int CurrentWarehouseId, TipoOperacionConvenioComisiones TipoOperacion, int CurrentUserId)
        {
            ResponseServiceSuccessVM result = new ResponseServiceSuccessVM
            {
                Success = true
            };
            try
            {
                CreCredito credito = _CreCreditoRepository.GetSingle(a => a.Id == CreditoId_FK);
                if (credito != null)
                {
                    if (credito.SA_POSId_FK != null)
                    {
                        //SA_POS SA_POS_Venta = _SAP_POSRepository.GetSingle(a => a.Id == SA_POSId_FK);
                        var CreatedUser = _UserRepository.GetSingle(a => a.Id == CurrentUserId);

                        DateTime dt = DateTime.Now;
                        decimal Monto = credito.TotalCredito - (credito.CapitalPagado + credito.InteresPagado);
                        DataDeviceVM dispositivo = DataDeviceByCredit(credito);
                        CreConvenioComisionTransacciones transaccion = new CreConvenioComisionTransacciones
                        {
                            Created_Date = dt,
                            Conciliado = false,
                            Created_User = CurrentUserId,
                            Cre_ConvenioId_FK = credito.ConvenioId.Value,
                            Cre_CreditoId_FK = credito.Id,
                            Cre_SocioId_FK = credito.SocioId.Value,
                            Descripcion = $"Nota crédito {TipoOperacion} {dispositivo.Marca} / {dispositivo.Modelo} / {dispositivo.IMEI}",
                            EntidadDestino = EntidadDestinoConvenioComisiones.Socio,
                            IMEI = dispositivo.IMEI,
                            Marca = dispositivo.Marca,
                            Modelo = dispositivo.Modelo,
                            Monto = Monto,
                            MontoOperado = Monto,
                            VendedorId_FK = CurrentUserId,// SA_POS_Venta.Created_User,
                            WarehouseId_FK = CurrentWarehouseId,// SA_POS_Venta.Warehouse.Id,
                            TipoEvento = TipoEventoConvenioComisiones.CreditoTotal,
                            TipoOperacion = TipoOperacion,
                            TipoMonto = TipoMontoConvenioComisiones.Monto,
                            NombreVendedor = CreatedUser.FullName,
                            Semanalidades = credito.SemanasPlazo,
                            ProductoCredito = credito.DescripcionProducto,
                        };
                        _CreConvenioComisionTransaccionesRepository.Add(transaccion);
                        _unitOfWork.Commit();

                    }
                }
            }
            catch (Exception ex) { result.Success = false; result.Message = ex.Message; Utilities.LogError(ex, CurrentUserId, 1); }

            return result;
        }

        public CreditInvoiceParams GetParamsFor(string InvoiceProcess)
        {

            CreditInvoiceParams result = new CreditInvoiceParams();
            result.ConfigName = InvoiceProcess;

            try
            {
                int BankId_FK = 0;
                int ArticleId_FK = 0;
                int CustomerId_FK = 0;
                int WarehouseId_FK = 0;
                int TypeInvoiceId_FK = 0;
                int Cat_CompanyId_FK = 0;
                int SAT_TypeDocumentId_FK = 0;
                string BankAccountNumber = string.Empty;
                string ArticleDescription = string.Empty;

                var TypeInvoice = _TypeInvoiceRepository.All.AsNoTracking().ToList();
                var SAT_TypeDocument = _SAT_TypeDocumentRepository.All.AsNoTracking().ToList();
                var Parametros = _CreParametrosRepository.All.AsNoTracking().Where(a => a.Categoria == InvoiceProcess).ToList();

                var Banco = Parametros.FirstOrDefault(a => a.Nombre == "IdBanco");
                var Sucursal = Parametros.FirstOrDefault(a => a.Nombre == "IdSucursal");
                var Articulo = Parametros.FirstOrDefault(a => a.Nombre == "IdArticuloGenerico");
                var Cliente = Parametros.FirstOrDefault(a => a.Nombre == "IdClienteFacturacion");
                var CuentaBanco = Parametros.FirstOrDefault(a => a.Nombre == "CuentaParaFacturar");
                var Empresa = Parametros.FirstOrDefault(a => a.Nombre == "IdEmpresa");

                if (Banco != null)
                    BankId_FK = Convert.ToInt32(Banco.Valor);

                if (Sucursal != null)
                    WarehouseId_FK = Convert.ToInt32(Sucursal.Valor);

                if (Articulo != null)
                {
                    ArticleId_FK = Convert.ToInt32(Articulo.Valor);
                    var Article = _ArticleRepository.GetSingle(a => a.Id == ArticleId_FK);
                    if (Article != null)
                    {
                        ArticleDescription = Article.Description;
                    }
                }

                if (Cliente != null)
                    CustomerId_FK = Convert.ToInt32(Cliente.Valor);

                if (CuentaBanco != null)
                    BankAccountNumber = CuentaBanco.Valor;

                if (Empresa != null)
                    Cat_CompanyId_FK = Convert.ToInt32(Empresa.Valor);

                result.BankId_FK = BankId_FK;
                result.CustomerId_FK = CustomerId_FK;
                result.WarehouseId_FK = WarehouseId_FK;
                result.Cat_CompanyId_FK = Cat_CompanyId_FK;
                result.BankAccountNumber = BankAccountNumber;

                result.ArticleId_FK = ArticleId_FK;
                result.TypeInvoiceId_FK = TypeInvoiceId_FK;
                result.ArticleDescription = ArticleDescription;
                result.SAT_TypeDocumentId_FK = SAT_TypeDocumentId_FK;


            }
            catch (Exception ex) { Utilities.LogError(ex, 1, 1); }

            return result;
        }
        public void ActualizarRegistros(List<string> UUIDs)
        {
            try
            {
                bool Commit = false;
                List<int> Cargas = new List<int>();
                foreach (var solicitud in _CreFacturacionSolicitudRepository.All.Where(a => UUIDs.Contains(a.UUID)))
                {

                    if (solicitud.SrcRef == null)
                    {
                        var LesPagoCargaDetalle = _CreLesPagoCargaDetalleRepository.All.Where(a => a.CreLesPagoCargaId_FK == solicitud.CargaId_FK && a.NumeroPedido == solicitud.CreditoId).FirstOrDefault();
                        if (LesPagoCargaDetalle != null)
                        {
                            LesPagoCargaDetalle.PathFactura = solicitud.IdFactura.ToString();
                            LesPagoCargaDetalle.PathFacturaCfdi = solicitud.IdFactura.ToString();
                            LesPagoCargaDetalle.ResultadoProcesoFacturacion = solicitud.Estatus.ToString();
                            LesPagoCargaDetalle.Modified_Date = DateTime.Now;
                            LesPagoCargaDetalle.Modified_User = 1;
                            if (!Cargas.Contains(Convert.ToInt32(solicitud.CargaId_FK)))
                            {
                                Cargas.Add(Convert.ToInt32(solicitud.CargaId_FK));
                            }
                            Commit = true;
                        }
                    }
                    else
                    {
                        int CargaDetalleId = Convert.ToInt32(solicitud.SrcRef);
                        var LesPagoCargaDetalle = _CreLesPagoCargaDetalleRepository.All.Where(a => a.Id == CargaDetalleId && a.CreLesPagoCargaId_FK == solicitud.CargaId_FK && a.NumeroPedido == solicitud.CreditoId).FirstOrDefault();
                        if (LesPagoCargaDetalle != null)
                        {
                            LesPagoCargaDetalle.PathFactura = solicitud.IdFactura.ToString();
                            LesPagoCargaDetalle.PathFacturaCfdi = solicitud.IdFactura.ToString();
                            LesPagoCargaDetalle.ResultadoProcesoFacturacion = solicitud.Estatus.ToString();
                            LesPagoCargaDetalle.Modified_Date = DateTime.Now;
                            LesPagoCargaDetalle.Modified_User = 1;
                            if (!Cargas.Contains(Convert.ToInt32(solicitud.CargaId_FK)))
                            {
                                Cargas.Add(Convert.ToInt32(solicitud.CargaId_FK));
                            }
                            Commit = true;
                        }
                    }
                }

                if (Commit)
                {
                    _unitOfWork.Commit();

                    Commit = false;
                    foreach (var id in Cargas)
                    {
                        var carga = _CreLesPagoCargaRepository.GetSingle(a => a.Id == id);
                        if (carga != null)
                        {
                            var procesados = _CreLesPagoCargaDetalleRepository.All.AsNoTracking().Where(a => a.CreLesPagoCargaId_FK == carga.Id && a.ResultadoProcesoFacturacion != null).ToList().Count();
                            var errores = _CreLesPagoCargaDetalleRepository.All.AsNoTracking().Where(a => a.CreLesPagoCargaId_FK == carga.Id && a.ResultadoProcesoFacturacion.Contains("Error")).Any();
                            carga.Modified_User = 1;
                            carga.Modified_Date = DateTime.Now;

                            carga.Estatus = LesPagoEstatus.EnProceso;
                            if (errores)
                                carga.Estatus = LesPagoEstatus.EnProcesoConErrores;

                            if (carga.RegistrosTotales == procesados)
                            {
                                carga.Estatus = LesPagoEstatus.Procesado;
                                if (errores)
                                    carga.Estatus = LesPagoEstatus.ProcesadoConErrores;

                            }
                            Commit = true;
                        }
                    }
                    if (Commit)
                    {
                        _unitOfWork.Commit();
                    }
                }

            }
            catch (Exception ex) { Utilities.LogError(ex, 1, 1); }

        }
        public void ActualizarRegistro(int CargaDetalleId)
        {
            try
            {
                bool Commit = false;
                List<int> Cargas = new List<int>();
                string _DetalleCargaId_FK = CargaDetalleId.ToString();
                var solicitud = _CreFacturacionSolicitudRepository.All.Where(a => a.SrcRef == _DetalleCargaId_FK).FirstOrDefault();
                if (solicitud != null)
                {
                    var LesPagoCargaDetalle = _CreLesPagoCargaDetalleRepository.All.Where(a => a.Id == CargaDetalleId && a.CreLesPagoCargaId_FK == solicitud.CargaId_FK && a.NumeroPedido == solicitud.CreditoId).FirstOrDefault();
                    if (LesPagoCargaDetalle != null)
                    {
                        LesPagoCargaDetalle.PathFactura = solicitud.IdFactura.ToString();
                        LesPagoCargaDetalle.PathFacturaCfdi = solicitud.IdFactura.ToString();
                        LesPagoCargaDetalle.ResultadoProcesoFacturacion = solicitud.Estatus.ToString();
                        LesPagoCargaDetalle.Modified_Date = DateTime.Now;
                        LesPagoCargaDetalle.Modified_User = 1;
                        if (!Cargas.Contains(Convert.ToInt32(solicitud.CargaId_FK)))
                        {
                            Cargas.Add(Convert.ToInt32(solicitud.CargaId_FK));
                        }
                        _unitOfWork.Commit();
                        Commit = true;
                    }
                }

                if (Commit)
                {
                    Commit = false;
                    foreach (var id in Cargas)
                    {
                        var carga = _CreLesPagoCargaRepository.GetSingle(a => a.Id == id);
                        if (carga != null)
                        {
                            var procesados = _CreLesPagoCargaDetalleRepository.All.AsNoTracking().Where(a => a.CreLesPagoCargaId_FK == carga.Id && a.ResultadoProcesoFacturacion != null).ToList().Count();
                            var errores = _CreLesPagoCargaDetalleRepository.All.AsNoTracking().Where(a => a.CreLesPagoCargaId_FK == carga.Id && a.ResultadoProcesoFacturacion.Contains("Error")).Any();

                            carga.Modified_User = 1;
                            carga.Modified_Date = DateTime.Now;

                            carga.Estatus = LesPagoEstatus.EnProceso;
                            if (errores)
                                carga.Estatus = LesPagoEstatus.EnProcesoConErrores;

                            if (carga.RegistrosTotales == procesados)
                            {
                                carga.Estatus = LesPagoEstatus.Procesado;
                                if (errores)
                                    carga.Estatus = LesPagoEstatus.ProcesadoConErrores;

                            }
                            _unitOfWork.Commit();
                        }
                    }
                }

            }
            catch (Exception ex) { Utilities.LogError(ex, 1, 1); }

        }
        public void ActualizarRegistros()
        {
            try
            {
                List<string> UUIDs = FacturasGeneradas();

                bool Commit = false;
                List<int> Cargas = new List<int>();
                foreach (var solicitud in _CreFacturacionSolicitudRepository.All.Where(a => UUIDs.Contains(a.UUID)))
                {
                    var LesPagoCargaDetalle = _CreLesPagoCargaDetalleRepository.All.Where(a => a.CreLesPagoCargaId_FK == solicitud.CargaId_FK && a.NumeroPedido == solicitud.CreditoId).FirstOrDefault();
                    if (LesPagoCargaDetalle != null)
                    {
                        LesPagoCargaDetalle.PathFactura = solicitud.IdFactura.ToString();
                        LesPagoCargaDetalle.PathFacturaCfdi = solicitud.IdFactura.ToString();
                        LesPagoCargaDetalle.ResultadoProcesoFacturacion = solicitud.Estatus.ToString();
                        if (!Cargas.Contains(Convert.ToInt32(solicitud.CargaId_FK)))
                        {
                            Cargas.Add(Convert.ToInt32(solicitud.CargaId_FK));
                        }
                        Commit = true;
                    }
                }

                if (Commit)
                {
                    _unitOfWork.Commit();

                    Commit = false;
                    foreach (var id in Cargas)
                    {
                        var carga = _CreLesPagoCargaRepository.GetSingle(a => a.Id == id);
                        if (carga != null)
                        {
                            var procesados = _CreLesPagoCargaDetalleRepository.All.AsNoTracking().Where(a => a.CreLesPagoCargaId_FK == carga.Id && a.ResultadoProcesoFacturacion != null).ToList().Count();
                            if (carga.RegistrosTotales == procesados)
                            {
                                carga.Estatus = LesPagoEstatus.Procesado;
                                carga.Modified_Date = DateTime.Now;
                                carga.Modified_User = 1;
                                Commit = true;
                            }
                        }
                    }
                    if (Commit)
                    {
                        _unitOfWork.Commit();
                    }
                }

            }
            catch (Exception ex) { Utilities.LogError(ex, 1, 1); }

        }
        public List<string> FacturasGeneradas()
        {
            return _CreFacturacionSolicitudRepository.All.AsNoTracking().Where(a => a.UUID != null).Select(a=>a.UUID).ToList();
        }
        public ResponseServiceSuccessVM<List<DatosFacturaLesPago>> CFDIsLesPago(string NumeroPedido)
        {
            ResponseServiceSuccessVM<List<DatosFacturaLesPago>> result = new ResponseServiceSuccessVM<List<DatosFacturaLesPago>>
            {
                Success = false,
                Value = new List<DatosFacturaLesPago>()
            };
            try
            {
                List<DatosFacturaLesPago> Datos = new List<DatosFacturaLesPago>();

                Datos.AddRange(FacturaLesPago(NumeroPedido, LesPagoTipoOperacion.Venta));
                Datos.AddRange(FacturaLesPago(NumeroPedido, LesPagoTipoOperacion.Pagos));

                result.Value = Datos;
            }
            catch (Exception ex) { result.Success = false; result.Value = new List<DatosFacturaLesPago>(); result.Message = ex.Message; Utilities.LogError(ex, 1, 1); }

            return result;
        }
        public ResponseServiceSuccessVM<List<CreCanalPagoBanco>> CanalPagoBanco(int Cat_CompanyId_FK)
        {
            ResponseServiceSuccessVM<List<CreCanalPagoBanco>> result = new ResponseServiceSuccessVM<List<CreCanalPagoBanco>>
            {
                Success = false,
                Value = new List<CreCanalPagoBanco>()
            };
            try
            {
                result.Value = _CreCanalPagoBancoRepository.All.AsNoTracking().ToList();
                result.Success = true;
            }
            catch (Exception ex) { result.Success = false; result.Value = new List<CreCanalPagoBanco>(); result.Message = ex.Message; Utilities.LogError(ex, 1, 1); }


            return result;
        }
        public ResponseServiceSuccessVM ActualizarCanalPagoBanco(int CanalPagoId, int? BancoId_FK, int CurrentUserId)
        {
            ResponseServiceSuccessVM result = new ResponseServiceSuccessVM
            {
                Success = false
            };
            try
            {
                CanalPago _CanalPago = (CanalPago)CanalPagoId;
                var CanalPagoBanco = _CreCanalPagoBancoRepository.GetSingle(a => a.CanalPagoEnum == _CanalPago);
                if (CanalPagoBanco == null)
                {
                    CanalPagoBanco = new CreCanalPagoBanco();
                    CanalPagoBanco.CanalPagoEnum = _CanalPago;
                    CanalPagoBanco.BankId_FK = BancoId_FK.Value;
                    CanalPagoBanco.Created_Date = DateTime.Now;
                    CanalPagoBanco.Created_User = CurrentUserId;
                    _CreCanalPagoBancoRepository.Add(CanalPagoBanco);
                }
                else
                {

                    if (BancoId_FK == null)
                    {
                        _CreCanalPagoBancoRepository.Delete(CanalPagoBanco);
                    }
                    else
                    {
                        CanalPagoBanco.BankId_FK = BancoId_FK.Value;
                        CanalPagoBanco.Modified_Date = DateTime.Now;
                        CanalPagoBanco.Modified_User = CurrentUserId;
                        _CreCanalPagoBancoRepository.Edit(CanalPagoBanco);
                    }

                }
                _unitOfWork.Commit();
                result.Success = true;
            }
            catch (Exception ex) { result.Success = false; result.Message = ex.Message; Utilities.LogError(ex, 1, 1); }


            return result;

        }
        public ResponseServiceSuccessVM EliminarCanalPagoBanco(int CanalPagoId)
        {
            ResponseServiceSuccessVM result = new ResponseServiceSuccessVM
            {
                Success = false
            };
            try
            {
                CanalPago _CanalPago = (CanalPago)CanalPagoId;
                var CanalPagoBanco = _CreCanalPagoBancoRepository.GetSingle(a => a.CanalPagoEnum == _CanalPago);
                if (CanalPagoBanco != null)
                {
                    _CreCanalPagoBancoRepository.Delete(CanalPagoBanco);
                }
                _unitOfWork.Commit();
                result.Success = true;
            }
            catch (Exception ex) { result.Success = false; result.Message = ex.Message; Utilities.LogError(ex, 1, 1); }


            return result;

        }

        public IEnumerable<GetAllInvoicesVM> GetInvoices(DateTime FechaIni , DateTime FechaFin , CreCompanyInvoice? Empresa = null, string CreditoId = null)
        {
            var Invoices = _CreFacturacionSolicitudRepository
                .FindBy(x => DbFunctions.TruncateTime(x.Created_Date) >= FechaIni.Date
                && DbFunctions.TruncateTime(x.Created_Date) <= FechaFin.Date
                && x.UUID != null
                && x.Estatus == CreFacturacionEstatus.Generado
                && x.SAT_TypeDocumentId_FK == 1
                && x.TypeInvoiceId_FK == 5
                && (CreditoId == null || x.CreditoId == CreditoId)
                && (Empresa == null|| (Empresa == CreCompanyInvoice.LesPago && x.CargaId_FK != null)|| (Empresa != CreCompanyInvoice.LesPago && x.CargaId_FK == null)))
                .AsNoTracking()
                .ToList()
                .Select(x => new GetAllInvoicesVM(x));

            return Invoices;
        }

        public GetAllInvoicesVM GetInvoice(CreCompanyInvoice Empresa, string CreditoId)
        {

            var Invoice = _CreFacturacionSolicitudRepository
                .FindBy(x =>
                x.UUID != null
                && x.Estatus == CreFacturacionEstatus.Generado
                && x.SAT_TypeDocumentId_FK == 1
                && x.TypeInvoiceId_FK == 5
                && (x.CreditoId == CreditoId)
                && ((Empresa == CreCompanyInvoice.LesPago && x.CargaId_FK != null) || (Empresa != CreCompanyInvoice.LesPago && x.CargaId_FK == null)))
                .AsNoTracking()
                .FirstOrDefault();

            if (Invoice != null)
                return new GetAllInvoicesVM(Invoice);

            return null;
        }

        public IEnumerable<GetAllInvoicesVM> GetInvoiceAndPayments(CreCompanyInvoice Empresa, string CreditoId)
        {

            List<GetAllInvoicesVM> result = new List<GetAllInvoicesVM>();

            var Invoice = _CreFacturacionSolicitudRepository
                .FindBy(x =>
                x.UUID != null
                && x.Estatus == CreFacturacionEstatus.Generado
                && x.SAT_TypeDocumentId_FK == 1
                && x.TypeInvoiceId_FK == 5
                && (x.CreditoId == CreditoId)
                && ((Empresa == CreCompanyInvoice.LesPago && x.CargaId_FK != null) || (Empresa != CreCompanyInvoice.LesPago && x.CargaId_FK == null)))
                .AsNoTracking()
                .FirstOrDefault();

            if (Invoice != null)
            {
                result.Add(new GetAllInvoicesVM(Invoice));
                result.AddRange(GetPaymentComplement(Invoice.UUID));
            }

            return result;
        }


        public IEnumerable<GetAllInvoicesVM> GetPaymentComplement(string UUIDRefFactura)
        {
            var Invoices = _CreFacturacionSolicitudRepository
                .FindBy(x => x.UUIDRefFactura == UUIDRefFactura
                && x.Estatus == CreFacturacionEstatus.Generado
                && x.SAT_TypeDocumentId_FK == 4
                && x.TypeInvoiceId_FK == 6)
                .AsNoTracking()
                .ToList()
                .Select(x => new GetAllInvoicesVM(x));

            return Invoices;
        }

        private CreditInvoiceParams GetParamsFor(string InvoiceFor, int CargaId)
        {

            CreditInvoiceParams result = new CreditInvoiceParams();

            try
            {
                int BankId_FK = 0;
                int ArticleId_FK = 0;
                int CustomerId_FK = 0;
                int WarehouseId_FK = 0;
                int TypeInvoiceId_FK = 0;
                int SAT_TypeDocumentId_FK = 0;
                string ArticleDescription = string.Empty;

                var TypeInvoice = _TypeInvoiceRepository.All.AsNoTracking().ToList();
                var SAT_TypeDocument = _SAT_TypeDocumentRepository.All.AsNoTracking().ToList();
                var Parametros = _CreParametrosRepository.All.AsNoTracking().Where(a => a.Categoria == InvoiceFor).ToList();

                var Banco = Parametros.FirstOrDefault(a => a.Nombre == "IdBanco");
                var Sucursal = Parametros.FirstOrDefault(a => a.Nombre == "IdSucursal");
                var Articulo = Parametros.FirstOrDefault(a => a.Nombre == "IdArticuloGenerico");
                var Cliente = Parametros.FirstOrDefault(a => a.Nombre == "IdClienteFacturacion");

                if (Banco != null)
                    BankId_FK = Convert.ToInt32(Banco.Valor);

                if (Sucursal != null)
                    WarehouseId_FK = Convert.ToInt32(Sucursal.Valor);

                if (Articulo != null)
                {
                    ArticleId_FK = Convert.ToInt32(Articulo.Valor);
                    var Article = _ArticleRepository.GetSingle(a => a.Id == ArticleId_FK);
                    ArticleDescription = Article.Description;
                }

                if (Cliente != null)
                    CustomerId_FK = Convert.ToInt32(Cliente.Valor);


                CreLesPagoCarga creLesPagoCarga = _CreLesPagoCargaRepository.GetSingle(a => a.Id == CargaId);
                switch (creLesPagoCarga.TipoOperacion)
                {
                    case LesPagoTipoOperacion.Venta:
                        TypeInvoiceId_FK = TypeInvoice.FirstOrDefault(a => a.Code == "F").Id;
                        SAT_TypeDocumentId_FK = SAT_TypeDocument.FirstOrDefault(a => a.Code == "I").Id;
                        break;
                    case LesPagoTipoOperacion.Pagos:
                        TypeInvoiceId_FK = TypeInvoice.FirstOrDefault(a => a.Code == "CP").Id;
                        SAT_TypeDocumentId_FK = SAT_TypeDocument.FirstOrDefault(a => a.Code == "P").Id;
                        break;
                }


                result.BankId_FK = Convert.ToInt32(Banco.Valor);
                result.CustomerId_FK = Convert.ToInt32(Cliente.Valor);
                result.WarehouseId_FK = Convert.ToInt32(Sucursal.Valor);

                result.ArticleId_FK = ArticleId_FK;
                result.TypeInvoiceId_FK = TypeInvoiceId_FK;
                result.ArticleDescription = ArticleDescription;
                result.SAT_TypeDocumentId_FK = SAT_TypeDocumentId_FK;


            }
            catch (Exception ex) { Utilities.LogError(ex, 1, 1); }

            return result;
        }
        private string GetUUIDRef(string NumeroPedido)
        {
            string result = null;
            try
            {
                var TypeInvoice = _TypeInvoiceRepository.All.AsNoTracking().ToList();
                var SAT_TypeDocument = _SAT_TypeDocumentRepository.All.AsNoTracking().ToList();
                int TypeInvoiceId_FK = TypeInvoice.FirstOrDefault(a => a.Code == "SE").Id;
                int SAT_TypeDocumentId_FK = SAT_TypeDocument.FirstOrDefault(a => a.Code == "I").Id;

                var record = _CreFacturacionSolicitudRepository.All.AsNoTracking()
                    .Where(a => a.CreditoId == NumeroPedido && a.TypeInvoiceId_FK == TypeInvoiceId_FK && a.SAT_TypeDocumentId_FK == SAT_TypeDocumentId_FK)
                    .FirstOrDefault();

                if (record != null)
                {
                    result = record.UUID;
                }
            }
            catch (Exception ex) { result = null; Utilities.LogError(ex, 1, 1); }
            return result;
        }

        private string GetUUIDRef(string NumeroPedido,int? TypeInvoiceSaleId,int? SAT_TypeDocumentSaleId)
        {
            string result = null;
            try
            {

                var record = _CreFacturacionSolicitudRepository.All.AsNoTracking()
                    .Where(a => a.CreditoId == NumeroPedido 
                    && a.TypeInvoiceId_FK == TypeInvoiceSaleId 
                    && a.SAT_TypeDocumentId_FK == SAT_TypeDocumentSaleId 
                    && a.Estatus == CreFacturacionEstatus.Generado)
                    .FirstOrDefault();

                if (record != null)
                {
                    result = record.UUID;
                }
            }
            catch { result = null; }
            return result;
        }
        
        private List<DatosFacturaLesPago> FacturaLesPago(string NumeroPedido, LesPagoTipoOperacion TipoOperacion)
        {

            List<DatosFacturaLesPago> result = new List<DatosFacturaLesPago>();

            try
            {


                int TypeInvoiceId_FK = 0;
                int SAT_TypeDocumentId_FK = 0;
                var TypeInvoice = _TypeInvoiceRepository.All.AsNoTracking().ToList();
                var SAT_TypeDocument = _SAT_TypeDocumentRepository.All.AsNoTracking().ToList();

                switch (TipoOperacion)
                {
                    case LesPagoTipoOperacion.Venta:
                        TypeInvoiceId_FK = TypeInvoice.FirstOrDefault(a => a.Code == "SE").Id;
                        SAT_TypeDocumentId_FK = SAT_TypeDocument.FirstOrDefault(a => a.Code == "I").Id;
                        break;
                    case LesPagoTipoOperacion.Pagos:
                        TypeInvoiceId_FK = TypeInvoice.FirstOrDefault(a => a.Code == "CP").Id;
                        SAT_TypeDocumentId_FK = SAT_TypeDocument.FirstOrDefault(a => a.Code == "P").Id;
                        break;
                }

                foreach (var data in _CreFacturacionSolicitudRepository.All.AsNoTracking()
                    .Where(a => a.CreditoId == NumeroPedido && a.SAT_TypeDocumentId_FK == SAT_TypeDocumentId_FK && a.TypeInvoiceId_FK == TypeInvoiceId_FK).ToList())
                {

                    var DFLP = new DatosFacturaLesPago
                    {
                        IdFactura = data.IdFactura,
                        Folio = data.Folio,
                        NombreCFDI = data.NombreCFDI,
                        NombreDocumento = data.NombreDocumento,
                        Path = data.Path,
                        UUID = data.UUID,
                        TipoOperacion = TipoOperacion.ToString(),
                        NombreCliente = data.Observaciones.Split('/')[0].Trim(),
                        NumeroPedido = NumeroPedido,
                        Total = data.Total,
                    };

                    var DetalleVenta = _CreLesPagoCargaDetalleRepository.All.AsNoTracking().Where(a => a.CreLesPagoCargaId_FK == data.CargaId_FK && a.NumeroPedido == NumeroPedido).FirstOrDefault();
                    if (DetalleVenta != null)
                    {
                        DFLP.DescripcionDispositivo = DetalleVenta.ModeloCelular;
                        DFLP.TiempoPedido = DetalleVenta.TiempoPedido;
                        DFLP.IMEI = DetalleVenta.Imei;
                    }

                    result.Add(DFLP);
                }

            }
            catch (Exception ex) { result = new List<DatosFacturaLesPago>(); Utilities.LogError(ex, 1, 1); }

            return result;


        }



        #endregion

        #region Privates

        #region Functions 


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
                // TODO 
                // Puede ser nulo
                if (device != null)
                {
                    Marca = device.CelMarca;
                    Modelo = device.CelModelo;
                    if (device != null)
                    {
                        IMEI = device.IMEI1.Trim();
                        if (IMEI.Contains(','))
                        {
                            IMEI = IMEI.Split(',')[0].Trim();
                        }
                    }

                }

            }
            catch (Exception ex) { Utilities.LogError(ex, 1, 1); return null; }
            return new DataDeviceVM { Marca = Marca, Modelo = Modelo, IMEI = IMEI };
        }
        private CanalPago VerifyPaymentChannel(string ClabeSTP)
        {
            string CustomerPrefix = ClabeSTP.Substring(6, 4);
            return CustomerPrefix == "6585"
                ? CanalPago.STPSOSA
                : CanalPago.STPCAPER;
        }

        #endregion

        #endregion

    }

    public class CreditInvoiceParams
    {
        public string ConfigName { get; set; }
        public int BankId_FK { get; set; } = 0;
        public int CustomerId_FK { get; set; } = 0;
        public int WarehouseId_FK { get; set; } = 0;
        public int TypeInvoiceId_FK { get; set; } = 0;
        public int SAT_TypeDocumentId_FK { get; set; } = 0;
        public int ArticleId_FK { get; set; } = 0;
        public string ArticleDescription { get; set; } = string.Empty;
        public string BankAccountNumber { get; set; } = string.Empty;
        public int Cat_CompanyId_FK { get; set; } = 0;
        public bool Valid
        {
            get
            {
                return CustomerId_FK != 0 && WarehouseId_FK != 0 && ArticleId_FK != 0 && Cat_CompanyId_FK != 0 && !string.IsNullOrEmpty(ArticleDescription);
            }
        }

        public CreditInvoiceParams() { }

    }

    public class DatosFacturaLesPago
    {
        public int IdFactura { get; set; }
        public string Folio { get; set; }
        public string UUID { get; set; }
        public string Path { get; set; }
        public string NombreDocumento { get; set; }
        public string NombreCFDI { get; set; }
        public string TipoOperacion { get; set; }
        public string NumeroPedido { get; set; }
        public decimal Total { get; set; }
        public string NombreCliente { get; set; }
        public string DescripcionDispositivo { get; set; }
        public DateTime TiempoPedido { get; set; }
        public string IMEI { get; set; }
    }
    public enum CreCompanyInvoice
    {
        [Display(Name = "Crédito Total")]
        CreditoTotal = 1,
        [Display(Name = @"LesPago")]
        LesPago = 2
    }

}
