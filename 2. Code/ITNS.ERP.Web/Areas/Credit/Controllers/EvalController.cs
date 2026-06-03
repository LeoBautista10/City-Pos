using ITNS.ERP.Controllers;
using ITNS.ERP.Data.Infrastructure;
using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Localization;
using ITNS.ERP.Model;
using ITNS.ERP.Services.Credit.Info;
using ITNS.ERP.Services.Credit.Services;
using ITNS.ERP.Services.Credit.STP;
using ITNS.ERP.Services.Credit.ViewModels.MetaMap;
using ITNS.ERP.Services.Notification;
using ITNS.ERP.Web.Helpers;
using ITNS.ERP.Web.Helpers.Credit;
using ITNS.ERP.Web.Helpers.MappingEntitiesToVM;
using ITNS.ERP.Web.ViewModels.Credit;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Data.Entity.Validation;
using System.Linq;
using System.Net;
using System.Threading.Tasks;
using System.Transactions;
using System.Web.Mvc;

namespace ITNS.ERP.Web.Areas.Credit.Controllers
{

    public class EvalController : BaseController
    {
        private readonly IEntityBaseRepository<Model.User> _UserRepository;
        private readonly IEntityBaseRepository<CreEvaluacionHistorico> _EvaluacionHistoricoRepository;
        private readonly IEntityBaseRepository<Company> _CompanyRepository;
        private readonly IEntityBaseRepository<CreCredito> _CreCreditoRepository;
        private readonly IEntityBaseRepository<CreProducto> _CreProductoRepository;
        private readonly IEntityBaseRepository<CreComprobantes> _ComprobanteRepository;
        private readonly IEntityBaseRepository<CreCliente> _CreClienteRepository;
        private readonly IEntityBaseRepository<NotificationTemplate> _NotificationTemplateRepository;
        private readonly IEntityBaseRepository<CreParametros> _CreParametrosRepository;
        private readonly IEntityBaseRepository<Cre_TruoraReferencia> _CreTruoraReferenciaRepository;
        private readonly IComboBox _ComboBoxExtensions;
        private readonly Sqids.SqidsEncoder _sqids;
        private readonly ISTPService _STPService;
        private readonly IEntityBaseRepository<Warehouse> _WarehouseRepository;
        private readonly ITemplateCreditoService _TemplateCreditoService;
        private readonly ICreditInfoService _CreditInfoService;
        private readonly ITruoraService _TruoraService;


        private readonly ICirculoCreditoService _CirculoCreditoService;
        private readonly ICreditEvalService _CreditEvalService;

        INotificationServices _notificationServices;

        public EvalController(
            IEntityBaseRepository<CreCredito> CreCreditoRepository
            , IEntityBaseRepository<Model.User> UserRepository
            , IEntityBaseRepository<CreEvaluacionHistorico> EvaluacionHistoricoRepository
            , IEntityBaseRepository<Company> CompanyRepository
            , IEntityBaseRepository<CreProducto> CreProductoRepository
            , IEntityBaseRepository<CreComprobantes> ComprobanteRepository
            , IEntityBaseRepository<CreCliente> CreClienteRepository
            , IEntityBaseRepository<CreParametros> CreParametrosRepository
            , IEntityBaseRepository<Cre_TruoraReferencia> CreTruoraReferenciaRepository
            , IUnitOfWork unitOfWork
            , IEntityBaseRepository<NotificationTemplate> NotificationTemplateRepository
            , INotificationServices notificationServices
            , IComboBox ComboBoxExtensions
            , ISTPService STPService
            , Sqids.SqidsEncoder sqids
            , ICirculoCreditoService CirculoCreditoService
            , IEntityBaseRepository<Warehouse> WarehouseRepository
            , ITemplateCreditoService TemplateCreditoService
            , ICreditInfoService CreditInfoService
            , ITruoraService TruoraService
            , ICreditEvalService CreditEvalService



        ) : base(unitOfWork)
        {
            _CreParametrosRepository = CreParametrosRepository;
            _CreClienteRepository = CreClienteRepository;
            _ComprobanteRepository = ComprobanteRepository;
            _CreProductoRepository = CreProductoRepository;
            _CreCreditoRepository = CreCreditoRepository;
            _NotificationTemplateRepository = NotificationTemplateRepository;
            _CompanyRepository = CompanyRepository;
            _notificationServices = notificationServices;
            _ComboBoxExtensions = ComboBoxExtensions;
            _STPService = STPService;
            _sqids = sqids;
            _CirculoCreditoService = CirculoCreditoService;
            _EvaluacionHistoricoRepository = EvaluacionHistoricoRepository;
            _UserRepository = UserRepository;
            _WarehouseRepository = WarehouseRepository;
            _TemplateCreditoService = TemplateCreditoService;
            _CreditInfoService = CreditInfoService;
            _TruoraService = TruoraService;
            _CreditEvalService = CreditEvalService;
            _CreTruoraReferenciaRepository = CreTruoraReferenciaRepository;
        }

        public ActionResult Index()
        {

            var Warehouse = _WarehouseRepository.All.Where(a => a.Id == CurrentUserWarehouseId).FirstOrDefault();
            if (Warehouse != null)
            {
                if (Warehouse.Cat_Cre_ConvenioId_FK == null)
                {
                    ViewBag.Error = "Esta sucursal no tiene un Convenio asignado. Comunicarse con el supervisor.";
                    return View("CreditGenericError");
                }
            }

            ViewBag.CreditStep = 1;
            SetViewModels(new CreClienteVM());

            var ModoOperacion = CreditParams.ParamValueInteger("ParametrosGenerales", "ModoOperacion");

            var EnumModoOperacion = (ModoOperacion)Enum.ToObject(typeof(ModoOperacion), ModoOperacion);

            if (EnumModoOperacion == Model.ModoOperacion.Manual)
            {
                return View("Manual");
            }

            return View();
        }

        public ActionResult Manual()
        {
            SetViewModels(new CreClienteVM());

            return View();
        }

        [HttpPost]
        public ActionResult Index(CreClienteVM ClienteVM, CreCreditoVM CreditoVM, CreProductoVM ProductoVM)
        {

            ViewBag.CreditStep = 1;
            var cliente = _CreClienteRepository.GetSingle(a => a.CURP == ClienteVM.CURP);
            if (cliente != null)
            {
                ClienteVM = new CreClienteVM(cliente);
            }
            if (ProductoVM == null)
            {
                ProductoVM = new CreProductoVM();
            }

            SetViewModels(ClienteVM, CreditoVM, ProductoVM);


            return View();
        }

