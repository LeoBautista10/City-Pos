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
using System.Web;
using System.IO;
using ITNS.ERP.Web.Helpers.Credit;
using System.Threading.Tasks;
using System.Net.Http;

namespace ITNS.ERP.Web.Areas.Credit.Controllers
{

    public class CellPhoneLockController : BaseController
    {
        private readonly IEntityBaseRepository<CrePublicidad> _CrePublicidadRepository;
        private readonly IEntityBaseRepository<CreDispositivo> _CreDispositivoRepository;
        private readonly IEntityBaseRepository<User> _UserRepository;
        private readonly IEntityBaseRepository<CreLogLlamadas> _CreLogLlamadasRepository;
        private readonly IEntityBaseRepository<CreFoliosAutorizacion> _CreFoliosAutorizacionRepository;
        private readonly IEntityBaseRepository<CreCancelacionFotoCel> _CreCancelacionFotoCelRepository;
        private readonly IEntityBaseRepository<CreCancelacionCredito> _CreCancelacionCreditoRepository;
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


        public CellPhoneLockController(
            IEntityBaseRepository<Parameter> ParameterRepository
            , IEntityBaseRepository<CreDispositivo> CreDispositivoRepository
            , IEntityBaseRepository<CrePublicidad> CrePublicidadRepository
            , IEntityBaseRepository<User> UserRepository
            , IEntityBaseRepository<CreLogLlamadas> CreLogLlamadasRepository
            , IEntityBaseRepository<CreFoliosAutorizacion> CreFoliosAutorizacionRepository
            , IEntityBaseRepository<CreCancelacionFotoCel> CreCancelacionFotoCelRepository
            , IEntityBaseRepository<CreCancelacionCredito> CreCancelacionCreditoRepository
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

        ) : base(unitOfWork)
        {
            _CreDispositivoRepository = CreDispositivoRepository;
            _CreLogLlamadasRepository = CreLogLlamadasRepository;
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
            _CreCancelacionCreditoRepository = CreCancelacionCreditoRepository;
            _CreCancelacionFotoCelRepository = CreCancelacionFotoCelRepository;
            _CreFoliosAutorizacionRepository = CreFoliosAutorizacionRepository;
            _UserRepository = UserRepository;
            _CrePublicidadRepository = CrePublicidadRepository;
        }

        public ActionResult Index() {
            List<CreDispositivoVM> bloqueos = new List<CreDispositivoVM>();
            List<CreBuroInternoCelularVM> data = new List<CreBuroInternoCelularVM>();
            foreach (var item in _CreDispositivoRepository.GetAll().OrderByDescending(a => a.Created_Date))
            {
                bloqueos.Add(new CreDispositivoVM(item));
            }
            foreach (var item in _CreBuroCelularRepository.GetAll().OrderByDescending(a => a.Created_Date))
            {
                data.Add(new CreBuroInternoCelularVM(item));
            }
            ViewBag.EstatusEnBuro = 0;
            return View(bloqueos);
        }

        [HttpPost]
        public ActionResult Index(FormCollection form)
        {
            List<CreBuroInternoCelularVM> data = new List<CreBuroInternoCelularVM>();
            foreach (var item in _CreBuroCelularRepository.GetAll().OrderByDescending(a => a.Created_Date))
            {
                data.Add(new CreBuroInternoCelularVM(item));
            }
            ViewBag.EstatusEnBuro = 0;
            return View(data);
        }

        public ActionResult AddDevice()
        {
            return View();
        }


        [HttpPost]
        public ActionResult FindDevice(string Id, string Tipo) 
        {
            var result = new { status = "success" };
            try
            {
                CreBuroInternoCelular item = null;
                switch (Tipo) {
                    case "numero":
                        item = _CreBuroCelularRepository.GetSingle(a => a.NumCelular == Id);
                        break;
                    case "imei":
                        item = _CreBuroCelularRepository.GetSingle(a => a.IMEI1 == Id);
                        break;
                }
                if (item != null)
                {
                    result = new { status = "error" };
                }
            }
            catch { }

                return Json(result);

        }

