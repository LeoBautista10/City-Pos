using ITNS.ERP.Controllers;
using ITNS.ERP.Data.Infrastructure;
using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Model;
using ITNS.ERP.Services.Credit.Info;
using ITNS.ERP.Services.Credit.Services;
using ITNS.ERP.Services.Credit.STP;
using ITNS.ERP.Services.Credit.ViewModels.MetaMap;
using ITNS.ERP.Services.Notification;
using ITNS.ERP.Web.Areas.Credit.Controllers;
using ITNS.ERP.Web.Helpers;
using ITNS.ERP.Web.Helpers.Credit;
using ITNS.ERP.Web.Helpers.MappingEntitiesToVM;
using ITNS.ERP.Web.ViewModels.Credit;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Threading.Tasks;
using System.Transactions;
using System.Web;
using System.Web.Mvc;

namespace ITNS.ERP.Web.Areas.NC.Controllers
{
    public class EvalController : BaseController
    {
        private readonly IEntityBaseRepository<Company> _CompanyRepository;
        private readonly IEntityBaseRepository<CreCredito> _CreCreditoRepository;
        private readonly IEntityBaseRepository<CreProducto> _CreProductoRepository;
        private readonly IEntityBaseRepository<CreComprobantes> _ComprobanteRepository;
        private readonly IEntityBaseRepository<CreCliente> _CreClienteRepository;
        private readonly IEntityBaseRepository<NotificationTemplate> _NotificationTemplateRepository;
        private readonly IEntityBaseRepository<CreParametros> _CreParametrosRepository;
        private readonly IComboBox _ComboBoxExtensions;
        private readonly Sqids.SqidsEncoder _sqids;
        private readonly ISTPService _STPService;
        private readonly ICirculoCreditoService _CirculoCreditoService;
        private readonly IEntityBaseRepository<Warehouse> _WarehouseRepository;
        private readonly ITruoraService _TruoraService;
        private readonly ICreditInfoService _CreditInfoService;
        private readonly IEntityBaseRepository<CreEvaluacionHistorico> _EvaluacionHistoricoRepository;







        INotificationServices _notificationServices;

        public EvalController(
            IEntityBaseRepository<CreCredito> CreCreditoRepository
            , IEntityBaseRepository<Company> CompanyRepository
            , IEntityBaseRepository<CreProducto> CreProductoRepository
            , IEntityBaseRepository<CreComprobantes> ComprobanteRepository
            , IEntityBaseRepository<CreCliente> CreClienteRepository
            , IEntityBaseRepository<CreParametros> CreParametrosRepository
            , IUnitOfWork unitOfWork
            , IEntityBaseRepository<NotificationTemplate> NotificationTemplateRepository
            , INotificationServices notificationServices
            , IComboBox ComboBoxExtensions
            , ISTPService STPService
            , Sqids.SqidsEncoder sqids
            , ICirculoCreditoService CirculoCreditoService
            , IEntityBaseRepository<Warehouse> WarehouseRepository
            , ITruoraService TruoraService
            , ICreditInfoService CreditInfoService
            , IEntityBaseRepository<CreEvaluacionHistorico> EvaluacionHistoricoRepository





        ) : base(unitOfWork)
        {
            //_ParameterRepository = ParameterRepository;
            _CreParametrosRepository = CreParametrosRepository;
            _CreClienteRepository = CreClienteRepository;
            //_CustomerRepository = CustomerRepository;
            //_ComboBoxExtensions = ComboBoxExtensions;
            //_CompanyRepository = CompanyRepository;
            //_ReferenciasRepository = ReferenciasRepository;
            _ComprobanteRepository = ComprobanteRepository;
            _CreProductoRepository = CreProductoRepository;
            _CreCreditoRepository = CreCreditoRepository;
            //_notificationServices = notificationServices;
            _NotificationTemplateRepository = NotificationTemplateRepository;
            _CompanyRepository = CompanyRepository;
            _notificationServices = notificationServices;
            _ComboBoxExtensions = ComboBoxExtensions;
            _STPService = STPService;
            _sqids = sqids;
            _CirculoCreditoService = CirculoCreditoService;
            _WarehouseRepository = WarehouseRepository;
            _TruoraService = TruoraService;
            _CreditInfoService = CreditInfoService;
            _EvaluacionHistoricoRepository = EvaluacionHistoricoRepository;
        }

