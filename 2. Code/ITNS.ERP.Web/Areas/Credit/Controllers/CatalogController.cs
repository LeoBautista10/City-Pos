using ITNS.ERP.Controllers;
using ITNS.ERP.Data.Infrastructure;
using ITNS.ERP.Services.Credit.Services;
using ITNS.ERP.Web.ViewModels.Credit;
using Newtonsoft.Json;
using System.Collections.Generic;
using System.Web.Mvc;
using ITNS.ERP.Localization;

namespace ITNS.ERP.Web.Areas.Credit.Controllers
{

    public class CatalogController : BaseController
    {

        private readonly ICreditCatalogService _CreditCatalogService;

        public CatalogController(IUnitOfWork unitOfWork
            , ICreditCatalogService CreditCatalogService
            ) : base(unitOfWork)
        {
            _CreditCatalogService = CreditCatalogService;
        }

        [Authorize(Roles = "Admin, CRE_Admin, CRE_Supevisor, CRE_MesaCreditos, CRE_MonitoreoITNS")]
        public ActionResult Index()
        {
            return View();
        }

        #region MotivoVentaCancelada

        [Authorize(Roles = "Admin, CRE_Admin, CRE_Supevisor, CRE_MesaCreditos, CRE_MonitoreoITNS")]
        public ActionResult MotivoVentaCancelada()
        {
            return View(MotivoVentaCanceladaAll);
        }

        [Authorize(Roles = "Admin, CRE_Admin, CRE_Supevisor, CRE_MesaCreditos, CRE_MonitoreoITNS")]
        public ActionResult VentaCanceladaCreate()
        {
            return View("VentaCancelada", new CreCatMotivoCancelacionVentaVM());
        }

        [Authorize(Roles = "Admin, CRE_Admin, CRE_Supevisor, CRE_MesaCreditos, CRE_MonitoreoITNS")]
        public ActionResult VentaCanceladaEdit(int? Id)
        {
            if (Id != null)
            {
                var vm = JsonConvert.DeserializeObject<CreCatMotivoCancelacionVentaVM>(_CreditCatalogService.MotivoVentaCancelada(Id.Value));
                return View("VentaCancelada", vm);
            }

            return RedirectToAction("Index");
        }

        [HttpPost]
        [Authorize(Roles = "Admin, CRE_Admin, CRE_Supevisor, CRE_MesaCreditos, CRE_MonitoreoITNS")]
        public ActionResult VentaCancelada(CreCatMotivoCancelacionVentaVM vm)
        {
            if (!ModelState.IsValid) 
                return View(vm);

            bool IsNew = vm.Created_User == 0;

            if (IsNew)
            {
                if (_CreditCatalogService.ExisteRegistroVentaCancelada(vm.Code, vm.CausaCancelacion))
                {
                    ModelState.AddModelError("Code", Resource.Duplicated);
                    ModelState.AddModelError("CausaCancelacion", Resource.Duplicated);
                    return View(vm);
                }
            }

            string json = JsonConvert.SerializeObject(vm);

            if (_CreditCatalogService.GuardarMotivoVentaCancelada(json, CurrentUserId, IsNew))
                return RedirectToAction("MotivoVentaCancelada");

            return View(vm);
        }

        [HttpPost] // AJAX
        [Authorize(Roles = "Admin, CRE_Admin, CRE_POSVenta, CRE_Supevisor, CRE_MesaCreditos, CRE_MonitoreoITNS")]
        public ActionResult CatalogoMotivoVentaCancelada()
        {
            return Json(MotivoVentaCanceladaAll);
        }

        private List<CreCatMotivoCancelacionVentaVM> MotivoVentaCanceladaAll
        {
            get
            {
                var vm = JsonConvert.DeserializeObject<List<CreCatMotivoCancelacionVentaVM>>(_CreditCatalogService.CatMotivoVentaCancelada()); return vm;
            }
        }

        #endregion

    }
}