        [HttpPost]
        public ActionResult AddDevice(FormCollection form)
        {
            try
            {
                var NumCelular = form["Numero"].ToString();
                var IMEI = form["IMEI1"].ToString();
                var cliente = _CreClienteRepository.GetSingle(a => a.Telefono == NumCelular);
                var item = _CreBuroCelularRepository.GetSingle(a => a.NumCelular == NumCelular || a.IMEI1 == IMEI);
                if (item == null)
                {
                    DateTime dt = DateTime.Now;
                    CreBuroInternoCelular celular = new CreBuroInternoCelular();
                    celular.NumCelular = form["Numero"].ToString();
                    celular.ComentarioIngreso = form["ComentarioIngreso"].ToString();
                    celular.EstatusBuro = TipoEstatusBuroCelular.EnBuro;
                    celular.TipoBloqueo = TipoBloqueoCelular.Administrativo;
                    celular.IMEI1 = form["IMEI1"].ToString();
                    celular.IMEI2 = form["IMEI2"].ToString();
                    celular.Marca = form["Marca"].ToString();
                    celular.Modelo = form["Modelo"].ToString();
                    celular.Tipo = form["TipoCelular"].ToString();
                    if (cliente != null)
                    {
                        celular.ClienteId_FK = cliente.Id;
                        celular.Cliente = cliente;
                    }
                    celular.Ingreso = dt;
                    celular.UserIngreso = CurrentUserId;
                    celular.Created_Date = dt;
                    celular.Created_User = CurrentUserId;
                    _CreBuroCelularRepository.Add(celular);
                    _unitOfWork.Commit();
                }
                else {
                    ViewBag.Error = "El dispositivo ya está registrado.";
                    return View("CreditGenericError");
                }
            }
            catch { }

            return RedirectToAction("Index");
        }

        [HttpPost]
        public ActionResult LiberarCelular(string Id, string Comentario)
        {
            var result = new { Estatus = TipoEstatusBuroCelular.EnBuro.ToString(), FechaSalida = string.Empty };
            int intId = Convert.ToInt32(Id);
            var cliente = _CreBuroCelularRepository.GetSingle(a => a.Id == intId);
            if (cliente != null)
            {
                DateTime dt = DateTime.Now;
                cliente.EstatusBuro = TipoEstatusBuroCelular.Liberado;
                cliente.Liberacion = dt;
                cliente.UserLiberacion = CurrentUserId;
                cliente.ComentarioLiberacion = string.IsNullOrWhiteSpace(Comentario) ? " " : Comentario;
                _CreBuroCelularRepository.Edit(cliente);
                _unitOfWork.Commit();
                result = new { Estatus = TipoEstatusBuroCelular.Liberado.ToString(), FechaSalida = dt.ToString("dd/MM/yyyy") };
            }
            return Json(result);
        }

        public ActionResult Create() {
            ViewBag.FormAction = "Create";
            return View("Item");
        }

        [HttpPost]
        public async Task<ActionResult> LockDevice(string IMEI, int tipo=1)
        {
            try
            {
                var dispositivo = _CreDispositivoRepository.GetSingle(a => a.IMEI1 == IMEI);
                if (dispositivo != null)
                {
                    bool r = true;

                    var response = await new CreditApiHelper().OnlineLock
                    (
                        new CreditApiHelper.OnlineLockData { imei = IMEI }
                    );

                    r = response.StatusCode == System.Net.HttpStatusCode.OK;

                    if (r)
                    {
                        DateTime dt = DateTime.Now;
                        var cliente = dispositivo.Credito.Cliente;
                        CreBuroInternoCelular celular = new CreBuroInternoCelular();
                        celular.NumCelular = string.Empty;
                        celular.ComentarioIngreso = "Ingreso manual";
                        celular.EstatusBuro = TipoEstatusBuroCelular.EnBuro;
                        celular.TipoBloqueo = tipo==1 ? TipoBloqueoCelular.Automatico : TipoBloqueoCelular.Administrativo;
                        celular.IMEI1 = IMEI;
                        celular.IMEI2 = string.Empty;
                        celular.Marca = ".";
                        celular.Modelo = ".";
                        celular.Tipo = ".";
                        if (cliente != null)
                        {
                            celular.ClienteId_FK = cliente.Id;
                            celular.Cliente = cliente;
                        }
                        celular.Ingreso = dt;
                        celular.UserIngreso = CurrentUserId;
                        celular.Created_Date = dt;
                        celular.Created_User = CurrentUserId;
                        _CreBuroCelularRepository.Add(celular);
                        dispositivo.EstatusBloqueo = EstatusBloqueo.Bloqueado;
                        _unitOfWork.Commit();

                    }


                }
            }
            catch { }

            return Json(new { Bloqueo = true });
        }