        public ActionResult Index()
        {
            ViewBag.CreditStep = 1;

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
            ViewBag.CreMontoCreditoPreAutorizado = 0;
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
                ClienteVM = new CreClienteVM(cliente);
                var CreditoAutorizado = _CreditInfoService.CreditoPreAutorizadoId(cliente.Id);
                if (CreditoAutorizado != null)
                {

                    var obj = _CreCreditoRepository.All.Where(a => a.Id == CreditoAutorizado.CreditoId && a.OrigenCredito == OrigenCredito.Financiero).FirstOrDefault();
                    if (obj != null)
                    {
                        ClienteVM.CreditoPreAutorizadoId = CreditoAutorizado.CreditoId;
                        ViewBag.CreMontoCreditoPreAutorizado = CreditoAutorizado.MontoPreautorizado;
                        if (CreditoAutorizado.SucursalId == CurrentUserWarehouseId)
                        {
                            ClienteVM.CreditoSqid = _sqids.Encode(CreditoAutorizado.CreditoId);
                        }
                        ClienteVM.CreditoSqid = _sqids.Encode(CreditoAutorizado.CreditoId);
                        ClienteVM.CreditoSucursal = CreditoAutorizado.SucursalId;
                        ClienteVM.CreditoSucursalNombre = CreditoAutorizado.SucursalNombre;
                    }

                }
                ClienteVM.EnBuroInterno = _CreditInfoService.ClienteEnBuroInterno(cliente.Id);
                if (!ClienteVM.Vigencia_INE)
                {
                    SetIdentityVerificationProvider();
                }
            }
            SetViewModels(ClienteVM);

