using ITNS.ERP.Controllers;
using ITNS.ERP.Data.Infrastructure;
using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Model;
using ITNS.ERP.Services.Credit.Info;
using ITNS.ERP.Web.ViewModels.Credit;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using ITNS.ERP.Web.Helpers;
using ITNS.ERP.Services.Credit.Pago;
using ITNS.ERP.Web.Helpers.MappingEntitiesToVM;
using ITNS.ERP.Web.Helpers.Credit;
using System.Net.Http;
using System.Threading.Tasks;
using Newtonsoft.Json;
using System.Data.Entity;
using ITNS.ERP.Services.Credit.Services;
using System.IO;
using ITNS.ERP.Services.Notification;
using ITNSPDF;

namespace ITNS.ERP.Web.Areas.NC.Controllers
{

    public class SalesController : BaseController
    {
        private readonly IEntityBaseRepository<CreArticuloSocio> _CreArticuloSocioRepository;
        private readonly IEntityBaseRepository<Article> _CreArticleRepository;
        private readonly IEntityBaseRepository<CreArticuloPrecio> _CreArticuloPrecioRepository;
        private readonly IEntityBaseRepository<CreMarca> _CreMarcaRepository;
        private readonly IEntityBaseRepository<CreCredito> _CreCreditoRepository;
        private readonly IEntityBaseRepository<CreArticulo> _CreArticuloRepository;
        private readonly IEntityBaseRepository<CreDispositivo> _CreDispositivoRepository;
        public readonly IEntityBaseRepository<CreCancelacionCredito> _CreCancelacionCreditoRepository;
        public readonly IEntityBaseRepository<CreFoliosAutorizacion> _CreFoliosAutorizacionRepository;
        public readonly IEntityBaseRepository<CreCandado> _CreCandadoRepository;
        private readonly IMultiCandadoService _MultiCandadoService;
        private readonly ISMSMasivosService _SMSMasivosService;
        private readonly IEntityBaseRepository<CreCliente> _CreClienteRepository;
        private readonly IEntityBaseRepository<CreParametros> _CreParametrosRepository;
        private readonly IEntityBaseRepository<CreAmortizacion> _CreAmortizacionRepository;

        private readonly IEntityBaseRepository<CreArticuloCaracteristica> _CreArticuloCaracteristicaRepository;
        private readonly IEntityBaseRepository<CreTipoProductoCaracteristica> _CreTipoProductoCaracteristicaRepository;

        // POS
        private readonly IEntityBaseRepository<Warehouse> _WarehouseRepository;
        private readonly IEntityBaseRepository<Customer> _CustomerRepository;
        // POS

        private readonly Sqids.SqidsEncoder _sqids;
        private readonly ICreditInfoService _CreditInfoService;
        private readonly INotificationServices _NotificationServices;

        private readonly ICreditPOSService _CreditPOSService;

        private readonly ITruoraService _TruoraService;

        private readonly ICreditInvoiceService _CreditInvoiceService;

        private readonly ICreditInfoService CreditInfoService;


        public SalesController(
            IUnitOfWork unitOfWork
            , IEntityBaseRepository<CreArticuloSocio> CreArticuloSocioRepository
            , IEntityBaseRepository<CreArticuloPrecio> CreArticuloPrecioRepository
            , IEntityBaseRepository<Article> CreArticleRepository
            , IEntityBaseRepository<CreMarca> CreMarcaRepository
            , IEntityBaseRepository<CreCredito> CreCreditoRepository
            , IEntityBaseRepository<CreArticulo> CreArticuloRepository
            , IEntityBaseRepository<CreDispositivo> CreDispositivoRepository
            , IEntityBaseRepository<CreCancelacionCredito> CreCancelacionCreditoRepository
            , IEntityBaseRepository<CreFoliosAutorizacion> CreFoliosAutorizacionRepository
            , IEntityBaseRepository<CreCandado> CreCandadoRepository
            , IEntityBaseRepository<CreCliente> CreClienteRepository
            , IEntityBaseRepository<CreParametros> CreParametrosRepository
            , IEntityBaseRepository<CreAmortizacion> CreAmortizacionRepository
            , IMultiCandadoService MultiCandadoService
            , ISMSMasivosService SMSMasivosService

            // POS
            , IEntityBaseRepository<Warehouse> WarehouseRepository
            , IEntityBaseRepository<Customer> CustomerRepository
            // POS

            , IEntityBaseRepository<CreArticuloCaracteristica> CreArticuloCaracteristicaRepository
            , IEntityBaseRepository<CreTipoProductoCaracteristica> CreTipoProductoCaracteristicaRepository


            , Sqids.SqidsEncoder sqids
            , ICreditInfoService CreditInfoService
            , INotificationServices NotificationServices

            , ICreditPOSService CreditPOSService
            , ITruoraService TruoraService
            , ICreditInvoiceService CreditInvoiceService

        ) : base(unitOfWork)
        {
            _CreArticleRepository = CreArticleRepository;
            _CreMarcaRepository = CreMarcaRepository;
            _CreCreditoRepository = CreCreditoRepository;
            _CreArticuloRepository = CreArticuloRepository;
            _CreDispositivoRepository = CreDispositivoRepository;
            _CreCancelacionCreditoRepository = CreCancelacionCreditoRepository;
            _CreFoliosAutorizacionRepository = CreFoliosAutorizacionRepository;
            _MultiCandadoService = MultiCandadoService;
            _SMSMasivosService = SMSMasivosService;
            _CreCandadoRepository = CreCandadoRepository;
            _CreClienteRepository = CreClienteRepository;
            _CreAmortizacionRepository = CreAmortizacionRepository;
            _CreArticuloPrecioRepository = CreArticuloPrecioRepository;
            _CreArticuloSocioRepository = CreArticuloSocioRepository;

            // POS
            _WarehouseRepository = WarehouseRepository;
            _CustomerRepository = CustomerRepository;
            // POS

            _sqids = sqids;
            _CreditInfoService = CreditInfoService;
            _NotificationServices = NotificationServices;
            _CreParametrosRepository = CreParametrosRepository;

            _CreArticuloCaracteristicaRepository = CreArticuloCaracteristicaRepository;
            _CreTipoProductoCaracteristicaRepository = CreTipoProductoCaracteristicaRepository;

            _CreditPOSService = CreditPOSService;
            _TruoraService = TruoraService;
            _CreditInvoiceService = CreditInvoiceService;
        }

        public ActionResult Index()
        {
            return View();
        }

        public ActionResult Equipo(string cre="")
        {
            if (string.IsNullOrEmpty(cre))
                return RedirectToAction("SearchCredit");

            CreDatosCreditoVM vm = null;
            ViewBag.cre = cre;
            ViewBag.EstatusCredito = "Pre Autorizado";
            ViewBag.SucursalId_FK = CurrentUserWarehouseId;
            ViewBag.OrigenCredito = OrigenCredito.Financiero.ToString();
            if (!string.IsNullOrEmpty(cre))
            {
                vm = DatosCredito(_sqids.Decode(cre)[0], OrigenCredito.Financiero);
                if (vm != null)
                {
                    ViewBag.OrigenCredito = vm.OrigenCredito;
                    ViewBag.SocioId_FK = vm.SocioId_FK;
                }
            }
            ViewBag.CurrentUserWarehouseId = CurrentUserWarehouseId;
            return View(vm);
        }