        [HttpPost]
        public ActionResult Customer(CreClienteVM ClienteVM)
        {
            ViewBag.CreditStep = 1;
            ViewBag.RenovarDatos = false;
            ViewBag.CreMontoCreditoPreAutorizado = -1;
            ViewBag.IdentityVerificationProvider = CreditParams.ParamValueInteger("Operacion", "IdentityVerificationProvider"); ;
            int MesesVigenciaINE = CreditParams.ParamValueInteger("ParametrosGenerales", "MesesVigenciaINE");
            int MesesAntiguedadComprobante = CreditParams.ParamValueInteger("ParametrosGenerales", "MesesAntiguedadComprobante");
            var cliente = _CreClienteRepository.GetSingle(a => a.CURP == ClienteVM.CURP);
            if (cliente == null)
            {

                //  Cliente no existe. Registrarlo.
                SetIdentityVerificationProvider();
            }
            else
            {
                //  Cliente ya existe. Mostrar datos y status.

                ViewBag.CreditStep = 2;
                ICreditInfoService CreditInfo = new CreditInfoService();
                ClienteVM = new CreClienteVM(cliente);
                ClienteVM.TieneCreditoPreAutorizado = false;
                var CreditoAutorizado = CreditInfo.CreditoPreAutorizadoId(cliente.Id);
                if (CreditoAutorizado != null)
                {
                    ClienteVM.CreditoPreAutorizadoId = CreditoAutorizado.CreditoId;
                    ViewBag.CreMontoCreditoPreAutorizado = CreditoAutorizado.MontoPreautorizado;
                    ClienteVM.TieneCreditoPreAutorizado = true;

                    /*
                     * 2024-12-02
                     * Permitir usar crédito asignado en cualquier sucursal
                     * 
                     */
                    ClienteVM.CreditoSqid = _sqids.Encode(CreditoAutorizado.CreditoId);

                    ClienteVM.CreditoSucursal = CreditoAutorizado.SucursalId;
                    ClienteVM.CreditoSucursalNombre = CreditoAutorizado.SucursalNombre;
                }
                ClienteVM.EnBuroInterno = CreditInfo.ClienteEnBuroInterno(cliente.Id);

                //ClienteVM.Vigencia_Comprobante = CreditPOSHelper.VigenciaComprobante(ClienteVM.Id);
                ClienteVM.Vigencia_INE = CreditPOSHelper.VigenciaComprobante(ClienteVM.Id, TipoComprobante.INE);
                ClienteVM.TieneCreditoActivo = ClienteVM.Creditos.Where(a => a.Activo && a.EstatusCredito == EstatusCredito.ActivoEnTiempo || a.EstatusCredito == EstatusCredito.ActivoRetraso).Count() > 0;

                if (!ClienteVM.Vigencia_INE)
                {

                    SetIdentityVerificationProvider();

                }
            }

            SetViewModels(ClienteVM);

            if (cliente != null)
            {
                //if (!ClienteVM.Vigencia_Comprobante || !ClienteVM.Vigencia_INE)
                if (!ClienteVM.Vigencia_INE)
                {
                    ViewBag.CreditStep = 1;
                    ViewBag.RenovarDatos = true;
                    //return View("ClienteRenovarINE");
                }
            }


            ViewBag.Ex = string.Empty;
            var RegistroSimple = CreditParams.ParamValueBoolean("Operacion", "RegistroSimple");
            if (RegistroSimple != null)
            {
                if (Convert.ToBoolean(RegistroSimple) == true)
                {
                    ViewBag.Ex += "Ex";
                }
            }
            return View();
        }

        [HttpPost]
        public ActionResult CustomerV2(string CURP)
        {
            ViewBag.CreditStep = 1;
            ViewBag.RenovarDatos = false;
            ViewBag.CreMontoCreditoPreAutorizado = -1;
            ViewBag.IdentityVerificationProvider = CreditParams.ParamValueInteger("Operacion", "IdentityVerificationProvider"); ;

            CreClienteVM ClienteVM = new CreClienteVM { CURP = CURP };

            var ServiceResponse = _CreditEvalService.BuscarCliente(CURP);

            if (!ServiceResponse.Success) { 
                switch(ServiceResponse.Message)
                {
                    case "100":
                        SetIdentityVerificationProvider();
                        break;
                }
            }
            else
            {

                ViewBag.CreditStep = 2;

                ClienteVM = new CreClienteVM();
                ClienteVM.Activo = ServiceResponse.Data.Activo;
                ClienteVM.Id = ServiceResponse.Data.ClienteId_FK;
                ClienteVM.TieneCreditoPreAutorizado = ServiceResponse.Data.TieneCreditoPreAutorizado;
                ClienteVM.Nombre = ServiceResponse.Data.Nombre;
                ClienteVM.ApPaterno = ServiceResponse.Data.ApPaterno;
                ClienteVM.ApMaterno = ServiceResponse.Data.ApMaterno;
                ClienteVM.CreditoPreAutorizadoId = ServiceResponse.Data.CreditoPreAutorizadoId;
                if (ServiceResponse.Data.TieneCreditoPreAutorizado)
                {
                    ClienteVM.CreditoSqid = _sqids.Encode(ServiceResponse.Data.CreditoPreAutorizadoId.Value);
                }
                ClienteVM.CURP = CURP;
                ClienteVM.FechaNacimiento = ServiceResponse.Data.FechaNacimiento;
                ClienteVM.INE = ServiceResponse.Data.INE;
                ClienteVM.RFC = ServiceResponse.Data.RFC;
                ClienteVM.Vigencia_INE = ServiceResponse.Data.Vigencia_INE;

                ClienteVM.EnBuroInterno = ServiceResponse.Data.EnBuroInterno;
                ClienteVM.TieneCreditoActivo = ServiceResponse.Data.TieneCreditoActivo;

                if (!ClienteVM.Vigencia_INE)
                {
                    ViewBag.CreditStep = 1;
                    SetIdentityVerificationProvider();
                }

            }


            SetViewModels(ClienteVM);

            return View();
        }

        [HttpPost]
        public ActionResult CM(CreClienteVM ClienteVM)
        {
            string ViewName = "CM";
            ViewBag.CreMontoCreditoPreAutorizado = -1;
            var cliente = _CreClienteRepository.GetSingle(a => a.CURP == ClienteVM.CURP);
            if (cliente == null)
            {

            }
            else
            {
                //  Cliente ya existe. Mostrar datos y status.

                ViewName = "Customer";

                ICreditInfoService CreditInfo = new CreditInfoService();
                ClienteVM = new CreClienteVM(cliente);
                var CreditoAutorizado = CreditInfo.CreditoPreAutorizadoId(cliente.Id);
                if (CreditoAutorizado != null)
                {
                    ClienteVM.CreditoPreAutorizadoId = CreditoAutorizado.CreditoId;
                    ViewBag.CreMontoCreditoPreAutorizado = CreditoAutorizado.MontoPreautorizado;

                    /*
                     * 2024-12-02
                     * Permitir usar crédito asignado en cualquier sucursal
                     * 
                     */
                    ClienteVM.CreditoSqid = _sqids.Encode(CreditoAutorizado.CreditoId);
                    ClienteVM.CreditoSucursal = CreditoAutorizado.SucursalId;
                    ClienteVM.CreditoSucursalNombre = CreditoAutorizado.SucursalNombre;
                }
                ClienteVM.EnBuroInterno = CreditInfo.ClienteEnBuroInterno(cliente.Id);

                ClienteVM.Vigencia_Comprobante = CreditPOSHelper.VigenciaComprobante(ClienteVM.Id);
                ClienteVM.Vigencia_INE = CreditPOSHelper.VigenciaComprobante(ClienteVM.Id, TipoComprobante.INE);

            }

            SetViewModels(ClienteVM);


            return View(ViewName);
        }

        [HttpPost]
        public ActionResult ActualizarReferenciaMetaMap(MetaMapReferenciaVM mapReferenciaVM)
        {
            IMetaMapService MetaMap = new MetaMapService();
            _ = MetaMap.InsertCreMetaMapReferencia(CurrentUserWarehouseId, CurrentUserId, mapReferenciaVM);

            return Json(new { result = true });
        }

