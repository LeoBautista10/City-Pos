using ITNS.ERP.Controllers;
using ITNS.ERP.Data.Infrastructure;
using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Model;
using ITNS.ERP.Web.ViewModels.Credit;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Web.Mvc;
using System.Linq;
using ITNS.ERP.Web.Helpers.Credit;
using ITNS.ERP.Data.Extensions;
using ITNSPDF;
using System.IO;
using ITNS.ERP.Services.Notification;
using System.Threading.Tasks;
using System.Net.Http;
using ITNS.ERP.Web.Helpers;
using ITNS.ERP.Services.Credit.Services;
using ITNS.ERP.Services.Credit.Pago;
using ITNS.ERP.Services.Credit.Info;
using System.Data.Entity;
using ITNS.ERP.Model.System.enums.Retail;

namespace ITNS.ERP.Web.Areas.Credit.Controllers
{
    public class CreditPOSController : BaseController
    {
        private static readonly HttpClient _httpClient = new HttpClient();

        private readonly IEntityBaseRepository<Brand> _BrandRepository;
        private readonly IEntityBaseRepository<CrePagos> _CrePagosRepository;
        private readonly IEntityBaseRepository<Warehouse> _WarehouseRepository;
        private readonly IEntityBaseRepository<WarehouseItem> _WarehouseItemRepository;
        private readonly IEntityBaseRepository<Warehouse_LotItem> _Warehouse_LotItemRepository;
        private readonly IEntityBaseRepository<CreCredito> _CreCreditoRepository;
        private readonly IEntityBaseRepository<CreAmortizacion> _CreAmortizacionesRepository;
        private readonly IEntityBaseRepository<CreDispositivo> _CreDispositivoRepository;
        private readonly IEntityBaseRepository<CreCliente> _CreClienteRepository;
        private readonly IEntityBaseRepository<RetailTypeSale> _RetailTypeSaleRepository;
        private readonly IEntityBaseRepository<CreSA_POS_Credito> _CreSAPOSCreditoRepository;
        private readonly INotificationServices _NotificationServices;
        private readonly IMultiCandadoService _MultiCandadoService;
        private readonly ISMSMasivosService _SMSMasivosService;
        private readonly Sqids.SqidsEncoder _sqids;
        private readonly ICreditInfoService _CreditInfo;
        private readonly IEntityBaseRepository<Model.Parameter> _ParameterRepository;
        private readonly IEntityBaseRepository<CreParametros> _CreParametrosRepository;
        private readonly IEntityBaseRepository<SA_POSInvoice> _SA_POSInvoiceRepository;
        private readonly IEntityBaseRepository<CFDI_Invoice> _CFDI_InvoiceRepository;
        private readonly IOXXOPayService _OXXOPayService;

        private readonly ICreditPOSService _CreditPOSService;
        private readonly IAppMovilService _AppMovilService;

        public CreditPOSController(
            IUnitOfWork unitOfWork
            , IEntityBaseRepository<Brand> BrandRepository
            , IEntityBaseRepository<CrePagos> CrePagosRepository
            , IEntityBaseRepository<Warehouse> WarehouseRepository
            , IEntityBaseRepository<WarehouseItem> WarehouseItemRepository
            , IEntityBaseRepository<Warehouse_LotItem> Warehouse_LotItemRepository
            , IEntityBaseRepository<CreCredito> CreCreditoRepository
            , IEntityBaseRepository<CreAmortizacion> CreAmortizacionesRepository
            , IEntityBaseRepository<CreDispositivo> CreDispositivoRepository
            , IEntityBaseRepository<CreCliente> CreClienteRepository
            , IEntityBaseRepository<CreParametros> CreParametrosRepository
            , IEntityBaseRepository<RetailTypeSale> RetailTypeSaleRepository
            , IEntityBaseRepository<CreSA_POS_Credito> CreSAPOSCreditoRepository
            , IEntityBaseRepository<Parameter> ParameterRepository
            , IEntityBaseRepository<SA_POSInvoice> SA_POSInvoiceRepository
            , IEntityBaseRepository<CFDI_Invoice> CFDI_InvoiceRepository
            , INotificationServices NotificationServices
            , IMultiCandadoService MultiCandadoService
            , ISMSMasivosService SMSMasivosService
            , Sqids.SqidsEncoder sqids
            , ICreditInfoService CreditInfo

            , ICreditPOSService CreditPOSService

            , IOXXOPayService OXXOPayService
            , IAppMovilService AppMovilService

            ) : base(unitOfWork)
        {
            _CrePagosRepository = CrePagosRepository;
            _CreCreditoRepository = CreCreditoRepository;
            _CreClienteRepository = CreClienteRepository;
            _RetailTypeSaleRepository = RetailTypeSaleRepository;
            _CreSAPOSCreditoRepository = CreSAPOSCreditoRepository;
            _NotificationServices = NotificationServices;
            _Warehouse_LotItemRepository = Warehouse_LotItemRepository;
            _sqids = sqids;
            _MultiCandadoService = MultiCandadoService;
            _SMSMasivosService = SMSMasivosService;
            _CreditInfo = CreditInfo;
            _WarehouseRepository = WarehouseRepository;
            _WarehouseItemRepository = WarehouseItemRepository;
            _BrandRepository = BrandRepository;
            _ParameterRepository = ParameterRepository;
            _CreParametrosRepository = CreParametrosRepository;

            _CreDispositivoRepository = CreDispositivoRepository;
            _CreAmortizacionesRepository = CreAmortizacionesRepository;

            _SA_POSInvoiceRepository = SA_POSInvoiceRepository;
            _CFDI_InvoiceRepository = CFDI_InvoiceRepository;

            _CreditPOSService = CreditPOSService;
            _OXXOPayService = OXXOPayService;
            _AppMovilService = AppMovilService;

        }

        [HttpPost]
        public ActionResult DatosCredito(string Id) {

            return Json(DatosCreditoV1(Id));

        }

        private ActionResult DatosCreditoV1(string Id)
        {
            CreDatosCreditoVM vm = new CreDatosCreditoVM();
            int intId = Convert.ToInt32(Id);
            /*
             * 2024-12-02
             * Permitir usar crédito asignado en cualquier sucursal
             * 
             */
            //var credito = _CreCreditoRepository.GetSingle(a => a.Id == intId && a.WarehouseId_FK == CurrentUserWarehouseId);
            var credito = _CreCreditoRepository.GetSingle(a => a.Id == intId);
            if (credito != null)
            {
                vm = new CreDatosCreditoVM(credito);
            }
            return Json(vm);
        }

        public async Task<string> DatosCreditoV2(string Id)
        {
            try
            {
                var url = $"http://localhost:44370/api/Creditos/POS/DatosCredito?Id={Id}";
                var request = new HttpRequestMessage(HttpMethod.Post, url);
                request.Headers.Add("X-API-Key", "u3ud0fIiVzszPAxinTJItE1IFb4uPAYSq1WWf8z0J6z/VYKvKaf4mkR5UOukPBC6");
                var response = await _httpClient.SendAsync(request);
                if (!response.IsSuccessStatusCode)
                    return null;

                var content = await response.Content.ReadAsStringAsync();
                return content;
            }
            catch { }
            return null;
        }

        [HttpPost]
        public async Task<ActionResult> DatosCreditoAPITest(string Id)
        {
            try
            {
                var url = $"http://localhost:44370/api/Creditos/POS/DatosCredito?Id={Id}";
                var request = new HttpRequestMessage(HttpMethod.Post, url);
                request.Headers.Add("X-API-Key", "u3ud0fIiVzszPAxinTJItE1IFb4uPAYSq1WWf8z0J6z/VYKvKaf4mkR5UOukPBC6");
                var response = await _httpClient.SendAsync(request);
                if (!response.IsSuccessStatusCode)
                    return new HttpStatusCodeResult((int)response.StatusCode, "Error calling external API");

                var content = await response.Content.ReadAsStringAsync();
                return Content(content, "application/json");
            }
            catch { }
            return Json(0);
        }

        [HttpPost]
        public ActionResult PlazosCredito(string CreditId, int Warehouse_LotItem, decimal Subtotal, decimal PagoAdicional = 0)
        {
            List<int> Articulos = new List<int>();
            Articulos.Add(Warehouse_LotItem);
            var plazos = _CreditPOSService.CalculaPlazos(Convert.ToInt32(CreditId), Articulos, CurrentUserWarehouseId, Subtotal, PagoAdicional, CurrentCompanyId);
            foreach (var plazo in plazos.Plazos)
            {
                plazo.TotalCredito = plazo.TotalCredito.NoDecimals();
                plazo.TotalSemanal = plazo.TotalSemanal.NoDecimals();
            }
            return Json(plazos);
        }

        [HttpPost]
        public ActionResult PlazosCreditoV2(string CreditId, int Warehouse_LotItem, decimal Subtotal, decimal PagoAdicional = 0, int Semanas=0, decimal MontoAPagarPorCliente = 0)
        {
            List<int> Articulos = new List<int>();
            Articulos.Add(Warehouse_LotItem);
            var plazos = _CreditPOSService.CalculaPlazos(Convert.ToInt32(CreditId), Articulos, CurrentUserWarehouseId, Subtotal, PagoAdicional, CurrentCompanyId, Semanas, Convert.ToDouble( MontoAPagarPorCliente));
            //foreach (var plazo in plazos.Plazos)
            //{
            //    plazo.TotalCredito = plazo.TotalCredito.NoDecimals();
            //    plazo.TotalSemanal = plazo.TotalSemanal.NoDecimals();
            //}
            return Json(plazos);
        }


