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
using System.Data;
using ITNS.ERP.Localization;

namespace ITNS.ERP.Web.Areas.Credit.Controllers
{

    [Authorize(Roles = "Admin, CRE_Admin")]

    public class QueryController : BaseController
    {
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


        public QueryController(
            IEntityBaseRepository<Parameter> ParameterRepository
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
        }

        public ActionResult Index() {
            ViewBag.DateStart = DateTime.Now;
            ViewBag.DateEnd = DateTime.Now;

            List<CreCreditoVM> vm = new List<CreCreditoVM>();
            return View(vm);
        }

        [HttpPost]
        public ActionResult Index(DateTime DateStart, DateTime DateEnd,int? CreditId, List<int> StatusId, string CustomerName = "", string filtro_id="")
        {
            ViewBag.DateStart = DateStart;
            ViewBag.DateEnd = DateEnd;

            List<CreCreditoVM> vm = new List<CreCreditoVM>();
            foreach (var item in _CreCreditoRepository.FilterBy(CreditId, StatusId, CustomerName, DateStart, DateEnd).OrderByDescending(a => a.Created_Date))
            {
                vm.Add(new CreCreditoVM(item));
            }
            ViewBag.filtro_id = filtro_id;
            ViewBag.Action = "Detail";
            ViewBag.Controller = "Query";
            ViewBag.Area = "Credit";
            ViewBag.StatusId = StatusId;
            return View(vm);
        }


        public ActionResult Detail(string Id) {
            if (string.IsNullOrWhiteSpace(Id)) {
                return RedirectToAction("Index");
            }
            int CreditoId = Convert.ToInt32(Id);
            var credito = _CreCreditoRepository.GetSingle(a=>a.Id == CreditoId);
            if (credito == null)
            {
                return RedirectToAction("Index");
            }
            //if (credito.Estatus == EstatusCredito.PreAutorizado && DateTime.Now > credito.FechaActivacionCredito)
            //{
            //    credito.Estatus = EstatusCredito.Caducado;
            //    _CreCreditoRepository.Edit(credito);
            //    _unitOfWork.Commit();
            //}

            Helpers.Credit.CreditKardexVM vm = Helpers.Credit.CreditKardex.Info(CreditoId);
            if (vm == null)
            {
                return RedirectToAction("Index");
            }
            vm.Modulo = "Detail.Query";

            var folio = _CreFoliosAutorizacionRepository.FindBy(a => a.CancelacionCredito.CreditoId_FK == CreditoId).OrderByDescending(a=>a.Created_Date).FirstOrDefault();
            if (folio != null) {
                vm.FolioAutorizacion_Id = folio.Id;
                vm.FolioAutorizacion_Fecha = folio.Created_Date;
                if (folio.Aprobo !=null)
                {
                    vm.FolioAutorizacion_SolicitadoPor = folio.Aprobo.FullName;
                }
                vm.FolioAutorizacion_Estatus = folio.EstatusAprobacion;
                vm.FolioAutorizacion_Tipo = folio.Tipo;
            }

            vm.EstadoCuenta = Helpers.Credit.CreditHelpers.EstadosCuenta(CreditoId, false, null, string.Empty);

            return View(vm);
        }

        public ActionResult GetExcelQuery(DateTime DateStart, DateTime DateEnd, int? CreditId, List<int> StatusId, string CustomerName = "")
        {
            try
            {

                DataTable dt = new DataTable();
                dt.Columns.Add($"#{Resource.Credit}", typeof(string));
                dt.Columns.Add($"{Resource.Active}", typeof(string));
                dt.Columns.Add($"{Resource.Origin}", typeof(string));
                dt.Columns.Add($"{Resource.Agreement}", typeof(string));
                dt.Columns.Add($"{Resource.Partner}", typeof(string));
                dt.Columns.Add($"{Resource.Last3} {Resource.Status}", typeof(string));
                dt.Columns.Add($"{Resource.BranchOffice}", typeof(string));
                dt.Columns.Add($"{Resource.CreatedDate}", typeof(string));
                dt.Columns.Add($"{Resource.Expires}", typeof(string));
                dt.Columns.Add($"{Resource.Product}", typeof(string));
                dt.Columns.Add($"{Resource.ProductType}", typeof(string));
                dt.Columns.Add($"{Resource.Customer}", typeof(string));
                dt.Columns.Add($"{Resource.Amount}", typeof(string));


                for (int i = 0; i < dt.Columns.Count; i++)
                    dt.Columns[i].AllowDBNull = true;

                List<CreCreditoVM> vm = new List<CreCreditoVM>();
                foreach (var item in _CreCreditoRepository.FilterBy(CreditId, StatusId, CustomerName,DateStart,DateEnd).OrderByDescending(a => a.Created_Date))
                {
                    vm.Add(new CreCreditoVM(item));
                }


                foreach (var item in vm)
                {
                    var detail = item; 





                    dt.Rows.Add(
                        detail.Id.ToString("D8"),
                        detail.Activo ? Resource.Yes :Resource.No ,
                        detail.OrigenCredito.ToString(),
                        $"{detail.ConvenioId} | {detail.ConvenioNombre}",
                        $"{detail.SocioId} | {detail.SocioNombre}",
                        detail.EstatusCredito,
                        detail.SucursalNombre,
                        detail.Created_Date.ToString("dd/MM/yyyy"),
                        detail.FechaVigenciaPre.ToString("dd/MM/yyyy"),
                        detail.NombreProducto,
                        $"{Resource.Credit} {detail.TipoCredito.ToString()} ({detail.TipoAdquisicion.ToString()})",
                        detail.NombreCliente,
                        detail.MontoMaximoCredito




                     );
                }
                string fileName = $"{Resource.Query}_{Resource.Credits}_{DateStart.ToString("yyyy_MM_dd")}_{DateEnd.ToString("yyyy_MM_dd")}";

                var fileBytes = Utilities.DataTableToExcel(dt, fileName, true);

                if (fileBytes == null)
                    return Content("No file name provided");
                else
                    return File(fileBytes, System.Net.Mime.MediaTypeNames.Application.Octet, string.Format("{0}.xlsx", fileName));

            }
            catch (Exception e) { return Content("No file name provided"); }
        }

    }
}