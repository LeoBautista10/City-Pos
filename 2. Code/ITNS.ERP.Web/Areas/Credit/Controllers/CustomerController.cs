using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using ITNS.ERP.Model;
using ITNS.ERP.Localization;
using ITNS.ERP.Web.ViewModels.Credit;
using ITNS.ERP.Web.Helpers.MappingEntitiesToVM;
using ITNS.ERP.Controllers;
using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Data.Infrastructure;
using ITNS.ERP.Web.ViewModels.Admin;
using ITNS.ERP.Data.Extensions;
using System.IO;
using ITNS.ERP.Web.Helpers;
using System.Text.RegularExpressions;
using ITNS.ERP.Web.Helpers.Credit;
using ITNS.ERP.Services.Credit.Info;
using ITNS.ERP.Services.Notification;
using ITNS.ERP.Web.Identity;
using System.Text;
using System.Security.Cryptography;
using Microsoft.AspNet.Identity;
using Microsoft.AspNet.Identity.EntityFramework;
using ITNS.ERP.Services.Credit.ViewModels.MetaMap;
using Newtonsoft.Json;
using ITNS.ERP.Services.Credit.Services;
using User = ITNS.ERP.Model.User;
using System.Data.Entity.Validation;
using System.Net.Mail;
using System.Data.Entity;
using ITNS.ERP.Services.Credit.ViewModels.Truora;
using System.Web.Helpers;
//using RestSharp;

namespace ITNS.ERP.Web.Areas.Credit.Controllers
{

    public class CustomerController : BaseController
    {
        private readonly INotificationServices _NotificationServices;
        private readonly IEntityBaseRepository<Cre_TruoraReferencia> _CreTruoraRepository;
        private readonly IEntityBaseRepository<City> _CatCityRepository;
        private readonly IEntityBaseRepository<Cre_MetaMapReferencia> _MetaMapReferenciaRepository;
        private readonly IEntityBaseRepository<User> _UserRepository;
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
            , IEntityBaseRepository<User> UserRepository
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
            , IPonderacionService PonderacionService
            , ITruoraService TruoraService
        ) : base(unitOfWork)
        {
            _CreTruoraRepository = CreTruoraRepository;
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
            _PonderacionService = PonderacionService;
            _TruoraService = TruoraService;
        }

        /*
         * Se modifica proceso de registro y edición de cliente para usar solamente funciones con terminación Ex.
         */

