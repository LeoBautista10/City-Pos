using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;
using ITNS.ERP.Model;
using ITNS.ERP.Web.ViewModels.Credit;
using ITNS.ERP.Web.Helpers.MappingEntitiesToVM;
using ITNS.ERP.Controllers;
using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Data.Infrastructure;
using ITNS.ERP.Web.Helpers;
using ITNS.ERP.Services.Notification;
using ITNS.ERP.Services;
using ITNS.ERP.Services.Credit.Info;
using ITNS.ERP.Services.Credit.Pago;
using ITNS.ERP.Services.Credit.Services;

namespace ITNS.ERP.Web.Areas.Credit.Controllers
{

    public class BureauController : BaseController
    {
        private readonly IEntityBaseRepository<CreDispositivo> _CreDispositivoRepository;
        private readonly IEntityBaseRepository<CreBuroInternoCelular> _CreBuroCelularRepository;
        private readonly IEntityBaseRepository<CreBuroInternoPersona> _CreBuroPersonaRepository;
        private readonly IEntityBaseRepository<CreCredito> _CreCreditoRepository;
        private readonly IEntityBaseRepository<CreProducto> _CreProductoRepository;
        private readonly IEntityBaseRepository<CreComprobantes> _ComprobanteRepository;
        private readonly IEntityBaseRepository<Parameter> _ParameterRepository;
        private readonly IEntityBaseRepository<CreParametros> _CreParametrosRepository;
        private readonly IEntityBaseRepository<CreCliente> _CreClienteRepository;
        private readonly IEntityBaseRepository<Customer> _CustomerRepository;
        private readonly IEntityBaseRepository<CreReferencias> _ReferenciasRepository;
        private readonly IEntityBaseRepository<Company> _CompanyRepository;
        private readonly IComboBox _ComboBoxExtensions;
        private readonly INotificationServices _notificationServices;
        private readonly IEntityBaseRepository<NotificationTemplate> _NotificationTemplateRepository;
        private readonly IMultiCandadoService _MultiCandadoService;


        public BureauController(
            IEntityBaseRepository<Parameter> ParameterRepository
            , IEntityBaseRepository<CreDispositivo> CreDispositivoRepository
            , IEntityBaseRepository<CreBuroInternoCelular> CreBuroCelularRepository
            , IEntityBaseRepository<CreBuroInternoPersona> CreBuroPersonaRepository
            , IEntityBaseRepository<CreCredito> CreCreditoRepository
            , IEntityBaseRepository<CreProducto> CreProductoRepository
            , IEntityBaseRepository<CreParametros> CreParametrosRepository
            , IEntityBaseRepository<CreComprobantes> ComprobanteRepository
            , IEntityBaseRepository<CreCliente> CreClienteRepository
            , IEntityBaseRepository<CreReferencias> ReferenciasRepository
            , IEntityBaseRepository<Customer> CustomerRepository
            , IEntityBaseRepository<Company> CompanyRepository
            , INotificationServices notificationServices
            , IUnitOfWork unitOfWork
            , IComboBox ComboBoxExtensions
            , IEntityBaseRepository<NotificationTemplate> NotificationTemplateRepository
            , IMultiCandadoService MultiCandadoService

        ) : base(unitOfWork)
        {
            _CreBuroCelularRepository = CreBuroCelularRepository;
            _CreBuroPersonaRepository = CreBuroPersonaRepository;
            _ParameterRepository = ParameterRepository;
            _CreParametrosRepository = CreParametrosRepository;
            _CreClienteRepository = CreClienteRepository;
            _CustomerRepository = CustomerRepository;
            _ComboBoxExtensions = ComboBoxExtensions;
            _CompanyRepository = CompanyRepository;
            _ReferenciasRepository = ReferenciasRepository;
            _ComprobanteRepository = ComprobanteRepository;
            _CreProductoRepository = CreProductoRepository;
            _CreCreditoRepository = CreCreditoRepository;
            _notificationServices = notificationServices;
            _NotificationTemplateRepository = NotificationTemplateRepository;
            _CreDispositivoRepository = CreDispositivoRepository;
            _MultiCandadoService = MultiCandadoService;
        }

        #region Clientes
        public ActionResult Customers() {
            List<CreBuroInternoPersonaVM> data = new List<CreBuroInternoPersonaVM>();
            foreach (var customer in _CreBuroPersonaRepository.GetAll().OrderByDescending(a=>a.Created_Date))
            {
                data.Add(new CreBuroInternoPersonaVM(customer));
            }
            ViewBag.EstatusEnBuro = 0;
            return View(data);
        }