        [HttpPost]
        public ActionResult PlazosCreditoV2Test(int CreditoId, double ValorCompra, double MontoAPagarPorCliente, int TemplateCreditoId_FK, int ArticuloTemplateId_FK, int Semanas)
        {
            var plazos = _CreditPOSService.PlazosConTemplateCreditoV2Test(CreditoId, ValorCompra, MontoAPagarPorCliente, TemplateCreditoId_FK, ArticuloTemplateId_FK, Semanas);
            return Json(plazos);
        }

        public ActionResult PlazosCreditoV2Test()
        {
            return View();
        }

        [HttpPost]
        public ActionResult DatosClienteCredito(int CreditId)
        {
            CreClienteVM vm = new CreClienteVM();
            try
            {
                var credito = _CreCreditoRepository.GetSingle(a => a.Id == CreditId);
                vm = new CreClienteVM(credito.Cliente);
            }
            catch { }
            return Json(vm);
        }

        [HttpGet]
        public ActionResult ClientesCredito(int? TipoAdquisicion, int? CreditId, string PhoneNumber = "", string CURP = "", int WarehouseId = 0)
        {

            List<CreClienteVM> vm = new List<CreClienteVM>();

            if (TipoAdquisicion != null) {

                var dt = DateTime.Now;
                var Tipo = (TipoAdquisicion)Enum.ToObject(typeof(TipoAdquisicion), TipoAdquisicion);

                bool _PhoneNumber = false;
                if (!string.IsNullOrWhiteSpace(PhoneNumber)) {
                    _PhoneNumber = true;
                }

                bool _CURP = false;
                if (!string.IsNullOrWhiteSpace(CURP))
                {
                    _CURP = true;
                }

                IEnumerable<CreCredito> creditos = null;

                if (TipoAdquisicion == 0) // Pago
                {
                    CreCliente _cliente = null;
                    CreCredito _credito = null;

                    if (!string.IsNullOrEmpty(CURP))
                    {
                        _cliente = _CreClienteRepository.GetSingle(a => a.CURP == CURP);
                    }
                    if (!string.IsNullOrEmpty(PhoneNumber))
                    {
                        _cliente = _CreClienteRepository.GetSingle(a => a.Telefono == PhoneNumber);
                    }
                    if (CreditId != null)
                    {
                        //_credito = _CreCreditoRepository.GetSingle(a => a.Id == CreditId && a.Activo && a.WarehouseId_FK == CurrentUserWarehouseId);
                        _credito = _CreCreditoRepository.GetSingle(a => a.Id == CreditId && a.Activo /*&& a.WarehouseId_FK == WarehouseId*/);
                        if (_credito != null)
                        {
                            _cliente = _credito.Cliente;
                        }
                    }
                    if (_credito == null && _cliente != null)
                    {
                        //_credito = _CreCreditoRepository.GetSingle(a => a.Activo && a.Cliente.Id == _cliente.Id && a.WarehouseId_FK == CurrentUserWarehouseId);
                        _credito = _CreCreditoRepository.GetSingle(a => a.Activo && a.Cliente.Id == _cliente.Id /*&& a.WarehouseId_FK == WarehouseId*/);
                    }
                    if (_cliente != null && _credito != null)
                    {
                        if (_credito.Estatus != EstatusCredito.Cancelado)
                        {
                            var clienteVM = new CreClienteVM(_cliente);
                            if (!clienteVM.TieneCreditos)
                            {
                                clienteVM.CreditoId = _credito.Id;
                                clienteVM.EstatusCredito = _credito.Estatus;
                                clienteVM.CreditoSqid = _sqids.Encode(_credito.Id);
                                CreditId = _credito.Id;
                                vm.Add(clienteVM);
                            }
                        }

                    }
                }
                else
                {
                    creditos = _CreCreditoRepository.FindBy(
                        a => a.Activo
                        && (a.Tipo == Tipo && a.Estatus == EstatusCredito.PreAutorizado)
                        && (dt <= a.FehaVigenciaPre)
                        && (CreditId == null || a.Id == CreditId)
                        && (_PhoneNumber == false || a.Cliente.Telefono == PhoneNumber)
                        && (_CURP == false || a.Cliente.CURP == CURP)
                        //&& a.WarehouseId_FK == WarehouseId
                    ).ToList();
                    if (creditos != null)
                    {
                        foreach (var credito in creditos.Where(a => a.Activo))
                        {
                            var cliente = _CreClienteRepository.GetSingle(a => a.Id == credito.ClienteId_FK);
                            var clienteVM = new CreClienteVM(cliente);
                            if (!clienteVM.TieneCreditos)
                            {
                                clienteVM.CreditoId = credito.Id;
                                clienteVM.EstatusCredito = credito.Estatus;
                                clienteVM.CreditoSqid = _sqids.Encode(credito.Id);
                                CreditId = credito.Id;
                                vm.Add(clienteVM);
                            }
                        }
                    }
                }

            }

            var Vista = "ClientesCredito";
            ViewBag.CantidadMaximaPagosExcedida = false;

            if (TipoAdquisicion == 0) {
                Vista += "Pago";
                ViewBag.CantidadMaximaPagosExcedida = true;
                if (CreditId != null)
                {
                    ICreditInfoService CreditInfo = new CreditInfoService();
                    ViewBag.CantidadMaximaPagosExcedida = CreditInfo.CantidadMaximoPagoExcedida((int)CreditId);
                }
            }

            return View(Vista, vm);
        }


        [HttpGet]
        public ActionResult ClientesCreditoV2(int? TipoAdquisicion, int? CreditId, string PhoneNumber = "", string CURP = "", int WarehouseId = 0)
        {

            List<CreClienteVM> vm = new List<CreClienteVM>();

            if (TipoAdquisicion != null)
            {

                var dt = DateTime.Now;
                var Tipo = (TipoAdquisicion)Enum.ToObject(typeof(TipoAdquisicion), TipoAdquisicion);


                if (TipoAdquisicion == 0) // Pago
                {
                    CreCliente _cliente = null;
                    CreCredito _credito = null;

                    // Buscar cliente por CURP
                    if (!string.IsNullOrEmpty(CURP))
                    {
                        _cliente = _CreClienteRepository.GetSingle(a => a.CURP == CURP);
                    }
                    // Buscar cliente por número de teléfono
                    if (!string.IsNullOrEmpty(PhoneNumber))
                    {
                        _cliente = _CreClienteRepository.GetSingle(a => a.Telefono == PhoneNumber);
                    }
                    // Buscar crédito directamente
                    if (CreditId != null)
                    {
                        _credito = _CreCreditoRepository.All.OrderByDescending(a=>a.Created_Date).Where(a => a.Id == CreditId && a.Activo && a.OrigenCredito == OrigenCredito.POS).FirstOrDefault();
                        if (_credito != null)
                        {
                            _cliente = _credito.Cliente;
                        }
                    }
                    // Se encontró el cliente pero no el crédito
                    if (_credito == null && _cliente != null)
                    {
                        _credito = _CreCreditoRepository.All.OrderByDescending(a => a.Created_Date).Where(a => a.Activo && a.ClienteId_FK == _cliente.Id && a.OrigenCredito == OrigenCredito.POS).FirstOrDefault();
                    }
                    // Se tiene cliente y crédito
                    if (_cliente != null && _credito != null)
                    {
                        // Verificar que el credito no esté cancelado
                        if (_credito.Estatus != EstatusCredito.Cancelado)
                        {
                            var clienteVM = new CreClienteVM(_cliente);
                            clienteVM.CreditoId = _credito.Id;
                            clienteVM.EstatusCredito = _credito.Estatus;
                            clienteVM.CreditoSqid = _sqids.Encode(_credito.Id);
                            clienteVM.Creditos.Clear();
                            clienteVM.Creditos.Add(new CreCreditoVM(_credito));
                            CreditId = _credito.Id;
                            vm.Add(clienteVM);
                        }
                    }
                }
                else
                {

                    int CreditoId = 0;
                    if (CreditId != null)
                    {
                        CreditoId = Convert.ToInt32(CreditId);
                    }

                    var info = _CreditInfo.CreditoPreAutorizado(CURP, PhoneNumber, CreditoId);
                    if (info != null)
                    {
                        var credito = _CreCreditoRepository.All.Where(a => a.Id == info.CreditoId && a.OrigenCredito == OrigenCredito.POS).FirstOrDefault();
                        var cliente = _CreClienteRepository.GetSingle(a => a.Id == info.ClienteId);
                        if (credito != null && cliente != null)
                        {
                            var clienteVM = new CreClienteVM(cliente);
                            clienteVM.CreditoId = credito.Id;
                            clienteVM.EstatusCredito = credito.Estatus;
                            clienteVM.CreditoSqid = _sqids.Encode(credito.Id);
                            clienteVM.Creditos.Clear();
                            clienteVM.Creditos.Add(new CreCreditoVM(credito));
                            CreditId = credito.Id;
                            vm.Add(clienteVM);
                        }
                    }
                }

            }

            var Vista = "ClientesCredito";
            ViewBag.CantidadMaximaPagosExcedida = false;

            if (TipoAdquisicion == 0)
            {
                Vista += "Pago";
                ViewBag.CantidadMaximaPagosExcedida = true;
                if (CreditId != null)
                {
                    ICreditInfoService CreditInfo = new CreditInfoService();

                    //if (CreditInfo.CreditoPagoHoy((int)CreditId))
                    //{
                    //    ViewBag.CantidadMaximaPagosExcedida = true;
                    //}
                    //else
                    //{
                    //    ViewBag.CantidadMaximaPagosExcedida = CreditInfo.CantidadMaximoPagoExcedida((int)CreditId);
                    //}
                    ViewBag.CantidadMaximaPagosExcedida = CreditInfo.CantidadMaximoPagoExcedida((int)CreditId);

                }
            }

            return View(Vista, vm);
        }


