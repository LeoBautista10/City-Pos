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
using ITNS.ERP.Data.Extensions;
using System.Data.Entity;

namespace ITNS.ERP.Web.Areas.Credit.Controllers
{

    public class CollectionController : BaseController
    {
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


        public CollectionController(
            IEntityBaseRepository<Parameter> ParameterRepository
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
        }

        public ActionResult Index() {
            List<CreCreditoVM> vm = new List<CreCreditoVM>();
            ViewBag.Action = "CallLog";
            ViewBag.Controller = "Collection";
            ViewBag.Area = "Credit";
            return View(vm);
        }

        [HttpPost]
        public ActionResult Index(int? CreditId, int? StatusId, string CustomerName = "")
        {
            var vm = _CreCreditoRepository
                .FilterBy(CreditId, StatusId, CustomerName)
                .OrderByDescending(a => a.Created_Date)
                .AsNoTracking()
                .ToList()
                .Select(item => new CreCreditoVM(item))
                .ToList();


            ViewBag.Action = "CallLog";
            ViewBag.Controller = "Collection";
            ViewBag.Area = "Credit";
            return View(vm);
        }

        public ActionResult CallLog(string Id) {
            if (string.IsNullOrWhiteSpace(Id)) {
                return RedirectToAction("Index");
            }
            int intId = Convert.ToInt32(Id);
            var credito = _CreCreditoRepository.GetSingle(a=>a.Id == intId);

            Helpers.Credit.CreditKardexVM vm = Helpers.Credit.CreditKardex.Info(intId);
            if (vm == null)
            {
                return RedirectToAction("Index");
            }
            vm.EstadoCuenta = Helpers.Credit.CreditHelpers.EstadosCuenta(intId, false, null, string.Empty);
            List<CreLogLlamadasVM> Log = new List<CreLogLlamadasVM>();
            foreach (var log in _CreLogLlamadasRepository.GetAll().Where(a => a.CreditoId_FK == intId).OrderByDescending(a => a.Created_Date)) {
                var item = new CreLogLlamadasVM(log);
                item.AgenteCobranza = _UserRepository.GetSingle(a => a.Id == log.Created_User).FullName;
                Log.Add(item);
            }
            ViewBag.Log = Log;
            return View(vm);
        }

        public ActionResult AddRecord(FormCollection form) {
            var result = new { status = "error", registro = new CreLogLlamadasVM() };

            var Comentarios = form["Comentarios"].ToString().Trim();
            var PersonaContactada = form["PersonaContactada"].ToString().Trim();

            if (string.IsNullOrWhiteSpace(PersonaContactada)) {
                return Json(result);
            }

            if (string.IsNullOrWhiteSpace(Comentarios))
            {
                return Json(result);
            }

            if (PersonaContactada == "undefined") {
                return Json(result);
            }

            if (Comentarios == "undefined")
            {
                return Json(result);
            }

            try
            {
                CreLogLlamadas item = new CreLogLlamadas
                {
                    Created_Date = DateTime.Now,
                    Created_User = CurrentUserId,
                    Comentarios = Comentarios,
                    PersonaContactada = PersonaContactada,
                    CreditoId_FK = Convert.ToInt32(form["CreditoId_FK"].ToString())
                };
                if (form["CompromisoPago"].ToString() == "true")
                {
                    item.CompromisoPago = Convert.ToDateTime(form["FechaCompromisoPago"].ToString());
                }
                _CreLogLlamadasRepository.Add(item);
                _unitOfWork.Commit();
                result = new { status = "success", registro = new CreLogLlamadasVM(item) };
            }
            catch { result = new { status = "error", registro = new CreLogLlamadasVM() }; }

            return Json(result);

        }
    }
}