        [HttpPost]
        public ActionResult Customers(int estatus_en_buro = 0)
        {
            if (estatus_en_buro == 0)
            {
                return RedirectToAction("Customers");
            }

            var Tipo = (TipoEstatusBuroPersona)Enum.ToObject(typeof(TipoEstatusBuroPersona), estatus_en_buro);

            List<CreBuroInternoPersonaVM> data = new List<CreBuroInternoPersonaVM>();
            foreach (var customer in _CreBuroPersonaRepository.FindBy(a => a.EstatusBuro == Tipo).OrderByDescending(a=>a.Created_Date))
            {
                data.Add(new CreBuroInternoPersonaVM(customer));

            }
            ViewBag.EstatusEnBuro = estatus_en_buro;
            return View(data);
        }

        public ActionResult Customer(string Id) {
            ViewBag.Action = "Detalle";
            CreBuroInternoPersonaVM vm = new CreBuroInternoPersonaVM();
            int intId = Convert.ToInt32(Id);
            var cliente = _CreBuroPersonaRepository.GetSingle(a => a.Id == intId);
            if (cliente != null)
            {
                vm = new CreBuroInternoPersonaVM(cliente);
                ViewBag.Action = "Editar";
            }
            return View(vm);
        }

        public ActionResult AddCustomer() {
            return View();
        }

        [HttpPost]
        public ActionResult BuscarClientesA(string tipo, string valor) {
            List<CreClienteVM> vm = new List<CreClienteVM>();
            switch (tipo) {
                case "telefono":
                    foreach (var cliente in _CreClienteRepository.FindBy(a => a.Telefono == valor)) {
                        vm.Add(new CreClienteVM(cliente));
                    }
                    break;
                case "nombre":
                    foreach (var cliente in _CreClienteRepository.GetAll())
                    {
                        var item = new CreClienteVM(cliente);
                        if (item.NombreCompleto.ToUpper().Contains(valor.ToUpper())) {
                            vm.Add(item);
                        }
                    }
                    break;
                default:
                    break;
            }
            return Json(vm);
        }

        [HttpPost]
        public ActionResult BuscarClientes(string tipo, string valor)
        {
            List<CreClienteNombreCurpTelefono> vm = new List<CreClienteNombreCurpTelefono>();
            switch (tipo)
            {
                case "telefono":
                    foreach (var cliente in _CreClienteRepository.FindBy(a => a.Telefono == valor))
                    {
                        vm.Add(new CreClienteNombreCurpTelefono(cliente));
                    }
                    break;
                case "curp":
                    foreach (var cliente in _CreClienteRepository.FindBy(a => a.CURP == valor))
                    {
                        vm.Add(new CreClienteNombreCurpTelefono(cliente));
                    }
                    break;
                case "nombre":
                    foreach (var cliente in _CreClienteRepository.GetAll())
                    {
                        var item = new CreClienteNombreCurpTelefono(cliente);
                        if (item.NombreCompleto.ToUpper().Contains(valor.ToUpper()))
                        {
                            vm.Add(item);
                        }
                    }
                    break;
                default:
                    break;
            }
            return Json(vm);
        }

        [HttpPost]
        public ActionResult Customer(string Id, bool LiberarCliente)
        {
            ViewBag.Action = "Detalle";
            CreBuroInternoPersonaVM vm = new CreBuroInternoPersonaVM();
            int intId = Convert.ToInt32(Id);
            var cliente = _CreBuroPersonaRepository.GetSingle(a => a.Id == intId);
            if (cliente != null)
            {
                if (LiberarCliente)
                {
                    DateTime dt = DateTime.Now;
                    cliente.EstatusBuro = TipoEstatusBuroPersona.Liberado;
                    cliente.Liberacion = dt;
                    _CreBuroPersonaRepository.Edit(cliente);
                    _unitOfWork.Commit();
                }
                //vm = new CreBuroInternoPersonaVM(cliente);
                return RedirectToAction("Customers");
            }
            return View(vm);
        }