        [HttpPost]
        public ActionResult ClientesCreditoV3(int? TipoAdquisicion, int? CreditId, string PhoneNumber = "", string CURP = "")
        {

            var result = new DatosCreditoV3(); result = null;


            //List<CreClienteVM> vm = new List<CreClienteVM>();

            if (TipoAdquisicion != null)
            {

                var dt = DateTime.Now;
                var Tipo = (TipoAdquisicion)Enum.ToObject(typeof(TipoAdquisicion), TipoAdquisicion);


                if (TipoAdquisicion == 0) // Pago
                {
                    CreCliente _cliente = null;
                    CreCredito _credito = null;

                    // Buscar cliente por CURP
                    if (!string.IsNullOrEmpty(CURP))
                    {
                        _cliente = _CreClienteRepository.GetSingle(a => a.CURP == CURP);
                    }
                    // Buscar cliente por número de teléfono
                    if (!string.IsNullOrEmpty(PhoneNumber))
                    {
                        _cliente = _CreClienteRepository.GetSingle(a => a.Telefono == PhoneNumber);
                    }
                    // Buscar crédito directamente
                    if (CreditId != null)
                    {
                        _credito = _CreCreditoRepository.All.OrderByDescending(a => a.Created_Date).Where(a => a.Id == CreditId && a.Activo && a.OrigenCredito == OrigenCredito.POS).FirstOrDefault();
                        if (_credito != null)
                        {
                            _cliente = _credito.Cliente;
                        }
                    }
                    // Se encontró el cliente pero no el crédito
                    if (_credito == null && _cliente != null)
                    {
                        _credito = _CreCreditoRepository.All.OrderByDescending(a => a.Created_Date).Where(a => a.Activo && a.ClienteId_FK == _cliente.Id && a.OrigenCredito == OrigenCredito.POS).FirstOrDefault();
                    }
                    // Se tiene cliente y crédito
                    if (_cliente != null && _credito != null)
                    {
                        // Verificar que el credito no esté cancelado
                        if (_credito.Estatus != EstatusCredito.Cancelado)
                        {

                            var am = _credito.Amortizaciones.FirstOrDefault();

                            result = new DatosCreditoV3
                            {
                                cliente_nombre = _cliente.NombreCompleto,
                                cliente_telefono = _cliente.Telefono,
                                cliente_direccion = _cliente.DireccionCompleta,

                                credito_id = _credito.Id,
                                credito_sqid = _sqids.Encode(_credito.Id),
                                credito_producto = _credito.Producto.DescripcionProducto,

                                credito_monto = (_credito.TotalCapital - _credito.CapitalPagado) + (_credito.TotalIntereses - _credito.InteresPagado),

                                TotalPagadoAmortizacion = am.PagosAmortizacion.Sum(a => a.MontoPago),
                                MontoTotalAmortizacion = am.MontoTotal,

                                SaldoPendienteAmortizacion = _credito.VigenciaMontoPagoAutorizado != null ? Convert.ToDecimal(_credito.MontoPagoAutorizado) : Convert.ToDecimal(am.SaldoPendienteCapital) + Convert.ToDecimal(am.SaldoPendienteIntereses),

                            };

                            ICreditInfoService CreditInfo = new CreditInfoService();
                            result.CantidadMaximaPagosExcedida = CreditInfo.CantidadMaximoPagoExcedida((int)CreditId);




                            //var clienteVM = new CreClienteVM(_cliente);
                            //clienteVM.CreditoId = _credito.Id;
                            //clienteVM.EstatusCredito = _credito.Estatus;
                            //clienteVM.CreditoSqid = _sqids.Encode(_credito.Id);
                            //clienteVM.Creditos.Clear();
                            //clienteVM.Creditos.Add(new CreCreditoVM(_credito));
                            //CreditId = _credito.Id;
                            //vm.Add(clienteVM);
                        }
                    }
                }
                else
                {

                    int CreditoId = 0;
                    if (CreditId != null)
                    {
                        CreditoId = Convert.ToInt32(CreditId);
                    }

                    var info = _CreditInfo.CreditoPreAutorizado(CURP, PhoneNumber, CreditoId);
                    if (info != null)
                    {
                        var credito = _CreCreditoRepository.All.Where(a => a.Id == info.CreditoId && a.OrigenCredito == OrigenCredito.POS).FirstOrDefault();
                        var cliente = _CreClienteRepository.GetSingle(a => a.Id == info.ClienteId);
                        if (credito != null && cliente != null)
                        {
                            result = new DatosCreditoV3 
                            {
                                cliente_nombre = cliente.NombreCompleto,
                                cliente_telefono = cliente.Telefono,
                                cliente_direccion = cliente.DireccionCompleta,

                                credito_id = credito.Id,
                                credito_sqid = _sqids.Encode(credito.Id),
                                credito_monto = credito.MontoPreAutorizado,
                                credito_producto = credito.Producto.DescripcionProducto,

                            };
                        }
                    }
                }

            }

            return Json(result);

        }


        public ActionResult CreditoActivo(int? CreditId, string PhoneNumber = "", string CURP = "")
        {

            CreCliente cliente = null;
            CreCredito credito = null;
            CreCreditoVM vm = null;

            ViewBag.CantidadMaximaPagosExcedida = false;

            if (!string.IsNullOrEmpty(CURP))
            {
                cliente = _CreClienteRepository.GetSingle(a => a.CURP == CURP);
            }
            if (!string.IsNullOrEmpty(PhoneNumber))
            {
                cliente = _CreClienteRepository.GetSingle(a => a.Telefono == PhoneNumber);
            }
            if (CreditId != null)
            {
                credito = _CreCreditoRepository.GetSingle(a => a.Id == CreditId);
            }
            if (credito == null && cliente != null)
            {
                credito = _CreCreditoRepository.GetSingle(a => a.Activo && a.Cliente == cliente);
            }

            if (credito != null)
            {
                DateTime dt = DateTime.Now;
                var dtInicio = new DateTime(dt.Year, dt.Month, dt.Day, 0, 0, 0);
                var dtFin = new DateTime(dt.Year, dt.Month, dt.Day, 23, 59, 59);
                var pagos = _CrePagosRepository.FindBy(a => a.CreditoId_FK == credito.Id && a.Created_Date >= dtInicio && a.Created_Date <= dtFin).ToList();
                if (pagos != null)
                {
                    var CantidadMaximaPagos = Helpers.Credit.CreditParams.ParamValueInteger("ParametrosGenerales", "MaximoCantidadPagosPorDia");
                    if (pagos.Count() >= CantidadMaximaPagos)
                    {
                        ViewBag.CantidadMaximaPagosExcedida = true;
                    }
                }
                vm = new CreCreditoVM(credito);
            }

            return View(vm);
        }

        [HttpPost]
        public ActionResult CreditoTotalID(string Id) {
            var result = new { ID = 0 };
            var item = _RetailTypeSaleRepository.GetSingle(a => a.Code == Id);
            if (item != null) {
                result = new { ID = item.Id };
            }
            return Json(result);
        }

        [HttpPost]
        public ActionResult AppsCredito()
        {
            var result = new { Instrucciones = CreditParams.ParamValueString("POSEquipo", "CityCellApps") };
            return Json(result);
        }

        public ActionResult Instalacion(int CreditoId_FK)
        {
            ViewBag.CreditStep = 4;

            string ReferenciaOXXO = ReferenciaOxxo(CreditoId_FK);

            var credito = _CreCreditoRepository.GetSingle(a => a.Id == CreditoId_FK && a.CompanyId_FK == CurrentCompanyId);
            var amortizacion = credito.Amortizaciones.LastOrDefault();

            string CLABE = string.IsNullOrEmpty(credito.stpClabe) ? string.Empty : credito.stpClabe;

            string CLABE_Masked = string.Format("{0} {1} {2} {3} {4}", CLABE.Substring(0, 4),
                              CLABE.Substring(4, 4), CLABE.Substring(8, 4), CLABE.Substring(12, 4), CLABE.Substring(16, 2));

            string Instrucciones = CreditParams.ParamValueString("POSEquipo", "CityCellApps");

            Instrucciones = Instrucciones.Replace("[CLABE]", CLABE_Masked);
            Instrucciones = Instrucciones.Replace("[CreditoId_FK]", CreditoId_FK.ToString("D8"));
            Instrucciones = Instrucciones.Replace("[NombreCliente]", credito.Cliente.NombreCompleto);
            Instrucciones = Instrucciones.Replace("[Referencia OXXO]", ReferenciaOXXO);
            Instrucciones = Instrucciones.Replace("[QR-PlayStore]", QRDescargaAppMovil(CreditoId_FK));
            Instrucciones = Instrucciones.Replace("[FechaTerminoCredito]", amortizacion.FechaVencim.ToString("dd/MM/yyyy"));

            Instrucciones = Instrucciones.Replace("[CLABE]", string.Empty);
            Instrucciones = Instrucciones.Replace("[CreditoId_FK]", string.Empty);
            Instrucciones = Instrucciones.Replace("[NombreCliente]", string.Empty);
            Instrucciones = Instrucciones.Replace("[Referencia OXXO]", string.Empty);
            Instrucciones = Instrucciones.Replace("[QR-PlayStore]", string.Empty);
            Instrucciones = Instrucciones.Replace("[FechaTerminoCredito]", string.Empty);

            ViewBag.Instrucciones = Instrucciones;
            return View();
        }

