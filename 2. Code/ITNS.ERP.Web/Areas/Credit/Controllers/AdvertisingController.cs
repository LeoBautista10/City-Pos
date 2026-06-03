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
using ITNS.ERP.Data.Extensions;

namespace ITNS.ERP.Web.Areas.Credit.Controllers
{

    public class AdvertisingController : BaseController
    {
        private readonly IEntityBaseRepository<CrePublicidad> _CrePublicidadRepository;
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


        public AdvertisingController(
            IEntityBaseRepository<Parameter> ParameterRepository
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
            List<CrePublicidadVM> vm = new List<CrePublicidadVM>();
            foreach (var item in _CrePublicidadRepository.GetAll().OrderByDescending(a=>a.Created_Date)) {
                vm.Add(new CrePublicidadVM(item));
            }
            return View(vm);
        }

        [HttpPost]
        public ActionResult Index(int? StatusId, int? ChannelId, string ItemName = "")
        {
            List<CrePublicidadVM> vm = new List<CrePublicidadVM>();
            foreach (var item in _CrePublicidadRepository.FilterBy(StatusId,ChannelId, ItemName).OrderByDescending(a => a.Created_Date))
            {
                vm.Add(new CrePublicidadVM(item));
            }
            return View(vm);
        }

        public ActionResult Create() {
            ViewBag.FormAction = "Create";
            return View("Item");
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
                    string FilePath = Folder + "/" + vm.ArchivoImagen.FileName;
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
                    string FilePath = Folder + "/" + vm.ArchivoImagen.FileName;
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