        [HttpPost]
        public async Task<ActionResult> UnLockDevice(string IMEI)
        {
            bool r = true;

            var response = await new CreditApiHelper().OnlineUnLock
            (
                new CreditApiHelper.OnlineUnLockData { imei = IMEI }
            );

            r = response.StatusCode == System.Net.HttpStatusCode.OK;

            if (r)
            {
                var dispositivo = _CreDispositivoRepository.GetSingle(a => a.IMEI1 == IMEI);
                if (dispositivo != null)
                {
                    var celular = _CreBuroCelularRepository.GetSingle(a => a.IMEI1 == dispositivo.IMEI1);
                    if (celular != null)
                    {
                        DateTime dt = DateTime.Now;
                        celular.EstatusBuro = TipoEstatusBuroCelular.Liberado;
                        celular.Liberacion = dt;
                        celular.UserLiberacion = CurrentUserId;
                        celular.ComentarioLiberacion = "Liberación manual";
                        _CreBuroCelularRepository.Edit(celular);
                        dispositivo.EstatusBloqueo = EstatusBloqueo.Desbloqueado;
                        _unitOfWork.Commit();
                    }

                }
            }




            return Json(new { Liberado = true });
        }


        public ActionResult Edit(string Id)
        {
            var vm = GetRecord(Id);
            if (vm == null)
            {
                return RedirectToAction("Index");
            }


            ViewBag.Action = "Edit";
            ViewBag.FormAction = "Edit";
            ViewBag.FolderImagenesPublicidad = CreditFolderPaths.AdvertisingFolder(CurrentCompanyId);

            return View("Item", vm);
        }

        [HttpPost]
        public ActionResult Edit(CrePublicidadVM vm)
        {
            ViewBag.FormAction = "Edit";
            try
            {
                var item = _CrePublicidadRepository.GetSingle(a => a.Id == vm.Id);
                if (item == null) {
                    return RedirectToAction("Index");
                }

                if (vm.ArchivoImagen != null)
                {
                    string Folder = CreditFolderPaths.AdvertisingFolder(CurrentCompanyId);
                    Directory.CreateDirectory(Server.MapPath(Folder));
                    string FilePath = Folder + vm.ArchivoImagen.FileName;
                    string fullPath = Server.MapPath(FilePath);
                    vm.ArchivoImagen.SaveAs(fullPath);
                    item.FotoPath = vm.ArchivoImagen.FileName;
                }

                item.Nombre = vm.Nombre;
                item.Descripcion = vm.Descripcion;
                item.Canal = vm.Canal;
                item.Activo = vm.Activo;
                item.Modified_Date = DateTime.Now;
                item.Modified_User = CurrentUserId;

                _CrePublicidadRepository.Edit(item);
                _unitOfWork.Commit();

                return RedirectToAction("Index");
            }
            catch { }


            return View("Item", vm);
        }

        public ActionResult Detail(string Id)
        {
            var vm = GetRecord(Id);
            if (vm == null)
            {
                return RedirectToAction("Index");
            }
            ViewBag.Action = "Detail";
            ViewBag.FormAction = "Detail";
            ViewBag.FolderImagenesPublicidad = CreditFolderPaths.AdvertisingFolder(CurrentCompanyId);
            return View("Item", vm);
        }

        [HttpPost]
        public ActionResult Create(CrePublicidadVM vm)
        {
            ViewBag.FormAction = "Create";
            try
            {
                if (vm.ArchivoImagen != null) {
                    string Folder = CreditFolderPaths.AdvertisingFolder(CurrentCompanyId);
                    Directory.CreateDirectory(Server.MapPath(Folder));
                    string FilePath = Folder + vm.ArchivoImagen.FileName;
                    string fullPath = Server.MapPath(FilePath);
                    vm.ArchivoImagen.SaveAs(fullPath);
                }



                CrePublicidad item = new CrePublicidad
                {
                    Created_Date = DateTime.Now,
                    Created_User = CurrentUserId,
                    Activo = true,
                    Canal = vm.Canal,
                    Descripcion = vm.Descripcion,
                    FotoPath = vm.ArchivoImagen.FileName,
                    Nombre = vm.Nombre
                };
                _CrePublicidadRepository.Add(item);
                _unitOfWork.Commit();
                return RedirectToAction("Index");
            }
            catch { }


            return View("Item", vm);
        }

        private CrePublicidadVM GetRecord(string Id) {
            if (string.IsNullOrWhiteSpace(Id))
            {
                return null;
            }

            int intId = Convert.ToInt32(Id);
            var publicidad = _CrePublicidadRepository.GetSingle(a => a.Id == intId);
            if (publicidad == null) {
                return null;
            }

            CrePublicidadVM vm = new CrePublicidadVM(publicidad);

            return vm;
        }

    }
}