        private string ReferenciaOxxo(int CreditoId_FK)
        {
            string result = string.Empty;
            try
            {
                var oxxo = _OXXOPayService.GetReferenceOXXO(CreditoId_FK, CurrentUserId);
                if (oxxo.Success)
                {
                    result = oxxo.Value.Referencia;
                }
            }
            catch { result = string.Empty; }
            return result;
        }

        private string QRDescargaAppMovil(int CreditoId_FK)
        {
            string result = string.Empty;
            try
            {
                var appMovil = _AppMovilService.GetStoreDownloadQrCode(CreditoId_FK);
                if (appMovil.Success)
                {
                    result = "<img src='data:image/png;base64, " + appMovil.Value.QrCodeImageBase64 + "' style='margin-bottom:20px;'/>";
                }
            }
            catch { }
            return result;
        }

        [HttpPost]
        public ActionResult EnviarContrato(FormCollection form)
        {

            bool HasErrors = false;
            DateTime FechaPrimerAmortizacion = new DateTime(1970, 1, 1);
            var result = new { CodigoAceptacion = false, FechaPrimerAmortizacion = FechaPrimerAmortizacion.ToString("yyyy-MM-dd"), CelCreditoTotal = string.Empty };

            

            try
            {
                var MontoAFinanciar = Convert.ToDecimal(form["MontoAFinanciar"].ToString());
                var Semanas = Convert.ToInt32(form["Semanas"].ToString());
                var Enganche = Convert.ToDecimal(form["Enganche"].ToString());
                var PagoAdicional = Convert.ToDecimal(form["PagoAdicional"].ToString());
                var PagoSemanal = Convert.ToDecimal(form["PagoSemanal"].ToString());
                var TotalAPagar = Convert.ToDecimal(form["TotalAPagar"].ToString());
                var Intereses = Convert.ToDecimal(form["Intereses"].ToString());
                var Capital = Convert.ToDecimal(form["Capital"].ToString());
                var PorcentajeEnganche = Convert.ToDecimal(form["PorcentajeEnganche"].ToString());

                var MontoPagoComisiones = Convert.ToDecimal(form["MontoPagoComisiones"].ToString());
                var MontoPagoDiferencial = Convert.ToDecimal(form["MontoPagoDiferencial"].ToString());

                var DiaPago = Convert.ToInt32(form["DiaPago"].ToString());
                var CreditoId = Convert.ToInt32(form["CreditoId"].ToString());
                var WHS_WarehouseLotItemId = Convert.ToInt32(form["WHS_WarehouseLotItemId"].ToString());
                var IMEI = form["IMEI"].ToString();
                var ItemId = Convert.ToInt32(form["ItemId"].ToString());
                var DescripcionEquipo = form["DescripcionEquipo"].ToString();
                var Subtotal = Convert.ToDecimal(form["Subtotal"].ToString());

                var CelCreditoTotal = string.Empty;
                bool NumeroTelefonoDuplicado = false;
                bool NumeroTelefonoInvalido = false;

                var credito = _CreCreditoRepository.GetSingle(a => a.Id == CreditoId);
                if (credito != null)
                {
                    var cliente = _CreClienteRepository.GetSingle(a => a.Id == credito.ClienteId_FK);
                    if (cliente != null)
                    {
                        CelCreditoTotal = cliente.Telefono;
                        if (form["CelCreditoTotal"] != null)
                        {
                            if (!string.IsNullOrEmpty(form["CelCreditoTotal"].ToString().Trim()))
                            {
                                if (form["CelCreditoTotal"].ToString().Trim() != cliente.Telefono)
                                {

                                    if (IsPhoneNumberValid(form["CelCreditoTotal"].ToString()))
                                    {
                                        if (TelefonoExiste(form["CelCreditoTotal"].ToString().Trim()))
                                        {
                                            NumeroTelefonoDuplicado = true;
                                            HasErrors = true;
                                        }
                                        else
                                        {
                                            cliente.Telefono = form["CelCreditoTotal"].ToString().Trim();
                                            _CreClienteRepository.Edit(cliente); _unitOfWork.Commit();
                                            CelCreditoTotal = form["CelCreditoTotal"].ToString().Trim();

                                        }
                                    } else {
                                        NumeroTelefonoInvalido = true;
                                        HasErrors = true;
                                    }

                                }
                            }
                        }
                    }
                }

                if (NumeroTelefonoDuplicado)
                {
                    result = new { CodigoAceptacion = false, FechaPrimerAmortizacion = FechaPrimerAmortizacion.ToString("yyyy-MM-dd"), CelCreditoTotal = "Duplicado" };
                }

                if (NumeroTelefonoInvalido)
                {
                    result = new { CodigoAceptacion = false, FechaPrimerAmortizacion = FechaPrimerAmortizacion.ToString("yyyy-MM-dd"), CelCreditoTotal = "TelefonoInvalido" };
                }

                if (!HasErrors)
                {
                    decimal PagoTotalCredito = 0;
                    var amortizaciones = credito.Amortizaciones;
                    var amortizacion = amortizaciones.OrderBy(a => a.Idx).FirstOrDefault();
                    int semanas = amortizaciones.Count();

                    if (amortizacion != null)
                    {
                        PagoTotalCredito = (amortizacion.Capital * semanas) + (amortizacion.Intereses * semanas) + Convert.ToDecimal(credito.MontoPagoInicial); // 2025-10-28
                    }

                    var DatosEquipo = new DatosEquipo
                    {
                        DescripcionEquipo = DescripcionEquipo,
                        IMEI = IMEI,
                        ItemId = ItemId,
                        Subtotal = Subtotal,
                        WHS_WarehouseLotItemId = WHS_WarehouseLotItemId,

                        MontoAFinanciar = MontoAFinanciar,
                        Semanas = Semanas,
                        Enganche = Enganche,
                        PagoAdicional = PagoAdicional,
                        PagoSemanal = PagoSemanal,
                        TotalAPagar = TotalAPagar,
                        Intereses = Intereses,
                        Capital = Capital,

                        DiaPago = DiaPago,

                        MontoPagoDiferencial = MontoPagoDiferencial,
                        MontoPagoComisiones = MontoPagoComisiones,

                        PagoTotalCredito = PagoTotalCredito, // 2025-10-28 // 2015-10-30


                    };

                    FechaPrimerAmortizacion = SendCreditAgreement(CreditoId, TotalAPagar, Enganche, PagoSemanal, Semanas, DatosEquipo);
                    if (_enviarCodigoAceptacion(CreditoId))
                    {
                        result = new { CodigoAceptacion = true, FechaPrimerAmortizacion = FechaPrimerAmortizacion.ToString("yyyy-MM-dd"), CelCreditoTotal = CelCreditoTotal };
                    }

                }

            }
            catch { result = new { CodigoAceptacion = false, FechaPrimerAmortizacion = FechaPrimerAmortizacion.ToString("yyyy-MM-dd"), CelCreditoTotal = string.Empty }; }

            return Json(result);
        }

        [HttpPost]
        public ActionResult EnviarContratoSoriana(int CreditoId, string CelCreditoTotal)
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
                        var amortizaciones = credito.Amortizaciones;
                        var amortizacion = amortizaciones.OrderBy(a => a.Idx).FirstOrDefault();
                        int semanas = amortizaciones.Count();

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
                            MontoPagoComisiones = Convert.ToDecimal(credito.MontoPagoComisiones),

                            PagoTotalCredito = (amortizacion.Capital * semanas) + (amortizacion.Intereses * semanas) + Convert.ToDecimal(credito.MontoPagoInicial), // 2025-10-28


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
        public ActionResult ContratoEquipo(string Id)
        {
            bool ContratoCreado = true;

            try
            {
                if (!string.IsNullOrEmpty(Id))
                {
                    int CreditoId = Convert.ToInt32(Id);

                    var credito = _CreCreditoRepository.All.Where(a => a.Id == CreditoId).FirstOrDefault();
                    var dispositivo = _CreDispositivoRepository.All.Where(a => a.CreditoId_FK == CreditoId).FirstOrDefault();
                    var amortizaciones = _CreAmortizacionesRepository.All.Where(a => a.CreditoId_FK == CreditoId);
                    var amortizacion = amortizaciones.OrderBy(a => a.Idx).FirstOrDefault();
                    int semanas = amortizaciones.Count();

                    var DatosEquipo = new DatosEquipo
                    {

                        DescripcionEquipo = dispositivo.DescripcionPOS,
                        IMEI = dispositivo.IMEI1,
                        ItemId = 0,
                        Subtotal = dispositivo.PrecioOriginal,
                        WHS_WarehouseLotItemId = 0,

                        MontoAFinanciar = 0,
                        Semanas = amortizaciones.Count(),
                        Enganche = Convert.ToDecimal(credito.MontoPagoEnganche),
                        PagoAdicional = Convert.ToDecimal(credito.MontoPagoInicial),
                        PagoSemanal = amortizacion.MontoTotal,
                        TotalAPagar = (amortizacion.MontoTotal * semanas),
                        Intereses = (amortizacion.Intereses * semanas),
                        Capital = (amortizacion.Capital * semanas),

                        DiaPago = (int)amortizacion.FechaVencim.DayOfWeek,

                        MontoPagoDiferencial = Convert.ToDecimal(credito.MontoPagoDiferencial),
                        MontoPagoComisiones = Convert.ToDecimal(credito.MontoPagoComisiones),

                        PagoTotalCredito = (amortizacion.Capital * semanas) + (amortizacion.Intereses * semanas) + Convert.ToDecimal(credito.MontoPagoInicial), // 2025-10-28

                    };


                    DateTime FechaEmision = amortizacion.Created_Date;
                    ViewBag.FechaEmision = FechaEmision;

                    ContratoCreado = CreateCreditAgreement(CreditoId, DatosEquipo, FechaEmision);

                }
            }
            catch
            {
                ContratoCreado = false;
            }


            return Json(new { ContratoCreado = ContratoCreado });
        }