        public ActionResult POS(string cre = "")
        {
            CreDatosCreditoVM vm = null;
            ViewBag.cre = cre;
            ViewBag.EstatusCredito = "Pre Autorizado";
            ViewBag.SucursalId_FK = CurrentUserWarehouseId;
            ViewBag.OrigenCredito = OrigenCredito.POS.ToString();
            if (!string.IsNullOrEmpty(cre))
            {
                vm = DatosCredito(_sqids.Decode(cre)[0], OrigenCredito.POS);
                if (vm != null)
                {
                    ViewBag.OrigenCredito = vm.OrigenCredito;
                }
            }
            ViewBag.CurrentUserWarehouseId = CurrentUserWarehouseId;
            return View("Equipo", vm);
        }

        public ActionResult BuscarArticulos(int SocioId_FK = 0, decimal PrecioInicial = 0, decimal PrecioFinal = 0)
        {

            var ArticulosSocio = ModelosPorSocio(SocioId_FK);

            List<object> items = new List<object>();
            try
            {
                foreach (var marca in _CreMarcaRepository.All.AsNoTracking().Where(a=>a.Activo))
                {
                    foreach (var articulo in marca.Articulos.Where(a=>a.Activo))
                    {
                        if (articulo.Activo)
                        {
                            if (articulo.CandadoId_FK != null)
                            {
                                if (articulo.PrecioListaSugerido != null)
                                {

                                    if (ArticulosSocio.Contains(articulo.Id))
                                    {
                                        var PrecioSocio = _CreArticuloPrecioRepository.GetSingle(a => a.SocioId_FK == SocioId_FK);

                                        List<CreArticuloCaracteristicasVM> vm = new List<CreArticuloCaracteristicasVM>();

                                        var CaracteristicasArticulo = _CreArticuloCaracteristicaRepository.All.AsNoTracking().Where(a => a.ArticuloId_FK == articulo.Id).ToList();
                                        var TipoProductoCaracteristicas = _CreTipoProductoCaracteristicaRepository.All.AsNoTracking().Where(a => a.Id == articulo.TipoProductoId_FK);

                                        foreach (var TipoProductoCaracteristica in _CreTipoProductoCaracteristicaRepository.All.AsNoTracking().Where(a => a.TipoProductoId_FK == articulo.TipoProductoId_FK))
                                        {
                                            int Id = 0;
                                            string Valor = string.Empty;
                                            if (CaracteristicasArticulo != null)
                                            {
                                                var item = CaracteristicasArticulo.FirstOrDefault(b => b.TipoProductoCaracteristicaId_FK == TipoProductoCaracteristica.Id);
                                                if (item != null)
                                                {
                                                    Id = item.Id;
                                                    Valor = item.Valor;
                                                }
                                            }
                                            vm.Add(new CreArticuloCaracteristicasVM
                                            {
                                                Id = Id,
                                                ArticuloId_FK = articulo.Id,
                                                TipoProductoCaracteristicaId_FK = TipoProductoCaracteristica.Id,
                                                Nombre = TipoProductoCaracteristica.Nombre,
                                                Alias = TipoProductoCaracteristica.Nombre.ToLower().Replace(" ", "-"),
                                                Valor = Valor
                                            });
                                        }

                                        items.Add(new
                                        {
                                            Codigo = articulo.Codigo,
                                            Descripcion = marca.Nombre + " " + articulo.Modelo,
                                            Marca = marca.Nombre,
                                            Precio = PrecioSocio == null ? articulo.PrecioListaSugerido : PrecioSocio.Precio,
                                            Minimo = articulo.PrecioMinimo,
                                            Maximo = articulo.PrecioMaximo,
                                            CandadoId_FK = articulo.CandadoId_FK ?? 0,
                                            Id = articulo.Id,
                                            IMEI = string.Empty,
                                            Caracteristicas = vm.ToList(),
                                            Imagen = articulo.Imagen
                                        });

                                    }


                                }
                            }
                        }
                    }
                }
            }
            catch { items = new List<object>(); }
            return Json(items);
        }

        public ActionResult Create()
        {
            List<CreMarcaVM> vm = new List<CreMarcaVM>();
            try
            {
                foreach (var marca in _CreMarcaRepository.All)
                    vm.Add(new CreMarcaVM(marca));
            }
            catch { }
            return View(vm);
        }

        public ActionResult SearchCredit()
        {
            ViewBag.EstatusCredito = "Pre Autorizado";
            ViewBag.CURP = string.Empty;
            ViewBag.Phone = string.Empty;
            ViewBag.Credit = string.Empty;
            return View();
        }

        [HttpPost]
        public ActionResult FindCredit(DatosCotizador datos)
        {
            ViewBag.EstatusCredito = "Pre Autorizado";
            ViewBag.CURP = string.Empty;
            ViewBag.Phone = string.Empty;
            ViewBag.Credit = string.Empty;
            ViewBag.Articulo = datos.Articulo;
            ViewBag.ArticuloPrecio = datos.Precio;
            ViewBag.IMEI = datos.IMEI;
            ViewBag.Candado = datos.Candado;
            return View("SearchCredit");
        }

        [HttpPost]
        public ActionResult SearchCredit(DatosCliente datos)
        {
            if (string.IsNullOrEmpty(datos.CURP) && string.IsNullOrEmpty(datos.Phone) && string.IsNullOrEmpty(datos.Credit))
                return RedirectToAction("SearchCredit");

            ViewBag.EstatusCredito = "Pre Autorizado";
            ViewBag.CURP = datos.CURP;
            ViewBag.Phone = datos.Phone;
            ViewBag.Credit = datos.Credit;
            ViewBag.Articulo = datos.Articulo;
            ViewBag.IMEI = datos.IMEI;
            ViewBag.ArticuloPrecio = datos.Precio;
            ViewBag.Candado= datos.Candado;
            ViewBag.OrigenCredito = datos.OrigenCredito;

            int CreditoId = 0;
            if (!string.IsNullOrEmpty(datos.Credit))
            {
                CreditoId = Convert.ToInt32(datos.Credit);
            }

            var credito = _CreditInfoService.CreditoPreAutorizado(datos.CURP, datos.Phone, CreditoId);
            if (credito != null)
            {
                ViewBag.OrigenCredito = credito.OrigenCredito;
                var obj = _CreCreditoRepository.All.AsNoTracking().Where(a => a.Id == credito.CreditoId && a.OrigenCredito == OrigenCredito.Financiero).FirstOrDefault();
                if (obj == null)
                {
                    ViewBag.Origen = 2;
                }
                credito.sqid = _sqids.Encode(credito.CreditoId);
                credito.Articulo = datos.Articulo;
                credito.ArticuloPrecio = datos.Precio;
                credito.IMEI = datos.IMEI;
                credito.Candado = datos.Candado;
            }
            return View(credito);
        }

        public ActionResult Plazos()
        {
            ViewBag.Title = "Cotizador";
            return RedirectToAction("SearchCredit");
        }