        [Authorize(Roles= "Admin, CRE_Admin, CRE_POSVenta")]
        public ActionResult Index() {

            int Vendedor = 0;
            if (User.IsInRole("CRE_POSVenta"))
            {
                Vendedor = CurrentUserId;
            }
            ViewBag.Vendedor = Vendedor;
            ViewBag.CRE_Admin = IsAdmin();

            ViewBag.Nombre = string.Empty;
            ViewBag.CURP = string.Empty;
            ViewBag.Telefono = string.Empty;

            List<CreCustomerIndexVM> vm = new List<CreCustomerIndexVM>();

            return View(vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin, CRE_Admin, CRE_POSVenta")]
        public ActionResult Index(string nombre = "", string curp = "", string telefono = "")
        {

            int Vendedor = 0;
            if (User.IsInRole("CRE_POSVenta"))
            {
                Vendedor = CurrentUserId;
            }
            ViewBag.Vendedor = Vendedor;
            ViewBag.CRE_Admin = IsAdmin();

            ViewBag.Nombre = nombre;
            ViewBag.CURP = curp;
            ViewBag.Telefono = telefono;


            List<CreCustomerIndexVM> resultado = new List<CreCustomerIndexVM>();
            if (!string.IsNullOrEmpty(nombre))
            {
                var PorNombre = new List<CreCustomerIndexVM>();
                foreach (var customer in _CreClienteRepository.All.AsNoTracking().ToList())
                    PorNombre.Add(new CreCustomerIndexVM(customer));

                foreach (var item in PorNombre.Where(a => a.NombreCompleto.ToUpper().Contains(nombre.ToUpper())))
                    resultado.Add(item);

            }
            if (!string.IsNullOrEmpty(curp))
            {
                foreach (var customer in _CreClienteRepository.All.AsNoTracking().Where(a => a.CURP.ToUpper().Contains(curp.ToUpper())))
                {
                    resultado.Add(new CreCustomerIndexVM(customer));
                }
            }
            if (!string.IsNullOrEmpty(telefono))
            {
                foreach (var customer in _CreClienteRepository.All.AsNoTracking().Where(a => a.Telefono.ToUpper().Contains(telefono.ToUpper())))
                {
                    resultado.Add(new CreCustomerIndexVM(customer));
                }
            }

            foreach(var vm in resultado)
            {
                var truora = _CreTruoraRepository.All.AsNoTracking().Where(a => a.CreClienteId_Ref == vm.Id).FirstOrDefault();
                if (truora != null)
                {
                    vm.ProveedorIdentidad = "Truora";
                }

            }

            return View(resultado);
        }

        public ActionResult Today(DateTime? date = null)
        {
            DateTime dt = date == null ? DateTime.Now : date.Value;
            DateTime StartDate = new DateTime(dt.Year, dt.Month, dt.Day);
            DateTime EndDate = StartDate.AddHours(23).AddMinutes(59).AddSeconds(59);
            List<CreCustomerIndexVM> resultado = new List<CreCustomerIndexVM>();
            foreach (var cliente in _CreClienteRepository.All.AsNoTracking().Where(a=> DbFunctions.TruncateTime(a.Created_Date) >= StartDate && DbFunctions.TruncateTime(a.Created_Date) <= EndDate))
                resultado.Add(new CreCustomerIndexVM(cliente));

            ViewBag.Date = dt;

            return View(resultado);
        }

        [Authorize(Roles = "Admin")]
        public ActionResult New()
        {

            ViewBag.Action = "Create";
            ViewBag.Controller = "Customer";
            ViewBag.ExitController = "Customer";

            CreClienteVM vM = new CreClienteVM { FechaNacimiento = DateTime.Now };
            vM.Referencias.Add(new CreReferenciasVM());
            vM.Referencias.Add(new CreReferenciasVM());

            ViewBag.Country = _ComboBoxExtensions.GetCountry(true);
            ViewBag.MesesAntiguedadComprobante = CreditParams.ParamValueInteger("ParametrosGenerales", "MesesAntiguedadComprobante");
            ViewBag.Title = Resource.Catalog + ": " + Resource.Add + " " + Resource.Customer;

            ViewBag.MesesVigenciaComprobanteDomicilio = CreditParams.ParamValueInteger("ParametrosGenerales", "MesesVigenciaComprobanteDomicilio");

            ViewBag.CreditStep = 1;

            return View("Customer", vM);
        }

        [Authorize(Roles = "Admin")]
        public ActionResult CreateEx()
        {

            ViewBag.Action = "Create";
            ViewBag.Controller = "Customer";
            ViewBag.ExitController = "Customer";

            CreClienteExVM vM = new CreClienteExVM { FechaNacimiento = DateTime.Now };
            vM.Referencias.Add(new CreReferenciasExVM());
            vM.Referencias.Add(new CreReferenciasExVM());

            ViewBag.Country = _ComboBoxExtensions.GetCountry(true);
            ViewBag.MesesAntiguedadComprobante = CreditParams.ParamValueInteger("ParametrosGenerales", "MesesAntiguedadComprobante");
            ViewBag.Title = Resource.Catalog + ": " + Resource.Add + " " + Resource.Customer;

            ViewBag.MesesVigenciaComprobanteDomicilio = CreditParams.ParamValueInteger("ParametrosGenerales", "MesesVigenciaComprobanteDomicilio");

            ViewBag.CreditStep = 1;

            return View("CustomerEx", vM);
        }

        [Authorize(Roles = "Admin, CRE_Admin, CRE_POSVenta")]
        public ActionResult Create(string Id = "")
        {

            ViewBag.Action = "Create";
            ViewBag.Controller = "Customer";
            ViewBag.ExitController = "Customer";

            if (!string.IsNullOrEmpty(Id))
            {
                ViewBag.ExitController = "Eval";
                if (_CreClienteRepository.GetSingle(a => a.CURP == Id) != null)
                {
                    ViewBag.Error = "Ya existe un cliente con esta CURP.";
                    return View("CreditGenericError");
                }
            }

            CreClienteVM vM = new CreClienteVM { FechaNacimiento = DateTime.Now };
            vM.CURP = Id;
            vM.Referencias.Add(new CreReferenciasVM());
            vM.Referencias.Add(new CreReferenciasVM());

            ViewBag.Country = _ComboBoxExtensions.GetCountry(true);
            ViewBag.MesesAntiguedadComprobante = CreditParams.ParamValueInteger("ParametrosGenerales", "MesesAntiguedadComprobante");
            ViewBag.Title = Resource.Catalog + ": " + Resource.Add + " " + Resource.Customer;

            ViewBag.CreditStep = 1;
            ViewBag.AntiguedadAceptadaComprobanteDomicilio = CreditParams.ParamValueInteger("ParametrosGenerales", "MesesVigenciaComprobanteDomicilio");

            ViewBag.ProofOfLifeInterval = CreditParams.ParamValueInteger("MetaMap", "ProofOfLifeInterval");
            ViewBag.ProofOfLifeAttempts = CreditParams.ParamValueInteger("MetaMap", "ProofOfLifeAttempts");



            return View("Customer", vM);
        }

        [Authorize(Roles = "Admin, CRE_Admin, CRE_POSVenta")]
        public ActionResult MetaMapCustomerA(FormCollection form)
        {

            ViewBag.Action = "Create";
            ViewBag.Controller = "Customer";
            ViewBag.ExitController = "Customer";

            CreClienteVM vm = new CreClienteVM();
            vm.Activo = true;
            vm.Nombre = form["Nombre"].ToString();
            vm.ApPaterno = form["ApPaterno"].ToString();
            vm.ApMaterno = form["ApMaterno"].ToString();
            vm.CURP = form["CURP"].ToString();
            vm.INE = form["INE"].ToString();
            vm.RFC = string.Empty;
            vm.FechaNacimiento = Convert.ToDateTime(form["FechaNacimiento"].ToString());
            vm.DirCalle = form["DirCalle"].ToString();

            vm.Referencias.Add(new CreReferenciasVM());
            vm.Referencias.Add(new CreReferenciasVM());

            ViewBag.Country = _ComboBoxExtensions.GetCountry(true);
            ViewBag.MesesAntiguedadComprobante = CreditParams.ParamValueInteger("ParametrosGenerales", "MesesAntiguedadComprobante");
            ViewBag.Title = Resource.Catalog + ": " + Resource.Add + " " + Resource.Customer;

            ViewBag.CreditStep = 1;
            ViewBag.AntiguedadAceptadaComprobanteDomicilio = CreditParams.ParamValueInteger("ParametrosGenerales", "MesesVigenciaComprobanteDomicilio");

            ViewBag.ProofOfLifeInterval = CreditParams.ParamValueInteger("MetaMap", "ProofOfLifeInterval");
            ViewBag.ProofOfLifeAttempts = CreditParams.ParamValueInteger("MetaMap", "ProofOfLifeAttempts");


            return View("Customer", vm);
        }

        [Authorize(Roles = "Admin, CRE_Admin, CRE_POSVenta")]
        public ActionResult Create(MetaMapReferenciaVM mapReferenciaVM)
        {

            ViewBag.Action = "Create";
            ViewBag.Controller = "Customer";
            ViewBag.ExitController = "Customer";


            CreClienteVM vm = new CreClienteVM();

            IMetaMapService MetaMap = new MetaMapService();
            ResultVerificationsVM mp = MetaMap.GetResultVerifications(mapReferenciaVM.VerificationId);

            if (mp!=null)
            {
                vm.Nombre = mp.Nombres;
                vm.ApMaterno = mp.Apellidos;
                vm.Activo = true;
                vm.CURP = mp.CURP;
                vm.DirCalle = mp.Direccion;
                vm.FechaNacimiento = mp.FechaNacimiento;
                vm.INE = mp.NumeroIne;
            }


            vm.Referencias.Add(new CreReferenciasVM());
            vm.Referencias.Add(new CreReferenciasVM());

            ViewBag.Country = _ComboBoxExtensions.GetCountry(true);
            ViewBag.MesesAntiguedadComprobante = CreditParams.ParamValueInteger("ParametrosGenerales", "MesesAntiguedadComprobante");
            ViewBag.Title = Resource.Catalog + ": " + Resource.Add + " " + Resource.Customer;

            ViewBag.CreditStep = 1;
            ViewBag.AntiguedadAceptadaComprobanteDomicilio = CreditParams.ParamValueInteger("ParametrosGenerales", "MesesVigenciaComprobanteDomicilio");

            ViewBag.ProofOfLifeInterval = CreditParams.ParamValueInteger("MetaMap", "ProofOfLifeInterval");
            ViewBag.ProofOfLifeAttempts = CreditParams.ParamValueInteger("MetaMap", "ProofOfLifeAttempts");


            return View("Customer", vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin, CRE_Admin, CRE_POSVenta")]
        public ActionResult Data(string MetaMapData)
        {

            ViewBag.Action = "Create";
            ViewBag.Controller = "Customer";
            ViewBag.ExitController = "Eval";
            ViewBag.CURP_Duplicado = false;

            CreClienteVM vm = new CreClienteVM();

            try {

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

                    if (_CheckIfExists("CURP", vm.CURP))
                    {
                        ViewBag.CURP_Duplicado = true;
                    }

                    var metaMapReferencia = _MetaMapReferenciaRepository.GetSingle(a => a.Referencia == mp.metadata.Referencia);
                    if (metaMapReferencia != null)
                    {
                        ViewBag.MetaMapVerificationId = metaMapReferencia.MetaMapVerification_Id;
                    }

                }


                vm.Referencias.Add(new CreReferenciasVM());
                vm.Referencias.Add(new CreReferenciasVM());

                ViewBag.Country = _ComboBoxExtensions.GetCountry(true);
                ViewBag.MesesAntiguedadComprobante = CreditParams.ParamValueInteger("ParametrosGenerales", "MesesAntiguedadComprobante");
                ViewBag.Title = Resource.Catalog + ": " + Resource.Add + " " + Resource.Customer;
                ViewBag.Caller = "MetaMap";
                ViewBag.CreditStep = 1;

                ViewBag.MesesVigenciaComprobanteDomicilio = CreditParams.ParamValueInteger("ParametrosGenerales", "MesesVigenciaComprobanteDomicilio");

                ViewBag.Ponderaciones = null;
                if (CreditParams.ParamValueBoolean("Operacion", "UsarPonderacionCliente") == true)
                {
                    ViewBag.Ponderaciones = _PonderacionService.GetClientPointsByCriteria();
                }


                return View("Customer", vm);
            }
            catch(Exception ex) { CreditPOSHelper.LogError("Customer.Data: " + ex.GetaAllMessages() + " || MetaMapData: " + MetaMapData, CurrentUserId, CurrentCompanyId);  }

            return RedirectToAction("Error");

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

                ViewBag.Ponderaciones = null;
                if (CreditParams.ParamValueBoolean("Operacion", "UsarPonderacionCliente") == true)
                {
                    ViewBag.Ponderaciones = _PonderacionService.GetClientPointsByCriteria();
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
                CreditPOSHelper.LogError("Customer.DataTruoraEx: " + ee.GetEntityValidationErrors(), CurrentUserId, CurrentCompanyId, "Credit.Customer.DataTruoraEx");
            }
            catch (Exception ex) { CreditPOSHelper.LogError("Customer.DataTruoraEx: " + ex.GetaAllMessages() + " || TruoraData: " + TruoraData, CurrentUserId, CurrentCompanyId, "Credit.Customer.DataTruoraEx"); }

            return RedirectToAction("Error");

        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin, CRE_Admin, CRE_POSVenta")]
        public ActionResult DataTruoraRenovacionINEEx(string TruoraData)
        {

            ViewBag.Action = "UpdateCustomerINE";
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


                    var ClienteId_FK = 0;
                    var Cliente = _CreClienteRepository.All.AsNoTracking().Where(a => a.CURP == vm.CURP).FirstOrDefault(); 
                    if (Cliente != null)
                    {
                        ClienteId_FK = Cliente.Id; 
                        vm.Id = ClienteId_FK;
                        vm.MetaMap = Cliente.CreCliente_MetaMap.FirstOrDefault(a=>a.ClienteId == ClienteId_FK);
                    }


                    vm.Genero = mp.Sexo;


                }


                vm.Referencias.Add(new CreReferenciasExVM());
                vm.Referencias.Add(new CreReferenciasExVM());

                ViewBag.Country = _ComboBoxExtensions.GetCountry(true);
                ViewBag.Title = Resource.Catalog + ": " + Resource.Add + " " + Resource.Customer;
                ViewBag.Caller = "Truora";
                ViewBag.CreditStep = 1;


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

                ViewBag.IdentityVerificationProvider = 1;

                return View("RenovacionINETruora", vm);
            }
            catch (DbEntityValidationException ee)
            {
                CreditPOSHelper.LogError("Customer.DataTruoraRenovacionEx: " + ee.GetEntityValidationErrors(), CurrentUserId, CurrentCompanyId, "Credit.Customer.DataTruoraRenovacionEx");
            }
            catch (Exception ex) { CreditPOSHelper.LogError("Customer.DataTruoraRenovacionEx: " + ex.GetaAllMessages() + " || TruoraData: " + TruoraData, CurrentUserId, CurrentCompanyId, "Credit.Customer.DataTruoraRenovacionEx"); }

            return RedirectToAction("Error");

        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin, CRE_Admin, CRE_POSVenta")]
        public ActionResult UpdateCustomerINE(CreClienteExVM vm)
        {

            int Id = vm.Id;
            bool DataOk = true;
            ViewBag.Error = false;

            //if (!ModelState.IsValid)
            //{
            //    DataOk = false;
            //}


            DataOk = ValidarDatos(vm, EsClienteNuevo: false);

            var ErrorReferencias = ValidarReferencias(vm.Referencias);
            foreach (var ErrorReferencia in ValidarReferencias(vm.Referencias))
            {
                DataOk = false;
                ModelState.AddModelError(ErrorReferencia, "Dato requerido.");
            }

            var city = _CatCityRepository.GetSingle(a => a.Id == vm.Cat_CityId);
            if (city != null)
            {
                vm.DirCiudad = city.Name;
                vm.DirEstado = city.State.Name;
            }
            else
            {
                ModelState.AddModelError("DirCiudad", string.Format("{0} {1}", Resource.Information, "Ciudad inválida."));
                DataOk = false;
            }


            if (DataOk)
            {
                try
                {
                    CreCliente cliente = _CreClienteRepository.GetSingle(a => a.Id == vm.Id);
                    if (cliente != null)
                    {
                        vm.Activo = true;
                        vm.CompanyId_FK = CurrentCompanyId;
                        cliente.SetData(vm, CurrentUserId, false);
                        _CreClienteRepository.Edit(cliente);
                        ImagenesINETruora(cliente.Id, vm.TruoraProcessId);
                        Referencias(vm.Referencias, cliente.Id);
                        _unitOfWork.Commit();
                        ViewBag.CURP = vm.CURP;


                        // Redireccionamiento con parámetro y AntiForgery
                        // para continuar el flujo del proceso

                        string formToken; string cookieToken;

                        AntiForgery.GetTokens(null, out cookieToken, out formToken);

                        Response.Cookies.Add(new HttpCookie("__RequestVerificationToken", cookieToken));

                        var data = new Dictionary<string, string>
                        {
                            { "CURP", vm.CURP },
                            { "__RequestVerificationToken", formToken }
                        };

                        var url = "/Credit/Eval/Customer";

                        var html = Utilities.RedirectPostForm(url, data);

                        return Content(html, "text/html");

                    }

                }
                catch (DbEntityValidationException ee)
                {
                    CreditPOSHelper.LogError("Customer.UpdateCustomerINE: " + ee.GetEntityValidationErrors(), CurrentUserId, CurrentCompanyId, "Credit.Customer.UpdateCustomerINE");
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError("", ex.Message); ViewBag.Error = true;
                    CreditPOSHelper.LogError("Customer.UpdateCustomerINE: " + ex.GetaAllMessages(), CurrentUserId, CurrentCompanyId, "Credit.Customer.UpdateCustomerINE");
                }
            }


            var oReferencias = vm.Referencias;
            vm = GetCustomerEx(Id);
            vm.Referencias = oReferencias;


            var erroresComoTexto = ModelState
    .Where(x => x.Value.Errors.Count > 0)
    .Select(x => $"{x.Key}: {string.Join(", ", x.Value.Errors.Select(e => e.ErrorMessage))}")
    .ToList();

            ViewBag.Errores = erroresComoTexto;


            ViewBag.Action = "UpdateCustomerINE";
            ViewBag.Country = _ComboBoxExtensions.GetCountry(true);
            ViewBag.PersonalProofPath = RutaImagenes(Id, "Identificacion");
            ViewBag.ProofOfAddress = RutaImagenes(Id, "Direccion");

            return View("RenovacionINETruora", vm);
        }



        [Authorize(Roles = "Admin, CRE_Admin, CRE_POSVenta")]
        public ActionResult DataM(string Id)
        {

            ViewBag.Action = "CreateM";
            ViewBag.Controller = "Customer";
            ViewBag.ExitController = "Eval";
            ViewBag.CURP_Duplicado = false;

            CreClienteMVM vm = new CreClienteMVM(); vm.CURP = Id;
            vm.FechaNacimiento = DateTime.Now;
            ViewBag.Country = _ComboBoxExtensions.GetCountry(true);
            ViewBag.Ponderaciones = _PonderacionService.GetClientPointsByCriteria();

            return View("CustomerM", vm);

        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin, CRE_Admin, CRE_POSVenta")]
        public ActionResult Create(CreClienteVM vm, HttpPostedFileBase[] ArchivoComprobante, HttpPostedFileBase INEFront, HttpPostedFileBase INEBack, int[] TipoComprobante, DateTime[] FechaEmisionComprobante, string ExitController = "", string Caller = "", string ArchivoComprobanteBase64 = "", string INEFrontBase64 = "", string INEBackBase64 = "")
        {

            ViewBag.Error = false;

            ViewBag.Action = "Create";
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
            if (TipoComprobante.Count()==1)
            {
                vm.TipoComprobante = TipoComprobante[0];
                ViewBag.TipoComprobante = TipoComprobante[0];
            }

            bool DataOK = true;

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


            if (string.IsNullOrEmpty(ArchivoComprobanteBase64))
            {
                foreach (var archivo in ArchivoComprobante)
                {
                    if (archivo is null)
                    {
                        ModelState.AddModelError("ArchivoComprobante", string.Format("{0} {1}", Resource.Information, Resource.Required));
                        DataOK = false;
                    }
                }
            }

            if (!AntiguedadComprobantes(FechaEmisionComprobante))
            {
                ModelState.AddModelError("FechaEmisionComprobante", "Fecha de emisión del comprobante");
                DataOK = false;
            }

            if(_CheckIfExists("INE",vm.INE))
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

            if (DataOK)
            {

                try
                {
                    var _referencias = ValidarReferencias(vm.Referencias);
                    if (_referencias.Count() > 0)
                    {
                        foreach (var _ref in _referencias)
                        {
                            ModelState.AddModelError("", _ref);
                        }
                    }
                    else
                    {


                        vm.Cat_CompanyId = CurrentCompanyId;
                        CreCliente cliente = new CreCliente();
                        vm.DirCiudad = " "; vm.DirEstado = " ";
                        cliente.SetData(vm, CurrentUserId, true);
                        _CreClienteRepository.Add(cliente);
                        _unitOfWork.Commit();
                        if (Caller == "MetaMap")
                        {
                            ImagenINE(vm.INEFrontBase64, cliente.Id);
                            ImagenINE(vm.INEBackBase64, cliente.Id);
                        } else
                        {
                            ImagenINE(INEFront, cliente.Id);
                            ImagenINE(INEBack, cliente.Id);
                        }

                        Referencias(vm.Referencias, cliente.Id);

                        _unitOfWork.Commit();

                        if (string.IsNullOrEmpty(ArchivoComprobanteBase64))
                        {
                            ArchivosComprobanteDomicilio(ArchivoComprobante, TipoComprobante, cliente.Id, FechaEmisionComprobante[0]);
                        } else
                        {
                            ArchivoComprobanteDomicilio(ArchivoComprobanteBase64, cliente.Id, ViewBag.TipoComprobante, FechaEmisionComprobante[0]);
                        }

                        _unitOfWork.Commit();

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

                        return RedirectToAction("CustomerCreated", new { Id = _sqids.Encode(cliente.Id), ec = ExitController });
                    }

                }
                catch (Exception ex) { CreditPOSHelper.LogError("Customer/Create :" + ex.GetaAllMessages(), CurrentUserId, CurrentCompanyId); }
            }

            ViewBag.CreditStep = 1;

            var metaMapReferencia = _MetaMapReferenciaRepository.GetSingle(a => a.Referencia == vm.MetaMap.MetaMapReferencia);
            if (metaMapReferencia != null)
            {
                ViewBag.MetaMapVerificationId = metaMapReferencia.MetaMapVerification_Id;
            }


            ViewBag.MesesAntiguedadComprobante = CreditParams.ParamValueInteger("ParametrosGenerales", "MesesAntiguedadComprobante");
            ViewBag.MesesVigenciaComprobanteDomicilio = CreditParams.ParamValueInteger("ParametrosGenerales", "MesesVigenciaComprobanteDomicilio");

            ViewBag.Error = true;

            return View("Customer", vm);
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
                } else
                {
                    var correo = _CreClienteRepository.All.AsNoTracking().Where(a => a.Email == vm.Email).FirstOrDefault();
                    if (correo != null)
                    {
                        ModelState.AddModelError("Email", Resource.Duplicated);
                        DataOK = false;
                    }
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

            if (!IsPhoneNumberValid(vm.Telefono)) {
                ModelState.AddModelError("Telefono", string.Format("{0} {1}", Resource.Information, Resource.Invalid));
                DataOK = false;

            }

            // 2026-03-09 Créditos Registro cliente Se elimina validación de dirección duplicada
            //if (ExisteDireccion(vm))
            //{
            //    ModelState.AddModelError("DirCol", string.Format("{0} {1}", Resource.Information, Resource.Duplicated));
            //    DataOK = false;
            //}

            if (string.IsNullOrEmpty(vm.CodigoPostal))
            {
                ModelState.AddModelError("CodigoPostal", string.Format("{0} {1}", Resource.Information, Resource.Required));
                DataOK = false;
            }

            if (!string.IsNullOrEmpty(vm.CodigoPostal))
            {
                if (vm.CodigoPostal.Length > 5)
                {
                    ModelState.AddModelError("CodigoPostal", string.Format("{0} {1}", Resource.Information, "El código postal debe ser de 5 caracteres."));
                    DataOK = false;
                }
                else {
                    var ubicacion = _CodigoPostalService.UbicacionPorCodigoPostal(Convert.ToInt32(vm.CodigoPostal));
                    if (ubicacion == null)
                    {
                        ModelState.AddModelError("CodigoPostal", string.Format("{0} {1}", Resource.Information, Resource.Invalid));
                        DataOK = false;
                    }
                }
            }

            var ErrorReferencias = ValidarReferencias(vm.Referencias);
            foreach (var ErrorReferencia in ValidarReferencias(vm.Referencias))
            {
                DataOK = false;
                ModelState.AddModelError(ErrorReferencia, "Dato requerido.");
            }


            if (DataOK)
            {

                try
                {


                    vm.Cat_CompanyId = CurrentCompanyId;
                    CreCliente cliente = new CreCliente();
                    cliente.SetData(vm, CurrentUserId, true);
                    _CreClienteRepository.Add(cliente);
                    _unitOfWork.Commit();

                    int IdentityVerificationProvider = CreditParams.ParamValueInteger("Operacion", "IdentityVerificationProvider");

                    switch(IdentityVerificationProvider)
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


                    switch (IdentityVerificationProvider) {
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

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin, CRE_Admin, CRE_POSVenta")]
        public ActionResult CreateM(CreClienteMVM vm, HttpPostedFileBase[] ArchivoComprobante, HttpPostedFileBase INEFront, HttpPostedFileBase selfie, int[] TipoComprobante, DateTime[] FechaEmisionComprobante, string ExitController = "", string INEFrontBase64 = "", string SelfieBase64 = "", FormCollection form = null)
        {

            ViewBag.Error = false;

            ViewBag.Action = "CreateM";
            ViewBag.Country = _ComboBoxExtensions.GetCountry(true);
            ViewBag.Title = Resource.Catalog + ": " + Resource.Add + " " + Resource.Customer;

            vm.Activo = true;

            vm.INEFrontBase64 = INEFrontBase64;
            ViewBag.INEFrontBase64 = INEFrontBase64;

            vm.SelfieBase64 = SelfieBase64;
            ViewBag.SelfieBase64 = SelfieBase64;

            ViewBag.ExitController = ExitController;

            bool DataOK = true;

            if (!ModelState.IsValid)
            {
                DataOK = false;
            }

            if (DataOK)
            {
                DataOK = ValidarDatos(vm);

                if (string.IsNullOrEmpty(INEFrontBase64) && INEFront is null)
                {
                    ModelState.AddModelError("INEFrontBase64", Resource.Required);
                    DataOK = false;
                }

                if (string.IsNullOrEmpty(SelfieBase64) && selfie is null)
                {
                    ModelState.AddModelError("SelfieBase64", Resource.Required);
                    DataOK = false;
                }

            }


            if (DataOK)
            {
                try
                {
                    var city = _CatCityRepository.GetSingle(a => a.Id == vm.Cat_CityId);
                    if (city != null)
                    {
                        vm.DirCiudad = city.Name;
                        vm.DirEstado = city.State.Name;
                    }
                    vm.Cat_CompanyId = CurrentCompanyId;
                    CreCliente cliente = new CreCliente();
                    cliente.SetData(vm, CurrentUserId, true);
                    _CreClienteRepository.Add(cliente);
                    _unitOfWork.Commit();
                    ImagenINE(INEFront, cliente.Id);
                    ImagenINE(selfie, cliente.Id);

                    _unitOfWork.Commit();

                    CreSolicitud solicitud = new CreSolicitud();
                    solicitud.ClienteId_FK = cliente.Id;
                    solicitud.ProductoId_FK = 1;
                    solicitud.CompanyId_FK = CurrentCompanyId;
                    solicitud.VendedorId_FK = CurrentUserId;
                    solicitud.WarehouseId_FK = CurrentUserWarehouseId;
                    solicitud.Created_Date = DateTime.Now;
                    solicitud.Created_User = CurrentUserId;

                    _CreSolicitudRepository.Add(solicitud);
                    _unitOfWork.Commit();

                    PonderacionCliente(cliente.Id, form);


                    return RedirectToAction("CustomerMCreated", new { Id = _sqids.Encode(solicitud.Id) });


                }
                catch (DbEntityValidationException ee)
                {
                    CreditPOSHelper.LogError("Customer.CreateM: " + ee.GetEntityValidationErrors(), CurrentUserId, CurrentCompanyId, "Credit.Customer.CreateM");
                }
                catch (Exception ex) { CreditPOSHelper.LogError("Customer.CreateM :" + ex.GetaAllMessages(), CurrentUserId, CurrentCompanyId, "Credit.Customer.CreateM"); }
            }


            ViewBag.Error = true;

            return View("CustomerM", vm);
        }

        public ActionResult CustomerMCreated(string Id)
        {
            ViewBag.Id = _sqids.Decode(Id)[0];
            return View();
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
            ViewBag.ClienteApp = string.IsNullOrEmpty(vm.Email) ? false : _CreateCreditUserAcccount(vm);
            ViewBag.CreditStep = 1;

            return View(vm);
        }

        [Authorize(Roles = "Admin, CRE_Admin")]
        public ActionResult Detail(int Id)
        {
            CreClienteVM vm = GetCustomer(Id);
            //CreCliente cliente = _CreClienteRepository.GetSingle(a => a.Id == Id);
            //if (cliente != null) {
            //    vm = new CreClienteVM(cliente);
            //    int referencias_faltantes = (2 - vm.Referencias.Count);
            //    for (var i = 1; i <= referencias_faltantes; i++) {
            //        vm.Referencias.Add(new CreReferenciasVM());
            //    }
            //}


            ViewBag.Action = "Detail";
            ViewBag.Country = _ComboBoxExtensions.GetCountry(true);
            ViewBag.PersonalProofPath = RutaImagenes(Id, "Identificacion");
            ViewBag.ProofOfAddress = RutaImagenes(Id, "Direccion");
            ViewBag.MesesAntiguedadComprobante = CreditParams.ParamValueInteger("ParametrosGenerales", "MesesAntiguedadComprobante");

            return View(vm);
        }

        [Authorize(Roles = "Admin, CRE_Admin")]
        public ActionResult EditA(int Id)
        {
            CreClienteVM vm = GetCustomer(Id);
            //CreCliente cliente = _CreClienteRepository.GetSingle(a => a.Id == Id);
            //if (cliente != null)
            //{
            //    vm = new CreClienteVM(cliente);
            //    int referencias_faltantes = (2 - vm.Referencias.Count);
            //    for (var i = 1; i <= referencias_faltantes; i++)
            //    {
            //        vm.Referencias.Add(new CreReferenciasVM());
            //    }
            //}
            ViewBag.Action = "Edit";
            ViewBag.Country = _ComboBoxExtensions.GetCountry(true);
            ViewBag.PersonalProofPath = RutaImagenes(Id, "Identificacion");
            ViewBag.ProofOfAddress = RutaImagenes(Id, "Direccion");
            ViewBag.MesesAntiguedadComprobante = CreditParams.ParamValueInteger("ParametrosGenerales", "MesesAntiguedadComprobante");
            ViewBag.MesesVigenciaComprobanteDomicilio = CreditParams.ParamValueInteger("ParametrosGenerales", "MesesVigenciaComprobanteDomicilio");

            if (!vm.Vigencia_INE)
            {
                IMetaMapService MetaMap = new MetaMapService();
                var referencia = MetaMap.InsertCreMetaMapReferencia(CurrentUserWarehouseId, CurrentUserId, null);
                ViewBag.MetaMapReferenciaId = referencia.Id;
                ViewBag.MetaMapReferencia = referencia.Referencia;

                ViewBag.MetaMapInterval = CreditParams.ParamValueInteger("MetaMap", "Interval");

                ViewBag.ProofOfLifeInterval = CreditParams.ParamValueInteger("MetaMap", "ProofOfLifeInterval");
                ViewBag.ProofOfLifeAttempts = CreditParams.ParamValueInteger("MetaMap", "ProofOfLifeAttempts");

            }

            return View("Customer", vm);
        }

        [Authorize(Roles = "Admin, CRE_Admin")]
        public ActionResult Edit(int Id)
        {
            CreClienteExVM vm = GetCustomerEx(Id);
            ViewBag.Action = "Edit";
            ViewBag.Country = _ComboBoxExtensions.GetCountry(true);
            ViewBag.PersonalProofPath = RutaImagenes(Id, "Identificacion");
            ViewBag.ProofOfAddress = RutaImagenes(Id, "Direccion");
            ViewBag.MesesAntiguedadComprobante = CreditParams.ParamValueInteger("ParametrosGenerales", "MesesAntiguedadComprobante");
            ViewBag.MesesVigenciaComprobanteDomicilio = CreditParams.ParamValueInteger("ParametrosGenerales", "MesesVigenciaComprobanteDomicilio");
            ViewBag.SolicitarRenovarDatos = CreditParams.ParamValueBoolean("Operacion", "SolicitarRenovarDatos");
            ViewBag.CreClienteId = Id;

            SetIdentityVerificationProvider();

            if (!vm.Vigencia_INE || CreditParams.ParamValueBoolean("Operacion", "SolicitarRenovarDatos") == true)
            {
                ViewBag.SolicitarRenovarDatos = true;
                SetIdentityVerificationProvider();
            }

            ViewBag.Ponderaciones = null;
            if (CreditParams.ParamValueBoolean("Operacion", "UsarPonderacionCliente") == true)
            {
                ViewBag.Ponderaciones = _PonderacionService.GetClientPointsByCriteria();
            }

            var truora = _CreTruoraRepository.All.AsNoTracking().Where(a => a.CreClienteId_Ref == vm.Id).FirstOrDefault();
            if (truora != null)
            {
                vm.ProveedorIdentidad = "Truora";
            }
            if (vm.MetaMap != null)
            {
                if (vm.MetaMap.MetaMapReferencia != null)
                {
                    vm.ProveedorIdentidad = "MetaMap";

                }
            }



            return View("CustomerEx", vm);
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin, CRE_Admin")]
        public ActionResult EditA(CreClienteVM vm, HttpPostedFileBase[] ArchivoComprobante, HttpPostedFileBase INEFront, HttpPostedFileBase INEBack, int[] TipoComprobante, DateTime[] FechaEmisionComprobante)
        {

            int Id = vm.Id;
            bool DataOk = true;
            ViewBag.Error = false;

            if (!AntiguedadComprobantes(FechaEmisionComprobante))
            {
                ModelState.AddModelError("FechaEmisionComprobante", "Fecha de emisión del comprobante");
                DataOk = false;
            }

            if (DataOk) {
                try
                {
                    var _referencias = ValidarReferencias(vm.Referencias);
                    if (_referencias.Count() > 0)
                    {
                        foreach (var _ref in _referencias)
                        {
                            ModelState.AddModelError("", _ref);
                        }
                    }
                    else
                    {
                        CreCliente cliente = _CreClienteRepository.GetSingle(a => a.Id == vm.Id);
                        if (cliente != null)
                        {
                            cliente.SetData(vm, CurrentUserId, false);
                            _CreClienteRepository.Edit(cliente);
                            ImagenINE(INEFront, cliente.Id);
                            ImagenINE(INEBack, cliente.Id);
                            Referencias(vm.Referencias, cliente.Id);
                            ArchivosComprobanteDomicilio(ArchivoComprobante, TipoComprobante, cliente.Id, FechaEmisionComprobante[0]);
                            _unitOfWork.Commit();
                            return RedirectToAction("Index");
                        }
                    }

                }
                catch (Exception ex) { ModelState.AddModelError("", ex.Message); ViewBag.Error = true; }
            }


            vm = GetCustomer(Id);

            ViewBag.Action = "Edit";
            ViewBag.Country = _ComboBoxExtensions.GetCountry(true);
            ViewBag.PersonalProofPath = RutaImagenes(Id, "Identificacion");
            ViewBag.ProofOfAddress = RutaImagenes(Id, "Direccion");
            ViewBag.MesesAntiguedadComprobante = CreditParams.ParamValueInteger("ParametrosGenerales", "MesesAntiguedadComprobante");
            ViewBag.MesesVigenciaComprobanteDomicilio = CreditParams.ParamValueInteger("ParametrosGenerales", "MesesVigenciaComprobanteDomicilio");

            return View("Customer", vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin, CRE_Admin")]
        public ActionResult Edit(CreClienteExVM vm, HttpPostedFileBase INEFront, HttpPostedFileBase INEBack, string ArchivoComprobanteBase64 = "", FormCollection form = null, HttpPostedFileBase[] ArchivoComprobante = null, int? TipoComprobante = null, DateTime[] FechaEmisionComprobante = null)
        {

            int Id = vm.Id;
            bool DataOk = true;
            ViewBag.Error = false;

            //if (!ModelState.IsValid)
            //{
            //    DataOk = false;
            //} 


            DataOk = ValidarDatos(vm, EsClienteNuevo: false);

            var city = _CatCityRepository.GetSingle(a => a.Id == vm.Cat_CityId);
            if (city != null)
            {
                vm.DirCiudad = city.Name;
                vm.DirEstado = city.State.Name;
            }
            else
            {
                ModelState.AddModelError("DirCiudad", string.Format("{0} {1}", Resource.Information, "Ciudad inválida."));
                DataOk = false;
            }

            if (string.IsNullOrEmpty(vm.Genero))
            {
                ModelState.AddModelError("Genero", "Género es requerido.");
                DataOk = false;
            }



            //var ErrorReferencias = ValidarReferencias(vm.Referencias);
            //foreach(var ErrorReferencia in ValidarReferencias(vm.Referencias))
            //{
            //    DataOk = false;
            //    ModelState.AddModelError(ErrorReferencia, "Dato requerido.");
            //}


            if (DataOk)
            {
                try
                {
                    CreCliente cliente = _CreClienteRepository.GetSingle(a => a.Id == vm.Id);
                    if (cliente != null)
                    {
                        cliente.SetData(vm, CurrentUserId, false);
                        _CreClienteRepository.Edit(cliente);
                        ImagenINE(INEFront, cliente.Id);
                        ImagenINE(INEBack, cliente.Id);
                        Referencias(vm.Referencias, cliente.Id);
                        if (!string.IsNullOrEmpty(ArchivoComprobanteBase64))
                        {
                            ArchivoComprobanteDomicilio(ArchivoComprobanteBase64, cliente.Id, TipoComprobante.Value, FechaEmisionComprobante[0]);
                        }
                        _unitOfWork.Commit();

                        PonderacionCliente(cliente.Id, form);

                        return RedirectToAction("Index");
                    }

                }
                catch (Exception ex) { ModelState.AddModelError("", ex.Message); ViewBag.Error = true; }
            }


            var oReferencias = vm.Referencias;
            vm = GetCustomerEx(Id);
            vm.Referencias = oReferencias;


            ViewBag.Error = true;
            ViewBag.Action = "Edit";
            ViewBag.Country = _ComboBoxExtensions.GetCountry(true);
            ViewBag.PersonalProofPath = RutaImagenes(Id, "Identificacion");
            ViewBag.ProofOfAddress = RutaImagenes(Id, "Direccion");
            ViewBag.MesesAntiguedadComprobante = CreditParams.ParamValueInteger("ParametrosGenerales", "MesesAntiguedadComprobante");
            ViewBag.MesesVigenciaComprobanteDomicilio = CreditParams.ParamValueInteger("ParametrosGenerales", "MesesVigenciaComprobanteDomicilio");
            //ViewBag.Ponderaciones = _PonderacionService.GetClientPointsByCriteria();

            return View("CustomerEx", vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin, CRE_Admin")]
        public ActionResult EditEx(CreClienteExVM vm, HttpPostedFileBase[] ArchivoComprobante, HttpPostedFileBase INEFront, HttpPostedFileBase INEBack, int[] TipoComprobante, DateTime[] FechaEmisionComprobante, FormCollection form = null)
        {

            int Id = vm.Id;
            bool DataOk = true;
            ViewBag.Error = false;

            if (!AntiguedadComprobantes(FechaEmisionComprobante))
            {
                ModelState.AddModelError("FechaEmisionComprobante", "Fecha de emisión del comprobante.");
                DataOk = false;
            }

            if (string.IsNullOrEmpty(vm.Genero))
            {
                ModelState.AddModelError("Genero", "Género es requerido.");
                DataOk = false;
            }

            if (!string.IsNullOrEmpty(vm.Email))
            {
                if (!IsMailValid(vm.Email))
                {
                    DataOk = false;
                    ModelState.AddModelError("Email", Resource.EmailInvalid);
                }
            }

            //var ErrorReferencias = ValidarReferencias(vm.Referencias);
            //foreach (var ErrorReferencia in ValidarReferencias(vm.Referencias))
            //{
            //    DataOk = false;
            //    ModelState.AddModelError(ErrorReferencia, "Dato requerido.");
            //}


            if (DataOk)
            {
                try
                {
                    CreCliente cliente = _CreClienteRepository.GetSingle(a => a.Id == vm.Id);
                    if (cliente != null)
                    {
                        cliente.SetData(vm, CurrentUserId, false);
                        _CreClienteRepository.Edit(cliente);
                        ImagenINE(INEFront, cliente.Id);
                        ImagenINE(INEBack, cliente.Id);
                        Referencias(vm.Referencias, cliente.Id);
                        ArchivosComprobanteDomicilio(ArchivoComprobante, TipoComprobante, cliente.Id, FechaEmisionComprobante[0]);
                        _unitOfWork.Commit();
                        PonderacionCliente(cliente.Id, form);
                        return RedirectToAction("Index");
                    }

                }
                catch (DbEntityValidationException ee)
                {
                    CreditPOSHelper.LogError("Customer.EditEx: " + ee.GetEntityValidationErrors(), CurrentUserId, CurrentCompanyId, "Credit.Customer.EditEx");
                }
                catch (Exception ex) 
                { 
                    ModelState.AddModelError("", ex.Message); ViewBag.Error = true;
                    CreditPOSHelper.LogError("Customer.EditEx: " + ex.GetaAllMessages(), CurrentUserId, CurrentCompanyId, "Credit.Customer.EditEx");
                }
            }


            var oReferencias = vm.Referencias;
            vm = GetCustomerEx(Id);
            vm.Referencias = oReferencias;


            ViewBag.Action = "EditEx";
            ViewBag.Country = _ComboBoxExtensions.GetCountry(true);
            ViewBag.PersonalProofPath = RutaImagenes(Id, "Identificacion");
            ViewBag.ProofOfAddress = RutaImagenes(Id, "Direccion");
            ViewBag.MesesAntiguedadComprobante = CreditParams.ParamValueInteger("ParametrosGenerales", "MesesAntiguedadComprobante");
            ViewBag.MesesVigenciaComprobanteDomicilio = CreditParams.ParamValueInteger("ParametrosGenerales", "MesesVigenciaComprobanteDomicilio");

            return View("Customer", vm);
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

        public ActionResult RenovarComprobante(string Id = "")
        {
            ViewBag.CURP = Id;
            ViewBag.MesesVigenciaComprobanteDomicilio = CreditParams.ParamValueInteger("ParametrosGenerales", "MesesAntiguedadComprobante");
            return View();
        }

        [HttpPost]
        public ActionResult RenovarComprobante(HttpPostedFileBase[] ArchivoComprobante, HttpPostedFileBase INEFront, HttpPostedFileBase INEBack, int TipoComprobante, DateTime[] FechaEmisionComprobante, string ArchivoComprobanteBase64 = "", string CURP = "")
        {

            bool DataOK = true;

            try
            {
                ViewBag.ArchivoComprobanteBase64 = ArchivoComprobanteBase64;
                ViewBag.MesesVigenciaComprobanteDomicilio = CreditParams.ParamValueInteger("ParametrosGenerales", "MesesAntiguedadComprobante");

                if (string.IsNullOrEmpty(ArchivoComprobanteBase64))
                {
                    foreach (var archivo in ArchivoComprobante)
                    {
                        if (archivo is null)
                        {
                            ModelState.AddModelError("ArchivoComprobante", string.Format("{0} {1}", Resource.Information, Resource.Required));
                            DataOK = false;
                        }
                    }
                }

                if (!AntiguedadComprobantes(FechaEmisionComprobante))
                {
                    ModelState.AddModelError("FechaEmisionComprobante", "Fecha de emisión del comprobante");
                    DataOK = false;
                }

                var cliente = _CreClienteRepository.GetSingle(a => a.CURP == CURP);
                if (cliente == null)
                {
                    DataOK = false;
                }

                ViewBag.CURP = cliente.CURP;

                if (DataOK)
                {
                    var comprobante = _ComprobanteRepository.FindBy(a => a.ClienteId_FK == cliente.Id).OrderByDescending(a => a.Created_Date).FirstOrDefault();
                    if (comprobante != null)
                    {
                        comprobante.Activo = false;
                        _unitOfWork.Commit();
                    }
                    ArchivoComprobanteDomicilio(ArchivoComprobanteBase64, cliente.Id, TipoComprobante, FechaEmisionComprobante[0]);

                    _unitOfWork.Commit();

                    return View("ComprobanteRenovado");
                }

            }
            catch { }

            return View(new { Id = CURP });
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


        [HttpPost]
        public ActionResult CheckIfExists(string Param, string Value)
        {
            var result = new {result = _CheckIfExists(Param, Value)};
            return Json(result);
        }

        public ActionResult App()
        {
            List<CreClienteVM> vm = new List<CreClienteVM>();
            foreach(var cliente in _CreClienteRepository.GetAll())
            {
                var clienteVM = new CreClienteVM(cliente);
                var _user = _UserRepository.GetSingle(a => a.UserName == cliente.Email);
                if (_user != null)
                {
                    clienteVM.AppAccountCreatedAt = _user.Created_Date;
                }
                vm.Add(clienteVM);
            }
            return View(vm);
        }

        public ActionResult MesesAntiguedadComprobanteDomicilio()
        {
            var result = new { meses = CreditParams.ParamValueInteger("ParametrosGenerales", "MesesVigenciaComprobanteDomicilio") };
            return Json(result);
        }

        public ActionResult UbicacionesPorCodigoPostal(int CodigoPostal)
        {
            var ubicaciones = _CodigoPostalService.UbicacionPorCodigoPostal(Convert.ToInt32(CodigoPostal));
            return Json(ubicaciones);
        }

        [Authorize(Roles = "Admin")]
        public ActionResult INE(int? Id)
        {
            List<string> imagenes = new List<string>();
            ViewBag.ComboClientes = ComboClientes(Id);
            if (Id!=null)
            {
                try
                {
                    CreCliente cliente = _CreClienteRepository.GetSingle(a => a.Id == Id);
                    if (cliente != null)
                    {
                        var ine = _ComprobanteRepository.FindBy(a => a.ClienteId_FK == Id && a.Tipo == TipoComprobante.INE).ToList();
                        if (ine != null)
                        {
                            foreach (var imagen in ine)
                            {
                                if (imagen.ImagePath.Contains("metamap.com"))
                                {
                                    var folder = CreditFolderPaths.CustomerPersonalProofFolder(CurrentCompanyId, Id.Value);
                                    var imgSrc = GetSaveImage(imagen.ImagePath, folder);
                                    if (!string.IsNullOrEmpty(imgSrc))
                                    {
                                        imagenes.Add(imgSrc);
                                        string NombreArchivo = NombreArchivoINE(imgSrc);
                                        if (!string.IsNullOrEmpty(NombreArchivo))
                                        {
                                            imagen.ImagePath = NombreArchivoINE(imgSrc);
                                            _ComprobanteRepository.Edit(imagen);
                                        }
                                    }
                                }
                            }
                            _unitOfWork.Commit();
                        }
                    }
                }
                catch { imagenes = new List<string>(); }
            }
            ViewBag.Imagenes = imagenes;
            return View();

        }

        [Authorize(Roles = "Admin, CRE_Admin")]
        public ActionResult Kardex(int? Id)
        {
            CreClienteVM vm = null;
            try
            {
                if (Id != null)
                {
                    var cliente = _CreClienteRepository.All.Where(a => a.Id == Id.Value).FirstOrDefault();
                    if (cliente != null)
                    {
                        vm = new CreClienteVM(cliente);
                        var truora = _CreTruoraRepository.All.AsNoTracking().Where(a => a.CreClienteId_Ref == vm.Id).FirstOrDefault();
                        if (truora != null)
                        {
                            vm.ProveedorIdentidad = "Truora";
                        }

                    }
                }
            }
            catch { }

            return View(vm);
        }

        public ActionResult GetTruoraImages(int ClienteId, string ProcessId)
        {
            return Json(GetTruoraMediaProcessResultVM(ClienteId, ProcessId));
        }

        public ActionResult ActualizarINETruora(int ClienteId, string TruoraProcessId)
        {
            try
            {
                ImagenesINETruora(ClienteId, TruoraProcessId);
            }
            catch { return Json(0); }
            return Json(1);
        }

        private List<TruoraMediaProcessResultVM> GetTruoraMediaProcessResultVM(int ClienteId, string ProcessId)
        {
            try
            {
                var folder = CreditFolderPaths.CustomerPersonalProofFolder(CurrentCompanyId, ClienteId);
                Directory.CreateDirectory(Server.MapPath(folder));
                var images = _TruoraService.GetMediaByProcess(ProcessId);
                foreach (var image in images)
                {
                    string _UrlFileName = UrlFileName(image.Url).Replace("/", string.Empty);
                    string FilePath = folder + "/" + ProcessId + "_" + _UrlFileName;
                    System.IO.File.WriteAllBytes(Server.MapPath(FilePath), ExecuteDownloadFile(image.Url));
                }
                return images;
            }
            catch { }
            return null;
        }

        private IEnumerable<string> ValidarReferencias(List<CreReferenciasVM> Referencias)
        {
            int i = -1;
            foreach (var r in Referencias)
            {
                i++;
                if (string.IsNullOrWhiteSpace(r.Nombre)) { yield return $"Referencias[{i}].Nombre"; }
                if (string.IsNullOrWhiteSpace(r.ApPaterno)) { yield return $"Referencias[{i}].ApPaterno"; }
                if (string.IsNullOrWhiteSpace(r.ApMaterno)) { yield return $"Referencias[{i}].ApMaterno"; }
                if (string.IsNullOrWhiteSpace(r.Telefono)) { yield return $"Referencias[{i}].Telefono"; }
                if (string.IsNullOrWhiteSpace(r.Calle)) { yield return $"Referencias[{i}].Calle"; }
                if (string.IsNullOrWhiteSpace(r.NumeroExterior)) { yield return $"Referencias[{i}].NumeroExterior"; }
                if (string.IsNullOrWhiteSpace(r.Colonia)) { yield return $"Referencias[{i}].Colonia"; }
                if (r.Cat_StateId < 1) { yield return $"Referencias[{i}].Cat_StateId"; }
                if (r.Cat_CityId < 1) { yield return $"Referencias[{i}].Cat_CityId"; }
            }

        }

        private IEnumerable<string> ValidarReferencias(List<CreReferenciasExVM> Referencias)
        {
            int i = -1;
            foreach (var r in Referencias)
            {
                i++;
                if (string.IsNullOrWhiteSpace(r.Nombre)) { yield return $"Referencias[{i}].Nombre"; }
                if (string.IsNullOrWhiteSpace(r.ApPaterno)) { yield return $"Referencias[{i}].ApPaterno"; }
                if (string.IsNullOrWhiteSpace(r.ApMaterno)) { yield return $"Referencias[{i}].ApMaterno"; }
                if (string.IsNullOrWhiteSpace(r.Telefono)) { yield return $"Referencias[{i}].Telefono"; }
                if (string.IsNullOrWhiteSpace(r.Calle)) { yield return $"Referencias[{i}].Calle"; }
                if (string.IsNullOrWhiteSpace(r.NumeroExterior)) { yield return $"Referencias[{i}].NumeroExterior"; }
                if (string.IsNullOrWhiteSpace(r.Colonia)) { yield return $"Referencias[{i}].Colonia"; }
                if (r.Cat_StateId < 1) { yield return $"Referencias[{i}].Cat_StateId"; }
                if (r.Cat_CityId < 1) { yield return $"Referencias[{i}].Cat_CityId"; }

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

        private void ImagenINE(HttpPostedFileBase Archivo, int ClienteId)
        {
            if (Archivo is null) return;

            var NombreArchivo = Path.GetFileName(Archivo.FileName);
            if (NombreArchivo.Length > 0)
            {
                try
                {
                    if (GuardarArchivoCliente(Archivo, ClienteId, "Identificacion")) {

                        // Desactivar archivos anteriores
                        foreach (var comprobante in _ComprobanteRepository.FindBy(a=>a.ClienteId_FK == ClienteId && a.Tipo == TipoComprobante.INE))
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

        private void Selfie(HttpPostedFileBase Archivo, int ClienteId)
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
                        foreach (var comprobante in _ComprobanteRepository.FindBy(a => a.ClienteId_FK == ClienteId && a.Tipo == TipoComprobante.Selfie))
                        {
                            comprobante.Activo = false;
                        }
                        _UnitOfWork.Commit();

                        CreComprobantes Comprobante = new CreComprobantes();
                        Comprobante.Activo = true;
                        Comprobante.ClienteId_FK = ClienteId;
                        Comprobante.ImagePath = NombreArchivo;
                        Comprobante.Tipo = TipoComprobante.Selfie;
                        Comprobante.Vigencia = DateTime.Now.AddMonths(MesesVigencia(Comprobante.Tipo));
                        Comprobante.Created_User = CurrentUserId;
                        Comprobante.Created_Date = DateTime.Now;
                        _ComprobanteRepository.Add(Comprobante);
                    }
                }
                catch { }
            }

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
                foreach(var img in images)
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

                _UnitOfWork.Commit();

            }
            catch { }

        }

        private void ArchivosComprobanteDomicilio(HttpPostedFileBase[] ArchivoComprobante, int[] TipoComprobante,  int ClienteId, DateTime FechaEmisionComprobante) {

            int i = 0;
            foreach (var Archivo in ArchivoComprobante) {
                if (Archivo != null) {
                    var NombreArchivo = Path.GetFileName(Archivo.FileName);
                    if (NombreArchivo.Length > 0)
                    {
                        try
                        {
                            if (GuardarArchivoCliente(Archivo, ClienteId, "Direccion"))
                            {
                                // Desactivar archivos anteriores
                                foreach (var comprobante in _ComprobanteRepository.FindBy(a => a.ClienteId_FK == ClienteId && a.Tipo == (TipoComprobante)Enum.ToObject(typeof(TipoComprobante), TipoComprobante[i])))
                                {
                                    comprobante.Activo = false;
                                }
                                _UnitOfWork.Commit();

                                CreComprobantes Comprobante = new CreComprobantes();
                                Comprobante.Activo = true;
                                Comprobante.ClienteId_FK = ClienteId;
                                Comprobante.ImagePath = NombreArchivo;
                                Comprobante.Tipo = (TipoComprobante)Enum.ToObject(typeof(TipoComprobante), TipoComprobante[i]);
                                Comprobante.Vigencia = DateTime.Now.AddMonths(MesesVigencia(Comprobante.Tipo));
                                Comprobante.Created_User = CurrentUserId;
                                Comprobante.Created_Date = DateTime.Now;
                                Comprobante.FechaEmision = FechaEmisionComprobante;
                                _ComprobanteRepository.Add(Comprobante);
                            }
                        }
                        catch { }
                    }
                }
                i++;
            }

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
            catch(Exception ex) { }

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

        private int MesesVigencia(TipoComprobante Tipo) {
            switch (Tipo) {
                case TipoComprobante.INE:
                    return ValorParametroGeneral("ParametrosGenerales", "MesesVigenciaINE");
                default:
                    return ValorParametroGeneral("ParametrosGenerales", "MesesAntiguedadComprobante");
            }
        }

        private bool GuardarArchivoCliente(HttpPostedFileBase Archivo, int ClienteId, string Tipo) {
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

        private string RutaImagenes(int ClienteId, string Tipo) {
            string Folder = CreditFolderPaths.ValorParametro("RutaArchivos", "RutaArchivosCliente" + Tipo);
            Folder = Folder.Replace("[CompanyId]", CurrentCompanyId.ToString());
            Folder = Folder.Replace("[CustomerId]", ClienteId.ToString());
            Folder = Folder.Replace("~", "");
            return Folder + "/";
        }

        private bool IsAdmin()
        {
            return User.IsInRole("CRE_Admin") || User.IsInRole("Admin");
        }

        private bool AntiguedadComprobantes(DateTime[] FechaEmisionComprobante)
        {
            bool result = true;
            var e = FechaEmisionComprobante.FirstOrDefault();
            if (e != null)
            {
                if (e.Year == 1)
                {
                    return true;
                }
            }

            var AntiguedadAceptadaComprobanteDomicilio = CreditParams.ParamValueInteger("ParametrosGenerales", "MesesAntiguedadComprobante");

            foreach (var fecha in FechaEmisionComprobante)
            {
                DateTime dt = DateTime.Now.DateBegin();
                int dif = dt.MonthsApart(fecha);
                if (dif > AntiguedadAceptadaComprobanteDomicilio)
                {
                    ModelState.AddModelError("FechaEmisionComprobante", "Fecha de emisión del comprobante");
                    result = false;
                }
            }
            return result;
        }

        private CreClienteVM GetCustomer(int Id)
        {
            CreClienteVM vm = new CreClienteVM();
            CreCliente cliente = _CreClienteRepository.GetSingle(a => a.Id == Id);
            if (cliente != null)
            {
                vm = new CreClienteVM(cliente);
                int referencias_faltantes = (2 - vm.Referencias.Count);
                for (var i = 1; i <= referencias_faltantes; i++)
                {
                    vm.Referencias.Add(new CreReferenciasVM());
                }
            }

            return vm;
        }

        private CreClienteExVM GetCustomerEx(int Id)
        {
            VerifyINEPath(Id);
            CreClienteExVM vm = new CreClienteExVM();
            CreCliente cliente = _CreClienteRepository.GetSingle(a => a.Id == Id);
            if (cliente != null)
            {
                vm = new CreClienteExVM(cliente);
                vm.Vigencia_Comprobante = CreditPOSHelper.VigenciaComprobante(vm.Id);
                vm.Vigencia_INE = CreditPOSHelper.VigenciaComprobante(vm.Id, TipoComprobante.INE);
                int referencias_faltantes = (2 - vm.Referencias.Count);
                for (var i = 1; i <= referencias_faltantes; i++)
                {
                    vm.Referencias.Add(new CreReferenciasExVM());
                }
            }

            return vm;
        }

        private void VerifyINEPath(int ClienteId)
        {
            CreCliente cliente = _CreClienteRepository.GetSingle(a => a.Id == ClienteId);
            if (cliente != null)
            {
                var ine = _ComprobanteRepository.FindBy(a => a.ClienteId_FK == ClienteId && a.Tipo == TipoComprobante.INE).ToList();
                if (ine != null)
                {
                    foreach (var imagen in ine)
                    {
                        if (imagen.ImagePath.Contains("metamap.com"))
                        {
                            var folder = CreditFolderPaths.CustomerPersonalProofFolder(CurrentCompanyId, ClienteId);
                            var imgSrc = GetSaveImage(imagen.ImagePath, folder);
                            if (!string.IsNullOrEmpty(imgSrc))
                            {
                                string NombreArchivo = NombreArchivoINE(imgSrc);
                                if (!string.IsNullOrEmpty(NombreArchivo))
                                {
                                    imagen.ImagePath = NombreArchivoINE(imgSrc);
                                    _ComprobanteRepository.Edit(imagen);
                                }
                            }
                        }
                    }
                    _unitOfWork.Commit();
                }
            }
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

        private bool _CreateCreditUserAcccount(CreClienteVM ClienteVM)
        {
            return false;

            //bool _NotificactionSent = true;
            //bool _CreateCreditUserAcccount = true;

            //var _user = _UserRepository.GetSingle(a => a.UserName == ClienteVM.Email && a.CURP == ClienteVM.CURP);


            //if (_user != null)
            //    return true;

            //try
            //{


            //    var UserManager = new UserManager<ApplicationUser, int>(new UserStore<ApplicationUser, CustomRole, int,
            //        CustomUserLogin, CustomUserRole, CustomUserClaim>(new ApplicationDbContext()));

            //    var _roleId = CreditParams.ParamValueInteger("App", "RolCliente");

            //    var user = new ApplicationUser()
            //    {
            //        UserName = ClienteVM.Email
            //        ,
            //        Email = ClienteVM.Email
            //        ,
            //        Name = ClienteVM.Nombre
            //        ,
            //        LastName = ClienteVM.ApPaterno
            //        ,
            //        PhoneNumber = ClienteVM.Telefono
            //        ,
            //        CellPhone = ClienteVM.Telefono
            //        ,
            //        CURP = ClienteVM.CURP
            //        ,
            //        Admin_User_TypeId_FK = 2
            //        ,
            //        Created_User = CurrentUserId
            //        ,
            //        Created_Date = DateTime.Now
            //        ,
            //        LockoutEnabled = false
            //    };

            //    string Password = GeneratePassword;

            //    var result = UserManager.Create(user, Password);

            //    if (result.Succeeded)
            //    {

            //        UserRole ur = new UserRole
            //        {
            //            Admin_RoleId_FK = _roleId
            //            ,
            //            Admin_UserId_FK = user.Id
            //        };

            //        _UserRoleRepository.Add(ur);

            //        _UnitOfWork.Commit();


            //        var template = CreditParams.ParamValueString("Cliente", "NuevoUsuarioApp");

            //        template = template.Replace("[NombreCompleto]", ClienteVM.NombreCompleto);
            //        template = template.Replace("[Email]", ClienteVM.Email);
            //        template = template.Replace("[Password]", Password);

            //        _NotificactionSent = _NotificationServices.NewCreditUser(ClienteVM.Email, "Crédito Total - Datos de acceso para aplicación móvil", template);

            //    } else
            //    {
            //        _CreateCreditUserAcccount = false;
            //    }
            //}

            //catch (Exception ex) { CreditPOSHelper.LogError("_CreateCreditUserAcccount: " + ex.GetaAllMessages(), CurrentUserId, CurrentCompanyId); _CreateCreditUserAcccount = false; }

            //return _CreateCreditUserAcccount && _NotificactionSent;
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
                    ).ToList();
                if (direccion != null)
                {
                    if (direccion.Count() >= 2)
                    {
                        result = true;
                    }
                }
            }
            catch { result = false;  }
            return result;
        }

        private bool ExisteDireccionM(CreClienteMVM vm)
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

        public string GeneratePassword
        {
            get
            {
                string Code = "";

                try
                {
                    var length = 14;
                    var Characters = _ParameterRepository.GetParameter("Admin", "CharactersForPassword");

                    StringBuilder res = new StringBuilder();
                    using (RNGCryptoServiceProvider rng = new RNGCryptoServiceProvider())
                    {
                        byte[] uintBuffer = new byte[sizeof(uint)];

                        while (length-- > 0)
                        {
                            rng.GetBytes(uintBuffer);
                            uint num = BitConverter.ToUInt32(uintBuffer, 0);
                            res.Append(Characters[(int)(num % (uint)Characters.Length)]);
                        }

                        Code = res.ToString();
                    }
                }
                catch { }

                return Code;
            }
        }

        private bool ValidarDatos(CreClienteMVM vm)
        {
            bool result = true;
            if (string.IsNullOrEmpty(vm.Nombre))
            {
                result = false;
                ModelState.AddModelError("Nombre", Resource.Required);
            }

            if (string.IsNullOrEmpty(vm.ApPaterno))
            {
                result = false;
                ModelState.AddModelError("ApPaterno", Resource.Required);
            }

            if (string.IsNullOrEmpty(vm.ApMaterno))
            {
                vm.ApMaterno = string.Empty;
                //result = false;
                //ModelState.AddModelError("ApMaterno", Resource.Required);
            }

            if (string.IsNullOrEmpty(vm.CURP))
            {
                result = false;
                ModelState.AddModelError("CURP", Resource.Required);
            }

            if (string.IsNullOrEmpty(vm.INE))
            {
                result = false;
                ModelState.AddModelError("INE", Resource.Required);
            }

            if (string.IsNullOrEmpty(vm.INEFrontBase64))
            {
                result = false;
                ModelState.AddModelError("INEFrontBase64", Resource.Required);
            }

            if (string.IsNullOrEmpty(vm.SelfieBase64))
            {
                result = false;
                ModelState.AddModelError("SelfieBase64", Resource.Required);
            }

            if (vm.Cat_CountryId == null)
            {
                result = false;
                ModelState.AddModelError("Cat_CountryId", Resource.Required);
            }

            if (vm.Cat_StateId == null)
            {
                result = false;
                ModelState.AddModelError("Cat_StateId", Resource.Required);
            }

            if (string.IsNullOrEmpty(vm.DirCol))
            {
                result = false;
                ModelState.AddModelError("DirCol", Resource.Required);
            }

            if (string.IsNullOrEmpty(vm.DirCalle))
            {
                result = false;
                ModelState.AddModelError("DirCalle", Resource.Required);
            }

            if (string.IsNullOrEmpty(vm.NumeroExterior))
            {
                result = false;
                ModelState.AddModelError("NumeroExterior", Resource.Required);
            }

            if (string.IsNullOrEmpty(vm.CodigoPostal))
            {
                result = false;
                ModelState.AddModelError("CodigoPostal", Resource.Required);
            }

            if (string.IsNullOrEmpty(vm.Telefono))
            {
                result = false;
                ModelState.AddModelError("Telefono", Resource.Required);
            }

            if (_CheckIfExists("INE", vm.INE))
            {
                result = false;
                ModelState.AddModelError("INE", string.Format("{0} {1}", Resource.Information, Resource.Duplicated));
            }

            if (_CheckIfExists("CURP", vm.CURP))
            {
                result = false;
                ModelState.AddModelError("CURP", string.Format("{0} {1}", Resource.Information, Resource.Duplicated));
            }

            if (_CheckIfExists("Telefono", vm.Telefono))
            {
                result = false;
                ModelState.AddModelError("Telefono", string.Format("{0} {1}", Resource.Information, Resource.Duplicated));
            }

            if (ExisteDireccionM(vm))
            {
                result = false;
                ModelState.AddModelError("DirColonia", string.Format("{0} {1}", Resource.Information, Resource.Duplicated));
            }

            if (vm.CreProductoId_FK == null)
            {
                result = false;
                ModelState.AddModelError("CreProductoId_FK", Resource.Required);
            }

            if (string.IsNullOrEmpty(vm.Genero))
            {
                result = false;
                ModelState.AddModelError("Genero", Resource.Required);
            }

            if (!string.IsNullOrEmpty(vm.Email))
            {
                if (!IsMailValid(vm.Email))
                {
                    result = false;
                    ModelState.AddModelError("Email", Resource.EmailInvalid);
                }
                else
                {
                    var correo = _CreClienteRepository.All.AsNoTracking().Where(a => a.Email == vm.Email).FirstOrDefault();
                    if (correo != null)
                    {
                        result = false;
                        ModelState.AddModelError("Email", Resource.Duplicated);
                    }
                }
            }

            return result;

        }

        private bool ValidarDatos(CreClienteExVM vm, bool EsClienteNuevo = true)
        {
            bool result = true;
            if (string.IsNullOrEmpty(vm.Nombre))
            {
                result = false;
                ModelState.AddModelError("Nombre", Resource.Required);
            }

            if (string.IsNullOrEmpty(vm.ApPaterno))
            {
                result = false;
                ModelState.AddModelError("ApPaterno", Resource.Required);
            }

            if (string.IsNullOrEmpty(vm.ApMaterno))
            {
                vm.ApMaterno = string.Empty;
                //result = false;
                //ModelState.AddModelError("ApMaterno", Resource.Required);
            }

            if (string.IsNullOrEmpty(vm.CURP))
            {
                result = false;
                ModelState.AddModelError("CURP", Resource.Required);
            }

            if (string.IsNullOrEmpty(vm.INE))
            {
                result = false;
                ModelState.AddModelError("INE", Resource.Required);
            }

            //if (string.IsNullOrEmpty(vm.INEFrontBase64))
            //{
            //    result = false;
            //    ModelState.AddModelError("INEFrontBase64", Resource.Required);
            //}


            if (vm.Cat_CountryId == null)
            {
                result = false;
                ModelState.AddModelError("Cat_CountryId", Resource.Required);
            }

            if (vm.Cat_StateId == null)
            {
                result = false;
                ModelState.AddModelError("Cat_StateId", Resource.Required);
            }

            if (string.IsNullOrEmpty(vm.DirCol))
            {
                result = false;
                ModelState.AddModelError("DirCol", Resource.Required);
            }

            if (string.IsNullOrEmpty(vm.DirCalle))
            {
                result = false;
                ModelState.AddModelError("DirCalle", Resource.Required);
            }

            if (string.IsNullOrEmpty(vm.NumeroExterior))
            {
                result = false;
                ModelState.AddModelError("NumeroExterior", Resource.Required);
            }

            if (string.IsNullOrEmpty(vm.CodigoPostal))
            {
                result = false;
                ModelState.AddModelError("CodigoPostal", Resource.Required);
            }

            if (string.IsNullOrEmpty(vm.Telefono.Trim()))
            {
                result = false;
                ModelState.AddModelError("Telefono", Resource.Required);
            }
            else
            {
                if (vm.Telefono.Length < 10)
                {
                    result = false;
                    ModelState.AddModelError("Telefono", string.Format("{0}: {1}", Resource.StringLength, "10"));
                }
                else
                {
                    if (!IsPhoneNumberValid(vm.Telefono))
                    {
                        result = false;
                        ModelState.AddModelError("Telefono", string.Format("{0} {1}", Resource.Information, Resource.Invalid));

                    } else
                    {
                        if (EsClienteNuevo)
                        {
                            if (_CheckIfExists("Telefono", vm.Telefono))
                            {
                                result = false;
                                ModelState.AddModelError("Telefono", string.Format("{0} {1}", Resource.Information, Resource.Duplicated));
                            }

                        }

                    }

                }
            }

            if (EsClienteNuevo)
            {
                if (_CheckIfExists("INE", vm.INE))
                {
                    result = false;
                    ModelState.AddModelError("INE", string.Format("{0} {1}", Resource.Information, Resource.Duplicated));
                }

                if (_CheckIfExists("CURP", vm.CURP))
                {
                    result = false;
                    ModelState.AddModelError("CURP", string.Format("{0} {1}", Resource.Information, Resource.Duplicated));
                }

            }


            if (string.IsNullOrEmpty(vm.Genero))
            {
                result = false;
                ModelState.AddModelError("Genero", Resource.Required);
            }

            if (!string.IsNullOrEmpty(vm.Email))
            {
                if (!IsMailValid(vm.Email))
                {
                    result = false;
                    ModelState.AddModelError("Email", Resource.EmailInvalid);
                }
                else
                {
                    if (EsClienteNuevo)
                    {
                        var correo = _CreClienteRepository.All.AsNoTracking().Where(a => a.Email == vm.Email).FirstOrDefault();
                        if (correo != null)
                        {
                            result = false;
                            ModelState.AddModelError("Email", Resource.Duplicated);
                        }
                    }
                }
            }



            return result;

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

        private IEnumerable<SelectListItem> ComboClientes(int? ClienteId)
        {
            int _Selected = ClienteId== null ? 0 : Convert.ToInt32(ClienteId.Value);

            foreach (var item in _CreClienteRepository.All.OrderByDescending(a => a.Created_Date))
            {
                yield return new SelectListItem
                {
                    Text = item.NombreCompleto
                    ,
                    Value = item.Id.ToString()
                    ,
                    Selected = item.Id == _Selected
                };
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

        private string NombreArchivoINE(string imgSrc)
        {
            var n = imgSrc; // nombre de archivo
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

            return n;
        }

        public bool IsMailValid(string emailaddress)
        {
            try
            {
                //var addr = new MailAddress(emailaddress);
                //return true; 
                return emailaddress.IsMail();
            }
            catch { }
            {
                return false;
            }
        }

        private bool NumeroDuplicado(int ClienteId, string Telefono)
        {
            var data = _CreClienteRepository.All.AsNoTracking().Where(a => a.Telefono.Contains(Telefono)).ToList();

            if (data == null) // no existen registros 
                return false; // número no duplicado

            if (data.Count == 0) // no existen registros con el número de teléfono
                return false; // número no duplicado

            if (data.Count > 1) // existe más de un registro con el número de teléfono
                return true; // número duplicado

            var cliente = data.Where(a => a.Id == ClienteId).FirstOrDefault();
            if (cliente != null && data.Count == 1) // existe solamente 1 registro con el número de teléfono y está asociado al cliente
                return false; // número no duplicado

            return true; // número duplicado

        }

        public byte[] ExecuteDownloadFile(string apiURL)
        {
            try
            {
                var client = new RestSharp.RestClient(apiURL);
                var request = new RestSharp.RestRequest(RestSharp.Method.GET);
                var result = client.DownloadData(request);

                return result;
            }
            catch (Exception ex)
            {

                throw new Exception("Error: " + ex.Message, ex);
            }
        }

        private string UrlFileName(string imgSrc)
        {
            var n = string.Empty; // nombre de archivo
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
            }
            return n + ".png";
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

        internal class RankString
        {
            public int Id { get; set; }
            public string Text { get; set; }
            public int Rank { get; set; }
        }


    }
}