        private bool CreateCreditAgreement(int CreditoId, DatosEquipo DatosEquipo, DateTime? FechaEmision = null)
        {
            bool result = true;
            try
            {
                var credito = _CreCreditoRepository.GetSingle(a => a.Id == CreditoId);
                if (credito != null)
                {
                    // Crear amortizaciones
                    var Amortizaciones = PrepararAmortizaciones(DatosEquipo, FechaEmision);
                    // Crear contrato
                    var Contrato = CreditPOSHelper.ContratoCreditoDispositivo(CreditoId, Amortizaciones, DatosEquipo, this, "/Areas/Credit/Views/Shared/ContratoEquipo.cshtml", FechaEmision);
                    var RutaArchivos = CreditFolderPaths.ValorParametro("RutaArchivos", "RutaArchivosCredito");
                    RutaArchivos = RutaArchivos.Replace("[CompanyId]", CurrentCompanyId.ToString());
                    RutaArchivos = RutaArchivos.Replace("[CreditId]", CreditoId.ToString());
                    Directory.CreateDirectory(Server.MapPath(RutaArchivos));
                    string fullPath = Server.MapPath(RutaArchivos + "/ContratoEquipo" + CreditoId.ToString("D8") + ".pdf");
                    //  Guardar contrato
                    CreditPOSHelper.CopyStream(Contrato.PDFResult.GetPdfStream(), fullPath);
                }
            }
            catch (Exception ex) { ViewBag.Error = ex.Message; result = false; }
            return result;

        }

        private List<_Amortizacion> PrepararAmortizaciones(DatosEquipo DatosEquipo, DateTime? FechaEmisionContrato = null)
        {
            List<_Amortizacion> Pagos = new List<_Amortizacion>();
            DateTime dt = DateTime.Now;
            if (FechaEmisionContrato != null)
            {
                dt = FechaEmisionContrato.Value;
            }
            DateTime FechaPrimerAmortizacion = CreditPOSHelper.FechaPrimerAmortizacion(DatosEquipo.DiaPago, dt.ToString("yyyy-MM-dd"));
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


        [HttpPost]
        public ActionResult EnviarCodigoAceptacion(int CreditoId)
        {
            var result = new { CodigoAceptacion = _enviarCodigoAceptacion(CreditoId) ? true : false }; ;
            return Json(result);
        }

        [HttpPost]
        public bool TelefonoExiste(string CelCreditoTotal)
        {
            var data = _CreClienteRepository.FindBy(a => a.Telefono == CelCreditoTotal).Select(a => a.Telefono).FirstOrDefault();
            return data != null;
        }



        [HttpPost]
        public ActionResult ValidarCodigoAceptacion(string CreditoId, string Codigo)
        {
            var result = new { CodigoAceptacion = false };
            try
            {
                var response = _SMSMasivosService.ValidateCodeSMS(Convert.ToInt32(CreditoId), Codigo, CurrentUserId);
                if (response != null)
                {
                    result = new { CodigoAceptacion = (response.StatusCode == System.Net.HttpStatusCode.OK) };
                }
                //SMS = null;
            }
            catch
            {
                result = new { CodigoAceptacion = false };
            }
            return Json(result);
        }

        [HttpPost]
        public ActionResult DatosClienteVenta(int SA_POSId)
        {
            var result = new { PhoneNumber = "", Email = "", ProspectName = "" };
            try
            {
                var rel = _CreSAPOSCreditoRepository.GetSingle(a => a.SA_POSId == SA_POSId);
                if (rel != null) {
                    result = new { PhoneNumber = rel.Credito.Cliente.Telefono, Email = rel.Credito.Cliente.Email, ProspectName = rel.Credito.Cliente.NombreCompleto };
                }
            }
            catch { result = new { PhoneNumber = "", Email = "", ProspectName = "" }; }
            return Json(result);
        }

        [HttpPost]
        public ActionResult CreditoAsociado(string Id = "")
        {
            var result = new { HasAssociatedCredit = false, RetailTypeSaleId_FK = 0, CreditoId_FK = 0 };

            if (string.IsNullOrWhiteSpace(Id))
                return Json(result);

            try
            {
                int _Id = _sqids.Decode(Id).Single();
                int SA_POSId = Convert.ToInt32(_Id);
                var rel = _CreSAPOSCreditoRepository.GetSingle(a => a.SA_POSId == SA_POSId);
                if (rel != null)
                {
                    int RetailTypeSaleId_FK = (int)rel.SA_POS.RetailTypeSaleId_FK;
                    result = new { HasAssociatedCredit = rel != null, RetailTypeSaleId_FK = RetailTypeSaleId_FK, CreditoId_FK = rel.CreditoId };
                }
            }
            catch { result = new { HasAssociatedCredit = false, RetailTypeSaleId_FK = 0, CreditoId_FK = 0 }; }
            return Json(result);
        }

        [HttpPost]
        public ActionResult CreditoAsociadoV2(string Id = "")
        {
            int InvoiceId_FK = 0;

            var result = new { HasAssociatedCredit = false, RetailTypeSaleId_FK = 0, CreditoId_FK = 0, InvoiceId_FK = InvoiceId_FK };

            if (string.IsNullOrWhiteSpace(Id))
                return Json(result);

            try
            {
                int _Id = _sqids.Decode(Id).Single();
                int SA_POSId = Convert.ToInt32(_Id);
                var rel = _CreSAPOSCreditoRepository.GetSingle(a => a.SA_POSId == SA_POSId);
                if (rel != null)
                {
                    InvoiceId_FK = GetInvoiceId(SA_POSId);
                    int RetailTypeSaleId_FK = (int)rel.SA_POS.RetailTypeSaleId_FK;
                    result = new { HasAssociatedCredit = rel != null, RetailTypeSaleId_FK = RetailTypeSaleId_FK, CreditoId_FK = rel.CreditoId, InvoiceId_FK = InvoiceId_FK };
                }
            }
            catch { result = new { HasAssociatedCredit = false, RetailTypeSaleId_FK = 0, CreditoId_FK = 0, InvoiceId_FK = InvoiceId_FK }; }
            return Json(result);
        }

        public int GetInvoiceId(int SA_POSId_FK)
        {
            // Obtener la factura relacionada a la venta
            var Invoice = _SA_POSInvoiceRepository.All.AsNoTracking().Where(a => a.SA_POSId_FK == SA_POSId_FK).FirstOrDefault();
            if (Invoice == null)
                return 0;

            // Verificar si ya existe la nota de crédito por el monto pendiente de la factura
            var CreditNote = _CFDI_InvoiceRepository.All.AsNoTracking()
                                                .Where(a => a.Cat_SAT_TypeRelationId_FK == 3
                                                && a.Cat_SAT_TypeDocumentId_FK == 2
                                                && a.Cat_TypeInvoiceId_FK == 3)
                                                .FirstOrDefault();
            if (CreditNote != null)
                return 0;

            // Nota de crédito no existe. Regresar el Id de la factura
            return Invoice.CFDI_Invoice.Id;

        }

        public FileContentResult ReciboCompra(string Id)
        {
            if (string.IsNullOrWhiteSpace(Id))
                return null;


            int _Id = _sqids.Decode(Id).Single();

            int SA_POSId = Convert.ToInt32(_Id);
            var ReciboCompra = CreditPOSHelper.ReciboCompra(SA_POSId, this, "ReciboCompra");
            if (ReciboCompra !=null)
            {
                return ReciboCompra.PDFResult.GetPdf();
            }
            return null;

        }

        [HttpPost]
        public async Task<ActionResult> SearchDevice(string IMEI, int CurrentUserWarehouseId, int? CreditoId)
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
                var Warehouse_LotItem = GetDevice(IMEI, CurrentUserWarehouseId);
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
                    HttpResponseMessage response = null;

                    if (CreditoId == null)
                    {
                        ISafeUEMService SafeUEM = new SafeUEMService();
                        response = await SafeUEM.Search(IMEI, CurrentUserId);
                    }
                    else
                    {
                        IMultiCandadoService multiCandadoService = new MultiCandadoService();
                        response = await _MultiCandadoService.Search(IMEI, CreditoId.Value, CurrentUserId, CandadoId_FK);
                    }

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
        public ActionResult SearchDeviceTest(string IMEI, int CurrentUserWarehouseId, int? CreditoId)
        {
            int CandadoId_FK = 0;
            string Vinculacion = string.Empty;
            string DeviceType = null;
            bool _found = true;
            try
            {
                var Warehouse_LotItem = GetDevice(IMEI, CurrentUserWarehouseId);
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


            var result = new
            {
                Found = _found,
                EnrollTime = new DateTime(1970, 1, 1),
                PeriodoIncubacionCompleto = true,
                DeviceType = DeviceType,
                LastOffline = new DateTime(1970, 1, 1),
                LastOnline = new DateTime(1970, 1, 1),
                Message = "",
                CandadoId = CandadoId_FK,
                Vinculacion = Vinculacion
            };


            return Json(result);
        }

        [HttpPost]
        public async Task<ActionResult> SearchForEnroll(string IMEI, int CurrentUserWarehouseId, int? CreditoId)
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

            if (IMEIYaActivo(IMEI))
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

            } else
            {
                try
                {
                    var Warehouse_LotItem = GetDevice(IMEI, CurrentUserWarehouseId);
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

                        if (CreditoId == null)
                        {
                            ISafeUEMService SafeUEM = new SafeUEMService();
                            response = await SafeUEM.Search(IMEI, CurrentUserId);
                        }
                        else
                        {
                            IMultiCandadoService multiCandadoService = new MultiCandadoService();
                            response = await _MultiCandadoService.SearchForEnroll(IMEI, CreditoId.Value, CurrentUserId, CandadoId_FK);
                        }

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
        public  ActionResult SearchForEnrollTest(string IMEI, int CurrentUserWarehouseId, int? CreditoId)
        {
            int CandadoId_FK = 0;
            string Vinculacion = string.Empty;
            string DeviceType = null;

            try
            {
                var Warehouse_LotItem = GetDevice(IMEI, CurrentUserWarehouseId);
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
                DeviceStatus = 2
            };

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

        public ActionResult CantidadMaximaPagosDiarios(int CreditoId)
        {
            var result = new { Maximo = 0 };
            try
            {
                ICreditInfoService CreditInfo = new CreditInfoService();
                //var Maximo = CreditParams.ParamValueInteger("ParametrosGenerales", "MaximoCantidadPagosPorDia");
                var Maximo = CreditInfo.MontoPagadoDiaActual(CreditoId);
                result = new { Maximo = (int)Maximo };
            }
            catch { result = new { Maximo = 0 }; }
            return Json(result);
        }

        [HttpPost]
        public ActionResult ValidarPago(decimal MontoPago, int CreditoId)
        {
            var result = new { Valido = true };
            try
            {
                var credito =_CreCreditoRepository.All.Where(a => a.Id == CreditoId).FirstOrDefault();
                if (credito != null)
                {

                    if (credito.VigenciaMontoPagoAutorizado != null)
                    {
                        DateTime dt = DateTime.Now;
                        if (dt > credito.VigenciaMontoPagoAutorizado)
                        {
                            result = new { Valido = false };
                            credito.VigenciaMontoPagoAutorizado = null;
                            credito.Modified_Date = DateTime.Now;
                            credito.Modified_User = CurrentUserId;
                            _CreCreditoRepository.Edit(credito);
                            _unitOfWork.Commit();
                        }
                    } else
                    {
                        ICreditInfoService CreditInfo = new CreditInfoService();
                        //if (CreditInfo.CreditoPagoHoy(CreditoId))
                        //{
                        //    result = new { Valido = false };
                        //}
                        //else
                        //{
                        //    var MaxMontoPago = CreditInfo.MaxMontoPago(CreditoId);
                        //    var PagosHoy = CreditInfo.MontoPagadoDiaActual(CreditoId);
                        //    if (MontoPago > MaxMontoPago)
                        //    {
                        //        result = new { Valido = false };
                        //    }
                        //    else
                        //    {
                        //        if ((PagosHoy + MontoPago) > +MaxMontoPago)
                        //        {
                        //            result = new { Valido = false };
                        //        }
                        //    }
                        //}
                        var MaxMontoPago = CreditInfo.MaxMontoPago(CreditoId);
                        var PagosHoy = CreditInfo.MontoPagadoDiaActual(CreditoId);
                        if (MontoPago > MaxMontoPago)
                        {
                            result = new { Valido = false };
                        }
                        else
                        {
                            if ((PagosHoy + MontoPago) > +MaxMontoPago)
                            {
                                result = new { Valido = false };
                            }
                        }


                    }
                }
            }
            catch { result = new { Valido = false }; }
            return Json(result);

        }

        public DateTime FechaPrimerAmortizacion(int DiaPago = 6)
        {
            DateTime dt = DateTime.Now;
            var _DiaPago = (DayOfWeek)Enum.ToObject(typeof(DayOfWeek), DiaPago);
            DateTime FechaPrimerAmortizacion = dt.NextDayOfWeek(_DiaPago);
            long dias = Math.Abs(FechaPrimerAmortizacion.DateDiff("day", dt));
            if (dias < 3)
            {
                FechaPrimerAmortizacion = FechaPrimerAmortizacion.AddDays(dias);
                FechaPrimerAmortizacion = FechaPrimerAmortizacion.NextDayOfWeek(_DiaPago);
            }
            return FechaPrimerAmortizacion;

        }

        public string GetDeviceType(string imei, int CurrentUserWarehouseId)
        {
            //var GruposVenta = Helpers.Credit.CreditHelpers.

            List<string> GruposVenta = Helpers.Credit.CreditPOSHelper.GruposVenta();

            return _Warehouse_LotItemRepository.FindBy(
                                                            x => x.Warehouse_Lot.WarehouseItem.Warehouse.Cat_CompanyId_FK==CurrentCompanyId &&
                                                            x.Warehouse_Lot.WarehouseItem.WHS_WarehouseId_FK == CurrentUserWarehouseId &&
                                                            x.NoSerie.ToUpper().Contains(imei.ToUpper()) && 
                                                            !x.Finished &&
                                                            (GruposVenta.Contains(x.Warehouse_Lot.WarehouseItem.Article.SubGroup.Group.Code)))
                                                .Select(x => x.Warehouse_Lot.WarehouseItem.Article.Classification_8.Name)
                                                .AsNoTracking()
                                                .FirstOrDefault();
        }

        public Warehouse_LotItem GetDevice(string imei, int CurrentUserWarehouseId)
        {
            List<string> GruposVenta = Helpers.Credit.CreditPOSHelper.GruposVenta();

            return _Warehouse_LotItemRepository.FindBy(
                                                            x => x.Warehouse_Lot.WarehouseItem.Warehouse.Cat_CompanyId_FK == CurrentCompanyId &&
                                                            x.Warehouse_Lot.WarehouseItem.WHS_WarehouseId_FK == CurrentUserWarehouseId &&
                                                            x.NoSerie.ToUpper().Contains(imei.ToUpper()) &&
                                                            !x.Finished &&
                                                            (GruposVenta.Contains(x.Warehouse_Lot.WarehouseItem.Article.SubGroup.Group.Code)))
                                                .AsNoTracking()
                                                .FirstOrDefault();
        }

        public async Task<ActionResult> EnrollDevice(string imei, int CandadoId)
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
                    } else
                    {
                        result = new { _UploadId = upload.UploadId, Error = upload.Message};
                    }
                }
            }
            catch(Exception ex) { CreditPOSHelper.LogError(ex.Message + "|" + ex.InnerException.GetaAllMessages(), CurrentUserId, CurrentCompanyId, "CreditPOS.EnrollDevice"); result = new { _UploadId = string.Empty, Error = ex.Message }; }
            return Json(result);
        }