        [HttpPost]
        public ActionResult Plazos(DatosCotizador data)
        {
            ViewBag.Title = "Cotizador";
            switch(data.OrigenCredito)
            {
                case "POS":
                    var ArticuloPOS = _CreArticleRepository.All.AsNoTracking().Where(a => a.Code == data.Articulo && a.Cat_CompanyId_FK == CurrentCompanyId).FirstOrDefault();
                    if (ArticuloPOS != null)
                    {
                        data.ArticuloDescripcion = ArticuloPOS.Code + " " + ArticuloPOS.Name;
                        data.ArticuloId = ArticuloPOS.Id;
                    }

                    break;
                default:
                    var articulo = _CreArticuloRepository.All.Where(a => a.Codigo == data.Articulo).FirstOrDefault();
                    if (articulo != null)
                    {
                        data.ArticuloDescripcion = articulo.Modelo;
                        data.ArticuloId = articulo.Id;
                    }
                    break;
            }
            List<int> Articulos = new List<int>();
            Articulos.Add(data.ArticuloId);

            var plazos = _CreditPOSService.PlazosParaModeloFinanciera(Convert.ToInt32(data.Credito), Convert.ToDouble(data.Precio), Convert.ToDouble(data.PagoAdicional), CurrentCompanyId, data.ArticuloId, data.Semanas, Convert.ToDouble(data.MontoAPagarPorCliente));

            ViewBag.Plazos = plazos;
            ViewBag.DatosCredito = DatosCredito(data.Credito);
            ViewBag.CurrentUserWarehouseId = CurrentUserWarehouseId;

            ViewBag.POSVM = POSVM();

            return View(data);
        }

        [HttpPost]
        public ActionResult IMEIActivo(string IMEI)
        {
            ICreditInfoService CreditInfo = new CreditInfoService();
            return Json(CreditInfo.VerificarSiIMEIYaEstaAsignado(IMEI));
        }