        [HttpPost]
        public ActionResult LiberarCliente(string Id, string Comentario) {
            var result = new { Estatus = TipoEstatusBuroPersona.EnBuro.ToString(), FechaSalida = string.Empty };
            int intId = Convert.ToInt32(Id);
            var cliente = _CreBuroPersonaRepository.GetSingle(a => a.Id == intId && a.EstatusBuro == TipoEstatusBuroPersona.EnBuro);
            if (cliente != null) {
                DateTime dt = DateTime.Now;
                cliente.EstatusBuro = TipoEstatusBuroPersona.Liberado;
                cliente.Liberacion = dt;
                cliente.UserLiberacion = CurrentUserId;
                cliente.ComentarioLiberacion = string.IsNullOrWhiteSpace(Comentario) ? " " : Comentario;
                _CreBuroPersonaRepository.Edit(cliente);
                _unitOfWork.Commit();
                result = new { Estatus = TipoEstatusBuroPersona.Liberado.ToString(), FechaSalida = dt.ToString("dd/MM/yyyy") };
            }
            return Json(result);
        }


        [HttpPost]
        public ActionResult AgregarCliente(string ClienteId, string Comentario, int EstatusBuro, bool Bloqueo)
        {
            DateTime dt = DateTime.Now;
            var result = new { Estatus = false };
            int intId = Convert.ToInt32(ClienteId);

            ICreditInfoService CreditInfo = new CreditInfoService();
            if (!CreditInfo.ClienteEnBuroInterno(intId))
            {
                var cliente = new CreBuroInternoPersona();
                cliente.ComentarioIngreso = string.IsNullOrEmpty(Comentario) ? " " : Comentario;
                cliente.TipoBloqueo = TipoBloqueoPersona.Automatico;
                if (Bloqueo)
                {
                    cliente.TipoBloqueo = TipoBloqueoPersona.Administrativo;
                }
                cliente.ClienteId_FK = intId;
                cliente.Ingreso = dt;
                cliente.UserIngreso = CurrentUserId;
                cliente.Created_User = CurrentUserId;
                cliente.Created_Date = dt;
                cliente.EstatusBuro = (TipoEstatusBuroPersona)Enum.ToObject(typeof(TipoEstatusBuroPersona), EstatusBuro);
                _CreBuroPersonaRepository.Add(cliente);
                _unitOfWork.Commit();
                result = new { Estatus = true };

            }




            return Json(result);
        }

        #endregion

        #region Celulares

        public ActionResult Devices()
        {
            List<CreBuroInternoCelularVM> data = new List<CreBuroInternoCelularVM>();
            foreach (var item in _CreBuroCelularRepository.GetAll().OrderByDescending(a=>a.Created_Date))
            {
                data.Add(new CreBuroInternoCelularVM(item));
            }
            ViewBag.EstatusEnBuro = 0;
            return View(data);
        }

        [HttpPost]
        public ActionResult Devices(int estatus_en_buro = 0)
        {
            if (estatus_en_buro == 0)
            {
                return RedirectToAction("Devices");
            }

            var Tipo = (TipoEstatusBuroCelular)Enum.ToObject(typeof(TipoEstatusBuroCelular), estatus_en_buro);

            List<CreBuroInternoCelularVM> data = new List<CreBuroInternoCelularVM>();
            foreach (var item in _CreBuroCelularRepository.FindBy(a => a.EstatusBuro == Tipo).OrderByDescending(a=>a.Created_Date))
            {
                data.Add(new CreBuroInternoCelularVM(item));

            }
            ViewBag.EstatusEnBuro = estatus_en_buro;
            return View(data);
        }

        public ActionResult AddDevice()
        {
            return View();
        }
    