        public async Task<ActionResult> EnrollStatus(string uploadID, int CandadoId)
        {
            var result = new { Registrado = false, Message = string.Empty };
            try
            {
                var response = await _MultiCandadoService.EnrollmentStatus(uploadID, CandadoId, CurrentUserId);
                if (response != null)
                {
                    if (response.StatusCode == System.Net.HttpStatusCode.OK)
                    {
                        result = new { Registrado = true, Message = string.Empty };
                    } else
                    {
                        var content = response.Content.ReadAsStringAsync();
                        var msg = await response.Content.ReadAsStringAsync();
                        if (msg != null)
                        {
                            var m = JsonConvert.DeserializeObject<SearchDeviceMessage>(msg);
                            if (m!=null)
                            {
                                result = new { Registrado = false, Message = m.Message.Trim() };
                            }
                        } else
                        {
                            result = new { Registrado = false, Message = ITNS.ERP.Localization.Resource.AnUnexpectedError.ToString() };
                        }
                    }
                }
            }
            catch(Exception ex) { CreditPOSHelper.LogError(ex.Message + "|" + ex.InnerException.GetaAllMessages(), CurrentUserId, CurrentCompanyId, "CreditPOS.EnrollStatus"); result = new { Registrado = false, Message = ex.Message }; }
            return Json(result);
        }

        public ActionResult VideoAgreementParams()
        {
            var result = new { Interval = 5000, Attempts = 12 };
            try
            {

                int Interval = CreditParams.ParamValueInteger("MetaMap", "ProofOfLifeInterval");
                int Attempts = CreditParams.ParamValueInteger("MetaMap", "ProofOfLifeAttempts");
                result = new { Interval = Interval, Attempts = Attempts };

            }
            catch { result = new { Interval = 5000, Attempts = 12 }; }
            return Json(result);
        }

        public ActionResult Vinculacion(string imei, int CurrentUserWarehouseId)
        {
            var GruposVenta = Helpers.Credit.CreditPOSHelper.GruposVenta();

            string vinculacion = null;
            var item = _Warehouse_LotItemRepository.FindBy(
                                                x => x.Warehouse_Lot.WarehouseItem.Warehouse.Cat_CompanyId_FK == CurrentCompanyId &&
                                                x.Warehouse_Lot.WarehouseItem.WHS_WarehouseId_FK == CurrentUserWarehouseId &&
                                                x.NoSerie.ToUpper().Contains(imei.ToUpper()) &&
                                                !x.Finished &&
                                                (GruposVenta.Contains(x.Warehouse_Lot.WarehouseItem.Article.SubGroup.Group.Code)))
                                    .AsNoTracking()
                                    .FirstOrDefault();

            if (item != null)
            {
                vinculacion = item.Warehouse_Lot.WarehouseItem.Article.CreArticulo.CandadoAsignado.Vinculacion.ToString();
            }

            var result = new { Vinculacion = vinculacion };
            return Json(result);
        }