        [HttpPost]
        public async Task<ActionResult> SearchDevice(string IMEI, int CurrentUserWarehouseId, int? CreditoId, int? CandadoId_FK)
        {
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


            if (CandadoId_FK == 0 && CreditoId != null)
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



                    var candado = _CreCandadoRepository.All.Where(a => a.Id == CandadoId_FK).FirstOrDefault();
                    if (candado != null)
                    {
                        if (candado.Vinculacion == null)
                        {

                            result = new
                            {
                                Found = false,
                                EnrollTime = new DateTime(1970, 1, 1),
                                PeriodoIncubacionCompleto = false,
                                DeviceType = DeviceType,
                                LastOffline = new DateTime(1970, 1, 1),
                                LastOnline = new DateTime(1970, 1, 1),
                                Message = "El candado asignado a este equipo no tiene definido método de vinculación.",
                                CandadoId = CandadoId_FK,
                                Vinculacion = Vinculacion
                            };
                        
                        }
                        else 
                        {
                            HttpResponseMessage response = null;

                            Vinculacion = candado.Vinculacion.ToString();
                            DeviceType = candado.SistemaOperativo.ToString().ToLower();

                            response = await _MultiCandadoService.Search(IMEI, CreditoId.Value, CurrentUserId, CandadoId_FK);
                            if (response != null)
                            {
                                var content = response.Content.ReadAsStringAsync();
                                var msg = await response.Content.ReadAsStringAsync();
                                SearchDeviceMessage message = new SearchDeviceMessage();
                                var device = JsonConvert.DeserializeObject<DeviceInfo>(content.Result);
                                switch (response.StatusCode)
                                {
                                    case System.Net.HttpStatusCode.OK:
                                        var PeriodoIncubacion = CreditParams.ParamValueInteger("ParametrosGenerales", "PeriodoIncubacionApple");
                                        DateTime dt = device.EnrollTime.AddDays(PeriodoIncubacion);
                                        dt = new DateTime(dt.Year, dt.Month, dt.Day, 23, 59, 59);
                                        bool PeriodoIncubacionCompleto = DateTime.Now > dt;
                                        //string deviceType = _Warehouse_LotItemRepository.GetSingle(x => x.NoSerie == IMEI && !x.Finished && x.Warehouse_Lot.WarehouseItem.Article.SubGroup.Group.Code == "TELEFONIA")?.Warehouse_Lot?.WarehouseItem?.Article?.Classification_8?.Name;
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

            return Json(result);
        }

        [HttpPost]
        public async Task<ActionResult> SearchForEnroll(string IMEI, int CurrentUserWarehouseId, int? CreditoId, int? CandadoId_FK)
        {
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

            ICreditInfoService CreditInfo = new CreditInfoService();
            if (CreditInfo.VerificarSiIMEIYaEstaAsignado(IMEI))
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

                        var candado = _CreCandadoRepository.All.Where(a => a.Id == CandadoId_FK).FirstOrDefault();
                        if (candado != null)
                        {
                            if (candado.Vinculacion == null )
                            {
                                result = new
                                {
                                    Found = false,
                                    EnrollTime = new DateTime(1970, 1, 1),
                                    PeriodoIncubacionCompleto = false,
                                    DeviceType = DeviceType,
                                    LastOffline = new DateTime(1970, 1, 1),
                                    LastOnline = new DateTime(1970, 1, 1),
                                    Message = "El candado asignado a este equipo no tiene definido un método de vinculación.",
                                    CandadoId = CandadoId_FK,
                                    Vinculacion = Vinculacion,
                                    DeviceStatus = 0
                                };

                            }
                            else
                            {

                                HttpResponseMessage response = null;

                                Vinculacion = candado.Vinculacion.ToString();

                                response = await _MultiCandadoService.SearchForEnroll(IMEI, CreditoId.Value, CurrentUserId, CandadoId_FK);

                                if (response != null)
                                {
                                    var content = response.Content.ReadAsStringAsync();
                                    var msg = await response.Content.ReadAsStringAsync();
                                    SearchDeviceMessage message = new SearchDeviceMessage();
                                    var device = JsonConvert.DeserializeObject<DeviceInfo>(content.Result);
                                    switch (response.StatusCode)
                                    {
                                        case System.Net.HttpStatusCode.OK:
                                            var PeriodoIncubacion = CreditParams.ParamValueInteger("ParametrosGenerales", "PeriodoIncubacionApple");
                                            DateTime dt = device.EnrollTime.AddDays(PeriodoIncubacion);
                                            dt = new DateTime(dt.Year, dt.Month, dt.Day, 23, 59, 59);
                                            bool PeriodoIncubacionCompleto = DateTime.Now > dt;
                                            //string deviceType = _Warehouse_LotItemRepository.GetSingle(x => x.NoSerie == IMEI && !x.Finished && x.Warehouse_Lot.WarehouseItem.Article.SubGroup.Group.Code == "TELEFONIA")?.Warehouse_Lot?.WarehouseItem?.Article?.Classification_8?.Name;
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


            return Json(result);
        }

        [HttpPost]
        public async Task<ActionResult> CodigoQR(int? CandadoId_FK)
        {
            var result = new { QR = string.Empty };
            try
            {
                HttpResponseMessage response = null;

                if (CandadoId_FK == null)
                {
                    ISafeUEMService SafeUEM = new SafeUEMService();
                    response = await SafeUEM.GetQRCode();
                }
                else
                {
                    //IMultiCandadoService multiCandadoService = new MultiCandadoService();
                    //response = await multiCandadoService.GetQR(Convert.ToInt32(CandadoId_FK));
                    response = await _MultiCandadoService.GetQR(Convert.ToInt32(CandadoId_FK));
                }
                if (response != null)
                {
                    if (response.StatusCode == System.Net.HttpStatusCode.OK)
                    {
                        var content = response.Content.ReadAsStringAsync();
                        var qr = JsonConvert.DeserializeObject<_QRCode>(content.Result);
                        result = new { QR = qr.QRCode };
                    }
                }
            }
            catch { result = new { QR = string.Empty }; }
            return Json(result);
        }

        [HttpPost]
        public ActionResult EnviarCodigoSMS(int CreditoId, string CelCreditoTotal)
        {
            bool NumeroTelefonoDuplicado = false;
            var result = new { CodigoEnviado = false, CelCreditoTotal = string.Empty };
            var credito = _CreCreditoRepository.All.Where(a => a.Id == CreditoId).FirstOrDefault();
            if (credito != null)
            {
                CelCreditoTotal = CelCreditoTotal.Trim();
                var cliente = _CreClienteRepository.GetSingle(a => a.Id == credito.ClienteId_FK);
                if (cliente != null)
                {
                    if (!string.IsNullOrEmpty(CelCreditoTotal))
                    {
                        if (CelCreditoTotal != cliente.Telefono)
                        {
                            if (TelefonoExiste(CelCreditoTotal))
                            {
                                NumeroTelefonoDuplicado = true;
                                CelCreditoTotal = cliente.Telefono;
                            }
                            else
                            {
                                cliente.Telefono = CelCreditoTotal;
                                _CreClienteRepository.Edit(cliente); _unitOfWork.Commit();
                            }
                        }
                    }
                }
                if (NumeroTelefonoDuplicado)
                {
                    result = new { CodigoEnviado = false, CelCreditoTotal = "Duplicado" };
                } else
                {
                    //_enviarCodigoAceptacion(CreditoId)
                    result = new { CodigoEnviado = _enviarCodigoAceptacion(CreditoId), CelCreditoTotal = CelCreditoTotal };
                }
            }
            return Json(result);
        }

        [HttpPost]
        public ActionResult ValidarCodigoSMS(string CreditoId, string Codigo)
        {
            var result = new { CodigoAceptacion = true };
            try
            {
                var response = _SMSMasivosService.ValidateCodeSMS(Convert.ToInt32(CreditoId), Codigo, CurrentUserId);
                if (response != null)
                {
                    result = new { CodigoAceptacion = (response.StatusCode == System.Net.HttpStatusCode.OK) };
                }
            }
            catch
            {
                result = new { CodigoAceptacion = false };
            }
            return Json(result);
        }

        [HttpPost]
        public ActionResult EnviarContrato(FormCollection form, int CreditoId, string CelCreditoTotal)
        {
            bool NumeroTelefonoDuplicado = false;



            DateTime FechaPrimerAmortizacion = new DateTime(1970, 1, 1);
            var result = new { CodigoAceptacion = false, FechaPrimerAmortizacion = FechaPrimerAmortizacion.ToString("yyyy-MM-dd"), CelCreditoTotal = string.Empty };

            var credito = _CreCreditoRepository.All.Where(a => a.Id == CreditoId).FirstOrDefault();

            if (credito != null)
            {
                CelCreditoTotal = CelCreditoTotal.Trim();
                var cliente = _CreClienteRepository.GetSingle(a => a.Id == credito.ClienteId_FK);
                if (cliente != null)
                {
                    if (!string.IsNullOrEmpty(CelCreditoTotal))
                    {
                        if (CelCreditoTotal != cliente.Telefono)
                        {
                            if (TelefonoExiste(CelCreditoTotal))
                            {
                                NumeroTelefonoDuplicado = true;
                                CelCreditoTotal = cliente.Telefono;
                            }
                            else
                            {
                                cliente.Telefono = CelCreditoTotal;
                                _CreClienteRepository.Edit(cliente); _unitOfWork.Commit();
                            }
                        }
                    }
                }

                if (NumeroTelefonoDuplicado)
                {
                    result = new { CodigoAceptacion = false, FechaPrimerAmortizacion = FechaPrimerAmortizacion.ToString("yyyy-MM-dd"), CelCreditoTotal = "Duplicado" };
                }
                else
                {
                    var dispositivo = credito.Dispositivos.OrderByDescending(a => a.Created_Date).Where(a => a.Estatus == EstatusDispositivo.Activo).FirstOrDefault();
                    if (dispositivo != null)
                    {
                        var amortizacion = credito.Amortizaciones.FirstOrDefault();

                        //@PagoInicial-@Enganche-@Comisiones-@Diferencial

                        var PagoAdicional = credito.MontoPagoInicial - credito.MontoPagoEnganche - credito.MontoPagoComisiones - credito.MontoPagoDiferencial;

                        var DatosEquipo = new DatosEquipo
                        {



                            DescripcionEquipo = dispositivo.DescripcionPOS,
                            IMEI = dispositivo.IMEI1,
                            ItemId = 0,
                            Subtotal = dispositivo.PrecioOriginal,
                            WHS_WarehouseLotItemId = 0,

                            MontoAFinanciar = 0,
                            Semanas = credito.SemanasPlazo,
                            Enganche = Convert.ToDecimal(credito.MontoPagoEnganche),
                            PagoAdicional = Convert.ToDecimal(PagoAdicional),
                            PagoSemanal = amortizacion.MontoTotal,
                            TotalAPagar = credito.TotalCredito,
                            Intereses = credito.TotalIntereses,
                            Capital = credito.TotalCapital,

                            DiaPago = (int)amortizacion.FechaVencim.DayOfWeek,

                            MontoPagoDiferencial = Convert.ToDecimal(credito.MontoPagoDiferencial),
                            MontoPagoComisiones = Convert.ToDecimal(credito.MontoPagoComisiones)

                        };


                        FechaPrimerAmortizacion = SendCreditAgreement(CreditoId, 0, 0, 0, 0, DatosEquipo);
                        if (_enviarCodigoAceptacion(CreditoId))
                        {
                            result = new { CodigoAceptacion = true, FechaPrimerAmortizacion = FechaPrimerAmortizacion.ToString("yyyy-MM-dd"), CelCreditoTotal = credito.Cliente.Telefono };
                        }
                        result = new { CodigoAceptacion = true, FechaPrimerAmortizacion = FechaPrimerAmortizacion.ToString("yyyy-MM-dd"), CelCreditoTotal = credito.Cliente.Telefono };

                    }

                }


            }



            return Json(result);
        }

        [HttpPost]
        public ActionResult Evidencia(DatosParaContrato DatosContrato)
        {

            try
            {
                var DatosEquipo = new DatosEquipo
                {

                    DescripcionEquipo = DatosContrato.Articulo,
                    IMEI = DatosContrato.IMEI,
                    ItemId = DatosContrato.ArticuloId,
                    Subtotal = DatosContrato.Precio,
                    WHS_WarehouseLotItemId = 0,

                    MontoAFinanciar = DatosContrato.MontoAFinanciar,
                    Semanas = DatosContrato.Semanas,
                    Enganche = Convert.ToDecimal(DatosContrato.Enganche),
                    PagoAdicional = Convert.ToDecimal(DatosContrato.PagoAdicional),
                    PagoSemanal = DatosContrato.PagoSemanal,
                    TotalAPagar = DatosContrato.TotalAPagar,
                    Intereses = DatosContrato.Intereses,
                    Capital = DatosContrato.Capital,

                    DiaPago = DatosContrato.DiaPago,

                    MontoPagoDiferencial = Convert.ToDecimal(DatosContrato.MontoPagoDiferencial),
                    MontoPagoComisiones = Convert.ToDecimal(DatosContrato.MontoPagoComisiones)

                };

                if (GuardarAmortizaciones(DatosContrato.Credito, DatosEquipo))
                {

                    var credito = _CreCreditoRepository.All.Where(a => a.Id == DatosContrato.Credito).FirstOrDefault();
                    if (credito != null)
                    {
                        var dt = DateTime.Now;
                  
                        credito.Activo = true;
                        credito.Estatus = EstatusCredito.ActivoEnTiempo;
                        credito.FechaActivacionCredito = dt;
                        credito.Modified_Date = dt;
                        credito.Modified_User = CurrentUserId;
                        credito.MontoPagoInicial = DatosEquipo.Enganche;
                        credito.MontoPagoComisiones = DatosEquipo.MontoPagoComisiones;
                        credito.MontoPagoDiferencial = DatosEquipo.MontoPagoDiferencial;
                        credito.TotalCredito = DatosEquipo.TotalAPagar;
                        credito.TotalCapital = DatosEquipo.Capital;
                        credito.TotalIntereses = DatosEquipo.Intereses;
                        credito.SemanasPlazo = Convert.ToInt32(DatosEquipo.Semanas);
                        credito.VendedorId_FK = CurrentUserId;
                        credito.PrecioOriginalEquipo = DatosContrato.Precio;
                        credito.PagoAdicional = DatosContrato.PagoAdicional;
                        _unitOfWork.Commit();

                        var articulo = _CreArticuloRepository.All.Where(a => a.Id == DatosContrato.ArticuloId).FirstOrDefault();
                        if (articulo != null)
                        {
                            var dispositivo = new CreDispositivo
                            {
                                CandadoId_FK = articulo.CandadoId_FK,
                                CelArticulo = DatosContrato.Articulo,
                                CelMarca = articulo.Marca.Nombre,
                                CelModelo = articulo.Modelo,
                                CelSistemaOperativo = articulo.SistemaOperativo.ToString(),
                                TipoCel = articulo.SistemaOperativo.ToString().ToLower().IndexOf("android") > -1 ? TipoCel.Android : TipoCel.iOS,
                                CostoOriginal = articulo.PrecioListaSugerido.Value,
                                CreditoId_FK = DatosContrato.Credito,
                                Created_Date = dt,
                                Created_User = CurrentUserId,
                                DescripcionPOS = articulo.Modelo,
                                Estatus = EstatusDispositivo.Activo,
                                IMEI1 = DatosEquipo.IMEI,
                                NumSerie = DatosEquipo.IMEI,
                                PrecioLista = DatosContrato.Precio,
                                Propiedad = PropiedadDispositivo.CityCell,
                                EstatusBloqueo = EstatusBloqueo.Desbloqueado
                            };
                            _CreDispositivoRepository.Add(dispositivo);
                        }

                        _unitOfWork.Commit();


                        var result = SendCreditAgreement(DatosContrato.Credito, 0, 0, 0, 0, DatosEquipo);

                        var datosCredito = DatosCredito(DatosContrato.Credito);

                        datosCredito.CurrentCompanyId = CurrentCompanyId;

                        ViewBag.DatosCredito = datosCredito;

                        //_MultiCandadoService.Unlock(DatosEquipo.IMEI, DatosContrato.Credito, CurrentUserId);

                        //IMetaMapService MetaMap = new MetaMapService();

                        //var referencia = MetaMap.InsertCreMetaMapReferencia(CurrentUserWarehouseId, 1, null);
                        //var MetaMapCreditInfoVM = new ITNS.ERP.Services.Credit.ViewModels.MetaMap.MetaMapCreditInfoVM
                        //{
                        //    Monto = DatosContrato.Precio,
                        //    Nombre = datosCredito.NombreCliente,
                        //    NumeroCredito = datosCredito.CreditoId.ToString()
                        //};
                        //ViewBag.VideoAgreementConfigurationId = MetaMap.GetConfigurationId(MetaMapCreditInfoVM);
                        //ViewBag.MetaMapInterval = Helpers.Credit.CreditParams.ParamValueInteger("MetaMap", "Interval");
                        //ViewBag.MetaMapVideoInterval = Helpers.Credit.CreditParams.ParamValueInteger("MetaMap", "ProofOfLifeInterval");
                        //ViewBag.MetaMapVideoAttempts = Helpers.Credit.CreditParams.ParamValueInteger("MetaMap", "ProofOfLifeAttempts");
                        //ViewBag.MetaMapReferencia = referencia.Referencia;
                        //ViewBag.MetaMapReferenciaId = referencia.Id;
                        

                        SetIdentityVerificationProvider();

                        if (_CreditInfoService.ParamValueBoolean("Operacion", "RegistrarTransacciones") == true)
                        {
                            _CreditInvoiceService.GenerarTransaccionVentaCT(credito.Id, CurrentUserId, true);
                        }


                    }

                }


            }
            catch { }

            return View(DatosContrato);
        }

        [HttpPost]
        public ActionResult RegistrarVentaPOS(DatosParaContrato DatosContrato)
        {

            try
            {
                var DatosEquipo = new DatosEquipo
                {

                    DescripcionEquipo = DatosContrato.Articulo,
                    IMEI = DatosContrato.IMEI,
                    ItemId = DatosContrato.ArticuloId,
                    Subtotal = DatosContrato.Precio,
                    WHS_WarehouseLotItemId = 0,

                    MontoAFinanciar = DatosContrato.MontoAFinanciar,
                    Semanas = DatosContrato.Semanas,
                    Enganche = Convert.ToDecimal(DatosContrato.Enganche),
                    PagoAdicional = Convert.ToDecimal(DatosContrato.PagoAdicional),
                    PagoSemanal = DatosContrato.PagoSemanal,
                    TotalAPagar = DatosContrato.TotalAPagar,
                    Intereses = DatosContrato.Intereses,
                    Capital = DatosContrato.Capital,

                    DiaPago = DatosContrato.DiaPago,

                    MontoPagoDiferencial = Convert.ToDecimal(DatosContrato.MontoPagoDiferencial),
                    MontoPagoComisiones = Convert.ToDecimal(DatosContrato.MontoPagoComisiones)

                };

                if (GuardarAmortizaciones(DatosContrato.Credito, DatosEquipo))
                {

                    var credito = _CreCreditoRepository.All.Where(a => a.Id == DatosContrato.Credito).FirstOrDefault();
                    if (credito != null)
                    {
                        var dt = DateTime.Now;

                        credito.Activo = true;
                        credito.Estatus = EstatusCredito.ActivoEnTiempo;
                        credito.FechaActivacionCredito = dt;
                        credito.Modified_Date = dt;
                        credito.Modified_User = CurrentUserId;
                        credito.MontoPagoInicial = DatosEquipo.Enganche;
                        credito.MontoPagoComisiones = DatosEquipo.MontoPagoComisiones;
                        credito.MontoPagoDiferencial = DatosEquipo.MontoPagoDiferencial;
                        credito.TotalCredito = DatosEquipo.TotalAPagar;
                        credito.TotalCapital = DatosEquipo.Capital;
                        credito.TotalIntereses = DatosEquipo.Intereses;
                        credito.SemanasPlazo = Convert.ToInt32(DatosEquipo.Semanas);
                        credito.VendedorId_FK = CurrentUserId;
                        credito.PrecioOriginalEquipo = DatosContrato.Precio;
                        credito.PagoAdicional = DatosContrato.PagoAdicional;
                        _unitOfWork.Commit();

                        var articulo = _CreArticuloRepository.All.Where(a => a.Id == DatosContrato.ArticuloId).FirstOrDefault();
                        if (articulo != null)
                        {
                            var dispositivo = new CreDispositivo
                            {
                                CandadoId_FK = articulo.CandadoId_FK,
                                CelArticulo = DatosContrato.Articulo,
                                CelMarca = articulo.Marca.Nombre,
                                CelModelo = articulo.Modelo,
                                CelSistemaOperativo = articulo.SistemaOperativo.ToString(),
                                TipoCel = articulo.SistemaOperativo.ToString().ToLower().IndexOf("android") > -1 ? TipoCel.Android : TipoCel.iOS,
                                CostoOriginal = articulo.PrecioListaSugerido.Value,
                                CreditoId_FK = DatosContrato.Credito,
                                Created_Date = dt,
                                Created_User = CurrentUserId,
                                DescripcionPOS = articulo.Modelo,
                                Estatus = EstatusDispositivo.Activo,
                                IMEI1 = DatosEquipo.IMEI,
                                NumSerie = DatosEquipo.IMEI,
                                PrecioLista = DatosContrato.Precio,
                                Propiedad = PropiedadDispositivo.CityCell,
                                EstatusBloqueo = EstatusBloqueo.Desbloqueado
                            };
                            _CreDispositivoRepository.Add(dispositivo);
                        }

                        _unitOfWork.Commit();


                        var result = SendCreditAgreement(DatosContrato.Credito, 0, 0, 0, 0, DatosEquipo);

                        var datosCredito = DatosCredito(DatosContrato.Credito);

                        datosCredito.CurrentCompanyId = CurrentCompanyId;

                        ViewBag.DatosCredito = datosCredito;

                        _MultiCandadoService.Unlock(DatosEquipo.IMEI, DatosContrato.Credito, CurrentUserId);

                        IMetaMapService MetaMap = new MetaMapService();

                        var referencia = MetaMap.InsertCreMetaMapReferencia(CurrentUserWarehouseId, 1, null);
                        var MetaMapCreditInfoVM = new ITNS.ERP.Services.Credit.ViewModels.MetaMap.MetaMapCreditInfoVM
                        {
                            Monto = DatosContrato.Precio,
                            Nombre = datosCredito.NombreCliente,
                            NumeroCredito = datosCredito.CreditoId.ToString()
                        };
                        ViewBag.VideoAgreementConfigurationId = MetaMap.GetConfigurationId(MetaMapCreditInfoVM);
                        ViewBag.MetaMapInterval = Helpers.Credit.CreditParams.ParamValueInteger("MetaMap", "Interval");
                        ViewBag.MetaMapVideoInterval = Helpers.Credit.CreditParams.ParamValueInteger("MetaMap", "ProofOfLifeInterval");
                        ViewBag.MetaMapVideoAttempts = Helpers.Credit.CreditParams.ParamValueInteger("MetaMap", "ProofOfLifeAttempts");
                        ViewBag.MetaMapReferencia = referencia.Referencia;
                        ViewBag.MetaMapReferenciaId = referencia.Id;

                    }

                }


            }
            catch { }

            return View(DatosContrato);
        }

        [HttpPost]
        public ActionResult Contrato(DatosParaContrato DatosContrato)
        {

            try 
            {
                var DatosEquipo = new DatosEquipo
                {

                    DescripcionEquipo = DatosContrato.Articulo,
                    IMEI = DatosContrato.IMEI,
                    ItemId = DatosContrato.ArticuloId,
                    Subtotal = DatosContrato.Precio,
                    WHS_WarehouseLotItemId = 0,

                    MontoAFinanciar = DatosContrato.MontoAFinanciar,
                    Semanas = DatosContrato.Semanas,
                    Enganche = Convert.ToDecimal(DatosContrato.Enganche),
                    PagoAdicional = Convert.ToDecimal(DatosContrato.PagoAdicional),
                    PagoSemanal = DatosContrato.PagoSemanal,
                    TotalAPagar = DatosContrato.TotalAPagar,
                    Intereses = DatosContrato.Intereses,
                    Capital = DatosContrato.Capital,

                    DiaPago = DatosContrato.DiaPago,

                    MontoPagoDiferencial = Convert.ToDecimal(DatosContrato.MontoPagoDiferencial),
                    MontoPagoComisiones = Convert.ToDecimal(DatosContrato.MontoPagoComisiones)

                };
                var result = SendCreditAgreement(DatosContrato.Credito, 0, 0, 0, 0, DatosEquipo);

                var datosCredito = DatosCredito(DatosContrato.Credito);

                datosCredito.CurrentCompanyId = CurrentCompanyId;

                ViewBag.DatosCredito = datosCredito;

            }
            catch { }

            return View(DatosContrato);
        }

        public List<int> ModelosPorSocio(int SocioId_FK)
        {
            List<int> result = null;
            try
            {
                result = _CreArticuloSocioRepository.FindBy(a => a.SocioId_FK == SocioId_FK).Select(a => a.ArticuloId_FK).ToList();
            }
            catch { result = null; }
            return result;
        }

        private DateTime SendCreditAgreement(int CreditoId, decimal MontoCredito, decimal Enganche, decimal PagoSemanal, int Plazo, DatosEquipo DatosEquipo)
        {
            DateTime result = new DateTime(1970, 1, 1);
            try
            {
                var credito = _CreCreditoRepository.GetSingle(a => a.Id == CreditoId);
                if (credito != null)
                {
                    // Crear amortizaciones
                    var Amortizaciones = PrepararAmortizaciones(DatosEquipo);
                    // Crear contrato
                    var Contrato = CreditPOSHelper.ContratoCreditoDispositivo(CreditoId, Amortizaciones, DatosEquipo, this, "ContratoEquipo");
                    var RutaArchivos = CreditFolderPaths.ValorParametro("RutaArchivos", "RutaArchivosCredito");
                    RutaArchivos = RutaArchivos.Replace("[CompanyId]", CurrentCompanyId.ToString());
                    RutaArchivos = RutaArchivos.Replace("[CreditId]", CreditoId.ToString());
                    Directory.CreateDirectory(Server.MapPath(RutaArchivos));
                    string fullPath = Server.MapPath(RutaArchivos + "/ContratoEquipo" + CreditoId.ToString("D8") + ".pdf");
                    //  Guardar contrato
                    CreditPOSHelper.CopyStream(Contrato.PDFResult.GetPdfStream(), fullPath);
                    // Verificar que el cliente tenga una cuenta de correo registrada
                    if (!string.IsNullOrEmpty(credito.Cliente.Email))
                    {
                        List<System.Net.Mail.Attachment> _attachments = new List<System.Net.Mail.Attachment>();
                        _attachments.Add(new System.Net.Mail.Attachment(fullPath));
                        var TextoMensaje = CreditFolderPaths.ValorParametro("Contratos", "CuerpoEmailContrato");

                        if (CurrentAppPruduction)
                            _NotificationServices.SendCreditAgreement(credito.Cliente.Email, "Contrato " + CreditoId.ToString("D8") + " para adquisición de equipo", TextoMensaje, _attachments);
                    }
                    result = Amortizaciones.OrderBy(a => a.FechaVencimiento).FirstOrDefault().FechaVencimiento;
                }
            }
            catch { result = new DateTime(1970, 1, 1); }
            return result;

        }

        private bool _enviarCodigoAceptacion(int CreditoId)
        {
            var result = false;
            try
            {
                var credito = _CreCreditoRepository.GetSingle(a => a.Id == CreditoId);
                if (credito != null)
                {
                    if (CurrentAppPruduction)
                    {
                        var response = _SMSMasivosService.SendCodeSMS(credito.Cliente.Telefono, CreditoId, CurrentUserId, false);
                        if (response != null)
                        {
                            result = (response.StatusCode == System.Net.HttpStatusCode.OK);
                        }
                    }
                    //SMS = null;
                }
            }
            catch { result = false; }
            return result;
        }

        [HttpPost]
        public bool TelefonoExiste(string CelCreditoTotal)
        {
            var data = _CreClienteRepository.FindBy(a => a.Telefono == CelCreditoTotal).Select(a => a.Telefono).FirstOrDefault();
            return data != null;
        }

        public FileContentResult ReciboCompra(DatosParaContrato data)
        {

            CreditReciboCompraVM result = new CreditReciboCompraVM();

            try
            {
                var Contrato = _CreParametrosRepository.All.Where(a => a.Categoria == "CreditPOS" && a.Nombre == "ReciboCompraEquipo").FirstOrDefault();
                if (Contrato != null)
                {
                    var credito = _CreCreditoRepository.All.Where(a => a.Id == data.Credito).FirstOrDefault();
                    CreditPlantillaReciboCompraVM vm = new CreditPlantillaReciboCompraVM();
                    if (credito != null)
                    {
                        var MontoFinanciado = data.MontoAFinanciar;// data.Precio - Convert.ToDecimal(credito.MontoPagoEnganche);
                        var dispositivo = credito.Dispositivos?.FirstOrDefault();

                        var PrimeraAmortizacion = credito.Amortizaciones.Where(a => a.CreditoId_FK == credito.Id).OrderBy(a => a.FechaVencim).FirstOrDefault();
                        var UltimaAmortizacion = credito.Amortizaciones.Where(a => a.CreditoId_FK == credito.Id).OrderByDescending(a => a.FechaVencim).FirstOrDefault();
                        var PagoSemanal = data.PagoSemanal;// (PrimeraAmortizacion.Capital + PrimeraAmortizacion.Intereses);
                        var CantidadTotal = data.TotalAPagar;// credito.TotalCredito;

                        if (credito != null)
                        {

                            result.CreditoId = credito.Id.ToString("D8");

                            vm.ClienteNombre = credito.Cliente.NombreCompleto;
                            vm.ClienteTelefono = credito.Cliente.Telefono;
                            vm.CreditoId = credito.Id.ToString("D8");
                            vm.CURP = credito.Cliente.CURP;
                            vm.Enganche = credito.MontoPagoInicial.Value.NoDecimals().ToString("C");
                            vm.MontoPagoInicial = credito.MontoPagoInicial.Value.NoDecimals().ToString("C");

                            vm.VendedorNombre = credito.Vendedor.FullName;

                            vm.FechaPrimerPago = credito.Amortizaciones.OrderBy(a => a.Id).FirstOrDefault().FechaVencim.ToString("dd/MM/yyyy");
                            vm.MontoPrimerPago = credito.Amortizaciones.OrderBy(a => a.Id).FirstOrDefault().MontoTotal.NoDecimals().ToString("C");

                            vm.Plazos = credito.SemanasPlazo.ToString();

                        }
                        vm.Equipo = data.Articulo;
                        vm.FechaCompra = credito.FechaActivacionCredito.Value.ToString();
                        if (dispositivo != null)
                        {
                            vm.IMEI = dispositivo.IMEI1;
                        }
                        vm.PagoSemanal = PagoSemanal.NoDecimals().ToString("C");
                        vm.PrecioCompra = data.Precio.NoDecimals().ToString("C");
                        vm.TotalCredito = CantidadTotal.NoDecimals().ToString("C");
                        vm.Sucursal = credito.Warehouse.Name;
                        vm.MontoPagoInicial = data.Enganche.ToString("C");
                        vm.TotalCredito = data.TotalAPagar.ToString("C");
                        var logoPath = (credito.Company == null ? "" : "/Files/" + credito.Company.Id + "/LoginConfig/" + (credito.Company.LogoUrl ?? ""));

                        if (string.IsNullOrEmpty(logoPath))
                            logoPath = "~/Content/img/logo.png";
                        else
                        {
                            if (!System.IO.File.Exists(Server.MapPath(logoPath)))
                                logoPath = "~/Content/img/logo.png";
                        }

                        vm.Logo = "<img src='" + logoPath + "' width='150' height='80' />";

                        var PlantillaReciboCompra = CreditParams.ParamValueString("CreditPOS", "ReciboCompraEquipo");
                        result.HtmlContent = PlantillaReciboCompra.ReplacePlaceholders(vm);

                        PDFResult Builder;
                        Builder = new PDFResult(this, "ReciboCompra", result, true, 550, 120, 0, 0, 3, 3);
                        result.PDFResult = Builder;

                    }
                }


            }
            catch { result = null; }

            return result == null ? null : result.PDFResult.GetPdf();
        }

        private List<_Amortizacion> PrepararAmortizaciones(DatosEquipo DatosEquipo)
        {
            List<_Amortizacion> Pagos = new List<_Amortizacion>();
            DateTime FechaPrimerAmortizacion = CreditPOSHelper.FechaPrimerAmortizacion(DatosEquipo.DiaPago);
            _Amortizacion pago = new _Amortizacion
            {
                Id = 1,
                FechaVencimiento = FechaPrimerAmortizacion,
                PagoSemanal = DatosEquipo.PagoSemanal.NoDecimals()
            };
            Pagos.Add(pago);
            for (int i = 2; i <= DatosEquipo.Semanas; i++)
            {
                FechaPrimerAmortizacion = FechaPrimerAmortizacion.AddDays(7);
                pago = new _Amortizacion
                {
                    Id = i,
                    FechaVencimiento = FechaPrimerAmortizacion,
                    PagoSemanal = DatosEquipo.PagoSemanal.NoDecimals()
                };
                Pagos.Add(pago);
            }
            return Pagos;
        }

        private bool GuardarAmortizaciones(int CreditoId, DatosEquipo DatosEquipo)
        {

            bool result = true;
            try
            {
                var dt = CreditPOSHelper.FechaPrimerAmortizacion(DatosEquipo.DiaPago); //
                var CreditAmortizacion = new Model.CreAmortizacion
                {
                    Capital = DatosEquipo.Capital.NoDecimals(),
                    CreditoId_FK = CreditoId,
                    FechaVencim = dt,
                    FechaVencimientoOriginal = dt,
                    Intereses = DatosEquipo.Intereses.NoDecimals(),
                    MontoTotal = DatosEquipo.PagoSemanal.NoDecimals(),
                    Created_Date = DateTime.Now,
                    Created_User = CurrentUserId,
                    Activo = true,
                    SaldoPendienteCapital = DatosEquipo.Capital.NoDecimals(),
                    SaldoPendienteIntereses = DatosEquipo.Intereses.NoDecimals(),
                    Idx = 1
                };

                _CreAmortizacionRepository.Add(CreditAmortizacion);
                for (var i = 2; i <= DatosEquipo.Semanas; i++)
                {
                    dt = dt.AddDays(7);
                    CreditAmortizacion = new Model.CreAmortizacion
                    {
                        Capital = DatosEquipo.Capital.NoDecimals(),
                        CreditoId_FK = CreditoId,
                        FechaVencim = dt,
                        FechaVencimientoOriginal = dt,
                        Intereses = DatosEquipo.Intereses.NoDecimals(),
                        MontoTotal = DatosEquipo.PagoSemanal.NoDecimals(),
                        Created_Date = DateTime.Now,
                        Created_User = CurrentUserId,
                        Activo = true,
                        SaldoPendienteCapital = DatosEquipo.Capital.NoDecimals(),
                        SaldoPendienteIntereses = DatosEquipo.Intereses.NoDecimals(),
                        Idx = i
                    };
                    _CreAmortizacionRepository.Add(CreditAmortizacion);
                }
                _unitOfWork.Commit();

            }
            catch { result = false; }

            return result;
        }

        private ITNS.ERP.Web.ViewModels.Sales.POS.POSVM POSVM()
        {
            int Cat_CustomerId = 0; // 2644
            string RFC = ViewBag.CompanyRFC;

            var Customer = _CustomerRepository.All.AsNoTracking().Where(a => a.RFC == RFC).FirstOrDefault();
            if (Customer != null)
            {
                Cat_CustomerId = Customer.Id;
            }

            ITNS.ERP.Web.ViewModels.Sales.POS.POSVM vm = new ITNS.ERP.Web.ViewModels.Sales.POS.POSVM
            {
                RequireInvoice = false,
                BranchOfficeId = CurrentUserWarehouseId,
                CanYouChangeBranch = false,

                POSInvoiceDataVM = new ITNS.ERP.Web.ViewModels.Sales.POS.POSInvoiceDataVM()
                {
                    SAT_PaymentMethodId = 1,//PUE

                },
                FinancialCompany = Model.System.enums.Retail.FinancialCompanies.CreditoTotal,
                Cat_CustomerId = Cat_CustomerId,
                FromReturnId = null,
                CustomerReturnId = null,
                AmountReturnMXN = null,
                SalesWithin_Soriana = _WarehouseRepository.GetSingle(a => a.Id == CurrentUserWarehouseId && a.Cat_CompanyId_FK == CurrentCompanyId).SalesWithin_Soriana
            };

            return vm;
        }


        private void SetIdentityVerificationProvider()
        {
            int IdentityVerificationProvider = CreditParams.ParamValueInteger("Operacion", "IdentityVerificationProvider");
            switch (IdentityVerificationProvider)
            {
                case 0:
                    SetMetaMapValues();
                    break;
                case 1:
                    SetTruoraValues();
                    break;
                default:
                    SetMetaMapValues();
                    break;
            }
            ViewBag.IdentityVerificationProvider = IdentityVerificationProvider;
        }

        private void SetTruoraValues()
        {
            var TruoraResponse = _TruoraService.GenerateProcessValidationQR(new Services.Credit.ViewModels.Truora.TruoraGenerateProcessParamsVM
            {
                TruoraGenerateProcessType = Services.Credit.Enums.TruoraGenerateProcessType.SalesConfirmation,
                CreatedUser = CurrentUserId,
                WareHouseId = CurrentUserWarehouseId
            });

            ViewBag.TruoraQR = TruoraResponse.Base64QrProcess;
            ViewBag.TruoraURL = TruoraResponse.UrlProcess;
            ViewBag.TruoraProcessId = TruoraResponse.ProcessId;

            ViewBag.MetaMapInterval = CreditParams.ParamValueInteger("MetaMap", "Interval");

            ViewBag.CURPInterval = CreditParams.ParamValueInteger("MetaMap", "CURPInterval");
            ViewBag.CURPAttempts = CreditParams.ParamValueInteger("MetaMap", "CURPAttempts");

        }

        private void SetMetaMapValues()
        {
            IMetaMapService MetaMap = new MetaMapService();
            var referencia = MetaMap.InsertCreMetaMapReferencia(CurrentUserWarehouseId, CurrentUserId, null);
            ViewBag.MetaMapReferenciaId = referencia.Id;
            ViewBag.MetaMapReferencia = referencia.Referencia;

            ViewBag.MetaMapInterval = CreditParams.ParamValueInteger("MetaMap", "Interval");

            ViewBag.ProofOfLifeInterval = CreditParams.ParamValueInteger("MetaMap", "ProofOfLifeInterval");
            ViewBag.ProofOfLifeAttempts = CreditParams.ParamValueInteger("MetaMap", "ProofOfLifeAttempts");

            ViewBag.CURPInterval = CreditParams.ParamValueInteger("MetaMap", "CURPInterval");
            ViewBag.CURPAttempts = CreditParams.ParamValueInteger("MetaMap", "CURPAttempts");

        }

        public class DatosCotizador
        {
            public int Credito { get; set; }
            public string Articulo { get; set; } = string.Empty;
            public int ArticuloId { get; set; } = 0;
            public decimal Precio { get; set; } = 0;
            public decimal PagoAdicional { get; set; } = 0;
            public string ArticuloDescripcion { get; set; } = string.Empty;
            public string IMEI { get; set; } = string.Empty;
            public decimal MontoPreAutorizado { get; set; } = 0;
            public int Candado { get; set; } = 0;
            public string OrigenCredito { get; set; }
            public int Semanas { get; set; } = 0;
            public decimal MontoAPagarPorCliente { get; set; } = 0;
        }

        public class DatosCliente
        {
            public string CURP { get; set; } = string.Empty;
            public string Phone { get; set; } = string.Empty;
            public string Credit { get; set; } = string.Empty;
            public string Articulo { get; set; } = string.Empty;
            public decimal Precio { get; set; } = 0;
            public string IMEI { get; set; } = string.Empty;
            public int Candado { get; set; } = 0;
            public string OrigenCredito { get; set; }

        }


        private CreDatosCreditoVM DatosCredito(int CreditoId)
        {
            CreDatosCreditoVM result = null;
            try
            {

                var credito = _CreCreditoRepository.All.AsNoTracking().Where(a => a.Id == CreditoId).FirstOrDefault();
                if (credito  != null)
                {
                    result = new CreDatosCreditoVM(credito);
                }
            }
            catch { }
            return result;
        }

        private CreDatosCreditoVM DatosCredito(int CreditoId, OrigenCredito OrigenCredito)
        {
            CreDatosCreditoVM result = null;
            try
            {

                var credito = _CreCreditoRepository.All.AsNoTracking().Where(a => a.Id == CreditoId && a.OrigenCredito == OrigenCredito).FirstOrDefault();
                if (credito != null)
                {
                    result = new CreDatosCreditoVM(credito);
                }
            }
            catch { }
            return result;
        }

        internal class DeviceInfo
        {
            public DateTime EnrollTime { get; set; }
            public string DeviceType { get; set; }
            public DateTime LastOffline { get; set; }
            public DateTime LastOnline { get; set; }
            public int DeviceStatus { get; set; }
        }

        internal class SearchDeviceMessage
        {
            public string Message { get; set; }
        }

        internal class _QRCode
        {
            public string QRCode { get; set; }
        }

        public class DatosParaContrato
        {
            public int Credito { get; set; }
            public decimal Precio { get; set; }
            public string Articulo { get; set; }
            public int ArticuloId { get; set; }
            public decimal MontoPreAutorizado { get; set; }
            public string IMEI { get; set; }
            public int Candado { get; set; }
            public decimal MontoAFinanciar { get; set; }
            public decimal MontoPagoComisiones { get; set; }
            public decimal MontoPagoDiferencial { get; set; }
            public decimal Semanas { get; set; }

            public decimal Enganche { get; set; }
            public decimal PagoAdicional { get; set; }
            public decimal PagoSemanal { get; set; }
            public decimal TotalAPagar { get; set; }
            public decimal Intereses { get; set; }
            public decimal Capital { get; set; }
            public int DiaPago { get; set; }
            public string OrigenCredito { get; set; }

        }


    }
}