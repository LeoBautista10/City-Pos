using ITNS.ERP.Controllers;
using ITNS.ERP.Data.Infrastructure;
using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Localization;
using ITNS.ERP.Model;
using ITNS.ERP.Services.Credit.Services;
using ITNS.ERP.Services.Credit.ViewModels.MetaMap;
using ITNS.ERP.Services.Credit.ViewModels.Truora;
using ITNS.ERP.Services.Notification;
using ITNS.ERP.Web.Helpers;
using ITNS.ERP.Web.Helpers.Credit;
using ITNS.ERP.Web.Helpers.MappingEntitiesToVM;
using ITNS.ERP.Web.ViewModels.Credit;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Data.Entity.Validation;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace ITNS.ERP.Web.Areas.NC.Controllers
{
    public class CustomerController : BaseController
    {

        private readonly INotificationServices _NotificationServices;
        private readonly IEntityBaseRepository<Cre_TruoraReferencia> _CreTruoraRepository;
        private readonly IEntityBaseRepository<City> _CatCityRepository;
        private readonly IEntityBaseRepository<Cre_MetaMapReferencia> _MetaMapReferenciaRepository;
        private readonly IEntityBaseRepository<ITNS.ERP.Model.User> _UserRepository;
        private readonly IEntityBaseRepository<UserRole> _UserRoleRepository;
        private readonly IEntityBaseRepository<CreBuroInternoCelular> _CreBuroInternoRepository;
        private readonly IEntityBaseRepository<CreCredito> _CreCreditoRepository;
        private readonly IEntityBaseRepository<CreComprobantes> _ComprobanteRepository;
        private readonly IEntityBaseRepository<Parameter> _ParameterRepository;
        private readonly IEntityBaseRepository<CreParametros> _CreParametrosRepository;
        private readonly IEntityBaseRepository<CreCliente> _CreClienteRepository;
        private readonly IEntityBaseRepository<Customer> _CustomerRepository;
        private readonly IEntityBaseRepository<CreReferencias> _ReferenciasRepository;
        private readonly IEntityBaseRepository<Company> _CompanyRepository;
        private readonly IEntityBaseRepository<CreCliente_MetaMap> _ClienteMetaMapRepository;
        private readonly IEntityBaseRepository<CreSolicitud> _CreSolicitudRepository;
        private readonly IComboBox _ComboBoxExtensions;
        protected readonly IUnitOfWork _UnitOfWork;
        private readonly Sqids.SqidsEncoder _sqids;
        private readonly ICodigoPostalService _CodigoPostalService;
        private readonly IPonderacionService _PonderacionService;
        private readonly ITruoraService _TruoraService;


        public CustomerController(
        IEntityBaseRepository<Parameter> ParameterRepository
        , IEntityBaseRepository<City> CatCityRepository
        , IEntityBaseRepository<Cre_TruoraReferencia> CreTruoraRepository
        , IEntityBaseRepository<Cre_MetaMapReferencia> MetaMapReferenciaRepository
        , IEntityBaseRepository<ITNS.ERP.Model.User> UserRepository
        , IEntityBaseRepository<UserRole> UserRoleRepository
        , IEntityBaseRepository<CreCredito> CreCreditoRepository
        , IEntityBaseRepository<CreBuroInternoCelular> CreBuroInternoRepository
        , IEntityBaseRepository<CreParametros> CreParametrosRepository
        , IEntityBaseRepository<CreComprobantes> ComprobanteRepository
        , IEntityBaseRepository<CreCliente> CreClienteRepository
        , IEntityBaseRepository<CreReferencias> ReferenciasRepository
        , IEntityBaseRepository<Customer> CustomerRepository
        , IEntityBaseRepository<Company> CompanyRepository
        , IEntityBaseRepository<CreCliente_MetaMap> ClienteMetaMapRepository
        , IEntityBaseRepository<CreSolicitud> CreSolicitudRepository
        , IUnitOfWork unitOfWork
        , IComboBox ComboBoxExtensions
        , INotificationServices NotificationServices
        , Sqids.SqidsEncoder sqids
        , ICodigoPostalService CodigoPostalService
        , ITruoraService TruoraService
        , IPonderacionService PonderacionService
        ) : base(unitOfWork)
        {
            _CatCityRepository = CatCityRepository;
            _ParameterRepository = ParameterRepository;
            _CreParametrosRepository = CreParametrosRepository;
            _CreClienteRepository = CreClienteRepository;
            _CustomerRepository = CustomerRepository;
            _ComboBoxExtensions = ComboBoxExtensions;
            _CompanyRepository = CompanyRepository;
            _ReferenciasRepository = ReferenciasRepository;
            _ComprobanteRepository = ComprobanteRepository;
            _CreCreditoRepository = CreCreditoRepository;
            _CreBuroInternoRepository = CreBuroInternoRepository;
            _UserRepository = UserRepository;
            _UserRoleRepository = UserRoleRepository;
            _NotificationServices = NotificationServices;
            _ClienteMetaMapRepository = ClienteMetaMapRepository;
            _UnitOfWork = unitOfWork;
            _MetaMapReferenciaRepository = MetaMapReferenciaRepository;
            _CreSolicitudRepository = CreSolicitudRepository;
            _sqids = sqids;
            _CodigoPostalService = CodigoPostalService;
            _TruoraService = TruoraService;
            _PonderacionService = PonderacionService;
            _CreTruoraRepository = CreTruoraRepository;
        }


        // GET: NC/Customer
        public ActionResult Index()
        {
            return View();
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin, CRE_Admin, CRE_POSVenta")]
        public ActionResult DataEx(string MetaMapData)
        {

            ViewBag.Action = "CreateEx";
            ViewBag.Controller = "Customer";
            ViewBag.ExitController = "Eval";
            ViewBag.CURP_Duplicado = false;

            CreClienteExVM vm = new CreClienteExVM();

            try
            {

                ResultVerificationsVM mp = JsonConvert.DeserializeObject<ResultVerificationsVM>(MetaMapData);

                ViewBag.Direccion = string.Empty;
                ViewBag.MetaMapVerificationId = string.Empty;

                if (mp != null)
                {
                    vm.Nombre = string.IsNullOrEmpty(mp.Nombres) ? string.Empty : mp.Nombres.Trim();
                    vm.ApPaterno = string.IsNullOrEmpty(mp.ApellidoPaterno) ? string.Empty : mp.ApellidoPaterno.Trim();
                    vm.ApMaterno = string.IsNullOrEmpty(mp.ApellidoMaterno) ? string.Empty : mp.ApellidoMaterno.Trim();
                    vm.Activo = true;
                    vm.CURP = string.IsNullOrEmpty(mp.CURP) ? string.Empty : mp.CURP.Trim();
                    vm.DirCalle = string.Empty;
                    if (mp.FechaNacimiento != null)
                    {
                        vm.FechaNacimiento = mp.FechaNacimiento;
                    }
                    vm.INE = string.IsNullOrEmpty(mp.NumeroIne) ? string.Empty : mp.NumeroIne.Trim();
                    vm.INEFrontBase64 = string.IsNullOrEmpty(mp.IneFrente) ? string.Empty : mp.IneFrente.Trim();
                    vm.INEBackBase64 = string.IsNullOrEmpty(mp.IneReverso) ? string.Empty : mp.IneReverso.Trim();
                    vm.MetaMap = new CreCliente_MetaMap
                    {
                        MetaMapReferenciaId = mp.metadata.Id,
                        MetaMapReferencia = mp.metadata.Referencia
                    };
                    ViewBag.Direccion = string.IsNullOrEmpty(mp.Direccion) ? string.Empty : mp.Direccion.Trim();
                    vm.CodigoPostal = string.IsNullOrEmpty(mp.CodigoPostal) ? string.Empty : mp.CodigoPostal.Trim();

                    if (_CheckIfExists("CURP", vm.CURP))
                    {
                        ViewBag.CURP_Duplicado = true;
                    }

                    vm.Genero = mp.Sexo;

                    var metaMapReferencia = _MetaMapReferenciaRepository.GetSingle(a => a.Referencia == mp.metadata.Referencia);
                    if (metaMapReferencia != null)
                    {
                        ViewBag.MetaMapVerificationId = metaMapReferencia.MetaMapVerification_Id;
                    }

                }


                vm.Referencias.Add(new CreReferenciasExVM());
                vm.Referencias.Add(new CreReferenciasExVM());

                ViewBag.Country = _ComboBoxExtensions.GetCountry(true);
                ViewBag.MesesAntiguedadComprobante = CreditParams.ParamValueInteger("ParametrosGenerales", "MesesAntiguedadComprobante");
                ViewBag.Title = Resource.Catalog + ": " + Resource.Add + " " + Resource.Customer;
                ViewBag.Caller = "MetaMap";
                ViewBag.CreditStep = 1;

                ViewBag.MesesVigenciaComprobanteDomicilio = CreditParams.ParamValueInteger("ParametrosGenerales", "MesesVigenciaComprobanteDomicilio");

                ViewBag.ComboColonias = null;

                if (!string.IsNullOrEmpty(mp.CodigoPostal))
                {
                    var ubicacion = _CodigoPostalService.UbicacionPorCodigoPostal(Convert.ToInt32(mp.CodigoPostal));
                    if (ubicacion != null)
                    {
                        if (ubicacion.CodigoPostalExiste)
                        {
                            vm.Cat_CountryId = 1;
                            vm.CodigoPostal = ubicacion.CodigoPostal.ToString();
                            vm.DirCiudad = ubicacion.Cat_City_Name;
                            vm.DirEstado = ubicacion.Cat_State_Name;
                            vm.Cat_CityId = ubicacion.Cat_CityId_FK;
                            vm.Cat_StateId = ubicacion.Cat_StateId_FK;
                            ViewBag.ComboColonias = ComboColonias(ubicacion.Colonias.Select(a => a.ColoniaNombre).ToList());
                        }
                    }
                }

                return View("CustomerEx", vm);
            }
            catch (DbEntityValidationException ee)
            {
                CreditPOSHelper.LogError("Customer.DataEx: " + ee.GetEntityValidationErrors(), CurrentUserId, CurrentCompanyId, "Credit.Customer.DataEx");
            }
            catch (Exception ex) { CreditPOSHelper.LogError("Customer.DataEx: " + ex.GetaAllMessages() + " || MetaMapData: " + MetaMapData, CurrentUserId, CurrentCompanyId, "Credit.Customer.DataEx"); }

            return RedirectToAction("Error");

        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin, CRE_Admin, CRE_POSVenta")]
        public ActionResult DataTruoraEx(string TruoraData)
        {

            ViewBag.Action = "CreateEx";
            ViewBag.Controller = "Customer";
            ViewBag.ExitController = "Eval";
            ViewBag.CURP_Duplicado = false;

            ViewBag.INEFrontBase64 = string.Empty;
            ViewBag.INEBackBase64 = string.Empty;


            CreClienteExVM vm = new CreClienteExVM();

            try
            {

                var ServiceResponse = JsonConvert.DeserializeObject<TruoraProcessResultVM>(TruoraData);

                var mp = ServiceResponse.DocumentResult;

                ViewBag.TruoraProcessId = string.Empty;
                ViewBag.Direccion = string.Empty;
                ViewBag.MetaMapVerificationId = string.Empty;

                if (mp != null)
                {

                    vm.TruoraProcessId = ServiceResponse.ProcessId;
                    ViewBag.TruoraProcessId = ServiceResponse.ProcessId;

                    vm.Nombre = string.IsNullOrEmpty(mp.Nombres) ? string.Empty : mp.Nombres.Trim();
                    vm.ApPaterno = string.IsNullOrEmpty(mp.ApellidoPaterno) ? string.Empty : mp.ApellidoPaterno.Trim();
                    vm.ApMaterno = string.IsNullOrEmpty(mp.ApellidoMaterno) ? string.Empty : mp.ApellidoMaterno.Trim();
                    vm.Activo = true;
                    vm.CURP = string.IsNullOrEmpty(mp.CURP) ? string.Empty : mp.CURP.Trim();
                    vm.DirCalle = string.Empty;
                    if (mp.FechaNacimiento != null)
                    {
                        vm.FechaNacimiento = mp.FechaNacimiento;
                    }
                    vm.INE = string.IsNullOrEmpty(mp.NumeroIne) ? string.Empty : mp.NumeroIne.Trim();
                    vm.INEFrontBase64 = string.IsNullOrEmpty(mp.IneFrente) ? string.Empty : mp.IneFrente.Trim();
                    vm.INEBackBase64 = string.IsNullOrEmpty(mp.IneReverso) ? string.Empty : mp.IneReverso.Trim();

                    ViewBag.INEFrontBase64 = vm.INEFrontBase64;
                    ViewBag.INEBackBase64 = vm.INEBackBase64;

                    ViewBag.Direccion = string.IsNullOrEmpty(mp.Direccion) ? string.Empty : mp.Direccion.Trim();
                    vm.CodigoPostal = string.IsNullOrEmpty(mp.CodigoPostal) ? string.Empty : mp.CodigoPostal.Trim();

                    if (_CheckIfExists("CURP", vm.CURP))
                    {
                        ViewBag.CURP_Duplicado = true;
                    }

                    vm.Genero = mp.Sexo;


                }


                vm.Referencias.Add(new CreReferenciasExVM());
                vm.Referencias.Add(new CreReferenciasExVM());

                ViewBag.Country = _ComboBoxExtensions.GetCountry(true);
                ViewBag.MesesAntiguedadComprobante = CreditParams.ParamValueInteger("ParametrosGenerales", "MesesAntiguedadComprobante");
                ViewBag.Title = Resource.Catalog + ": " + Resource.Add + " " + Resource.Customer;
                ViewBag.Caller = "Truora";
                ViewBag.CreditStep = 1;

                ViewBag.MesesVigenciaComprobanteDomicilio = CreditParams.ParamValueInteger("ParametrosGenerales", "MesesVigenciaComprobanteDomicilio");

                ViewBag.ComboColonias = null;

                if (!string.IsNullOrEmpty(mp.CodigoPostal))
                {
                    var ubicacion = _CodigoPostalService.UbicacionPorCodigoPostal(Convert.ToInt32(mp.CodigoPostal));
                    if (ubicacion != null)
                    {
                        if (ubicacion.CodigoPostalExiste)
                        {
                            vm.Cat_CountryId = 1;
                            vm.CodigoPostal = ubicacion.CodigoPostal.ToString();
                            vm.DirCiudad = ubicacion.Cat_City_Name;
                            vm.DirEstado = ubicacion.Cat_State_Name;
                            vm.Cat_CityId = ubicacion.Cat_CityId_FK;
                            vm.Cat_StateId = ubicacion.Cat_StateId_FK;
                            ViewBag.ComboColonias = ComboColonias(ubicacion.Colonias.Select(a => a.ColoniaNombre).ToList());
                        }
                    }
                }


                ViewBag.Ponderaciones = null;
                if (CreditParams.ParamValueBoolean("Operacion", "UsarPonderacionCliente") == true)
                {
                    ViewBag.Ponderaciones = _PonderacionService.GetClientPointsByCriteria();
                }

                ViewBag.Vigencia_INE = true;

                return View("CustomerEx", vm);
            }
            catch (DbEntityValidationException ee)
            {
                CreditPOSHelper.LogError("NC.Customer.DataTruoraEx: " + ee.GetEntityValidationErrors(), CurrentUserId, CurrentCompanyId, "NC.Customer.DataTruoraEx");
            }
            catch (Exception ex) { CreditPOSHelper.LogError("NC.Customer.DataTruoraEx: " + ex.GetaAllMessages() + " || TruoraData: " + TruoraData, CurrentUserId, CurrentCompanyId, "NC.Customer.DataTruoraEx"); }

            return RedirectToAction("Error");

        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin, CRE_Admin, CRE_POSVenta")]
        public ActionResult CreateEx(CreClienteExVM vm, HttpPostedFileBase[] ArchivoComprobante, HttpPostedFileBase INEFront, HttpPostedFileBase INEBack, int[] TipoComprobante, DateTime[] FechaEmisionComprobante, string ExitController = "", string Caller = "", string ArchivoComprobanteBase64 = "", string INEFrontBase64 = "", string INEBackBase64 = "", FormCollection form = null)
        {

            ViewBag.Error = false;

            ViewBag.Action = "CreateEx";
            ViewBag.Country = _ComboBoxExtensions.GetCountry(true);
            ViewBag.Title = Resource.Catalog + ": " + Resource.Add + " " + Resource.Customer;

            vm.Activo = true;
            vm.ArchivoComprobanteBase64 = ArchivoComprobanteBase64;
            ViewBag.ArchivoComprobanteBase64 = ArchivoComprobanteBase64;

            vm.INEFrontBase64 = INEFrontBase64;
            vm.INEBackBase64 = INEBackBase64;
            ViewBag.INEFrontBase64 = INEFrontBase64;
            ViewBag.INEBackBase64 = INEBackBase64;

            ViewBag.Caller = Caller;
            ViewBag.ExitController = ExitController;

            // Un solo comprobante
            ViewBag.TipoComprobante = 0;
            if (TipoComprobante.Count() == 1)
            {
                vm.TipoComprobante = TipoComprobante[0];
                ViewBag.TipoComprobante = TipoComprobante[0];
            }

            bool DataOK = true;

            var city = _CatCityRepository.GetSingle(a => a.Id == vm.Cat_CityId);
            if (city != null)
            {
                vm.DirCiudad = city.Name;
                vm.DirEstado = city.State.Name;
            }
            else
            {
                ModelState.AddModelError("DirCiudad", string.Format("{0} {1}", Resource.Information, "Ciudad inválida."));
                DataOK = false;
            }

            if (Caller == "MetaMap")
            {
                if (string.IsNullOrEmpty(vm.INEFrontBase64))
                {
                    ModelState.AddModelError("INEFront", Resource.Required);
                    DataOK = false;
                }
                if (string.IsNullOrEmpty(vm.INEBackBase64))
                {
                    ModelState.AddModelError("INEFront", Resource.Required);
                    DataOK = false;
                }
            }
            else
            {
                if (string.IsNullOrEmpty(INEFrontBase64) && INEFront is null)
                {
                    ModelState.AddModelError("INEFront", Resource.Required);
                    DataOK = false;
                }

                if (string.IsNullOrEmpty(INEBackBase64) && INEBack is null)
                {
                    ModelState.AddModelError("INEBack", Resource.Required);
                    DataOK = false;
                }
            }


            if (!string.IsNullOrEmpty(vm.Email))
            {
                if (!IsMailValid(vm.Email))
                {
                    ModelState.AddModelError("Email", Resource.EmailInvalid);
                    DataOK = false;
                }
            }

            if (string.IsNullOrEmpty(vm.Genero))
            {
                ModelState.AddModelError("Genero", Resource.Required);
                DataOK = false;
            }


            if (_CheckIfExists("INE", vm.INE))
            {
                ModelState.AddModelError("INE", string.Format("{0} {1}", Resource.Information, Resource.Duplicated));
                DataOK = false;
            }

            if (_CheckIfExists("CURP", vm.CURP))
            {
                ModelState.AddModelError("CURP", string.Format("{0} {1}", Resource.Information, Resource.Duplicated));
                DataOK = false;
            }

            if (_CheckIfExists("Telefono", vm.Telefono))
            {
                ModelState.AddModelError("Telefono", string.Format("{0} {1}", Resource.Information, Resource.Duplicated));
                DataOK = false;
            }


            if (ExisteDireccion(vm))
            {
                ModelState.AddModelError("DirColonia", string.Format("{0} {1}", Resource.Information, Resource.Duplicated));
                DataOK = false;
            }

            if (DataOK)
            {

                try
                {

                    int IdentityVerificationProvider = CreditParams.ParamValueInteger("Operacion", "IdentityVerificationProvider");


                    vm.Cat_CompanyId = CurrentCompanyId;
                    CreCliente cliente = new CreCliente();
                    cliente.SetData(vm, CurrentUserId, true);
                    _CreClienteRepository.Add(cliente);
                    _unitOfWork.Commit();

                    //if (Caller == "MetaMap")
                    //{
                    //    ImagenINE(vm.INEFrontBase64, cliente.Id);
                    //    ImagenINE(vm.INEBackBase64, cliente.Id);
                    //}
                    //else
                    //{
                    //    ImagenINE(INEFront, cliente.Id);
                    //    ImagenINE(INEBack, cliente.Id);
                    //}

                    switch (IdentityVerificationProvider)
                    {
                        case 0:
                            ImagenINE(vm.INEFrontBase64, cliente.Id);
                            ImagenINE(vm.INEBackBase64, cliente.Id);
                            break;
                        case 1:
                            ImagenesINETruora(cliente.Id, vm.TruoraProcessId);
                            break;
                        default:
                            ImagenINE(INEFront, cliente.Id);
                            ImagenINE(INEBack, cliente.Id);
                            break;
                    }


                    Referencias(vm.Referencias, cliente.Id);

                    _unitOfWork.Commit();

                    if (!string.IsNullOrEmpty(ArchivoComprobanteBase64))
                    {
                        ArchivoComprobanteDomicilio(ArchivoComprobanteBase64, cliente.Id, ViewBag.TipoComprobante, FechaEmisionComprobante[0]);
                    }

                    _unitOfWork.Commit();


                    switch (IdentityVerificationProvider)
                    {
                        case 0:
                            var cm = _ClienteMetaMapRepository.GetSingle(a => a.ClienteId == cliente.Id);
                            if (cm == null)
                            {
                                CreCliente_MetaMap mp = new CreCliente_MetaMap
                                {
                                    ClienteId = cliente.Id,
                                    MetaMapReferencia = vm.MetaMap.MetaMapReferencia,
                                    MetaMapReferenciaId = vm.MetaMap.MetaMapReferenciaId
                                };
                                _ClienteMetaMapRepository.Add(mp);
                            }
                            break;
                        case 1:
                            // TODO
                            // Agregar referencia del cliente recién creado
                            // a la tabla Tb_Cre_TruoraReferencia
                            if (vm.TruoraProcessId != null)
                            {
                                Cre_TruoraReferencia TruoraReferencia = _CreTruoraRepository.GetSingle(a => a.ProcessId == vm.TruoraProcessId);
                                if (TruoraReferencia != null)
                                {
                                    TruoraReferencia.CreClienteId_Ref = cliente.Id;
                                    TruoraReferencia.Modified_Date = DateTime.Now;
                                    TruoraReferencia.Modified_User = CurrentUserId;
                                    _CreTruoraRepository.Edit(TruoraReferencia);

                                }
                            }

                            break;
                        default:
                            break;
                    }


                    //  MetaMap
                    if (vm.MetaMap != null)
                    {
                        var cm = _ClienteMetaMapRepository.GetSingle(a => a.ClienteId == cliente.Id);
                        if (cm == null)
                        {
                            CreCliente_MetaMap mp = new CreCliente_MetaMap
                            {
                                ClienteId = cliente.Id,
                                MetaMapReferencia = vm.MetaMap.MetaMapReferencia,
                                MetaMapReferenciaId = vm.MetaMap.MetaMapReferenciaId
                            };
                            _ClienteMetaMapRepository.Add(mp);
                        }
                    }

                    _unitOfWork.Commit();

                    PonderacionCliente(cliente.Id, form);

                    return RedirectToAction("CustomerCreated", new { Id = _sqids.Encode(cliente.Id), ec = ExitController });


                }
                catch (DbEntityValidationException ee)
                {
                    CreditPOSHelper.LogError("Customer.CreateEx: " + ee.GetEntityValidationErrors(), CurrentUserId, CurrentCompanyId, "Credit.Customer.CreateEx");
                }
                catch (Exception ex) { CreditPOSHelper.LogError("Customer.CreateEx :" + ex.GetaAllMessages(), CurrentUserId, CurrentCompanyId, "Credit.Customer.CreateEx"); }
            }

            ViewBag.CreditStep = 1;

            var metaMapReferencia = _MetaMapReferenciaRepository.GetSingle(a => a.Referencia == vm.MetaMap.MetaMapReferencia);
            if (metaMapReferencia != null)
            {
                ViewBag.MetaMapVerificationId = metaMapReferencia.MetaMapVerification_Id;
            }

            ViewBag.MesesAntiguedadComprobante = CreditParams.ParamValueInteger("ParametrosGenerales", "MesesAntiguedadComprobante");
            ViewBag.MesesVigenciaComprobanteDomicilio = CreditParams.ParamValueInteger("ParametrosGenerales", "MesesAntiguedadComprobante");

            ViewBag.Error = true;

            return View("CustomerEx", vm);
        }

        public ActionResult CustomerCreated(string Id, string ec = "")
        {

            if (string.IsNullOrEmpty(Id))
            {
                return RedirectToAction("Index", ec);
            }

            int ClienteId = _sqids.Decode(Id)[0];
            var cliente = _CreClienteRepository.GetSingle(a => a.Id == ClienteId);
            if (cliente == null)
            {
                return RedirectToAction("Index", ec);
            }
            ViewBag.CURP = cliente.CURP;
            ViewBag.ExitController = ec;
            CreClienteVM vm = new CreClienteVM(cliente);
            ViewBag.ClienteApp = false;
            ViewBag.CreditStep = 1;

            return View(vm);
        }

        private bool _CheckIfExists(string Param, string Value)
        {
            bool _exists = false;
            try
            {
                switch (Param.ToUpper())
                {
                    case "CURP":
                        _exists = _CreClienteRepository.GetSingle(a => a.CURP == Value) != null;
                        break;
                    case "INE":
                        _exists = _CreClienteRepository.GetSingle(a => a.INE == Value) != null;
                        break;
                    case "TELEFONO":
                        _exists = _CreClienteRepository.GetSingle(a => a.Telefono == Value) != null;
                        break;
                }
            }
            catch { _exists = true; }
            return _exists;

        }

        private IEnumerable<SelectListItem> ComboColonias(List<string> colonias)
        {
            foreach (var item in colonias.OrderBy(a => a))
            {
                yield return new SelectListItem
                {
                    Text = item
                    ,
                    Value = item
                    ,
                    Selected = false
                };
            }
        }

        public bool IsMailValid(string emailaddress)
        {
            try
            {
                return emailaddress.IsMail();
            }
            catch { }
            {
                return false;
            }
        }

        [HttpPost]
        public ActionResult GetStatesForCountry(int country)
        {
            return Json(_ComboBoxExtensions.GetState(country, true));
        }

        [HttpPost]
        public ActionResult GetCitysForState(int state)
        {
            return Json(_ComboBoxExtensions.GetCity(state, true));
        }


        private bool ExisteDireccion(CreClienteExVM vm)
        {
            bool result = false;

            try
            {
                var direccion = _CreClienteRepository.FindBy(
                    a => (a.DirCalle.Trim().ToUpper() == vm.DirCalle.Trim().ToUpper())
                    && (a.DirCol.Trim().ToUpper() == vm.DirCol.Trim().ToUpper())
                    && (a.DirCiudad.Trim().ToUpper() == vm.DirCiudad.Trim().ToUpper())
                    && (a.CodigoPostal.Trim().ToUpper() == vm.CodigoPostal.Trim().ToUpper())
                    && (a.DirEstado.Trim().ToUpper() == vm.DirEstado.Trim().ToUpper())
                    );
                if (direccion != null)
                {
                    if (direccion.Count() >= 2)
                    {
                        result = true;
                    }
                }
            }
            catch { result = false; }
            return result;
        }

        private void ImagenINE(HttpPostedFileBase Archivo, int ClienteId)
        {
            if (Archivo is null) return;

            var NombreArchivo = Path.GetFileName(Archivo.FileName);
            if (NombreArchivo.Length > 0)
            {
                try
                {
                    if (GuardarArchivoCliente(Archivo, ClienteId, "Identificacion"))
                    {

                        // Desactivar archivos anteriores
                        foreach (var comprobante in _ComprobanteRepository.FindBy(a => a.ClienteId_FK == ClienteId && a.Tipo == TipoComprobante.INE))
                        {
                            comprobante.Activo = false;
                        }
                        _UnitOfWork.Commit();

                        CreComprobantes Comprobante = new CreComprobantes();
                        Comprobante.Activo = true;
                        Comprobante.ClienteId_FK = ClienteId;
                        Comprobante.ImagePath = NombreArchivo;
                        Comprobante.Tipo = TipoComprobante.INE;
                        Comprobante.Vigencia = DateTime.Now.AddMonths(MesesVigencia(Comprobante.Tipo));
                        Comprobante.Created_User = CurrentUserId;
                        Comprobante.Created_Date = DateTime.Now;
                        _ComprobanteRepository.Add(Comprobante);
                    }
                }
                catch { }
            }

        }

        private void Referencias(List<CreReferenciasVM> Referencias, int ClienteId)
        {
            try
            {
                foreach (var Item in Referencias)
                {
                    CreReferencias NewEntity;
                    if (Item.Id == -1)
                    {
                        NewEntity = new CreReferencias();
                        Item.ClienteId_FK = ClienteId;
                        NewEntity.SetData(Item, CurrentUserId, true);
                        _ReferenciasRepository.Add(NewEntity);
                    }
                    else
                    {
                        NewEntity = _ReferenciasRepository.GetSingle(a => a.Id == Item.Id);
                        if (NewEntity != null)
                        {
                            NewEntity.SetData(Item, CurrentUserId, false);
                            _ReferenciasRepository.Edit(NewEntity);
                        }
                    }
                }
            }
            catch { }

        }

        private void Referencias(List<CreReferenciasExVM> Referencias, int ClienteId)
        {
            try
            {
                foreach (var Item in Referencias)
                {
                    if (Item.Cat_CityId != 0)
                    {
                        CreReferencias NewEntity;
                        if (Item.Id == -1)
                        {
                            NewEntity = new CreReferencias();
                            Item.ClienteId_FK = ClienteId;
                            NewEntity.SetData(Item, CurrentUserId, true);
                            _ReferenciasRepository.Add(NewEntity);
                        }
                        else
                        {
                            NewEntity = _ReferenciasRepository.GetSingle(a => a.Id == Item.Id);
                            if (NewEntity != null)
                            {
                                NewEntity.SetData(Item, CurrentUserId, false);
                                _ReferenciasRepository.Edit(NewEntity);
                            }
                        }
                    }
                }
            }
            catch { }

        }

        private void ImagenINE(string ImageSrc, int ClienteId)
        {
            try
            {
                // Desactivar archivos anteriores
                foreach (var comprobante in _ComprobanteRepository.FindBy(a => a.ClienteId_FK == ClienteId && a.Tipo == TipoComprobante.INE))
                {
                    comprobante.Activo = false;
                }
                _UnitOfWork.Commit();

                var folder = CreditFolderPaths.CustomerPersonalProofFolder(CurrentCompanyId, ClienteId);
                var imgSrc = GetSaveImage(ImageSrc, folder);

                CreComprobantes Comprobante = new CreComprobantes();
                Comprobante.Activo = true;
                Comprobante.ClienteId_FK = ClienteId;
                Comprobante.ImagePath = imgSrc;// ImageSrc;
                Comprobante.Tipo = TipoComprobante.INE;
                Comprobante.Vigencia = DateTime.Now.AddMonths(MesesVigencia(Comprobante.Tipo));
                Comprobante.Created_User = CurrentUserId;
                Comprobante.Created_Date = DateTime.Now;
                _ComprobanteRepository.Add(Comprobante);
            }
            catch { }

        }

        private void ArchivoComprobanteDomicilio(string ArchivoComprobanteBase64, int ClienteId, int TipoComprobante, DateTime FechaEmisionComprobante)
        {

            if (string.IsNullOrEmpty(ArchivoComprobanteBase64))
            {
                return;
            }
            var img = Helpers.Utilities.Base64ToImage(ArchivoComprobanteBase64);
            string NombreArchivo = Guid.NewGuid().ToString() + ".jpg";
            try
            {
                if (GuardarArchivoCliente(img, NombreArchivo, ClienteId, "Direccion"))
                {
                    // Desactivar archivos anteriores
                    var TipoComprobanteEnum = (TipoComprobante)Enum.ToObject(typeof(TipoComprobante), TipoComprobante);
                    var comprobantes = _ComprobanteRepository.FindBy(a => a.ClienteId_FK == ClienteId && a.Tipo == TipoComprobanteEnum);
                    if (comprobantes != null)
                    {
                        foreach (var comprobante in comprobantes)
                        {
                            comprobante.Activo = false;
                        }
                    }
                    _UnitOfWork.Commit();


                    CreComprobantes Comprobante = new CreComprobantes();
                    Comprobante.Activo = true;
                    Comprobante.ClienteId_FK = ClienteId;
                    Comprobante.ImagePath = NombreArchivo;
                    Comprobante.Tipo = (TipoComprobante)Enum.ToObject(typeof(TipoComprobante), TipoComprobante);
                    Comprobante.Vigencia = DateTime.Now.AddMonths(MesesVigencia(Comprobante.Tipo));
                    Comprobante.Created_User = CurrentUserId;
                    Comprobante.Created_Date = DateTime.Now;
                    Comprobante.FechaEmision = FechaEmisionComprobante;
                    _ComprobanteRepository.Add(Comprobante);
                }
            }
            catch (Exception ex) { }

        }

        private bool GuardarArchivoCliente(HttpPostedFileBase Archivo, int ClienteId, string Tipo)
        {
            bool result = true;
            try
            {
                string Folder = CreditFolderPaths.ValorParametro("RutaArchivos", "RutaArchivosCliente" + Tipo);
                Folder = Folder.Replace("[CompanyId]", CurrentCompanyId.ToString());
                Folder = Folder.Replace("[CustomerId]", ClienteId.ToString());
                Folder = Folder.Replace("~", "");
                Directory.CreateDirectory(Server.MapPath(Folder));
                string FilePath = Folder + "/" + Archivo.FileName;
                string fullPath = Server.MapPath(FilePath);
                Archivo.SaveAs(fullPath);
            }
            catch { result = false; }

            return result;
        }

        private bool GuardarArchivoCliente(System.Drawing.Image Archivo, string NombreArchivo, int ClienteId, string Tipo)
        {
            bool result = true;
            try
            {
                string Folder = CreditFolderPaths.ValorParametro("RutaArchivos", "RutaArchivosCliente" + Tipo);
                Folder = Folder.Replace("[CompanyId]", CurrentCompanyId.ToString());
                Folder = Folder.Replace("[CustomerId]", ClienteId.ToString());
                Folder = Folder.Replace("~", "");
                Directory.CreateDirectory(Server.MapPath(Folder));
                string FilePath = Folder + "/" + NombreArchivo;
                string fullPath = Server.MapPath(FilePath);
                Archivo.Save(fullPath);
            }
            catch { result = false; }

            return result;
        }

        private int MesesVigencia(TipoComprobante Tipo)
        {
            switch (Tipo)
            {
                case TipoComprobante.INE:
                    return ValorParametroGeneral("ParametrosGenerales", "MesesVigenciaINE");
                default:
                    return ValorParametroGeneral("ParametrosGenerales", "MesesAntiguedadComprobante");
            }
        }

        private string GetSaveImage(string imgSrc, string folder)
        {
            string result = string.Empty;

            // https://media-cdn.prod.metamap.com/documents/production/edd33879-4bc5-4716-ab94-2605e87c1b3a.jpeg?Expires=1725751388&Policy=eyJTdGF0ZW1lbnQiOlt7IlJlc291cmNlIjoiaHR0cHM6Ly9tZWRpYS1jZG4ucHJvZC5tZXRhbWFwLmNvbS9kb2N1bWVudHMvcHJvZHVjdGlvbi9lZGQzMzg3OS00YmM1LTQ3MTYtYWI5NC0yNjA1ZTg3YzFiM2EuanBlZyIsIkNvbmRpdGlvbiI6eyJEYXRlTGVzc1RoYW4iOnsiQVdTOkVwb2NoVGltZSI6MTcyNTc1MTM4OH19fV19&Signature=H0wCo8AcF6sTt9lHfY6fN4BGs2fVhb92GQX2qe9EpazC0tus5G-vPgMSNvKgpa7HxqUIpPfqQ2Ysh23s9cYJ~F0cc35h1B1xz1V4ZvXXJWxzv0Sz-RoNUsDfI2VPAXKsE5uLBnFlQ0kt2atgAzSIPdIxPjnL-ed~0gVPY~V0I2UOpTVj~mc~U2h1sCXBeSTn1G7UP8TtEkfakQylP94w0QxCk~NZF8xBDC4Gj90fshMiSng-7ot5NgDaorYWiJjXbmkHUThbAbLqIdsQ8waA3cjrLHN65Zx1QpqN8SpkLzgYxRkt0pPJS4DHc~4~-Chnhv1QJ-h3y7f8He7kU9e37w__&Key-Pair-Id=K3UFJ5LH7J6562
            try
            {
                var n = string.Empty; // nombre de archivo
                var e = string.Empty; // extensión de archivo

                var f = imgSrc.IndexOf('?');
                if (f != -1)
                {
                    var g = imgSrc.Substring(0, f);

                    // nombre de archivo
                    var h = g.LastIndexOf('/');
                    if (h != -1)
                    {
                        n = g.Substring(h, g.Length - h);
                    }

                    if (!string.IsNullOrEmpty(n))
                    {
                        // extensión de archivo
                        var p = n.LastIndexOf('.');
                        if (p != -1)
                        {
                            e = n.Substring(p, n.Length - p);
                        }
                    }
                }

                if (!string.IsNullOrEmpty(n))
                {
                    string FilePath = folder + n;
                    IMetaMapService MetaMap = new MetaMapService();
                    var data = MetaMap.GetVerificationMedia(imgSrc);
                    Directory.CreateDirectory(Server.MapPath(folder));
                    string fullPath = Server.MapPath(FilePath);


                    System.IO.File.WriteAllBytes(fullPath, data);


                    //http://localhost:59785/Credit/Test/i



                    result = folder + n;
                }

            }
            catch (Exception ex) { result = string.Empty; }

            return result;

        }

        private int ValorParametroGeneral(string Categoria, string NombreParametro)
        {
            int result = 0;
            try
            {
                string valor = ValorParametro(Categoria, NombreParametro);
                if (!string.IsNullOrEmpty(valor))
                {
                    result = Convert.ToInt32(valor);
                }
            }
            catch { }
            return result;
        }

        private string ValorParametro(string Categoria, string NombreParametro)
        {
            string result = string.Empty;
            try
            {
                var CreParametro = _CreParametrosRepository.GetSingle(a => a.Nombre == NombreParametro && a.Categoria == Categoria);
                if (CreParametro != null)
                {
                    result = CreParametro.Valor;
                }
            }
            catch { }
            return result;

        }

        private void ImagenesINETruora(int ClienteId, string TruoraProcessId)
        {
            try
            {
                // Desactivar archivos anteriores
                foreach (var comprobante in _ComprobanteRepository.FindBy(a => a.ClienteId_FK == ClienteId && a.Tipo == TipoComprobante.INE))
                {
                    comprobante.Activo = false;
                }
                _UnitOfWork.Commit();

                var folder = CreditFolderPaths.CustomerPersonalProofFolder(CurrentCompanyId, ClienteId);

                var images = _TruoraService.GetMediaByProcess(TruoraProcessId);
                foreach (var img in images)
                {
                    var imgSrc = SaveImageFromTruora(img.Url, folder);
                    CreComprobantes Comprobante = new CreComprobantes();
                    Comprobante.Activo = true;
                    Comprobante.ClienteId_FK = ClienteId;
                    Comprobante.ImagePath = imgSrc;
                    Comprobante.Tipo = TipoComprobante.INE;
                    Comprobante.Vigencia = DateTime.Now.AddMonths(MesesVigencia(TipoComprobante.INE));
                    Comprobante.Created_User = CurrentUserId;
                    Comprobante.Created_Date = DateTime.Now;
                    _ComprobanteRepository.Add(Comprobante);
                }


            }
            catch { }

        }

        private string SaveImageFromTruora(string imgSrc, string folder)
        {
            string result = string.Empty;

            // https://media-cdn.prod.metamap.com/documents/production/edd33879-4bc5-4716-ab94-2605e87c1b3a.jpeg?Expires=1725751388&Policy=eyJTdGF0ZW1lbnQiOlt7IlJlc291cmNlIjoiaHR0cHM6Ly9tZWRpYS1jZG4ucHJvZC5tZXRhbWFwLmNvbS9kb2N1bWVudHMvcHJvZHVjdGlvbi9lZGQzMzg3OS00YmM1LTQ3MTYtYWI5NC0yNjA1ZTg3YzFiM2EuanBlZyIsIkNvbmRpdGlvbiI6eyJEYXRlTGVzc1RoYW4iOnsiQVdTOkVwb2NoVGltZSI6MTcyNTc1MTM4OH19fV19&Signature=H0wCo8AcF6sTt9lHfY6fN4BGs2fVhb92GQX2qe9EpazC0tus5G-vPgMSNvKgpa7HxqUIpPfqQ2Ysh23s9cYJ~F0cc35h1B1xz1V4ZvXXJWxzv0Sz-RoNUsDfI2VPAXKsE5uLBnFlQ0kt2atgAzSIPdIxPjnL-ed~0gVPY~V0I2UOpTVj~mc~U2h1sCXBeSTn1G7UP8TtEkfakQylP94w0QxCk~NZF8xBDC4Gj90fshMiSng-7ot5NgDaorYWiJjXbmkHUThbAbLqIdsQ8waA3cjrLHN65Zx1QpqN8SpkLzgYxRkt0pPJS4DHc~4~-Chnhv1QJ-h3y7f8He7kU9e37w__&Key-Pair-Id=K3UFJ5LH7J6562
            try
            {
                var n = string.Empty; // nombre de archivo
                var e = string.Empty; // extensión de archivo

                var f = imgSrc.IndexOf('?');
                if (f != -1)
                {
                    var g = imgSrc.Substring(0, f);

                    // nombre de archivo
                    var h = g.LastIndexOf('/');
                    if (h != -1)
                    {
                        n = g.Substring(h, g.Length - h);
                    }

                    if (!string.IsNullOrEmpty(n))
                    {
                        // extensión de archivo
                        var p = n.LastIndexOf('.');
                        if (p != -1)
                        {
                            e = n.Substring(p, n.Length - p);
                        }
                    }
                }

                if (!string.IsNullOrEmpty(n))
                {
                    string FilePath = folder + n;
                    IMetaMapService MetaMap = new MetaMapService();
                    var data = MetaMap.GetVerificationMedia(imgSrc);
                    Directory.CreateDirectory(Server.MapPath(folder));
                    string fullPath = Server.MapPath(FilePath);


                    System.IO.File.WriteAllBytes(fullPath, data);


                    //http://localhost:59785/Credit/Test/i



                    result = folder + n;
                }

            }
            catch (Exception ex) { result = string.Empty; }

            return result;

        }

        private void PonderacionCliente(int ClienteId_FK, FormCollection form)
        {

            if (form == null)
                return;

            var cliente = _CreClienteRepository.GetSingle(a => a.Id == ClienteId_FK);

            if (cliente == null)
                return;


            Dictionary<int, string> SelectedPoints = new Dictionary<int, string>();

            foreach (var ponderacion in _PonderacionService.GetClientPointsByCriteria())
            {
                string data = null;
                if (form["Ponderacion_" + ponderacion.CriterioId] != null)
                {
                    data = form["Ponderacion_" + ponderacion.CriterioId].ToString();
                    switch (ponderacion.CriterioId)
                    {
                        case (int)CriterioEvaluacionCliente.Edad:
                            cliente.DinamicoEdadValor = Convert.ToInt32(data);
                            break;
                        case (int)CriterioEvaluacionCliente.IngresosSemanal:
                            cliente.DinamicoIngresoSemanalValor = Convert.ToInt32(data);
                            break;
                        case (int)CriterioEvaluacionCliente.AntiguedadLaboral:
                            cliente.DinamicoAntiguedadLaboralValor = Convert.ToInt32(data);
                            break;
                        case (int)CriterioEvaluacionCliente.DependientesEconomicos:
                            cliente.DinamicoDependientesEconomicosValor = Convert.ToInt32(data);
                            break;


                        case (int)CriterioEvaluacionCliente.Ocupacion:
                            cliente.DinamicoOcupacionDescripcion = ponderacion.Items.FirstOrDefault(a => a.Id == Convert.ToInt32(data)).Valor;
                            cliente.DinamicoOcupacionValor = Convert.ToInt32(data);
                            break;

                        case (int)CriterioEvaluacionCliente.NivelEducativo:
                            cliente.DinamicoNivelEducativoDescripcion = ponderacion.Items.FirstOrDefault(a => a.Id == Convert.ToInt32(data)).Valor;
                            cliente.DinamicoNivelEducativoValor = Convert.ToInt32(data);
                            break;

                        case (int)CriterioEvaluacionCliente.EstadoCivil:
                            cliente.DinamicoEstadoCivilDescripcion = ponderacion.Items.FirstOrDefault(a => a.Id == Convert.ToInt32(data)).Valor;
                            cliente.DinamicoEstadoCivilValor = Convert.ToInt32(data);
                            break;

                        case (int)CriterioEvaluacionCliente.TipoVivienda:
                            cliente.DinamicoTipoViviendaDescripcion = ponderacion.Items.FirstOrDefault(a => a.Id == Convert.ToInt32(data)).Valor;
                            cliente.DinamicoTipoViviendaValor = Convert.ToInt32(data);
                            break;

                        case (int)CriterioEvaluacionCliente.ContratoLaboral:
                            cliente.DinamicoContratoLaboralDescripcion = ponderacion.Items.FirstOrDefault(a => a.Id == Convert.ToInt32(data)).Valor;
                            cliente.DinamicoContratoLaboralValor = Convert.ToInt32(data);
                            break;

                        case (int)CriterioEvaluacionCliente.SegundaIdentificacion:
                            cliente.DinamicoSegundaIdentificacionDescripcion = ponderacion.Items.FirstOrDefault(a => a.Id == Convert.ToInt32(data)).Valor;
                            cliente.DinamicoSegundaIdentificacionValor = Convert.ToInt32(data);
                            break;

                        default:
                            break;
                    }
                }
                SelectedPoints.Add(ponderacion.CriterioId, data);
            }

            _unitOfWork.Commit();

            //decimal points = _PonderacionService.CalculateClientPoints(SelectedPoints);


        }


    }
}