        public ActionResult BuscarArticulosPOS(int BranchId, int? RetailTypeSaleId)
        {

            try
            {
                var GetTypeSale = _RetailTypeSaleRepository.GetSingle(a => (RetailTypeSaleId == null || a.Id == RetailTypeSaleId) && a.Cat_CompanyId_FK == CurrentCompanyId && a.Active);
                var BranchData = _WarehouseRepository.GetSingle(a => a.Id == BranchId && a.Cat_CompanyId_FK == CurrentCompanyId);
                List<object> Lst_Items = new List<object>();
                if (GetTypeSale == null || BranchData == null)
                    return Json(Lst_Items);

                if (BranchData.Cat_PriceListId_FK == null)
                    return Json(0);



                List<int> TypeProductIds = new List<int>();
                bool? Serial = null, SpecificItems = null;

                if (GetTypeSale.RetailTypeSaleTypeItems != null)
                {
                    foreach (var TypeItem in GetTypeSale.RetailTypeSaleTypeItems.Select(a => a.RetailTypeItems).ToList())
                    {
                        switch (TypeItem)
                        {
                            case TypeItems.AllProducts:
                                TypeProductIds.Add(2);
                                TypeProductIds.Add(4);
                                break;
                            case TypeItems.ProductLot:
                                TypeProductIds.Add(2);
                                Serial = false;
                                break;
                            case TypeItems.ProductSerial:
                                TypeProductIds.Add(2);
                                Serial = true;
                                break;
                            case TypeItems.Services:
                                TypeProductIds.Add(4);
                                Serial = false;
                                break;
                        }
                    }
                    TypeProductIds = TypeProductIds.Distinct().ToList();
                }


                List<WarehouseItem> WarehouseItems = new List<WarehouseItem>();
                IEnumerable<int> SpecificItemsId = new List<int>();

                SpecificItems = GetTypeSale.RetailTypeSaleSpecificItems.Any();

                if (SpecificItems == true)
                    SpecificItemsId = GetTypeSale.RetailTypeSaleSpecificItems.Select(a => a.Cat_ItemId_FK).ToList();


                List<int> Group1 = new List<int>(), Group2 = new List<int>(), Group3 = new List<int>();

                if (GetTypeSale.RetailTypeSaleSubGroupTwo != null && GetTypeSale.RetailTypeSaleSubGroupTwo.Count > 0)
                    Group3 = GetTypeSale.RetailTypeSaleSubGroupTwo.Select(a => a.Cat_ThirdGroupId_FK).ToList();
                else
                {
                    if (GetTypeSale.RetailTypeSaleSubGroup != null && GetTypeSale.RetailTypeSaleSubGroup.Count > 0)
                        Group2 = GetTypeSale.RetailTypeSaleSubGroup.Select(a => a.Cat_SubGroupId_FK).ToList();
                    else
                        Group1 = GetTypeSale.RetailTypeSaleGroupOne?.Select(a => a.Cat_GroupId_FK).ToList();
                }


                if (GetTypeSale.RetailTypeSaleTypeItems.Count() == 1 && GetTypeSale.RetailTypeSaleTypeItems.Any(a => a.RetailTypeItems == TypeItems.ProductSerial))
                {
                    WarehouseItems = _WarehouseItemRepository.FindBy(a => a.Warehouse.Cat_CompanyId_FK == CurrentCompanyId &&
                                                                       a.Active &&
                                                                       a.WHS_WarehouseId_FK == BranchId &&
                                                                       a.Article.ArticleTypeProduct.Any(b => TypeProductIds.Contains(b.Sys_TypeProductId_FK)) &&
                                                                       (Serial == null || a.Article.Serialized == Serial) &&
                                                                       (SpecificItemsId.Count() == 0 || SpecificItemsId.Contains(a.Cat_ArticleId_FK)) &&
                                                                        (Group3.Count == 0 || Group3.Contains(a.Article.Cat_ThirdGroupId_FK ?? 0)) &&
                                                                          (Group2.Count == 0 || Group2.Contains(a.Article.Cat_SubgroupId_FK)) &&
                                                                          (Group1.Count == 0 || Group1.Contains(a.Article.SubGroup.Cat_GroupId_FK))

                                                                       ).ToList();
                }
                else
                {
                    WarehouseItems = _WarehouseItemRepository.FindBy(a => a.Warehouse.Cat_CompanyId_FK == CurrentCompanyId &&
                                                                        a.Active &&
                                                                        a.WHS_WarehouseId_FK == BranchId &&
                                                                        a.Article.ArticleTypeProduct.Any(b => TypeProductIds.Contains(b.Sys_TypeProductId_FK)) &&
                                                                        //(Serial == null || a.Article.Serialized == Serial) &&
                                                                        (SpecificItemsId.Count() == 0 || SpecificItemsId.Contains(a.Cat_ArticleId_FK)) &&
                                                                          (Group3.Count == 0 || Group3.Contains(a.Article.Cat_ThirdGroupId_FK ?? 0)) &&
                                                                          (Group2.Count == 0 || Group2.Contains(a.Article.Cat_SubgroupId_FK)) &&
                                                                          (Group1.Count == 0 || Group1.Contains(a.Article.SubGroup.Cat_GroupId_FK))


                                                                        ).ToList();
                }


                //seriales 
                if (Serial == true)
                {

                    WarehouseItems.Where(a => a.Article.Serialized)
                        .ToList()
                        .ForEach(item =>
                        {
                            if (item.Quantity <= 0)
                            {

                                //var Marca = _BrandRepository.All.AsNoTracking().Where(a => a.Cat_CompanyId_FK == CurrentCompanyId && a.Id == item.Article.Cat_BrandId_FK).FirstOrDefault();


                                //Lst_Items.Add(new
                                //{
                                //    Name = item.Article.GetFullName_POS,
                                //    Existence = 0,
                                //    item.Id,
                                //    ItemId = item.Cat_ArticleId_FK,
                                //    Price = item.Article.AverageCost,
                                //    Group = "Series",
                                //    Series = new List<string>(),
                                //    DownPaymentPercentage = item.Article.SubGroup.Group.RetailDownPaymentPercentages?.Percentage
                                //});




                            }
                            else
                            {
                                item.Warehouse_Lot.
                            Where(a => a.Warehouse_LotItem.Any(b => b.Quantity > 0 && b.Finished == false))
                            .ToList()
                            .ForEach(serieLot =>
                            {
                                var Marca = _BrandRepository.All.AsNoTracking().Where(a => a.Cat_CompanyId_FK == CurrentCompanyId && a.Id == item.Article.Cat_BrandId_FK).FirstOrDefault();

                                /*
                                        Codigo = articulo.Codigo,
                                        Descripcion = marca.Nombre + " " + articulo.Modelo,
                                        Marca = marca.Nombre,
                                        Precio = articulo.PrecioListaSugerido,
                                        Minimo = articulo.PrecioMinimo,
                                        Maximo = articulo.PrecioMaximo,
                                        CandadoId_FK = articulo.CandadoId_FK ?? 0,
                                        Id = articulo.Id,

                                        Name = serie.ArticleFullName,
                                        Existence = serie.CurrentQuantity,
                                        serie.Id,
                                        ItemId = item.Cat_ArticleId_FK,
                                        Price = item.Article.AverageCost,
                                        Group = "Series",
                                        Series = serie.NoSerie.Trim(),
                                        DownPaymentPercentage = item.Article.SubGroup.Group.RetailDownPaymentPercentages?.Percentage,
                                 
                                 */

                                serieLot.Warehouse_LotItem.Where(a => a.Quantity > 0 && !a.Finished)
                                        .ToList()
                                        .ForEach(serie => Lst_Items.Add(new
                                        {
                                            Codigo = serie.ArticleCode,
                                            Descripcion = serie.ArticleCode + " " + serie.ArticleName,
                                            Marca = Marca.Name,
                                            Precio = PrecioArticuloPOS(CurrentUserWarehouseId, true, serie.Id, null),
                                            Minimo = 0,
                                            Maximo = 0,
                                            CandadoId_FK = item.Article.CreArticulo == null ? 0 : item.Article.CreArticulo.CandadoId_FK,
                                            Id = item.Cat_ArticleId_FK,
                                            IMEI = serie.NoSerie.Trim()
                                        }));



                            });
                            }

                        });

                }

                return Json(Lst_Items);
            }
            catch
            {

                return Json(0);
            }
        }