        [HttpPost]
        public ActionResult AddDevice(FormCollection form)
        {
            ViewBag.Error = string.Empty;
            ViewBag.Source = "Buró celulares";
            ViewBag.Goto = "/Credit/Bureau/Devices";

            try
            {

                var IMEI = form["IMEI1"].ToString();
                var NumCelular = form["Numero"].ToString();
                //  Buscar el registro más reciente del celular
                var item = _CreBuroCelularRepository.FindBy(a => a.NumCelular == NumCelular || a.IMEI1 == IMEI).OrderByDescending(a => a.Created_Date).FirstOrDefault();
                if (item == null)
                {
                    //  El celular no está en el buró. Registrarlo.
                    _AddDevice(form);
                }
                else
                {
                    //  El celular si está en el buró. Su último estatus es liberado.
                    if (item.EstatusBuro == TipoEstatusBuroCelular.Liberado)
                    {
                        //  Registrar entrada.
                        _AddDevice(form);
                    }
                    else
                    {

                        var TipoBloqueo = (form["bloqueo_administrativo"] is null) ? TipoBloqueoCelular.Automatico : TipoBloqueoCelular.Administrativo;
                        
                        if (TipoBloqueo == TipoBloqueoCelular.Administrativo && item.TipoBloqueo == TipoBloqueoCelular.Automatico)
                        {

                            //  Si el tipo de bloqueo recibido es Administrativo
                            //  Si el celular no está liberado pero su entrada es de tipo automático
                            //  Registrar salida para cerrar el ciclo anterior.
                            if (_RemoveDevice(item.Id, "Salida para permitir bloqueo Administrativo.", false))
                            {
                                //  Registrar entrada con bloqueo Administrativo
                                _AddDevice(form);
                            }
                        } else
                        {
                            ViewBag.Error = "El dispositivo ya está registrado con bloqueo " + item.TipoBloqueo.ToString();
                            return View("CreditGenericError");
                        }
                    }
                }
            }
            catch { }

            if (!string.IsNullOrEmpty(ViewBag.Error)) {
                return View("CreditGenericError");
            }

            return RedirectToAction("Devices");
        }

        [HttpPost]
        public ActionResult LiberarCelular(string Id, string Comentario)
        {
            var _error = string.Empty;
            var result = new { Estatus = TipoEstatusBuroCelular.EnBuro.ToString(), FechaSalida = string.Empty };
            try {
                int intId = Convert.ToInt32(Id);
                if (_RemoveDevice(Convert.ToInt32(Id), Comentario))
                {
                    result = new { Estatus = TipoEstatusBuroCelular.Liberado.ToString(), FechaSalida = DateTime.Now.ToString("dd/MM/yyyy") };
                }
            }
            catch(Exception ex) { Helpers.Credit.CreditPOSHelper.LogError("BureauController.LiberarCelular: " + _error + " " + ex.Message, CurrentUserId, CurrentCompanyId);  result = new { Estatus = TipoEstatusBuroCelular.EnBuro.ToString(), FechaSalida = string.Empty }; }

            return Json(result);
        }

        [HttpPost]
        public ActionResult BuscarCelulares(string tipo, string valor)
        {
            List<CreClienteVM> vm = new List<CreClienteVM>();
            foreach (var cliente in _CreClienteRepository.FindBy(a => a.Telefono == valor))
            {
                vm.Add(new CreClienteVM(cliente));
            }
            return Json(vm);
        }


        [HttpPost]
        public ActionResult AgregarCelular(string ClienteId, string Comentario, bool Bloqueo)
        {
            DateTime dt = DateTime.Now;
            var result = new { Estatus = false };
            int intId = Convert.ToInt32(ClienteId);
            var cliente = _CreBuroPersonaRepository.GetSingle(a => a.ClienteId_FK == intId);

            if (cliente != null)
            {
                cliente.ComentarioIngreso = string.IsNullOrWhiteSpace(Comentario) ? " " : Comentario;
                cliente.TipoBloqueo = TipoBloqueoPersona.Automatico;
                if (Bloqueo)
                {
                    cliente.TipoBloqueo = TipoBloqueoPersona.Administrativo;
                }
                cliente.Ingreso = dt;
                cliente.UserIngreso = CurrentUserId;
                cliente.Modified_User = CurrentUserId;
                cliente.Modified_Date = dt;
                cliente.EstatusBuro = TipoEstatusBuroPersona.EnBuro;
                cliente.Liberacion = null;
                cliente.ComentarioLiberacion = " ";
                cliente.UserLiberacion = null;
                _CreBuroPersonaRepository.Edit(cliente);
                _unitOfWork.Commit();
                result = new { Estatus = true };
            }
            else
            {
                cliente = new CreBuroInternoPersona();
                cliente.ComentarioIngreso = string.IsNullOrEmpty(Comentario) ? " " : Comentario;
                cliente.TipoBloqueo = TipoBloqueoPersona.Automatico;
                if (Bloqueo)
                {
                    cliente.TipoBloqueo = TipoBloqueoPersona.Administrativo;
                }
                cliente.ClienteId_FK = intId;
                cliente.Ingreso = dt;
                cliente.UserIngreso = CurrentUserId;
                cliente.Created_User = CurrentUserId;
                cliente.Created_Date = dt;
                cliente.EstatusBuro = TipoEstatusBuroPersona.EnBuro;
                _CreBuroPersonaRepository.Add(cliente);
                _unitOfWork.Commit();
                result = new { Estatus = true };
            }
            return Json(result);
        }

