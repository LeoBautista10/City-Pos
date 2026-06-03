using ITNS.ERP.Controllers;
using ITNS.ERP.Data.Infrastructure;
using ITNS.ERP.Localization;
using ITNS.ERP.Model;
using ITNS.ERP.Services.Credit.Services;
using ITNS.ERP.Services.Credit.ViewModels.VentaCancelada;
using ITNS.ERP.Web.Helpers;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace ITNS.ERP.Web.Areas.Credit.Controllers
{
    public class SaleCanceledController : BaseController
    {
        #region Properties
        private readonly IVentaCanceladaService _VentaCanceladaService;
        private readonly Sqids.SqidsEncoder _sqids;
        #endregion

        #region Constructor
        public SaleCanceledController(
              IVentaCanceladaService VentaCanceladaService
            , Sqids.SqidsEncoder sqids
            , IUnitOfWork unitOfWork) : base(unitOfWork)
        {
            _sqids = sqids;
            _VentaCanceladaService = VentaCanceladaService;
        }
        #endregion

        #region Actions
        // GET: Credit/SaleCanceled
        public ActionResult Index()
        {
            ViewBag.EstatusCredito = Utilities.GetEnumSelectList<EstatusCredito>(); ;
            //var xd = _VentaCanceladaService.CreateVentaCancelada(1, 12, 201, "Samsung", "Galaxy", "102354ASDAGAS12", 1);
            //_VentaCanceladaService.UpdateVentaCancelada(xd.Value.VentaCanceladaId, "No pago", 1);

            DateTime DateStart = DateTime.Now;
            DateTime DateEnd = DateTime.Now;

            ViewBag.DateStart = DateStart;
            ViewBag.DateEnd = DateEnd;

            return View(new List<GetCancelacionVentaVM>());
        }
        [HttpPost]
        public ActionResult Index(DateTime DateStart, DateTime DateEnd, EstatusCredito? EstatusCreditoId)
        {
            ViewBag.EstatusCredito = Utilities.GetEnumSelectList<EstatusCredito>(); 

            ViewBag.DateStart = DateStart;
            ViewBag.DateEnd = DateEnd;
            var VentaCancelada = _VentaCanceladaService.GetCancelacionVenta(DateStart, DateEnd, EstatusCreditoId);
            return View(VentaCancelada);
        }

        public ActionResult GetExcelReportSalesCanceledProccessCT(DateTime DateStart, DateTime DateEnd, EstatusCredito? EstatusCreditoId)
        {

            try
            {
                DataTable dt = new DataTable();
                dt.Columns.Add(Resource.CreatedDate, typeof(string));
                dt.Columns.Add($"{Resource.Hour} {Resource.Created2}", typeof(string));
                dt.Columns.Add(Resource.DateRegisterCause, typeof(string));
                dt.Columns.Add($"{Resource.HourRegisterCause}", typeof(string));
                dt.Columns.Add($"#{Resource.Credit}", typeof(int));

                dt.Columns.Add(Resource.Division, typeof(string));
                dt.Columns.Add(Resource.Zone, typeof(string));
                dt.Columns.Add(Resource.State, typeof(string));
                dt.Columns.Add(Resource.City, typeof(string));
                dt.Columns.Add(Resource.Plaza, typeof(string));
                dt.Columns.Add(Resource.BranchOffice, typeof(string));
                dt.Columns.Add(Resource.Agent, typeof(string));

                dt.Columns.Add(Resource.Brand, typeof(string));
                dt.Columns.Add(Resource.Model, typeof(string));
                dt.Columns.Add(Resource.IMEI, typeof(string));

                dt.Columns.Add(Resource.CauseCancellation, typeof(string));
                dt.Columns.Add(Resource.Description, typeof(string));

                for (int i = 0; i < dt.Columns.Count; i++)
                    dt.Columns[i].AllowDBNull = true;

                var lstRSaleProcessVt = _VentaCanceladaService.GetCancelacionVenta(DateStart, DateEnd, EstatusCreditoId);

                foreach (var detail in lstRSaleProcessVt)
                {
                    dt.Rows.Add(detail.FechaCreacion.ToString("yyyy-MM-dd"),
                                detail.FechaCreacion.ToString("HH:mm:ss"),
                                detail.FechaActualizacion.HasValue ? detail.FechaActualizacion.Value.ToString("yyyy-MM-dd") : "",
                                detail.FechaActualizacion.HasValue ? detail.FechaActualizacion.Value.ToString("HH:mm:ss") : "",

                                detail.CreditoId,
                                detail.Division,
                                detail.Zona,
                                detail.Estado,

                                detail.Ciudad,
                                detail.Plaza,
                                detail.Sucursal,
                                detail.Vendedor,

                                detail.Marca,
                                detail.Modelo,
                                detail.IMEI,

                                detail.TextoCatalogoMotivoCancelacion,
                                detail.CausaCanceacion);
                }

                string fileName = $"{Resource.Process}_{Resource.Sale}{Resource.Canceled}_CT_{DateTime.Now.ToString("yyyy_MM_dd")}";

                var fileBytes = Utilities.DataTableToExcel(dt, fileName, true);

                if (fileBytes == null)
                    return Content("No file name provided");
                else
                    return File(fileBytes, System.Net.Mime.MediaTypeNames.Application.Octet, string.Format("{0}.xlsx", fileName));

            }
            catch (Exception) { return Content("No file name provided"); }
        }

        public ActionResult CancelSaleDetail(string Id)
        {
            int _Id = _sqids.Decode(Id).Single();
            CancelSaleDataVM  vm= new CancelSaleDataVM();
            vm.Id = _Id;
            return View(vm);
        }

        #endregion

        #region AJAX

        public ActionResult CancelSale(CancelSaleDataVM vm)
        {
            _ = new { VentaCanceladaId = 0 };
            object result;
            try
            {
                vm.Marca = vm.Marca is null ? string.Empty : vm.Marca;
                vm.Modelo = vm.Modelo is null ? string.Empty : vm.Modelo;
                vm.IMEI= vm.IMEI is null ? string.Empty : vm.IMEI;

                var xd = _VentaCanceladaService.CreateVentaCancelada(vm.CreditoId, CurrentUserId, vm.CurrentWarehouseId, vm.Marca, vm.Modelo, vm.IMEI, CurrentUserId);
                //result = new { VentaCanceladaId = _sqids.Encode(xd.Value.VentaCanceladaId) };
                result = new { VentaCanceladaId = xd.Value.VentaCanceladaId };
            }
            catch { result = new { VentaCanceladaId = 0 }; }
            return Json(result);
        }

        [HttpPost]
        public ActionResult UpdateCancelSale(CancelSaleDataVM vm)
        {
            _ = new { success = false };
            object result;

            if (string.IsNullOrEmpty(vm.CausaCancelacion))
            {
                result = new { success = false };
            } else
            {
                try
                {
                    var VentaCancelada = _VentaCanceladaService.UpdateVentaCancelada(vm.Id, vm.CausaCancelacion, CurrentUserId, vm.CreCatMotivoVentaCanceladaId_FK);
                    result = new { success = VentaCancelada.Success };
                }
                catch { result = new { VentaCanceladaId = false }; }
            }
            return Json(result);
        }


        #endregion

        public class CancelSaleDataVM
        {
            public int Id { get; set; }
            public int CreditoId { get; set; } 
            public string Marca { get; set; }
            public string Modelo { get; set; }
            public string IMEI { get; set; }
            public int CurrentWarehouseId { get; set; }
            public string CausaCancelacion { get; set; }
            public int CreCatMotivoVentaCanceladaId_FK { get; set; }
        }
    }
}