        [HttpPost]
        public ActionResult GetMetaMapResult(string Id)
        {
            ResultVerificationsVM ResultVerificationsVM = new ResultVerificationsVM();
            if (!string.IsNullOrEmpty(Id))
            {
                IMetaMapService MetaMap = new MetaMapService();
                ResultVerificationsVM = MetaMap.GetResultVerifications(Id);


            }

            var json = Json(ResultVerificationsVM);

            var t = Newtonsoft.Json.JsonConvert.SerializeObject(ResultVerificationsVM);

            return Json(ResultVerificationsVM);
        }

        [HttpPost]
        public ActionResult GetTruoraResult(string Id)
        {
            var ServiceResponse = _TruoraService.GetProcessResult(Id);

            return Json(ServiceResponse);
        }

        [HttpPost]
        public ActionResult ProductosCredito(CreClienteVM ClienteVM, FormCollection form)
        {
            ViewBag.CreditStep = 2;
            int TipoCredito = 0;
            if (!string.IsNullOrEmpty(form["TipoCredito"].ToString()))
            {
                TipoCredito = Convert.ToInt32(form["TipoCredito"].ToString());
                var cliente = _CreClienteRepository.GetSingle(a => a.CURP == ClienteVM.CURP);
                var CreditoPreAutorizado = _CreditInfoService.CreditoPreAutorizadoId(cliente.Id);
                if (CreditoPreAutorizado != null)
                {
                    ClienteVM.CreditoPreAutorizadoId = CreditoPreAutorizado.CreditoId;
                }
                ClienteVM.Activo = cliente.Activo;
            }
            SetViewModels(ClienteVM, null, null, TipoCredito);
            return View("Customer");
        }

