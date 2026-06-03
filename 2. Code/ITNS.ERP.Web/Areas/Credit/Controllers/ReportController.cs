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
using ITNS.ERP.Web.ViewModels.Credit.Report;

namespace ITNS.ERP.Web.Areas.Credit.Controllers
{
    public class ReportController  :BaseController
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
    private readonly IComboBox _IComboBox;
    private readonly INotificationServices _notificationServices;
    private readonly IEntityBaseRepository<NotificationTemplate> _NotificationTemplateRepository;


    public ReportController(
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
        , IComboBox IComboBox
        , IEntityBaseRepository<NotificationTemplate> NotificationTemplateRepository

    ) : base(unitOfWork)
    {
        _CreBuroCelularRepository = CreBuroCelularRepository;
        _CreBuroPersonaRepository = CreBuroPersonaRepository;
        _ParameterRepository = ParameterRepository;
        _CreParametrosRepository = CreParametrosRepository;
        _CreClienteRepository = CreClienteRepository;
        _CustomerRepository = CustomerRepository;
        _IComboBox = IComboBox;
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

        // GET: Credit/Report
        public ActionResult DetalleCartera()
        {
            ViewBag.Division = _IComboBox.GetDivision(CurrentCompanyId, true);
            ViewBag.Zone = _IComboBox.GetZone(CurrentCompanyId, true);
            ViewBag.State = _IComboBox.GetState(1, true);
            ViewBag.Plaza = _IComboBox.GetPlaza(CurrentCompanyId, true);
            ViewBag.Warehouse = _IComboBox.GetWarehouse(CurrentCompanyId, true);
            ViewBag.Sellers = _IComboBox.GetUserSellers(CurrentCompanyId);
            ViewBag.Status = CbmStatus;

            List<ReportDetCarteraVM> result = new List<ReportDetCarteraVM>();
            try
            {
            }
            catch
            { }

            return View(result);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult DetalleCartera(DateTime DateStart, DateTime DateEnd,
            int? Warehouse,
            int? Zone, int? Division,
            int? State, int? City,
            int? Plaza, int? SellerId,
            EstatusCredito? StatusId)
        {
            ViewBag.Division = _IComboBox.GetDivision(CurrentCompanyId, true);
            ViewBag.Zone = _IComboBox.GetZone(CurrentCompanyId, true);
            ViewBag.State = _IComboBox.GetState(1, true);
            ViewBag.Plaza = _IComboBox.GetPlaza(CurrentCompanyId, true);
            ViewBag.Warehouse = _IComboBox.GetWarehouse(CurrentCompanyId, true);
            ViewBag.Sellers = _IComboBox.GetUserSellers(CurrentCompanyId);
            ViewBag.Status = CbmStatus;
            List<ReportDetCarteraVM> result = new List<ReportDetCarteraVM>();
            try
            {
                var r = _CreCreditoRepository.GetAll().Where(w => 
                (w.Warehouse.Cat_DivisionId_FK==Division || Division==null)
                && (w.Created_Date >= DateStart && w.Created_Date <= DateEnd)
                && (w.Warehouse.Cat_ZoneId_FK == Zone || Zone == null)
                && (w.Warehouse.City.Cat_StateId_FK == State || State == null)
                && (w.Warehouse.Cat_CityId_FK == City || City == null)
                && (w.Warehouse.Cat_PlazaId_FK == Plaza || Plaza == null)
                && (w.WarehouseId_FK == Warehouse || Warehouse == null)
                && (w.VendedorId_FK == SellerId || SellerId == null)
                && (w.Estatus == StatusId || StatusId == null)
                );

                foreach (var c in r)
                    result.Add(new ReportDetCarteraVM(c));
            }
            catch
            { }
            return View(result);
        }

        // GET: Credit/Report
        public ActionResult CarteraConsolidada()
        {
            ViewBag.Division = _IComboBox.GetDivision(CurrentCompanyId, true);
            ViewBag.Zone = _IComboBox.GetZone(CurrentCompanyId, true);
            ViewBag.State = _IComboBox.GetState(1, true);
            ViewBag.Plaza = _IComboBox.GetPlaza(CurrentCompanyId, true);
            ViewBag.Warehouse = _IComboBox.GetWarehouse(CurrentCompanyId, true);
            ViewBag.Sellers = _IComboBox.GetUserSellers(CurrentCompanyId);
            ViewBag.Status = CbmStatus;

            List<ReportCarteraConVM> result = new List<ReportCarteraConVM>();
            try
            {
            }
            catch
            { }

            return View(result);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult CarteraConsolidada(DateTime DateStart, DateTime DateEnd,
            int? Warehouse,
            int? Zone, int? Division,
            int? State, int? City,
            int? Plaza, int? SellerId,
            EstatusCredito? StatusId)
        {
            ViewBag.Division = _IComboBox.GetDivision(CurrentCompanyId, true);
            ViewBag.Zone = _IComboBox.GetZone(CurrentCompanyId, true);
            ViewBag.State = _IComboBox.GetState(1, true);
            ViewBag.Plaza = _IComboBox.GetPlaza(CurrentCompanyId, true);
            ViewBag.Warehouse = _IComboBox.GetWarehouse(CurrentCompanyId, true);
            ViewBag.Sellers = _IComboBox.GetUserSellers(CurrentCompanyId);
            ViewBag.Status = CbmStatus;
            List<ReportCarteraConVM> result = new List<ReportCarteraConVM>();
            try
            {
                var r = _CreCreditoRepository.GetAll().Where(w =>
                (w.Warehouse.Cat_DivisionId_FK == Division || Division == null)
                && (w.Created_Date >= DateStart && w.Created_Date <= DateEnd)
                && (w.Warehouse.Cat_ZoneId_FK == Zone || Zone == null)
                && (w.Warehouse.City.Cat_StateId_FK == State || State == null)
                && (w.Warehouse.Cat_CityId_FK == City || City == null)
                && (w.Warehouse.Cat_PlazaId_FK == Plaza || Plaza == null)
                && (w.WarehouseId_FK == Warehouse || Warehouse == null)
                && (w.VendedorId_FK == SellerId || SellerId == null)
                && (w.Estatus == StatusId || StatusId == null)
                ); 

                foreach (var c in r.Select(s => s.Estatus).Distinct())
                {
                    var ListStatus = r.Where(w => w.Estatus == c).ToList();
                    ReportCarteraConVM model = new ReportCarteraConVM();

                    model.Estatus = c.ToString();
                    model.Cantidad = ListStatus.Count();
                    model.Monto_Credito = ListStatus.Sum(s => s.TotalCredito);
                    model.Monto_Pagado = ListStatus.SelectMany(s => s.Amortizaciones).Where(w => w.PagosAmortizacion.Count != 0).Sum(s => s.MontoTotal);
                    model.Monto_Pendiente = ListStatus.SelectMany(s => s.Amortizaciones).Where(w => w.PagosAmortizacion.Count == 0).Sum(s => s.MontoTotal);  

                    model.Capital_Total = ListStatus.Sum(s => s.TotalCapital);
                    model.Capital_Pagado = ListStatus.Sum(s => s.CapitalPagado);
                    model.Capital_Pendiente = model.Capital_Total - model.Capital_Pagado;
                      
                    model.Interes_Pagado = ListStatus.SelectMany(s => s.Amortizaciones).Where(w => w.PagosAmortizacion.Count != 0).Sum(s => s.Intereses);
                    model.Interes_Pendiente = ListStatus.SelectMany(s => s.Amortizaciones).Where(w => w.PagosAmortizacion.Count == 0).Sum(s => s.Intereses);

                    model.Comisiones = ListStatus.Sum(s => s.Enagnche);
                    result.Add(model);
                }


                foreach (var model in result)
                { 
                    model.Por_Monto_Credito =(model.Monto_Credito)/( result.Sum(s => s.Monto_Credito)==0?1:result.Sum(s => s.Monto_Credito));
                    model.Por_Monto_Pagado = (model.Monto_Pagado ) /( result.Sum(s => s.Monto_Pagado) == 0 ? 1 : result.Sum(s => s.Monto_Pagado));
                    model.Por_Monto_Pendiente = (model.Monto_Pendiente ) /( result.Sum(s => s.Monto_Pendiente) == 0 ? 1 : result.Sum(s => s.Monto_Pendiente));

                    model.Por_Capital_Total = (model.Capital_Total ) / (result.Sum(s => s.Capital_Total) == 0 ? 1 : result.Sum(s => s.Capital_Total));
                    model.Por_Capital_Pagado = (model.Capital_Pagado ) / (result.Sum(s => s.Capital_Pagado) == 0 ? 1 : result.Sum(s => s.Capital_Pagado));
                    model.Por_Capital_Pendiente = (model.Capital_Pendiente ) / (result.Sum(s => s.Capital_Pendiente) == 0 ? 1 : result.Sum(s => s.Capital_Pendiente));

                    model.Por_Interes_Pagado = (model.Interes_Pagado  ) / (result.Sum(s => s.Interes_Pagado) == 0 ? 1 : result.Sum(s => s.Interes_Pagado));
                    model.Por_Interes_Pendiente = (model.Interes_Pendiente) / (result.Sum(s => s.Interes_Pendiente) == 0 ? 1 : result.Sum(s => s.Interes_Pendiente));

                    model.Por_Comisiones = (model.Comisiones ) / (result.Sum(s => s.Comisiones) == 0 ? 1 : result.Sum(s => s.Comisiones));
                }

            }
            catch (Exception e)
            { }
            return View(result);
        }


        public ActionResult GetCityForState(int StateId)
        {
            try
            {
                return Json(_IComboBox.GetCity(StateId, true));
            }
            catch { return Json(0); }
        }

        public ActionResult GetPlazaForCity(int CityId)
        {
            try
            {
                if (User.IsInRole("POS_Supervisor"))
                {
                    return Json(_IComboBox.GetPlaza(CurrentCompanyId, true).Where(w => w.Value == CurrentUserPlazaId + ""));
                }
                return Json(_IComboBox.GetPlaza(CurrentCompanyId, true));
            }
            catch { return Json(0); }
        }
         
        private IEnumerable<SelectListItem> CbmStatus
        {
            get
            {
                yield return new SelectListItem { Text = "Pre Autorizado", Value = "00" };
                yield return new SelectListItem { Text = "Activo En Tiempo", Value = "01" }; 
                yield return new SelectListItem { Text = "ActivoRetraso", Value = "02" }; 
                yield return new SelectListItem { Text = "Fraude", Value = "03" }; 
                yield return new SelectListItem { Text = "Terminado Fraude", Value = "04" };
                yield return new SelectListItem { Text = "Terminado Correcto", Value = "05" };
                yield return new SelectListItem { Text = "Cancelado", Value = "06" };
                yield return new SelectListItem { Text = "Caducado", Value = "10" };


            }
        }
    }
}