        public decimal PrecioArticuloPOS(int BranchId, bool IsSerial, int LotItemIdOrLotId, decimal? PriceLimit)
        {


            try
            {
                decimal? PriceList = null;
                var Lst_Images = new List<string>();

                if (IsSerial)
                {

                    var DataItemLot = _Warehouse_LotItemRepository.FindBy(a => a.Id == LotItemIdOrLotId &&
                                                                            a.Warehouse_Lot.WarehouseItem.Warehouse.Cat_CompanyId_FK == CurrentCompanyId &&
                                                                            a.Warehouse_Lot.WarehouseItem.WHS_WarehouseId_FK == BranchId &&
                                                                            a.Warehouse_Lot.WarehouseItem.Article.Serialized)
                                                                    .Include(a => a.Warehouse_Lot.WarehouseItem.Warehouse.PriceList)
                                                                    .Include(a => a.Warehouse_Lot.WarehouseItem.Warehouse.SpeecialOffer)
                                                                    .FirstOrDefault();


                    // &&a.NoSerie != null);

                    if (DataItemLot == null)
                    {
                        var DataSerieItem = _WarehouseItemRepository.GetSingle(a => a.Id == LotItemIdOrLotId &&
                                                                     a.Warehouse.Cat_CompanyId_FK == CurrentCompanyId
                                                                   );
                        if (DataSerieItem == null)
                            return 0;

                        if (DataSerieItem.Quantity == 0)
                            return 0;
                    }

                    if (DataItemLot.Finished)
                        return 0;

                    if (DataItemLot.Warehouse_Lot.WarehouseItem.Warehouse.PriceList == null)
                        return 0;


                    var LastPriceChild2 = Utilities.GetPriceListLastChild(DataItemLot.Warehouse_Lot.WarehouseItem.Warehouse.PriceList);

                    if (LastPriceChild2 == null)
                        return 0;

                    var PriceListItemExist2 = LastPriceChild2.PriceListItems.Where(a => a.Cat_ItemId_FK == DataItemLot.Warehouse_Lot.WarehouseItem.Cat_ArticleId_FK).FirstOrDefault();
                    if (PriceListItemExist2 == null)
                        return 0;
                    //else
                    //{
                    //    if (PriceLimit != null && PriceLimit > 0)
                    //    {
                    //        if (PriceListItemExist2.Price > PriceLimit)
                    //            return Json(4);
                    //    }
                    //}





                    if (DataItemLot.Warehouse_Lot.WarehouseItem.Warehouse.SpeecialOffer != null)
                    {
                        if (DataItemLot.Warehouse_Lot.WarehouseItem.Warehouse.SpeecialOffer.Active)
                        {
                            var OfferList = DataItemLot.Warehouse_Lot.WarehouseItem.Warehouse.SpeecialOffer.PriceListItems.Where(a => a.Cat_ItemId_FK == DataItemLot.Warehouse_Lot.WarehouseItem.Cat_ArticleId_FK).FirstOrDefault();
                            if (OfferList != null)
                            {
                                PriceList = OfferList.Price;
                            }
                        }
                    }

                    if (PriceList == null)
                    {
                        PriceList = PriceListItemExist2.Price;
                    }


                    //int ItemId = DataItemLot.Warehouse_Lot.WarehouseItem.Cat_ArticleId_FK;
                    //var ImagesItem = DataItemLot.Warehouse_Lot.WarehouseItem.Article.ArticleImage.Where(a => a.Active).ToList();
                    //string PathFiles = Path.Combine(_ParameterRepository.GetParameter("Admin", "DefaultPathFiles"), CurrentCompanyId.ToString(), "Articles", ItemId.ToString());
                    //ImagesItem.ForEach(img => Lst_Images.Add(Path.Combine(PathFiles, img.NameFile)));


                    return Convert.ToDecimal(PriceList);


                }
                else
                {
                    var DataItem = _WarehouseItemRepository.GetSingle(a => a.Id == LotItemIdOrLotId &&
                                                                 a.Warehouse.Cat_CompanyId_FK == CurrentCompanyId
                                                               );
                    if (DataItem == null)
                        return 0;

                    if (DataItem.Warehouse.PriceList == null)
                        return 0;

                    var LastPriceChild = Utilities.GetPriceListLastChild(DataItem.Warehouse.PriceList);

                    if (LastPriceChild == null)
                        return 0;

                    var PriceListItemExist = LastPriceChild.PriceListItems.Where(a => a.Cat_ItemId_FK == DataItem.Cat_ArticleId_FK).FirstOrDefault();
                    if (PriceListItemExist == null)
                        return 0;
                    //else
                    //{
                    //    if (PriceLimit != null && PriceLimit > 0)
                    //    {
                    //        if (PriceListItemExist.Price > PriceLimit)
                    //            return Json(4);
                    //    }
                    //}


                    if (DataItem.Warehouse.SpeecialOffer != null)
                    {
                        var LastSpeccialOffer = Utilities.GetPriceListLastChild(DataItem.Warehouse.SpeecialOffer);


                        if (LastSpeccialOffer.Active)
                        {
                            var OfferList = LastSpeccialOffer.PriceListItems.Where(a => a.Cat_ItemId_FK == DataItem.Cat_ArticleId_FK).FirstOrDefault();
                            if (OfferList != null)
                            {
                                PriceList = OfferList.Price;
                            }
                        }
                    }

                    if (PriceList == null)
                    {
                        PriceList = PriceListItemExist.Price;
                    }

                    if (DataItem.Quantity <= 0)
                        return 0;

                    int ItemId = DataItem.Cat_ArticleId_FK;
                    var ImagesItem = DataItem.Article.ArticleImage.Where(a => a.Active).ToList();

                    string PathFiles = Path.Combine(_ParameterRepository.GetParameter("Admin", "DefaultPathFiles"), CurrentCompanyId.ToString(), "Articles", ItemId.ToString());
                    ImagesItem.ForEach(img => Lst_Images.Add(Path.Combine(PathFiles, img.NameFile)));



                    return Convert.ToDecimal(PriceList);
                }


            }
            catch 
            {

                return 0;
            }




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
                        _NotificationServices.SendCreditAgreement(credito.Cliente.Email, "Contrato " + CreditoId.ToString("D8") + " para adquisición de equipo", TextoMensaje, _attachments);
                    }
                    result = Amortizaciones.OrderBy(a => a.FechaVencimiento).FirstOrDefault().FechaVencimiento;
                }
            }
            catch { result = new DateTime(1970, 1, 1); }
            return result;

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

        private List<_Amortizacion> PrepararAmortizaciones(decimal MontoCredito, decimal Enganche, decimal PagoSemanal, int Plazo, int DiaPago)
        {
            List<_Amortizacion> Pagos = new List<_Amortizacion>();
            DateTime FechaPrimerAmortizacion = CreditPOSHelper.FechaPrimerAmortizacion(DiaPago);
            _Amortizacion pago = new _Amortizacion
            {
                Id = 1,
                FechaVencimiento = FechaPrimerAmortizacion,
                PagoSemanal = PagoSemanal.NoDecimals()
            };
            Pagos.Add(pago);
            for (int i = 2; i <= Plazo; i++)
            {
                pago = new _Amortizacion
                {
                    Id = i,
                    FechaVencimiento = FechaPrimerAmortizacion.AddDays(7),
                    PagoSemanal = PagoSemanal.NoDecimals()
                };
                Pagos.Add(pago);
            }
            return Pagos;
        }

        private string RandomString() {
            var charsALL = "ABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789abcdefghijklmnopqrstuvwxyz";
            var randomIns = new Random();
            int N = 6;
            var rndChars = Enumerable.Range(0, N)
                            .Select(_ => charsALL[randomIns.Next(charsALL.Length)])
                            .ToArray();
            rndChars[randomIns.Next(rndChars.Length)] = "0123456789"[randomIns.Next(10)];

            return new String(rndChars);
        }

        private bool _enviarCodigoAceptacion(int CreditoId)
        {
            var result = false;
            try
            {
                var credito = _CreCreditoRepository.GetSingle(a => a.Id == CreditoId);
                if (credito != null)
                {
                    var response = _SMSMasivosService.SendCodeSMS(credito.Cliente.Telefono, CreditoId, CurrentUserId, false);
                    if (response != null)
                    {
                        result = (response.StatusCode == System.Net.HttpStatusCode.OK);
                    }
                    //SMS = null;
                }
            }
            catch { result = false; }
            return result;
        }

        [HttpPost]
        private bool IMEIYaActivo(string IMEI)
        {
            ICreditInfoService CreditInfo = new CreditInfoService();
            return CreditInfo.VerificarSiIMEIYaEstaAsignado(IMEI);
        }

        private bool IsPhoneNumberValid(string PhoneNumber)
        {
            try
            {
                PhoneNumber = PhoneNumber.Trim();

                if (!PhoneNumber.All(char.IsDigit))
                    return false;

                if (string.IsNullOrEmpty(PhoneNumber))
                    return false;

                if (PhoneNumber.Contains(" "))
                    return false;

                if (PhoneNumber.Length < 10)
                    return false;

                return true;
            }
            catch { return false; }
        }


        internal class _QRCode
        {
            public string QRCode { get; set; }
        }

        internal class _UploadId
        {
            public string UploadId { get; set; }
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

        internal class SearchDeviceMessage
        {
            public string Message { get; set; }
        }

        internal class DatosCreditoV3
        {
            public string cliente_nombre { get; set; }
            public string cliente_telefono { get; set; }
            public string cliente_direccion { get; set; }

            public int credito_id { get; set; }
            public string credito_sqid { get; set; }
            public decimal credito_monto { get; set; }
            public string credito_producto { get; set; }
            public bool CantidadMaximaPagosExcedida { get; set; } = false;

            public DateTime VigenciaMontoPagoAutorizado { get; set; }

            public decimal TotalPagadoAmortizacion { get; set; }
            public decimal MontoTotalAmortizacion { get; set; }
            public decimal SaldoPendienteAmortizacion { get; set; }
            public decimal SaldoPendienteCapitalAmortizacion { get; set; }
            public decimal SaldoPendienteInteresesAmortizacio { get; set; }
        }

    }
}