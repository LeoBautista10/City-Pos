using ITNS.ERP.Data.Infrastructure;
using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Localization;
using ITNS.ERP.Model;
using ITNS.ERP.Services.Credit.Info;
using ITNS.ERP.Services.Credit.Pago;
using ITNS.ERP.Services.Credit.ViewModels.Credito;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Services.Credit.Services
{

    public interface ICreditoService
    {
        int CrearFolioAutorizacion(string json);
        int CrearFolioAutorizacion(dtoSolicitudFolioAutorizacion vm);
        object DatosCredito(string Id = null, string Phone = null, int? Credit = null);
        object DatosUltimoCredito(string CURP = null, int? ClienteId = null);
        List<dtoCreditoOtorgadoPorFecha> CreditosOtorgadosPorFecha(DateTime? date = null);
        bool TelefonoExiste(string CelCreditoTotal);
        Task<object> SearchDevice(string IMEI, int CurrentUserWarehouseId, int CreditoId, int CurrentUserId, int CurrentCompanyId);
        Task<object> SearchForEnroll(string IMEI, int CurrentUserWarehouseId, int CreditoId, int CurrentUserId, int CurrentCompanyId);
        Task<object> EnrollDevice(string imei, int CandadoId, int CurrentUserId);
        object DatosClientePorIdVenta(int SA_POSId);
        object DatosClientePorTicketVenta(string Ticket);
        dtoDatosCredito DatosCreditoV1(int Id);
        CreditServiceResponse<dtoDatosCredito> DatosCredito(int Id);
        CreditServiceResponse<object> DatosClienteCredito(string Id = null, string Phone = null, int? Credit = null);
    }

    public class CreditoService : ICreditoService
    {

        private readonly string _INDEFINIDO_ = "No disponible.";
        private readonly string _NO_PARAMETERS_ = Resource.Parameter + " " + Resource.Missing + ".";


        #region Properties
        protected readonly IUnitOfWork _unitOfWork;
        private readonly ICreditInfoService _CreditInfo;
        private readonly ISafeUEMService _SafeUEMService;
        private readonly IMultiCandadoService _MultiCandadoService;
        private readonly IEntityBaseRepository<SA_POS> _SA_POSRepository;
        private readonly IEntityBaseRepository<CrePagos> _CrePagosRepository;
        private readonly IEntityBaseRepository<CreCredito> _CreCreditoRepository;
        private readonly IEntityBaseRepository<CreCliente> _CreClienteRepository;
        private readonly IEntityBaseRepository<Parameter> _ParameterRepository;
        private readonly IEntityBaseRepository<CreParametros> _CreParametrosRepository;
        private readonly IEntityBaseRepository<CreSA_POS_Credito> _CreSA_POSRepository;
        private readonly IEntityBaseRepository<CreCancelacionCredito> _CreCancelacionCreditoRepository;
        private readonly IEntityBaseRepository<CreFoliosAutorizacion> _CreFoliosAutorizacionRepository;

        private readonly IEntityBaseRepository<Warehouse> _WarehouseRepository;
        private readonly IEntityBaseRepository<WarehouseItem> _WarehouseItemRepository;
        private readonly IEntityBaseRepository<Warehouse_LotItem> _Warehouse_LotItemRepository;


        #endregion


        public CreditoService(IUnitOfWork unitOfWork
            , ICreditInfoService CreditInfo
            , ISafeUEMService SafeUEMService
            , IMultiCandadoService MultiCandadoService
            , IEntityBaseRepository<SA_POS> SA_POSRepository
            , IEntityBaseRepository<CrePagos> CrePagosRepository
            , IEntityBaseRepository<CreCredito> CreCreditoRepository
            , IEntityBaseRepository<CreCliente> CreClienteRepository
            , IEntityBaseRepository<Parameter> ParameterRepository
            , IEntityBaseRepository<CreParametros> CreParametrosRepository
            , IEntityBaseRepository<CreSA_POS_Credito> CreSA_POSRepository
            , IEntityBaseRepository<CreCancelacionCredito> CreCancelacionCreditoRepository
            , IEntityBaseRepository<CreFoliosAutorizacion> CreFoliosAutorizacionRepository
            , IEntityBaseRepository<Warehouse> WarehouseRepository
            , IEntityBaseRepository<WarehouseItem> WarehouseItemRepository
            , IEntityBaseRepository<Warehouse_LotItem> Warehouse_LotItemRepository
            )
        {
            _unitOfWork = unitOfWork;
            _CreditInfo = CreditInfo;
            _SafeUEMService = SafeUEMService;
            _SA_POSRepository = SA_POSRepository;
            _CrePagosRepository = CrePagosRepository;
            _MultiCandadoService = MultiCandadoService;
            _CreClienteRepository = CreClienteRepository;
            _CreCreditoRepository = CreCreditoRepository;
            _ParameterRepository = ParameterRepository;
            _CreSA_POSRepository = CreSA_POSRepository;
            _CreParametrosRepository = CreParametrosRepository;
            _CreCancelacionCreditoRepository = CreCancelacionCreditoRepository;
            _CreFoliosAutorizacionRepository = CreFoliosAutorizacionRepository;
            _WarehouseRepository = WarehouseRepository;
            _WarehouseItemRepository = WarehouseItemRepository;
            _Warehouse_LotItemRepository = Warehouse_LotItemRepository;
        }

        public int CrearFolioAutorizacion(string json)
        {
            return CrearFolioAutorizacion(JsonConvert.DeserializeObject<dtoSolicitudFolioAutorizacion>(json));
        }

        public int CrearFolioAutorizacion(dtoSolicitudFolioAutorizacion vm)
        {
            int result = 0; 

            CreFoliosAutorizacion folio = null;

            if (!string.IsNullOrEmpty(vm.BasePath))
            {
                try
                {
                    //  http://localhost:59785/Credit/Cancel/CreditA/66
                    //  IMEI puede ser nulo. Es el caso de créditos que no se han activado (sin registro relacionado en POS)
                    var IMEI = vm.imei;
                    var CreditoId = vm.CreditoId;
                    var CompanyId = vm.CurrentCompanyId;
                    var CurrentUserId = vm.CurrentUserId;
                    var MotivoCancelacion = vm.motivo_cancelacion;

                    CreCancelacionCredito cancelacion = null;

                    string Folder = _CreditInfo.CreditCancelFolder(CompanyId, CreditoId);
                    string FolderINE = RutaCompleta(vm.BasePath, Folder + "/INE");
                    string FolderImagenesCelular = RutaCompleta(vm.BasePath, Folder + "/ImagenesCelular");

                    string INEFrontFileName = string.Empty;
                    string INEBackFileName = string.Empty;
                    string selfieFileName = string.Empty;

                    Directory.CreateDirectory(FolderINE);
                    Directory.CreateDirectory(FolderImagenesCelular);

                    if (vm.ine_frontBase64 != null)
                    {
                        INEFrontFileName = GuardarImagenBase64(vm.ine_frontBase64, FolderINE);
                    }

                    if (vm.ine_backBase64 != null)
                    {
                        INEBackFileName = GuardarImagenBase64(vm.ine_backBase64, FolderINE);
                    }

                    if (vm.selfieBase64 != null)
                    {
                        selfieFileName = GuardarImagenBase64(vm.selfieBase64, FolderINE);
                    }

                    cancelacion = new CreCancelacionCredito
                    {
                        IMEI = IMEI,
                        CreditoId_FK = CreditoId,
                        Selfie = selfieFileName,
                        INEBack = INEBackFileName,
                        Created_Date = DateTime.Now,
                        INEFront = INEFrontFileName,
                        Created_User = CurrentUserId,
                        MotivoCancelacion = MotivoCancelacion
                    };

                    _CreCancelacionCreditoRepository.Add(cancelacion);

                    _unitOfWork.Commit();

                    if (!string.IsNullOrEmpty(IMEI))
                    {
                        if (_CreditInfo.IMEIValido(IMEI, CreditoId))
                        {
                            //if (FotoCelular != null)
                            //{
                            //    foreach (var archivo in FotoCelular)
                            //    {
                            //        if (archivo != null)
                            //        {

                            //            Directory.CreateDirectory(Server.MapPath(FolderImagenesCelular));
                            //            string FilePath = FolderImagenesCelular + "/" + archivo.FileName;
                            //            string fullPath = Server.MapPath(FilePath);
                            //            archivo.SaveAs(fullPath);

                            //            CreCancelacionFotoCel foto = new CreCancelacionFotoCel
                            //            {
                            //                CancelacionCreditoId_FK = cancelacion.Id,
                            //                Created_Date = DateTime.Now,
                            //                Created_User = CurrentUserId,
                            //                Foto = archivo.FileName,
                            //            };
                            //            _CreCancelacionFotoCelRepository.Add(foto);
                            //        }
                            //    }
                            //}
                        }
                    }

                    TipoFolioAutorizacion TipoFolioAutorizacion = 0;
                    TipoFolioAutorizacion = (TipoFolioAutorizacion)Enum.ToObject(typeof(TipoFolioAutorizacion), vm.TipoFolio);


                    folio = new CreFoliosAutorizacion
                    {
                        Created_Date = DateTime.Now,
                        Created_User = CurrentUserId,
                        SolicitanteId_FK = CurrentUserId,
                        SolicitudId_FK = cancelacion.Id,
                        EstatusAprobacion = EstatusFolioAutorizacion.Pendiente,
                        Tipo = TipoFolioAutorizacion
                    };

                    _CreFoliosAutorizacionRepository.Add(folio);
                    _unitOfWork.Commit();

                    //ViewBag.Mensaje = "Se generó el folio " + folio.Id + " para revisión en mesa de control.";




                }
                catch
                {
                    result = 0;
                    //ViewBag.Error = "Se presentó un error inesperado."; CreditPOSHelper.LogError(ex.Message, CurrentUserId, CurrentCompanyId); 
                }

            }

            if (folio != null)
            {
                result = folio.Id;
                //ViewBag.FolioAutorizacionId = folio.Id.ToString();
            }

            return result;
        }

        public object DatosCredito(string Id = null, string Phone = null, int? Credit = null) {
            try
            {

                if (Id is null && Phone is null && Credit is null)
                {
                    return null;
                }

                var credito = _CreCreditoRepository.All.AsNoTracking().Where(
                    a => (Credit == null
                         || a.Id == Credit)
                         && (Phone == null || a.Cliente.Telefono == Phone)
                         && (Id == null || a.Cliente.CURP == Id)
                    ).OrderByDescending(a => a.Created_Date).FirstOrDefault();


                if (credito == null)
                {
                    return null;
                }

                bool PuedeCambiarse = _CreditInfo.PuedeCambiarse(credito.Id);
                bool PuedeCancelarse = _CreditInfo.PuedeCancelarse(credito.Id);
                bool PuedeDevolverse = _CreditInfo.PuedeDevolverse(credito.Id);
                decimal SaldoPendiente = _CreditInfo.SaldoPendiente(credito.Id);
                DateTime? FechaActivacionCredito = credito.FechaActivacionCredito;
                DateTime? FechaMaximaCancelacion = _CreditInfo.FechaMaximaCancelacion(credito.Id);
                DateTime? FechaMaximaDevolucion = _CreditInfo.FechaMaximaDevolucion(credito.Id);

                int FolioAutorizacionId = 0;

                var Cancelacion = _CreCancelacionCreditoRepository.All.AsNoTracking()
                                                                      .Where(a => a.CreditoId_FK == credito.Id)
                                                                      .OrderByDescending(a => a.Created_Date)
                                                                      .FirstOrDefault();

                if (Cancelacion != null)
                {
                    var FolioAutorizacion = _CreFoliosAutorizacionRepository.All.AsNoTracking()
                                                                                .Where(a => a.CancelacionCredito.Id == Cancelacion.Id && (a.Tipo == TipoFolioAutorizacion.CancelacionCredito || a.Tipo == TipoFolioAutorizacion.DevolucionCredito || a.Tipo == TipoFolioAutorizacion.Swap) && (a.EstatusAprobacion == EstatusFolioAutorizacion.Pendiente || a.EstatusAprobacion == EstatusFolioAutorizacion.Aprobado))
                                                                                .OrderByDescending(a => a.Created_Date)
                                                                                .FirstOrDefault();

                    if (FolioAutorizacion != null)
                    {
                        FolioAutorizacionId = FolioAutorizacion.Id;
                    }
                }


                var IMEI = _CreditInfo.IMEIByCredit(credito.Id);

                object result = new
                {
                    Cliente = new
                    {
                        Id = credito.Cliente.Id,
                        NombreCompleto = credito.Cliente.NombreCompleto,
                        DireccionCompleta = credito.Cliente.DireccionCompleta,
                        CURP = credito.Cliente.CURP,
                        Telefono = credito.Cliente.Telefono,
                    },
                    Credito = new
                    {
                        Id = credito.Id,
                        Created_Date = credito.Created_Date.ToString("dd/MM/yyyy"),
                        Vigencia = credito.FehaVigenciaPre.ToString("dd/MM/yyyy"),
                        FechaActivacion = FechaActivacionCredito == null ? _INDEFINIDO_ : FechaActivacionCredito.Value.ToString("dd/MM/yyyy"),
                        Estatus = credito.Estatus.ToString(),
                        PuedeCancelarse = PuedeCancelarse,
                        PuedeDevolverse = PuedeDevolverse,
                        PuedeCambiarse = PuedeCambiarse,
                        FechaMaximaCancelacion = FechaMaximaCancelacion == null ? _INDEFINIDO_ : FechaMaximaCancelacion.Value.ToString("dd/MM/yyyy"),
                        FechaMaximaDevolucion = FechaMaximaDevolucion == null ? _INDEFINIDO_ : FechaMaximaDevolucion.Value.ToString("dd/MM/yyyy"),
                        SaldoPendiente = SaldoPendiente,
                        FolioAutorizacion = FolioAutorizacionId,
                        IMEI = IMEI,
                    }
                };
                return result;

            }
            catch
            {
                return null;
            }
        }

        public CreditServiceResponse <object> DatosClienteCredito(string Id = null, string Phone = null, int? Credit = null)
        {
            try
            {

                if (Id is null && Phone is null && Credit is null)
                {
                    return new CreditServiceResponse<object>
                    {
                        Success = false,
                        Message = _NO_PARAMETERS_,
                        Data = null
                    };

                }

                var credito = _CreCreditoRepository.All.AsNoTracking().Where(
                    a => (Credit == null
                         || a.Id == Credit)
                         && (Phone == null || a.Cliente.Telefono == Phone)
                         && (Id == null || a.Cliente.CURP == Id)
                    ).OrderByDescending(a => a.Created_Date).FirstOrDefault();


                if (credito == null)
                {
                    return new CreditServiceResponse<object>
                    {
                        Success = false,
                        Message = "Crédito no encontrado",
                        Data = null
                    };

                }

                bool PuedeCambiarse = _CreditInfo.PuedeCambiarse(credito.Id);
                bool PuedeCancelarse = _CreditInfo.PuedeCancelarse(credito.Id);
                bool PuedeDevolverse = _CreditInfo.PuedeDevolverse(credito.Id);
                decimal SaldoPendiente = _CreditInfo.SaldoPendiente(credito.Id);
                DateTime? FechaActivacionCredito = credito.FechaActivacionCredito;
                DateTime? FechaMaximaCancelacion = _CreditInfo.FechaMaximaCancelacion(credito.Id);
                DateTime? FechaMaximaDevolucion = _CreditInfo.FechaMaximaDevolucion(credito.Id);

                int FolioAutorizacionId = 0;

                var Cancelacion = _CreCancelacionCreditoRepository.All.AsNoTracking()
                                                                      .Where(a => a.CreditoId_FK == credito.Id)
                                                                      .OrderByDescending(a => a.Created_Date)
                                                                      .FirstOrDefault();

                if (Cancelacion != null)
                {
                    var FolioAutorizacion = _CreFoliosAutorizacionRepository.All.AsNoTracking()
                                                                                .Where(a => a.CancelacionCredito.Id == Cancelacion.Id && (a.Tipo == TipoFolioAutorizacion.CancelacionCredito || a.Tipo == TipoFolioAutorizacion.DevolucionCredito || a.Tipo == TipoFolioAutorizacion.Swap) && (a.EstatusAprobacion == EstatusFolioAutorizacion.Pendiente || a.EstatusAprobacion == EstatusFolioAutorizacion.Aprobado))
                                                                                .OrderByDescending(a => a.Created_Date)
                                                                                .FirstOrDefault();

                    if (FolioAutorizacion != null)
                    {
                        FolioAutorizacionId = FolioAutorizacion.Id;
                    }
                }


                var IMEI = _CreditInfo.IMEIByCredit(credito.Id);

                object result = new
                {
                    Cliente = new
                    {
                        Id = credito.Cliente.Id,
                        NombreCompleto = credito.Cliente.NombreCompleto,
                        DireccionCompleta = credito.Cliente.DireccionCompleta,
                        CURP = credito.Cliente.CURP,
                        Telefono = credito.Cliente.Telefono,
                    },
                    Credito = new
                    {
                        Id = credito.Id,
                        Created_Date = credito.Created_Date.ToString("dd/MM/yyyy"),
                        Vigencia = credito.FehaVigenciaPre.ToString("dd/MM/yyyy"),
                        FechaActivacion = FechaActivacionCredito == null ? _INDEFINIDO_ : FechaActivacionCredito.Value.ToString("dd/MM/yyyy"),
                        Estatus = credito.Estatus.ToString(),
                        PuedeCancelarse = PuedeCancelarse,
                        PuedeDevolverse = PuedeDevolverse,
                        PuedeCambiarse = PuedeCambiarse,
                        FechaMaximaCancelacion = FechaMaximaCancelacion == null ? _INDEFINIDO_ : FechaMaximaCancelacion.Value.ToString("dd/MM/yyyy"),
                        FechaMaximaDevolucion = FechaMaximaDevolucion == null ? _INDEFINIDO_ : FechaMaximaDevolucion.Value.ToString("dd/MM/yyyy"),
                        SaldoPendiente = SaldoPendiente,
                        FolioAutorizacion = FolioAutorizacionId,
                        IMEI = IMEI,
                    }
                };
                return new CreditServiceResponse<object>
                {
                    Success = true,
                    Message = string.Empty,
                    Data = result
                };

            }
            catch (Exception ex)
            {
                return new CreditServiceResponse<object>
                {
                    Success = false,
                    Message = string.Empty,
                    Data = ex.Message
                };
            }
        }

        public object DatosUltimoCredito(string CURP = "", int? ClienteId = null)
        {

            

            try
            {

                if (string.IsNullOrEmpty(CURP) && ClienteId is null)
                    return ObjUltimoCredito();

                if (string.IsNullOrEmpty(CURP))
                    CURP = null;

                CreCliente cliente = null;
                CreCredito credito = null;
                CreAmortizacion pago = null;

                cliente = _CreClienteRepository.All.AsNoTracking().Where(
                    a => (CURP == null
                          || a.CURP == CURP)
                         && (ClienteId == null || a.Id == ClienteId)
                    ).FirstOrDefault();

                if (cliente == null)
                    return ObjUltimoCredito();

                credito = _CreCreditoRepository.All.AsNoTracking().Where(
                    a => a.ClienteId_FK == cliente.Id
                         && a.Activo == false
                         && a.Estatus == EstatusCredito.TerminadoCorrecto
                    ).OrderByDescending(a => a.Created_Date).FirstOrDefault();

                if (credito == null)
                    return ObjUltimoCredito();

                //pago = _CrePagosRepository.All.AsNoTracking().Where(a => a.CreditoId_FK == credito.Id).OrderByDescending(a => a.FechaPago).FirstOrDefault();
                pago = credito.Amortizaciones.LastOrDefault();
            
                //if (pago.FechaPago > pago.FechaVencim)
                //    return null;

                object result = new
                {
                    Cliente = new
                    {
                        Id = credito.Cliente.Id,
                        NombreCompleto = credito.Cliente.NombreCompleto,
                        DireccionCompleta = credito.Cliente.DireccionCompleta,
                        CURP = credito.Cliente.CURP,
                        Telefono = credito.Cliente.Telefono,
                    },
                    Credito = new
                    {
                        Id = credito.Id,
                        Created_Date = credito.Created_Date.ToString("dd/MM/yyyy"),
                        TotalCredito = credito.TotalCredito.ToString("C"),
                        MontoPreAutorizado = credito.MontoPreAutorizado.ToString("C"),
                        FechaActivacion = credito.FechaActivacionCredito.Value.ToString("dd/MM/yyyy"),
                        Estatus = credito.Estatus.ToString(),
                        FechaUltimoPago = pago.Created_Date.ToString("dd/MM/yyyy")
                    }
                };
                return result;
            }
            catch
            {
                return ObjUltimoCredito();
            }
        }

        public object DatosClientePorIdVenta(int SA_POSId)
        {
            var result = new { PhoneNumber = "", Email = "", ProspectName = "" };
            try
            {
                var rel = _CreSA_POSRepository.GetSingle(a => a.SA_POSId == SA_POSId);
                if (rel != null)
                {
                    result = new { PhoneNumber = rel.Credito.Cliente.Telefono, Email = rel.Credito.Cliente.Email, ProspectName = rel.Credito.Cliente.NombreCompleto };
                }
            }
            catch { result = new { PhoneNumber = "", Email = "", ProspectName = "" }; }
            return result;
        }

        public object DatosClientePorTicketVenta(string Ticket)
        {
            var result = new { PhoneNumber = "", Email = "", ProspectName = "" };
            try
            {
                var SA_POS = _SA_POSRepository.All.AsNoTracking().Where(a => a.Folio == Ticket).FirstOrDefault();

                var rel = _CreSA_POSRepository.GetSingle(a => a.SA_POSId == SA_POS.Id);
                if (rel != null)
                {
                    result = new { PhoneNumber = rel.Credito.Cliente.Telefono, Email = rel.Credito.Cliente.Email, ProspectName = rel.Credito.Cliente.NombreCompleto };
                }
            }
            catch { result = new { PhoneNumber = "", Email = "", ProspectName = "" }; }
            return result;
        }


        public List<dtoCreditoOtorgadoPorFecha> CreditosOtorgadosPorFecha(DateTime? date = null)
        {
            DateTime dt = date == null ? DateTime.Now : date.Value;
            DateTime StartDate = new DateTime(dt.Year, dt.Month, dt.Day);
            DateTime EndDate = StartDate.AddHours(23).AddMinutes(59).AddSeconds(59);
            List<dtoCreditoOtorgadoPorFecha> vm = new List<dtoCreditoOtorgadoPorFecha>();
            foreach (var credito in _CreCreditoRepository.All.AsNoTracking().Where(a => DbFunctions.TruncateTime(a.Created_Date) >= StartDate && DbFunctions.TruncateTime(a.Created_Date) <= EndDate).ToList())
            {
                var item = new dtoCreditoOtorgadoPorFecha();
                item.ClienteId_FK = credito.ClienteId_FK;
                item.Cliente_NombreCompleto = credito.Cliente.NombreCompleto;
                item.Created_Date = credito.Created_Date;
                item.CreditoId_FK = credito.Id;
                item.DescripcionProductoCredito = credito.DescripcionProducto;
                item.MontoPreAutorizado = credito.MontoPreAutorizado;
                item.WarehouseId_FK = credito.WarehouseId_FK;
                item.Warehouse_Code = credito.Warehouse.Code;
                item.Warehouse_Name = credito.Warehouse.Name;
                item.EsRenovacion = EsRenovacion(credito.ClienteId_FK, credito.Id);
                vm.Add(item);
            }
            return vm;
        }

        public bool TelefonoExiste(string CelCreditoTotal)
        {
            var data = _CreClienteRepository.FindBy(a => a.Telefono == CelCreditoTotal).Select(a => a.Telefono).FirstOrDefault();
            return data != null;
        }

        public dtoDatosCredito DatosCreditoV1(int Id)
        {
            dtoDatosCredito vm = new dtoDatosCredito();
            var credito = _CreCreditoRepository.All.AsNoTracking().Where(a => a.Id == Id).FirstOrDefault();
            if (credito != null)
            {
                vm = new dtoDatosCredito(credito);
            }
            return vm;
        }


        public CreditServiceResponse<dtoDatosCredito> DatosCredito(int Id)
        {
            var credito = _CreCreditoRepository.All.AsNoTracking().Where(a => a.Id == Id).FirstOrDefault();
            if (credito == null)
            {
                return new CreditServiceResponse<dtoDatosCredito>
                {
                    Success = false,
                    Message = "Crédito no encontrado",
                    Data = null
                };
            }

            dtoDatosCredito vm = new dtoDatosCredito(credito);
            return new CreditServiceResponse<dtoDatosCredito>
            {
                Success = true,
                Data = vm
            };
        }




        #region Enrolamiento

        public async Task<object> SearchForEnroll(string IMEI, int CurrentUserWarehouseId, int CreditoId, int CurrentUserId, int CurrentCompanyId)
        {
            int CandadoId_FK = 0;
            string Vinculacion = string.Empty;
            string DeviceType = null;
            var result = new
            {
                Found = false,
                EnrollTime = new DateTime(1970, 1, 1),
                PeriodoIncubacionCompleto = false,
                DeviceType = DeviceType,
                LastOffline = new DateTime(1970, 1, 1),
                LastOnline = new DateTime(1970, 1, 1),
                Message = string.Empty,
                CandadoId = CandadoId_FK,
                Vinculacion = Vinculacion,
                DeviceStatus = 0
            };

            if (_CreditInfo.VerificarSiIMEIYaEstaAsignado(IMEI))
            {
                result = new
                {
                    Found = false,
                    EnrollTime = new DateTime(1970, 1, 1),
                    PeriodoIncubacionCompleto = false,
                    DeviceType = DeviceType,
                    LastOffline = new DateTime(1970, 1, 1),
                    LastOnline = new DateTime(1970, 1, 1),
                    Message = "Este IMEI ya está asignado a un crédito activo.",
                    CandadoId = CandadoId_FK,
                    Vinculacion = Vinculacion,
                    DeviceStatus = 0
                };

            }
            else
            {
                try
                {
                    var Warehouse_LotItem = GetDevice(IMEI, CurrentUserWarehouseId, CurrentCompanyId);
                    if (Warehouse_LotItem != null)
                    {
                        DeviceType = Warehouse_LotItem.Warehouse_Lot.WarehouseItem.Article.Classification_8.Name;
                        if (Warehouse_LotItem.Warehouse_Lot.WarehouseItem.Article.CreArticulo != null)
                        {
                            if (Warehouse_LotItem.Warehouse_Lot.WarehouseItem.Article.CreArticulo.CandadoId_FK != null)
                            {
                                CandadoId_FK = Warehouse_LotItem.Warehouse_Lot.WarehouseItem.Article.CreArticulo.CandadoId_FK.Value;
                                Vinculacion = Warehouse_LotItem.Warehouse_Lot.WarehouseItem.Article.CreArticulo.CandadoAsignado.Vinculacion.ToString();
                            }
                        }
                    }
                }
                catch { CandadoId_FK = 0; Vinculacion = string.Empty; }

                if (CandadoId_FK == 0)
                {
                    result = new
                    {
                        Found = false,
                        EnrollTime = new DateTime(1970, 1, 1),
                        PeriodoIncubacionCompleto = false,
                        DeviceType = DeviceType,
                        LastOffline = new DateTime(1970, 1, 1),
                        LastOnline = new DateTime(1970, 1, 1),
                        Message = "Este modelo de equipo no tiene un candado asignado.",
                        CandadoId = CandadoId_FK,
                        Vinculacion = Vinculacion,
                        DeviceStatus = 0
                    };
                }
                else
                {
                    try
                    {
                        HttpResponseMessage response = null;

                        IMultiCandadoService multiCandadoService = new MultiCandadoService();
                        response = await _MultiCandadoService.SearchForEnroll(IMEI, CreditoId, CurrentUserId, CandadoId_FK);

                        if (response != null)
                        {
                            var content = response.Content.ReadAsStringAsync();
                            var msg = await response.Content.ReadAsStringAsync();
                            SearchDeviceMessage message = new SearchDeviceMessage();
                            var device = JsonConvert.DeserializeObject<DeviceInfo>(content.Result);
                            switch (response.StatusCode)
                            {
                                case System.Net.HttpStatusCode.OK:
                                    var PeriodoIncubacion = _CreditInfo.ParamValueInteger("ParametrosGenerales", "PeriodoIncubacionApple");
                                    DateTime dt = device.EnrollTime.AddDays(PeriodoIncubacion);
                                    dt = new DateTime(dt.Year, dt.Month, dt.Day, 23, 59, 59);
                                    bool PeriodoIncubacionCompleto = DateTime.Now > dt;
                                    result = new
                                    {
                                        Found = true,
                                        EnrollTime = device.EnrollTime,
                                        PeriodoIncubacionCompleto = PeriodoIncubacionCompleto,
                                        DeviceType = DeviceType,
                                        LastOffline = device.LastOffline,
                                        LastOnline = device.LastOnline,
                                        Message = string.Empty,
                                        CandadoId = CandadoId_FK,
                                        Vinculacion = Vinculacion,
                                        DeviceStatus = device.DeviceStatus
                                    };
                                    break;
                                case System.Net.HttpStatusCode.NotFound:
                                    result = new
                                    {
                                        Found = false,
                                        EnrollTime = new DateTime(1970, 1, 1),
                                        PeriodoIncubacionCompleto = false,
                                        DeviceType = DeviceType,
                                        LastOffline = new DateTime(1970, 1, 1),
                                        LastOnline = new DateTime(1970, 1, 1),
                                        Message = string.Empty,
                                        CandadoId = CandadoId_FK,
                                        Vinculacion = Vinculacion,
                                        DeviceStatus = 0
                                    };
                                    break;
                                default:
                                    message = JsonConvert.DeserializeObject<SearchDeviceMessage>(msg);
                                    result = new
                                    {
                                        Found = false,
                                        EnrollTime = new DateTime(1970, 1, 1),
                                        PeriodoIncubacionCompleto = false,
                                        DeviceType = DeviceType,
                                        LastOffline = new DateTime(1970, 1, 1),
                                        LastOnline = new DateTime(1970, 1, 1),
                                        Message = message.Message.Trim(),
                                        CandadoId = CandadoId_FK,
                                        Vinculacion = Vinculacion,
                                        DeviceStatus = 0
                                    };
                                    break;
                            }
                        }
                    }
                    catch
                    {
                        result = new
                        {
                            Found = false,
                            EnrollTime = new DateTime(1970, 1, 1),
                            PeriodoIncubacionCompleto = false,
                            DeviceType = DeviceType,
                            LastOffline = new DateTime(1970, 1, 1),
                            LastOnline = new DateTime(1970, 1, 1),
                            Message = string.Empty,
                            CandadoId = CandadoId_FK,
                            Vinculacion = Vinculacion,
                            DeviceStatus = 0
                        };
                    }

                }

            }


            return result;
        }

        public async Task<object> SearchDevice(string IMEI, int CurrentUserWarehouseId, int CreditoId, int CurrentUserId, int CurrentCompanyId)
        {
            int CandadoId_FK = 0;
            string Vinculacion = string.Empty;
            string DeviceType = null;

            var result = new
            {
                Found = false,
                EnrollTime = new DateTime(1970, 1, 1),
                PeriodoIncubacionCompleto = false,
                DeviceType = DeviceType,
                LastOffline = new DateTime(1970, 1, 1),
                LastOnline = new DateTime(1970, 1, 1),
                Message = string.Empty,
                CandadoId = CandadoId_FK,
                Vinculacion = Vinculacion
            };

            try
            {
                var Warehouse_LotItem = GetDevice(IMEI, CurrentUserWarehouseId, CurrentCompanyId);
                if (Warehouse_LotItem != null)
                {
                    DeviceType = Warehouse_LotItem.Warehouse_Lot.WarehouseItem.Article.Classification_8.Name;
                    if (Warehouse_LotItem.Warehouse_Lot.WarehouseItem.Article.CreArticulo != null)
                    {
                        if (Warehouse_LotItem.Warehouse_Lot.WarehouseItem.Article.CreArticulo.CandadoId_FK != null)
                        {
                            CandadoId_FK = Warehouse_LotItem.Warehouse_Lot.WarehouseItem.Article.CreArticulo.CandadoId_FK.Value;
                            Vinculacion = Warehouse_LotItem.Warehouse_Lot.WarehouseItem.Article.CreArticulo.CandadoAsignado.Vinculacion.ToString();
                        }
                    }
                }
            }
            catch { CandadoId_FK = 0; Vinculacion = string.Empty; }

            if (CandadoId_FK == 0)
            {
                result = new
                {
                    Found = false,
                    EnrollTime = new DateTime(1970, 1, 1),
                    PeriodoIncubacionCompleto = false,
                    DeviceType = DeviceType,
                    LastOffline = new DateTime(1970, 1, 1),
                    LastOnline = new DateTime(1970, 1, 1),
                    Message = "Este modelo de equipo no tiene un candado asignado.",
                    CandadoId = CandadoId_FK,
                    Vinculacion = Vinculacion
                };
            }
            else
            {
                try
                {
                    HttpResponseMessage response = null;

                    IMultiCandadoService multiCandadoService = new MultiCandadoService();
                    response = await _MultiCandadoService.Search(IMEI, CreditoId, CurrentUserId, CandadoId_FK);

                    if (response != null)
                    {
                        var content = response.Content.ReadAsStringAsync();
                        var msg = await response.Content.ReadAsStringAsync();
                        SearchDeviceMessage message = new SearchDeviceMessage();
                        var device = JsonConvert.DeserializeObject<DeviceInfo>(content.Result);
                        switch (response.StatusCode)
                        {
                            case System.Net.HttpStatusCode.OK:
                                var PeriodoIncubacion = _CreditInfo.ParamValueInteger("ParametrosGenerales", "PeriodoIncubacionApple");
                                DateTime dt = device.EnrollTime.AddDays(PeriodoIncubacion);
                                dt = new DateTime(dt.Year, dt.Month, dt.Day, 23, 59, 59);
                                bool PeriodoIncubacionCompleto = DateTime.Now > dt;
                                result = new
                                {
                                    Found = true,
                                    EnrollTime = device.EnrollTime,
                                    PeriodoIncubacionCompleto = PeriodoIncubacionCompleto,
                                    DeviceType = DeviceType,
                                    LastOffline = device.LastOffline,
                                    LastOnline = device.LastOnline,
                                    Message = string.Empty,
                                    CandadoId = CandadoId_FK,
                                    Vinculacion = Vinculacion
                                };
                                break;
                            case System.Net.HttpStatusCode.NotFound:
                                result = new
                                {
                                    Found = false,
                                    EnrollTime = new DateTime(1970, 1, 1),
                                    PeriodoIncubacionCompleto = false,
                                    DeviceType = DeviceType,
                                    LastOffline = new DateTime(1970, 1, 1),
                                    LastOnline = new DateTime(1970, 1, 1),
                                    Message = string.Empty,
                                    CandadoId = CandadoId_FK,
                                    Vinculacion = Vinculacion
                                };
                                break;
                            default:
                                message = JsonConvert.DeserializeObject<SearchDeviceMessage>(msg);
                                result = new
                                {
                                    Found = false,
                                    EnrollTime = new DateTime(1970, 1, 1),
                                    PeriodoIncubacionCompleto = false,
                                    DeviceType = DeviceType,
                                    LastOffline = new DateTime(1970, 1, 1),
                                    LastOnline = new DateTime(1970, 1, 1),
                                    Message = message.Message.Trim(),
                                    CandadoId = CandadoId_FK,
                                    Vinculacion = Vinculacion
                                };
                                break;
                        }
                    }
                }
                catch
                {
                    result = new
                    {
                        Found = false,
                        EnrollTime = new DateTime(1970, 1, 1),
                        PeriodoIncubacionCompleto = false,
                        DeviceType = DeviceType,
                        LastOffline = new DateTime(1970, 1, 1),
                        LastOnline = new DateTime(1970, 1, 1),
                        Message = string.Empty,
                        CandadoId = CandadoId_FK,
                        Vinculacion = Vinculacion
                    };
                }

            }

            return result;
        }

        public async Task<object> EnrollDevice(string imei, int CandadoId, int CurrentUserId)
        {
            var result = new { _UploadId = string.Empty, Error = string.Empty };
            try
            {
                var response = await _MultiCandadoService.Enroll(imei, CandadoId, CurrentUserId);
                if (response != null)
                {
                    var content = response.Content.ReadAsStringAsync();
                    var upload = JsonConvert.DeserializeObject<_UploadId>(content.Result);
                    if (response.StatusCode == System.Net.HttpStatusCode.OK)
                    {
                        result = new { _UploadId = upload.UploadId, Error = string.Empty };
                    }
                    else
                    {
                        result = new { _UploadId = upload.UploadId, Error = upload.Message };
                    }
                }
            }
            catch (Exception ex) { result = new { _UploadId = string.Empty, Error = ex.Message }; }
            return result;
        }


        private Warehouse_LotItem GetDevice(string imei, int CurrentUserWarehouseId, int CurrentCompanyId)
        {
            List<string> GruposVenta = ObtenerGruposVenta();

            return _Warehouse_LotItemRepository.FindBy(
                    x => x.Warehouse_Lot.WarehouseItem.Warehouse.Cat_CompanyId_FK == CurrentCompanyId &&
                    x.Warehouse_Lot.WarehouseItem.WHS_WarehouseId_FK == CurrentUserWarehouseId &&
                    x.NoSerie.ToUpper().Contains(imei.ToUpper()) &&
                    !x.Finished &&
                    (GruposVenta.Contains(x.Warehouse_Lot.WarehouseItem.Article.SubGroup.Group.Code)))
                    .AsNoTracking()
                    .FirstOrDefault();
        }

        private List<string> ObtenerGruposVenta()
        {
            List<string> GruposVenta = new List<string>();
            var param = _ParameterRepository.All.Where(a => a.Category == "CreditPOS" && a.Name == "GruposVenta").FirstOrDefault().Value;
            if (param != null)
            {
                string valor = param.Trim();
                if (valor.IndexOf(",") > -1)
                {
                    var arr = valor.Split(',');
                    foreach (var s in arr)
                    {
                        GruposVenta.Add(s.Trim());
                    }
                }
                else
                {
                    GruposVenta.Add(valor);
                }
            }

            return GruposVenta;
        }


        internal class SearchDeviceMessage
        {
            public string Message { get; set; }
        }

        internal class DeviceInfo
        {
            public DateTime EnrollTime { get; set; }
            public string DeviceType { get; set; }
            public DateTime LastOffline { get; set; }
            public DateTime LastOnline { get; set; }
            public int DeviceStatus { get; set; }
        }

        internal class _UploadId
        {
            public string UploadId { get; set; }
            public string Message { get; set; }
        }


        #endregion


        private string GuardarImagenBase64(string ImageSrc, string Folder)
        {
            string NombreArchivo = string.Empty;
            try
            {
                var img = Helpers.Utilities.Base64ToImage(ImageSrc);
                NombreArchivo = Guid.NewGuid().ToString() + ".jpg";
                string FilePath = Folder + "/" + NombreArchivo;
                string fullPath = FilePath;
                img.Save(fullPath);
            }
            catch { }
            return NombreArchivo;

        }

        private string RutaCompleta(string BasePath, string FolderPath)
        {
            return BasePath + FolderPath;
        }

        private void GuardarArchivo(string directoryPath, string filePath, string content)
        {
            // Create the directory if it doesn't exist
            Directory.CreateDirectory(directoryPath);

            // Create the file and write to it
            File.WriteAllText(Path.Combine(directoryPath, filePath), content);
        }

        private object ObjUltimoCredito()
        {
            object result = new
            {
                Cliente = new
                {
                    Id = string.Empty,
                    NombreCompleto = string.Empty,
                    DireccionCompleta = string.Empty,
                    CURP = string.Empty,
                    Telefono = string.Empty,
                },
                Credito = new
                {
                    Id = string.Empty,
                    Created_Date = string.Empty,
                    TotalCredito = string.Empty,
                    MontoPreAutorizado = string.Empty,
                    FechaActivacion = string.Empty,
                    Estatus = string.Empty,
                    FechaUltimoPago = string.Empty
                }
            };

            return result;
        }

        private bool EsRenovacion(int ClienteId_FK, int CreditoId_FK)
        {
            var credito_anterior = _CreCreditoRepository.All.AsNoTracking().OrderByDescending(a => a.Created_Date).Where(a => a.ClienteId_FK == ClienteId_FK && a.Id != CreditoId_FK).FirstOrDefault();
            if (credito_anterior == null)
            {
                return false;
            }
            if (credito_anterior.Estatus == EstatusCredito.TerminadoCorrecto)
            {
                return true;
            }
            return false;

        }



    }
}