            if (cliente != null)
            {
                var RenovarDatos = CreditParams.ParamValueBoolean("Operacion", "SolicitarRenovarDatos");
                if (RenovarDatos != null)
                {
                    if (RenovarDatos == true)
                    {
                        if (!ClienteVM.Vigencia_Comprobante || !ClienteVM.Vigencia_INE)
                        {
                            ViewBag.CreditStep = 1;
                            return View("ClienteRenovarDatos");
                        }
                    }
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
        public ActionResult ProductosCredito(CreClienteVM ClienteVM, FormCollection form)
        {
            ViewBag.CreditStep = 2;
            int TipoCredito = 0;
            if (!string.IsNullOrEmpty(form["TipoCredito"].ToString()))
            {
                TipoCredito = Convert.ToInt32(form["TipoCredito"].ToString());
                var cliente = _CreClienteRepository.GetSingle(a => a.CURP == ClienteVM.CURP);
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

            if (string.IsNullOrEmpty(form["TipoCredito"].ToString()) || string.IsNullOrEmpty(form["TipoProducto"].ToString()))
            {
                SetViewModels(ClienteVM, null, null, 0, 0);
            }
            else
            {

                int ClienteId = Convert.ToInt32(ClienteVM.Id);

                var Cliente = _CreClienteRepository.GetSingle(a => a.Id == ClienteId);

                int TipoCredito = Convert.ToInt32(form["TipoCredito"].ToString());
                int ProductoId = Convert.ToInt32(form["TipoProducto"].ToString());

                ClienteVM.Activo = Cliente.Activo;

                SetViewModels(ClienteVM, null, null, Convert.ToInt32(form["TipoCredito"].ToString()), Convert.ToInt32(form["TipoProducto"].ToString()));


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

                var Respuesta = await CreditHelpers.CapCredit(ClienteId, ProductoId, new List<decimal>(), CalifCirculoCredito, CirculoCreditoId, CurrentUserId, CurrentUserWarehouseId);


                //var Respuesta = await CreditHelpers.CapCredit(ClienteId, ProductoId, new List<decimal>());

                var CreMontoCreditoPreAutorizado = Respuesta.CreditoaOtorgar.NoDecimals();
                var CalificacionBuro = Respuesta.califBuroCredito;

                if (Respuesta.Error.Count() == 0)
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
                    ViewBag.CreCalifBuroCredito = CalificacionBuro;
                    ViewBag.EvalId_FK = Respuesta.EvaluacionHistorico_Id;


                }
                else
                {
                    foreach (var error in Respuesta.Error)
                    {
                        ViewBag.Error += error + ", ";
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
                                                        int? EvalId_FK = 0)
        {

            ViewBag.CreditStep = 2;

            CreCredito credito = new CreCredito();
            int ClienteId = Convert.ToInt32(CreClienteId);
            int ProductoId = Convert.ToInt32(CreProductoId);

            var producto = _CreProductoRepository.GetSingle(a => a.Id == ProductoId);

            var plazos = producto.Plazos.Where(a => a.Activo).Count();

            if (plazos == 0)
            {

            }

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

                    using (TransactionScope scope = new TransactionScope(TransactionScopeOption.RequiresNew, new TimeSpan(0, 5, 0)))
                    {
                        decimal MontoCreditoPreAutorizado = Convert.ToDecimal(CreMontoCreditoPreAutorizado).NoDecimals();
                        decimal CalifBuroCredito = Convert.ToDecimal(CreCalifBuroCredito).NoDecimals();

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
                            credito.MontoMaximoCredito = MontoCreditoPreAutorizado;
                            credito.Tipo = TipoAdquisicion.EquipoPropio;
                            credito.FehaVigenciaPre = DateTime.Now.AddDays(CreditParams.ParamValueInteger("ParametrosGenerales", "DiasVigenciaCreditoAutorizado"));
                            credito.CalifBuroCredito = CalifBuroCredito;

                            credito.OrigenCredito = OrigenCredito.Financiero;

                            var Warehouse = _WarehouseRepository.All.Where(a => a.Id == CurrentUserWarehouseId).FirstOrDefault();
                            if (Warehouse != null)
                            {
                                credito.ConvenioId = Warehouse.Cat_Cre_ConvenioId_FK;
                                credito.ConvenioNombre = Warehouse.Cre_Convenio.Name;
                                credito.SocioId = Warehouse.Cre_SocioId_FK;
                                credito.SocioNombre = Warehouse.Cre_Socio.Name;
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

                            foreach (var plazo in producto.Plazos.Where(a => a.Activo))
                            {
                                CrePlazos item = new CrePlazos();
                                item.SemanasPlazo = plazo.SemanasPlazo;
                                item.CreditoId_FK = credito.Id;
                                item.Created_User = CurrentUserId;
                                item.Created_Date = DateTime.Now;
                                item.InteresOrdinarioAnual = plazo.InteresOrdinarioAnual;
                                credito.CrePlazos.Add(item);
                            }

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
                        }
                    }
                    return View();



                }
                catch (Exception ex) { ViewBag.Error = ex.Message + " | " + ex.InnerException?.ToString(); CreditPOSHelper.LogError(ex.Message + " | " + ex.InnerException?.ToString(), CurrentUserId, CurrentCompanyId); }

            }




            return View("CreditGenericError");


        }

        public ActionResult ClienteConCreditoExistente()
        {
            return View();
        }

        [HttpPost]
        public ActionResult GetTruoraResult(string Id)
        {
            var ServiceResponse = _TruoraService.GetProcessResult(Id);

            return Json(ServiceResponse);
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


            //var items = _CreProductoRepository.FindBy(a => (a.Activo == true) && (a.Plazos.Count() > 0)
            //                                       && ((int)a.TipoCredito == TipoCredito && a.CompanyId_FK == CurrentCompanyId));


            var items = _CreProductoRepository.FindBy(a => (a.Activo == true) && (a.Plazos.Count() > 0)
                                                   && ((int)a.TipoCredito == TipoCredito && a.Origen == OrigenCredito.Financiero));

            foreach (var item in items)
            {
                if (item.Plazos.Where(a => a.Activo).Any())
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



        }

        private string RutaImagenes(int ClienteId, string Tipo)
        {
            string Folder = CreditFolderPaths.ValorParametro("RutaArchivos", "RutaArchivosCliente" + Tipo);
            Folder = Folder.Replace("[CompanyId]", CurrentCompanyId.ToString());
            Folder = Folder.Replace("[CustomerId]", ClienteId.ToString());
            Folder = Folder.Replace("~", "");
            return Folder + "/";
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


            if (ClienteVM != null)
            {
                ViewBag.ProofOfAddress = RutaImagenes(ClienteVM.Id, "Direccion");
                ViewBag.PersonalProofPath = RutaImagenes(ClienteVM.Id, "Identificacion");
            }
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
}