        [HttpPost]
        public async Task<ActionResult> CapacidadCrediticia(CreClienteVM ClienteVM, FormCollection form)
        {

            ViewBag.CreditStep = 2;

            ViewBag.Error = string.Empty;
            ViewBag.CreMontoCreditoPreAutorizado = -1;
            ViewBag.CreditoAutorizado = true;

            if (string.IsNullOrEmpty(form["TipoCredito"].ToString()) || string.IsNullOrEmpty(form["TipoProducto"].ToString()))
            {
                SetViewModels(ClienteVM, null, null, 0, 0);
            }
            else
            {

                List<string> ErrorCount = new List<string>();

                int ClienteId = Convert.ToInt32(ClienteVM.Id);

                var Cliente = _CreClienteRepository.GetSingle(a => a.Id == ClienteId);

                int TipoCredito = Convert.ToInt32(form["TipoCredito"].ToString());
                int ProductoId = Convert.ToInt32(form["TipoProducto"].ToString());

                ClienteVM.Activo = Cliente.Activo;

                SetViewModels(ClienteVM, null, null, Convert.ToInt32(form["TipoCredito"].ToString()), Convert.ToInt32(form["TipoProducto"].ToString()));

                ClienteVM.CustomerProcessId = DateTime.Now.Ticks;

                //  Calificación Círculo de crédito
                int? CirculoCreditoId = null;
                double CalifCirculoCredito = 0;

                // 2026-01-14
                // el cliente esta pidiendo desactivar la consulta de circulo de crédito
                //var CirculoCredito = await ConsultaCirculoCredito(ClienteId);

                //if (CirculoCredito != null)
                //{
                //    CirculoCreditoId = CirculoCredito.Id;
                //    CalifCirculoCredito = CirculoCredito.Score;
                //}



                var CreditoPreAutorizado = _CreditInfoService.CreditoPreAutorizadoId(Cliente.Id);
                if (CreditoPreAutorizado != null)
                {
                    ClienteVM.CreditoPreAutorizadoId = CreditoPreAutorizado.CreditoId;
                    ErrorCount.Add("Este cliente ya tiene un crédito preautorizado.");
                }


                decimal CreCalifBuro = 0;
                int EvaluacionHistorico_Id = 0;
                decimal CreCalifBuroCredito = 0;
                decimal CreCalifCirculoCredito = 0;
                decimal CreMontoCreditoPreAutorizado = 0;
                TipoScoring tipoScoring = TipoScoring.Modelias;

                // 2026-03-22
                // Score Crediticio incluyendo flujo Modelias

                if (ErrorCount.Count() == 0)
                {
                    var Respuesta = await _CreditEvalService.CapacidadCrediticia(ClienteId, ProductoId, CurrentCompanyId, new List<decimal>(), CalifCirculoCredito, CirculoCreditoId, CurrentUserId, CurrentUserWarehouseId);
                    ErrorCount = Respuesta.Error;
                    CreCalifBuro = Respuesta.califBuro;
                    tipoScoring = Respuesta.TipoScoring;
                    CreCalifBuroCredito = Respuesta.califBuroCredito;
                    CreCalifCirculoCredito = Respuesta.CalifCirculoCredito;
                    EvaluacionHistorico_Id = Respuesta.EvaluacionHistorico_Id;
                    CreMontoCreditoPreAutorizado = Respuesta.CreditoaOtorgar.NoDecimals();
                }




                if (ErrorCount.Count() == 0)
                {

                    CreNewCreditVM vm = new CreNewCreditVM();

                    DateTime dt = DateTime.Now;
                    DateTime Vigencia = DateTime.Now.AddDays(CreditParams.ParamValueInteger("ParametrosGenerales", "DiasVigenciaCreditoAutorizado"));
                    var ProductoCredito = _CreProductoRepository.GetSingle(a => a.Id == ProductoId);

                    vm.FechaAprobacion = dt.ToString("dd/MM/yyyy");
                    vm.FechaVigencia = Vigencia.ToString("dd/MM/yyyy");
                    vm.TipoCredito = ProductoCredito.TipoCredito.ToString() + " (" + ProductoCredito.NombreProducto + ")";
                    vm.MontoPreAutorizado = CreMontoCreditoPreAutorizado.ToString("C");
                    vm.NombreCliente = string.Format("{0} {1} {2}", Cliente.Nombre?.ToString(), Cliente.ApPaterno?.ToString(), Cliente.ApMaterno?.ToString());
                    vm.Correo = Cliente.Email?.ToString();

                    vm.TipoAdquisicion = "";

                    var template = _CreParametrosRepository.GetSingle(a => a.Nombre == "CreditoAutorizado").Valor;

                    template = template.Replace("[Folio]", "PENDIENTE");
                    template = template.Replace("[NombreCliente]", vm.NombreCliente);
                    template = template.Replace("[TipoCredito]", vm.TipoCredito);
                    template = template.Replace("[TipoAdquisicion]", vm.TipoAdquisicion);
                    template = template.Replace("[FechaAprobacion]", vm.FechaAprobacion);
                    template = template.Replace("[FechaVigencia]", vm.FechaVigencia);
                    template = template.Replace("[MontoPreAutorizado]", vm.MontoPreAutorizado);

                    ClienteVM.Activo = Cliente.Activo;

                    SetViewModels(ClienteVM, null, null, TipoCredito, ProductoId);

                    ViewBag.Id = vm.Id;
                    ViewBag.Correo = vm.Correo;
                    ViewBag.DetalleCredito = template.ToString();

                    ViewBag.CreClienteId = ClienteId;
                    ViewBag.CreProductoId = ProductoId;
                    ViewBag.CreMontoCreditoPreAutorizado = CreMontoCreditoPreAutorizado;
                    ViewBag.CreCalifBuro = CreCalifBuro;
                    ViewBag.CreCalifBuroCredito = CreCalifBuroCredito;
                    ViewBag.CreCalifCirculoCredito = CreCalifCirculoCredito;
                    ViewBag.CreditoAutorizado = CreMontoCreditoPreAutorizado > 0;
                    ViewBag.EvalId_FK = EvaluacionHistorico_Id;


                    if (CreMontoCreditoPreAutorizado > 0)
                    {

                        // 2026-02-10
                        // Crear registro en la tabla de crédito
                        // en lugar de mostrar la pantalla para que el cliente acepte o decline

                        CreCredito credito = new CreCredito();

                        var producto = _CreProductoRepository.GetSingle(a => a.Id == ProductoId);
                        var plazos = producto.Plazos.Where(a => a.Activo).Count();


                        try
                        {
                            bool SalesWithin_Soriana = _WarehouseRepository.GetSingle(a => a.Id == CurrentUserWarehouseId && a.Cat_CompanyId_FK == CurrentCompanyId).SalesWithin_Soriana;



                            using (TransactionScope scope = new TransactionScope(TransactionScopeOption.RequiresNew, new TimeSpan(0, 5, 0)))
                            {
                                decimal MontoCreditoPreAutorizado = Convert.ToDecimal(CreMontoCreditoPreAutorizado).NoDecimals();

                                decimal CalifBuroCredito = Convert.ToDecimal(CreCalifBuroCredito).NoDecimals();
                                decimal CalifBuro = Convert.ToDecimal(CreCalifBuro).NoDecimals();
                                //decimal CalifCirculoCredito = Convert.ToDecimal(CreCalifCirculoCredito).NoDecimals();

                                producto = _CreProductoRepository.GetSingle(a => a.Id == ProductoId);
                                if (producto != null)
                                {

                                    credito.FillProduct(producto);

                                    credito.Activo = true;
                                    credito.PathFotoEntrega = " ";
                                    credito.ClienteId_FK = ClienteId;
                                    credito.Cliente = Cliente;
                                    credito.Created_Date = DateTime.Now;
                                    credito.Created_User = CurrentUserId;
                                    credito.ProductoId_FK = ProductoId;
                                    credito.VendedorId_FK = CurrentUserId;
                                    credito.CompanyId_FK = CurrentCompanyId;
                                    credito.Estatus = EstatusCredito.PreAutorizado;
                                    credito.WarehouseId_FK = CurrentUserWarehouseId;
                                    credito.MontoPreAutorizado = MontoCreditoPreAutorizado;
                                    //credito.MontoMaximoCredito = MontoCreditoPreAutorizado;
                                    credito.Tipo = TipoAdquisicion.EquipoPropio;
                                    credito.FehaVigenciaPre = DateTime.Now.AddDays(CreditParams.ParamValueInteger("ParametrosGenerales", "DiasVigenciaCreditoAutorizado"));
                                    credito.CalifBuroCredito = CalifBuroCredito;
                                    credito.CalifBuro = CalifBuro;
                                    credito.CalifiCirculoCredito = Convert.ToDecimal(CalifCirculoCredito).NoDecimals();
                                    credito.ModoOperacion = ModoOperacion.Normal;
                                    if (SalesWithin_Soriana)
                                    {
                                        credito.RetailTypeSaleId_FK = CreditParams.ParamValueInteger("ParametrosGenerales", "TipoVentaSoriana");
                                    }
                                    else
                                    {
                                        credito.RetailTypeSaleId_FK = CreditParams.ParamValueInteger("TipoVenta", credito.Tipo.ToString());
                                    }

                                    credito.OrigenCredito = OrigenCredito.POS;


                                    // 2025-12-02
                                    // Asegurar que se deba usar el template de crédito

                                    int TemplateCreditoId_FK = 0;
                                    bool UsarTemplate = _CreditInfoService.ParamValueBoolean("Operacion", "UsarTemplateCredito").Value;

                                    var Warehouse = _WarehouseRepository.All.Where(a => a.Id == CurrentUserWarehouseId).FirstOrDefault();
                                    if (Warehouse != null)
                                    {
                                        credito.ConvenioId = Warehouse.Cat_Cre_ConvenioId_FK;
                                        credito.ConvenioNombre = Warehouse.Cre_Convenio.Name;
                                        credito.SocioId = Warehouse.Cre_SocioId_FK;
                                        credito.SocioNombre = Warehouse.Cre_Socio.Name;
                                        if (Warehouse.Cre_TemplateCredito_FK != null && UsarTemplate)
                                        {
                                            TemplateCreditoId_FK = Warehouse.Cre_TemplateCredito_FK.Value;
                                        }
                                    }

                                    // 2026-03-21 | 2026-03-22
                                    // Tipo Score 
                                    credito.TipoScoring = tipoScoring;

                                    _CreCreditoRepository.Add(credito);
                                    _unitOfWork.Commit();

                                    // Actualizar tabla EvaluacionHistorico con el Id del credito creado

                                    int EvalId_FK = EvaluacionHistorico_Id;

                                    var eval = _EvaluacionHistoricoRepository.GetSingle(a => a.Id == EvalId_FK);
                                    if (eval != null)
                                    {
                                        // Actualizar tabla EvaluacionHistorico con el Id del credito creado
                                        eval.CreditoId_FK = credito.Id;
                                        _EvaluacionHistoricoRepository.Edit(eval);
                                        _unitOfWork.Commit();
                                    }

                                    foreach (var comision in producto.Comisiones)
                                    {
                                        CreComisiones item = new CreComisiones();
                                        item.Costo = comision.Costo;
                                        item.CreditoId_FK = credito.Id;
                                        item.Nombre = comision.Nombre;
                                        item.Created_User = CurrentUserId;
                                        item.Created_Date = DateTime.Now;
                                        credito.CreComisiones.Add(item);
                                    }


                                    List<CrePlazos> PlazosCredito = new List<CrePlazos>();


                                    if (UsarTemplate)
                                    {
                                        // Se toman los plazos del template para los plazos del crédito
                                        var TemplateCredito = _TemplateCreditoService.GetTemplate(TemplateCreditoId_FK);
                                        if (TemplateCredito != null)
                                        {
                                            if (TemplateCredito.PlazosTemplate != null)
                                            {
                                                // TODO: Agregar columna TemplateCreditoId_FK que acepte valores NULL a modelo CreCredito

                                                credito.TemplateCreditoId_FK = TemplateCreditoId_FK;

                                                // Se reasigna la variable para usar los plazos del template
                                                PlazosCredito = new List<CrePlazos>();

                                            }
                                        }
                                    }

                                    credito.CrePlazos = PlazosCredito;



                                    _unitOfWork.Commit();

                                    CreNewCreditVM vmNewCredit = new CreNewCreditVM(credito);
                                    vmNewCredit.TipoAdquisicion = "";

                                    template = string.Empty;
                                    template = _CreParametrosRepository.GetSingle(a => a.Nombre == "CreditoAutorizado").Valor;
                                    template = template.Replace("[Folio]", vmNewCredit.Id.ToString("D8"));
                                    template = template.Replace("[NombreCliente]", vmNewCredit.NombreCliente);
                                    template = template.Replace("[TipoCredito]", vmNewCredit.TipoCredito);
                                    template = template.Replace("[TipoAdquisicion]", vmNewCredit.TipoAdquisicion);
                                    template = template.Replace("[FechaAprobacion]", vmNewCredit.FechaAprobacion);
                                    template = template.Replace("[FechaVigencia]", vmNewCredit.FechaVigencia);
                                    template = template.Replace("[MontoPreAutorizado]", vmNewCredit.MontoPreAutorizado);

                                    ViewBag.Id = _sqids.Encode(vmNewCredit.Id);
                                    ViewBag.Correo = vmNewCredit.Correo;
                                    ViewBag.DetalleCredito = template.ToString();

                                    // Enviar solamente notificación de crédito asignado
                                    if (CurrentAppPruduction)
                                    {
                                        _notificationServices.SendCreditAgreement(credito.Cliente.Email, "Crédito " + credito.Id.ToString("D8") + " para adquisición de equipo", template, null);
                                    }

                                }


                                scope.Complete();
                            }

                            if (credito != null)
                            {
                                var response = await _STPService.GetCuentaClave(credito.Id, CurrentUserId, CurrentCompanyId);
                                if (response != null)
                                {
                                    if (response.StatusCode == System.Net.HttpStatusCode.OK)
                                    {
                                        var CLABE = await response.Content.ReadAsStringAsync();
                                        CLABE = CLABE.Replace("\"", "");
                                        credito.stpClabe = CLABE;
                                        _CreCreditoRepository.Edit(credito);
                                        _unitOfWork.Commit();
                                    }
                                    else
                                    {
                                        CreditPOSHelper.LogError("Clave STP no recibida. Crédito " + credito.Id, CurrentUserId, CurrentCompanyId, "Credit.Eval.CreditoAsignado");
                                    }
                                }
                            }
                            return View("CreditoAsignado");
                        }
                        catch (DbEntityValidationException ee)
                        {
                            CreditPOSHelper.LogError("Eval.CreditoAsignado: " + ee.GetEntityValidationErrors(), CurrentUserId, CurrentCompanyId, "Credit.Eval.CreditoAsignado");
                        }
                        catch (Exception ex) { ViewBag.Error = ex.Message + " | " + ex.InnerException?.ToString(); CreditPOSHelper.LogError(ex.Message + " | " + ex.InnerException?.ToString(), CurrentUserId, CurrentCompanyId, "Credit.Eval.CreditoAsignado"); }


                    }


                }
                else
                {
                    foreach (var error in ErrorCount)
                    {
                        ViewBag.Error += error + " ";
                    }
                }


            }



            return View("Customer");
        }