        #endregion

        private bool _AddDevice(FormCollection form)
        {
            bool result = true;

            string _error = string.Empty;

            try
            {
                DateTime dt = DateTime.Now;
                string IMEI = form["IMEI1"].ToString();
                string NumCelular = form["Numero"].ToString();
                CreBuroInternoCelular celular = new CreBuroInternoCelular();
                var cliente = _CreClienteRepository.GetSingle(a => a.Telefono == NumCelular);
                if (cliente == null)
                {
                    _error = "Liberando celular: no hay cliente registrado con el teléfono " + NumCelular;
                    ViewBag.Error = _error;
                    Helpers.Credit.CreditPOSHelper.LogError("BureauController._AddDevice: " + _error, CurrentUserId, CurrentCompanyId);
                }
                else 
                {
                    celular.NumCelular = NumCelular;
                    celular.ComentarioIngreso = form["ComentarioIngreso"].ToString();
                    celular.EstatusBuro = TipoEstatusBuroCelular.EnBuro;
                    celular.TipoBloqueo = (form["bloqueo_administrativo"] is null) ? TipoBloqueoCelular.Automatico : TipoBloqueoCelular.Administrativo;
                    celular.IMEI1 = form["IMEI1"].ToString();
                    celular.IMEI2 = form["IMEI2"].ToString();
                    celular.Marca = form["Marca"].ToString();
                    celular.Modelo = form["Modelo"].ToString();
                    celular.Tipo = form["TipoCelular"].ToString();
                    celular.ClienteId_FK = cliente.Id;
                    celular.Cliente = cliente;
                    celular.Ingreso = dt;
                    celular.UserIngreso = CurrentUserId;
                    celular.Created_Date = dt;
                    celular.Created_User = CurrentUserId;

                    _error = "Liberando celular " + celular.IMEI1;

                    _CreBuroCelularRepository.Add(celular);
                    _unitOfWork.Commit();

                    var device = _CreDispositivoRepository.GetSingle(a => a.IMEI1 == IMEI);
                    if (device != null)
                    {

                        _MultiCandadoService.Lock(IMEI, device.CreditoId_FK, CurrentUserId);

                        //device.Estatus = EstatusDispositivo.EnBuro;
                        device.Modified_Date = DateTime.Now;
                        device.Modified_User = CurrentUserId;
                        _unitOfWork.Commit();

                    }

                }
            }
            catch (Exception ex)
            {
                ViewBag.Error = _error;
                Helpers.Credit.CreditPOSHelper.LogError("BureauController._AddDevice: " + _error + " " + ex.Message, CurrentUserId, CurrentCompanyId); result = false; 
            }
            return result;

        }

        private bool _RemoveDevice(int Id, string Comentario, bool UnlockDevice = true)
        {
            bool result = true;
            string _error = string.Empty;
            try
            {
                var celular = _CreBuroCelularRepository.GetSingle(a => a.Id == Id);
                if (celular != null)
                {
                    DateTime dt = DateTime.Now;
                    celular.EstatusBuro = TipoEstatusBuroCelular.Liberado;
                    celular.Liberacion = dt;
                    celular.UserLiberacion = CurrentUserId;
                    celular.ComentarioLiberacion = string.IsNullOrWhiteSpace(Comentario) ? " " : Comentario;
                    _CreBuroCelularRepository.Edit(celular);

                    _error = "Liberando celular " + celular.IMEI1;

                    _unitOfWork.Commit();

                    string IMEI = celular.IMEI1;

                    var device = _CreDispositivoRepository.GetSingle(a => a.IMEI1 == IMEI);
                    if (device != null)
                    {
                        //device.Estatus = EstatusDispositivo.Activo;
                        device.Modified_Date = DateTime.Now;
                        device.Modified_User = CurrentUserId;
                        _error = "Modificando estatus de dispositivo " + IMEI;
                        _unitOfWork.Commit();

                        if (UnlockDevice)
                        {
                            _error = "Liberando celular " + IMEI;
                            _MultiCandadoService.Unlock(IMEI, device.CreditoId_FK, CurrentUserId);
                        }

                    }


                }
            }
            catch (Exception ex)
            {
                Helpers.Credit.CreditPOSHelper.LogError("BureauController._RemoveDevice: " + _error + " " + ex.Message, CurrentUserId, CurrentCompanyId); result = false; 
            }

            return result;

        }
    }
}