        [HttpPost]
        public async Task<ActionResult> CreditoAsignado(string CreProductoId,
                                                        string CreClienteId,
                                                        string CreMontoCreditoPreAutorizado,
                                                        string CreCalifBuroCredito,
                                                        string CreCalifBuro,
                                                        string CreCalifCirculoCredito,
                                                        int? EvalId_FK = 0)
        {



            if (EvalId_FK == null)
            {
                return View("ClienteSinEvaluacion");
            }

            ViewBag.CreditStep = 2;

            CreCredito credito = new CreCredito();
            int ClienteId = Convert.ToInt32(CreClienteId);
            int ProductoId = Convert.ToInt32(CreProductoId);

            var producto = _CreProductoRepository.GetSingle(a => a.Id == ProductoId);

            var plazos = producto.Plazos.Where(a => a.Activo).Count();


            var Cliente = _CreClienteRepository.GetSingle(a => a.Id == ClienteId && a.Activo);

            if (Cliente == null)
            {
                ViewBag.Error = "El cliente " + ClienteId + " no está activo en el sistema."; CreditPOSHelper.LogError("El cliente " + ClienteId + " no está activo en el sistema.", CurrentUserId, CurrentCompanyId);
            }
            else
            {
                if (_CreCreditoRepository.FindBy(a => a.ClienteId_FK == ClienteId && a.Activo).FirstOrDefault() != null)
                {
                    ViewBag.CreditoId = credito.Id.ToString("D8");
                    ViewBag.Cliente = Cliente.NombreCompleto;
                    ViewBag.FechaCredito = credito.Created_Date.ToString("dd/MM/yyyy");
                    ViewBag.EstatusCredito = credito.Estatus.ToString();
                    return View("ClienteConCreditoExistente");
                }

                try
                {
                    bool SalesWithin_Soriana = _WarehouseRepository.GetSingle(a => a.Id == CurrentUserWarehouseId && a.Cat_CompanyId_FK == CurrentCompanyId).SalesWithin_Soriana;



                    using (TransactionScope scope = new TransactionScope(TransactionScopeOption.RequiresNew, new TimeSpan(0, 5, 0)))
                    {
                        decimal MontoCreditoPreAutorizado = Convert.ToDecimal(CreMontoCreditoPreAutorizado).NoDecimals();

                        decimal CalifBuroCredito = Convert.ToDecimal(CreCalifBuroCredito).NoDecimals();
                        decimal CalifBuro = Convert.ToDecimal(CreCalifBuro).NoDecimals();
                        decimal CalifCirculoCredito = Convert.ToDecimal(CreCalifCirculoCredito).NoDecimals();

                        producto = _CreProductoRepository.GetSingle(a => a.Id == ProductoId);
                        if (producto != null)
                        {

                            credito.FillProduct(producto);

                            credito.Activo = true;
                            credito.PathFotoEntrega = " ";
                            credito.ClienteId_FK = ClienteId;
                            credito.Cliente = Cliente;
                            credito.Created_Date = DateTime.Now;
                            credito.Created_User = CurrentUserId;
                            credito.ProductoId_FK = ProductoId;
                            credito.VendedorId_FK = CurrentUserId;
                            credito.CompanyId_FK = CurrentCompanyId;
                            credito.Estatus = EstatusCredito.PreAutorizado;
                            credito.WarehouseId_FK = CurrentUserWarehouseId;
                            credito.MontoPreAutorizado = MontoCreditoPreAutorizado;
                            //credito.MontoMaximoCredito = MontoCreditoPreAutorizado;
                            credito.Tipo = TipoAdquisicion.EquipoPropio;
                            credito.FehaVigenciaPre = DateTime.Now.AddDays(CreditParams.ParamValueInteger("ParametrosGenerales", "DiasVigenciaCreditoAutorizado"));
                            credito.CalifBuroCredito = CalifBuroCredito;
                            credito.CalifBuro = CalifBuro;
                            credito.CalifiCirculoCredito = CalifCirculoCredito;
                            credito.ModoOperacion = ModoOperacion.Normal;
                            if (SalesWithin_Soriana)
                            {
                                credito.RetailTypeSaleId_FK = CreditParams.ParamValueInteger("ParametrosGenerales", "TipoVentaSoriana");
                            }
                            else
                            {
                                credito.RetailTypeSaleId_FK = CreditParams.ParamValueInteger("TipoVenta", credito.Tipo.ToString());
                            }

                            credito.OrigenCredito = OrigenCredito.POS;

                            // 2025-12-02
                            // Asegurar que se deba usar el template de crédito

                            int TemplateCreditoId_FK = 0;
                            bool UsarTemplate = _CreditInfoService.ParamValueBoolean("Operacion", "UsarTemplateCredito").Value;

                            var Warehouse = _WarehouseRepository.All.Where(a => a.Id == CurrentUserWarehouseId).FirstOrDefault();
                            if (Warehouse != null)
                            {
                                credito.ConvenioId = Warehouse.Cat_Cre_ConvenioId_FK;
                                credito.ConvenioNombre = Warehouse.Cre_Convenio.Name;
                                credito.SocioId = Warehouse.Cre_SocioId_FK;
                                credito.SocioNombre = Warehouse.Cre_Socio.Name;
                                if (Warehouse.Cre_TemplateCredito_FK != null && UsarTemplate)
                                {
                                    TemplateCreditoId_FK = Warehouse.Cre_TemplateCredito_FK.Value;
                                }
                            }

                            _CreCreditoRepository.Add(credito);
                            _unitOfWork.Commit();

                            // Actualizar tabla EvaluacionHistorico con el Id del credito creado

                            if (EvalId_FK != null)
                            {
                                var eval = _EvaluacionHistoricoRepository.All.AsNoTracking().Where(a => a.Id == EvalId_FK.Value).FirstOrDefault();
                                if (eval != null)
                                {
                                    // Actualizar tabla EvaluacionHistorico con el Id del credito creado
                                    eval.CreditoId_FK = credito.Id;
                                }
                                _EvaluacionHistoricoRepository.Edit(eval);
                                _unitOfWork.Commit();
                            }

                            foreach (var comision in producto.Comisiones)
                            {
                                CreComisiones item = new CreComisiones();
                                item.Costo = comision.Costo;
                                item.CreditoId_FK = credito.Id;
                                item.Nombre = comision.Nombre;
                                item.Created_User = CurrentUserId;
                                item.Created_Date = DateTime.Now;
                                credito.CreComisiones.Add(item);
                            }


                            List<CrePlazos> PlazosCredito = new List<CrePlazos>();


                            if (UsarTemplate)
                            {
                                // Se toman los plazos del template para los plazos del crédito
                                var TemplateCredito = _TemplateCreditoService.GetTemplate(TemplateCreditoId_FK);
                                if (TemplateCredito != null)
                                {
                                    if (TemplateCredito.PlazosTemplate != null)
                                    {
                                        // TODO: Agregar columna TemplateCreditoId_FK que acepte valores NULL a modelo CreCredito

                                        credito.TemplateCreditoId_FK = TemplateCreditoId_FK;

                                        // Se reasigna la variable para usar los plazos del template
                                        PlazosCredito = new List<CrePlazos>();

                                    }
                                }
                            }

                            credito.CrePlazos = PlazosCredito;



                            _unitOfWork.Commit();

                            CreNewCreditVM vm = new CreNewCreditVM(credito);
                            vm.TipoAdquisicion = "";

                            var template = _CreParametrosRepository.GetSingle(a => a.Nombre == "CreditoAutorizado").Valor;
                            template = template.Replace("[Folio]", vm.Id.ToString("D8"));
                            template = template.Replace("[NombreCliente]", vm.NombreCliente);
                            template = template.Replace("[TipoCredito]", vm.TipoCredito);
                            template = template.Replace("[TipoAdquisicion]", vm.TipoAdquisicion);
                            template = template.Replace("[FechaAprobacion]", vm.FechaAprobacion);
                            template = template.Replace("[FechaVigencia]", vm.FechaVigencia);
                            template = template.Replace("[MontoPreAutorizado]", vm.MontoPreAutorizado);

                            ViewBag.Id = _sqids.Encode(vm.Id);
                            ViewBag.Correo = vm.Correo;
                            ViewBag.DetalleCredito = template.ToString();

                            // Enviar solamente notificación de crédito asignado
                            _notificationServices.SendCreditAgreement(credito.Cliente.Email, "Crédito " + credito.Id.ToString("D8") + " para adquisición de equipo", template, null);

                        }


                        scope.Complete();
                    }

                    if (credito != null)
                    {
                        var response = await _STPService.GetCuentaClave(credito.Id, CurrentUserId, CurrentCompanyId);
                        if (response != null)
                        {
                            if (response.StatusCode == System.Net.HttpStatusCode.OK)
                            {
                                var CLABE = await response.Content.ReadAsStringAsync();
                                CLABE = CLABE.Replace("\"", "");
                                credito.stpClabe = CLABE;
                                _CreCreditoRepository.Edit(credito);
                                _unitOfWork.Commit();
                            }
                            else
                            {
                                CreditPOSHelper.LogError("Clave STP no recibida. Crédito " + credito.Id, CurrentUserId, CurrentCompanyId, "Credit.Eval.CreditoAsignado");
                            }
                        }
                    }
                    return View();
                }
                catch (DbEntityValidationException ee)
                {
                    CreditPOSHelper.LogError("Eval.CreditoAsignado: " + ee.GetEntityValidationErrors(), CurrentUserId, CurrentCompanyId, "Credit.Eval.CreditoAsignado");
                }
                catch (Exception ex) { ViewBag.Error = ex.Message + " | " + ex.InnerException?.ToString(); CreditPOSHelper.LogError(ex.Message + " | " + ex.InnerException?.ToString(), CurrentUserId, CurrentCompanyId, "Credit.Eval.CreditoAsignado"); }

            }




            return View("CreditGenericError");


        }

        public ActionResult ClienteConCreditoExistente()
        {
            return View();
        }

        public ActionResult History()
        {
            ViewBag.FechaInicial = DateTime.Now;
            ViewBag.FechaFinal = DateTime.Now;

            return View(new List<CreEvaluacionHistoricoVM>());
        }
        
        [HttpPost]
        public ActionResult History(DateTime DateStart, DateTime DateEnd)
        {

            ViewBag.FechaInicial = DateStart;
            ViewBag.FechaFinal = DateEnd;

            List<CreEvaluacionHistoricoVM> vm = new List<CreEvaluacionHistoricoVM>();
            foreach (var item in _EvaluacionHistoricoRepository.FindBy(x => DbFunctions.TruncateTime(x.Created_Date) >= DateStart.Date
                && DbFunctions.TruncateTime(x.Created_Date) <= DateEnd.Date).OrderByDescending(a => a.Created_Date))
            {
                var e = new CreEvaluacionHistoricoVM(item);
                var user = _UserRepository.FindBy(a => a.Id == item.Created_User).FirstOrDefault();
                if (user != null)
                {
                    e.UserName = user.FullName;
                }
                vm.Add(e);

            }

            return View(vm);
        }
       
        public ActionResult GetExcelReportEvalHistoryProccessCT(DateTime DateStart, DateTime DateEnd)
        {

            try
            {
                DataTable dt = new DataTable();
                dt.Columns.Add(Resource.CreatedDate, typeof(string));
                dt.Columns.Add($"{Resource.Hour} {Resource.Created2}", typeof(string));

                dt.Columns.Add(Resource.Qualification, typeof(string));

                dt.Columns.Add("Tipo Scoring", typeof(string));
                dt.Columns.Add("Rango Asignado", typeof(string));

                dt.Columns.Add($"{Resource.Credit} {Resource.PreAuthorized}", typeof(string));

                //dt.Columns.Add(Resource.Bureau, typeof(string));
                //dt.Columns.Add(Resource.CirculoCredito2, typeof(string));

                dt.Columns.Add(Resource.TypeCredit, typeof(string));
                dt.Columns.Add($"#{Resource.Credit}", typeof(int));
                dt.Columns.Add(Resource.CreditActivationDate, typeof(string));

                dt.Columns.Add(Resource.Division, typeof(string));
                dt.Columns.Add(Resource.Zone, typeof(string));
                dt.Columns.Add(Resource.Plaza, typeof(string));
                dt.Columns.Add(Resource.BranchOffice, typeof(string));
                dt.Columns.Add(Resource.CreatedBy2, typeof(string));
                dt.Columns.Add($"{Resource.Name} {Resource.Client}", typeof(string));
                dt.Columns.Add(Resource.PhoneNumber, typeof(string));
                dt.Columns.Add(Resource.Address, typeof(string));

                for (int i = 0; i < dt.Columns.Count; i++)
                    dt.Columns[i].AllowDBNull = true;



                List<CreEvaluacionHistoricoVM> lstEvalHistory = new List<CreEvaluacionHistoricoVM>();
                foreach (var item in _EvaluacionHistoricoRepository.FindBy(x => DbFunctions.TruncateTime(x.Created_Date) >= DateStart.Date
                    && DbFunctions.TruncateTime(x.Created_Date) <= DateEnd.Date).OrderByDescending(a => a.Created_Date))
                {
                    var e = new CreEvaluacionHistoricoVM(item);
                    var user = _UserRepository.FindBy(a => a.Id == item.Created_User).FirstOrDefault();
                    if (user != null)
                    {
                        e.UserName = user.FullName;
                    }
                    lstEvalHistory.Add(e);

                }

                foreach (var detail in lstEvalHistory)
                {
                    dt.Rows.Add(detail.Fecha.ToString("yyyy-MM-dd"),
                                detail.Fecha.ToString("HH:mm:ss"),

                                detail.CalificacionBuro.ToString("N"),

                                detail.TipoScoring.ToString(),
                                detail.RangoAsignado.ToString(),

                                detail.MontoAutorizado.ToString("C"),

                                //detail.EvalBuro.ToString(),
                                //detail.EvalCirculoCredito.ToString(),

                                detail.TipoCredito ?? string.Empty,
                                detail.CreditoId,
                                detail.FechaActivacionCredito ?? string.Empty,
                                detail.Division ?? string.Empty,
                                detail.Zona ?? string.Empty,
                                detail.Plaza ?? string.Empty,
                                detail.Sucursal?.Name ?? string.Empty,
                                detail.UserName ?? string.Empty,
                                detail.ClienteNombre ?? string.Empty,
                                detail.TelCliente ?? string.Empty,
                                detail.DireccionCliente ?? string.Empty);
                }

                string fileName = $"{Resource.Process}_{Resource.Consultation}{Resource.Evaluation}_CT_{DateTime.Now.ToString("yyyy_MM_dd")}";

                var fileBytes = Utilities.DataTableToExcel(dt, fileName, true);

                if (fileBytes == null)
                    return Content("No file name provided");
                else
                    return File(fileBytes, System.Net.Mime.MediaTypeNames.Application.Octet, string.Format("{0}.xlsx", fileName));

            }
            catch (Exception ex) { return Content("No file name provided"); }
        }

        public ActionResult CustomerHistory(string CustomerId = "")
        {
            ViewBag.NombreCliente = string.Empty;
            List<CreEvaluacionHistoricoVM> vm = new List<CreEvaluacionHistoricoVM>();
            if (!string.IsNullOrEmpty(CustomerId))
            {
                int Customer = Convert.ToInt32(CustomerId);
                var cliente = _CreClienteRepository.FindBy(a => a.Id == Customer).FirstOrDefault();
                if (cliente != null)
                {
                    ViewBag.NombreCliente = cliente.NombreCompleto;
                    foreach (var item in _EvaluacionHistoricoRepository.All.Where(a => a.ClienteId_FK == Customer).OrderByDescending(a => a.Created_Date))
                        vm.Add(new CreEvaluacionHistoricoVM(item));
                }
            }
            return View(vm);
        }

        private string RutaImagenes(int ClienteId, string Tipo)
        {
            string Folder = CreditFolderPaths.ValorParametro("RutaArchivos", "RutaArchivosCliente" + Tipo);
            Folder = Folder.Replace("[CompanyId]", CurrentCompanyId.ToString());
            Folder = Folder.Replace("[CustomerId]", ClienteId.ToString());
            Folder = Folder.Replace("~", "");
            return Folder + "/";
        }

        public IEnumerable<SelectListItem> TiposCredito(int TipoCredito)
        {
            foreach (var item in Enum.GetValues(typeof(ITNS.ERP.Model.TipoCredito)))
            {
                yield return new SelectListItem
                {
                    Text = item.ToString()
                    ,
                    Value = Convert.ToInt32(item).ToString()
                    ,
                    Selected = TipoCredito == Convert.ToInt32(item)
                };
            }
        }

        public IEnumerable<SelectListItem> TiposProducto(int TipoCredito, int ProductoId = 0)
        {


            var items = _CreProductoRepository.FindBy(a => (a.Activo == true) && (a.Plazos.Count() > 0)
                                                   && ((int)a.TipoCredito == TipoCredito && a.CompanyId_FK == CurrentCompanyId));

            // 2025-12-18
            // Mostrar todos los productos
            foreach (var item in items)
            {
                yield return new SelectListItem
                {
                    Text = string.Format("{0}-{1}", item.Id.ToString(), item.NombreProducto)
    ,
                    Value = item.Id.ToString()
    ,
                    Selected = ProductoId == item.Id
                };
            }

        }

        public ActionResult Info(DateTime? StartDate, DateTime? EndDate)
        {

            DateTime dt = DateTime.Now;
            
            if(StartDate == null) StartDate = new DateTime(dt.Year, dt.Month, dt.Day);
            if (EndDate == null) EndDate = StartDate.Value.AddHours(23).AddMinutes(59).AddSeconds(59);

            ViewBag.StartDate = StartDate;
            ViewBag.EndDate = EndDate;

            List<CreEvaluacionHistoricoInfoVM> vm = new List<CreEvaluacionHistoricoInfoVM>();
            foreach(var eval in _EvaluacionHistoricoRepository.All.AsNoTracking().Where(a => DbFunctions.TruncateTime(a.Created_Date) >= StartDate && DbFunctions.TruncateTime(a.Created_Date) <= EndDate).OrderBy(a=>a.Created_Date).ToList())
            {
                var item = new CreEvaluacionHistoricoInfoVM
                {
                    RangoAsignado = eval.RangoAsignado.ToString(),
                    ClienteId_FK = eval.ClienteId_FK,
                    ClienteNombre = eval.ClienteNombre,
                    Fecha = eval.Created_Date,
                    Id = eval.Id,
                    MontoCreditoPreAutorizado = eval.MontoAutorizado,
                    Score = eval.CalificacionBuro,
                    ResultadoAprobacion = eval.ResultadoAprobacion.ToString(),
                    ProductoCredito = eval.DescripcionProducto,
                };

                if (eval.RangoAsignadoValorMinimo != null)
                    item.RangoAsignadoValorMinimo = eval.RangoAsignadoValorMinimo.ToString();

                if (eval.RangoAsignadoValorMinimo != null)
                    item.RangoAsignadoValorMaximo = eval.RangoAsignadoValorMaximo.ToString();

                if (eval.TipoScoring != null)
                    item.TipoScoring = eval.TipoScoring.Value.ToString();

                if (eval.CreditoId_FK != null)
                    item.CreditoId_FK = eval.CreditoId_FK.ToString();

                vm.Add(item);
            }
            return View(vm);
        }

        public ActionResult InfoA(DateTime? StartDate, DateTime? EndDate)
        {

            DateTime dt = DateTime.Now;

            if (StartDate == null) StartDate = new DateTime(dt.Year, dt.Month, dt.Day);
            if (EndDate == null) EndDate = StartDate.Value.AddHours(23).AddMinutes(59).AddSeconds(59);

            ViewBag.StartDate = StartDate;
            ViewBag.EndDate = EndDate;

            List<CreEvaluacionHistoricoInfoVM> vm = new List<CreEvaluacionHistoricoInfoVM>();
            foreach (var eval in _EvaluacionHistoricoRepository.All.AsNoTracking().Where(a => a.CreditoId_FK != null && DbFunctions.TruncateTime(a.Created_Date) >= StartDate && DbFunctions.TruncateTime(a.Created_Date) <= EndDate).OrderBy(a => a.Created_Date).ToList())
            {
                var CalificacionBuro = eval.Credito.CalifBuro;
                var ClasificacionRiesgo = string.Empty;

                if (CalificacionBuro >= eval.Credito.MinCalifMin && CalificacionBuro <= eval.Credito.MinCalifMax)
                {
                    ClasificacionRiesgo = "Bajo";
                }
                if (CalificacionBuro >= eval.Credito.MedCalifMin && CalificacionBuro <= eval.Credito.MedCalifMax)
                {
                    ClasificacionRiesgo = "Medio";
                }
                if (CalificacionBuro >= eval.Credito.AltoCalifMin && CalificacionBuro <= eval.Credito.AltoCalifMax)
                {
                    ClasificacionRiesgo = "Alto";
                }
                if (CalificacionBuro > 0 && CalificacionBuro < eval.Credito.MinCalifMin)
                {
                    ClasificacionRiesgo = "Rechazado";
                }
                if (CalificacionBuro == 0)
                {
                    ClasificacionRiesgo = "Cero";
                }

                vm.Add(new CreEvaluacionHistoricoInfoVM
                {
                    RangoAsignado = ClasificacionRiesgo,
                    ClienteId_FK = eval.ClienteId_FK,
                    ClienteNombre = eval.ClienteNombre,
                    Fecha = eval.Created_Date,
                    Id = eval.Id,
                    MontoCreditoPreAutorizado = eval.MontoAutorizado,
                    Score = eval.CalificacionBuro,
                });
            }
            return View("Info", vm);
        }

        public ActionResult Track(string CURP = "", string Telefono = "")
        {
            List<EvalTracking> result = new List<EvalTracking>();

            CreCliente cliente = null;
            CreEvaluacionHistorico eval = null;
            Cre_TruoraReferencia truora = null;

            if (!string.IsNullOrEmpty(CURP))
                cliente = _CreClienteRepository.All.AsNoTracking().Where(a => a.CURP == CURP).FirstOrDefault();

            if (!string.IsNullOrEmpty(Telefono))
                cliente = _CreClienteRepository.All.AsNoTracking().Where(a => a.Telefono == Telefono).FirstOrDefault();

            if (cliente != null)
            {
                eval = _EvaluacionHistoricoRepository.All.AsNoTracking().Where(a => a.ClienteId_FK == cliente.Id).FirstOrDefault();
                truora = _CreTruoraReferenciaRepository.All.AsNoTracking().Where(a => a.CreClienteId_Ref == cliente.Id).FirstOrDefault();

                result.Add(new EvalTracking
                {
                    Fecha = truora.Created_Date,
                    Id = truora.ProcessId,
                    Proceso = "Truora",
                    Descripcion = "Inicia"
                });

                result.Add(new EvalTracking
                {
                    Fecha = truora.Modified_Date.Value,
                    Id = truora.ProcessId,
                    Proceso = "Truora",
                    Descripcion = "Finaliza"
                });

                result.Add(new EvalTracking
                {
                    Fecha = truora.Modified_Date.Value,
                    Proceso = "Registro Cliente",
                    Descripcion = "Inicia"
                });

            }

            return View();
        }

        private void SetViewModels(CreClienteVM ClienteVM = null, CreCreditoVM CreditoVM = null, CreProductoVM ProductoVM = null, int TipoCredito = 0, int ProductoId = 0)
        {

            if (!string.IsNullOrEmpty(ClienteVM.CURP))
            {
                ClienteVM.CURP = ClienteVM.CURP.ToUpper();
            }

            ViewBag.Cliente = ClienteVM;
            ViewBag.Credito = CreditoVM;
            ViewBag.Producto = ProductoVM;
            ViewBag.ComboTipoCredito = TiposCredito(TipoCredito);
            ViewBag.ComboTipoProducto = TiposProducto(TipoCredito, ProductoId);

            ViewBag.ProofOfAddress = string.Empty;
            ViewBag.PersonalProofPath = string.Empty;
            ViewBag.Country = _ComboBoxExtensions.GetCountry(true);

            ViewBag.CreMontoCreditoPreAutorizado = 0;
            ViewBag.CustomerProcessId = ClienteVM.CustomerProcessId;


            if (ClienteVM != null)
            {
                ViewBag.ProofOfAddress = RutaImagenes(ClienteVM.Id, "Direccion");
                ViewBag.PersonalProofPath = RutaImagenes(ClienteVM.Id, "Identificacion");
            }
        }

        private async Task<double> CirculoCredito(int ClienteId)
        {
            double result = 0;
            try
            {
                var response = _CirculoCreditoService.GetReporteCreditoConsolidadoFicoPLDCheckScore(ClienteId, CurrentUserId, CurrentCompanyId);
                var contentString = await response.Content.ReadAsStringAsync();
                var value = contentString.Trim('"');
                if (response.StatusCode == HttpStatusCode.OK)
                {
                    dynamic scoreResponse = JsonConvert.DeserializeObject<dynamic>(contentString);
                    var Score = (string)scoreResponse.Score;
                    var CirculoCreditoId = (string)scoreResponse.CirculoCreditoId;
                    result = Convert.ToDouble(Score);
                }
                else
                {
                    CreditPOSHelper.LogError("_CirculoCreditoService.HttpStatusCode: " + response.StatusCode.ToString(), CurrentUserId, CurrentCompanyId);
                }
            }
            catch (Exception ex) { result = 0; CreditPOSHelper.LogError("_CirculoCreditoService.Exception: " + ex.Message, CurrentUserId, CurrentCompanyId); }
            return result;
        }

        private async Task<DatosCirculoCredito> ConsultaCirculoCredito(int ClienteId)
        {
            DatosCirculoCredito result = null;
            try
            {
                var response = _CirculoCreditoService.GetReporteCreditoConsolidadoFicoPLDCheckScore(ClienteId, CurrentUserId, CurrentCompanyId);
                var contentString = await response.Content.ReadAsStringAsync();
                var value = contentString.Trim('"');
                if (response.StatusCode == HttpStatusCode.OK)
                {
                    dynamic scoreResponse = JsonConvert.DeserializeObject<dynamic>(contentString);
                    var Score = (string)scoreResponse.Score;
                    var CirculoCreditoId = (string)scoreResponse.CirculoCreditoId;
                    result = new DatosCirculoCredito
                    {
                        Id = Convert.ToInt32(CirculoCreditoId),
                        Score = Convert.ToDouble(Score)
                    };
                }
                else
                {
                    CreditPOSHelper.LogError("_CirculoCreditoService.HttpStatusCode: " + response.StatusCode.ToString(), CurrentUserId, CurrentCompanyId);
                }
            }
            catch (Exception ex) { result = null; CreditPOSHelper.LogError("_CirculoCreditoService.Exception: " + ex.Message, CurrentUserId, CurrentCompanyId); }
            return result;
        }

        private void SetIdentityVerificationProvider()
        {
            int IdentityVerificationProvider = CreditParams.ParamValueInteger("Operacion", "IdentityVerificationProvider");
            switch(IdentityVerificationProvider)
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
                TruoraGenerateProcessType = Services.Credit.Enums.TruoraGenerateProcessType.CustomerOnboarding,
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

    }
    internal class DatosCirculoCredito
    {
        public int Id { get; set; }
        public double Score { get; set; }
    }

    public class EvalTracking
    {
        public string Proceso { get; set; }
        public DateTime Fecha { get; set; }
        public string Id { get; set; } = string.Empty;
        public string Descripcion { get; set; } = string.Empty;
    }


}