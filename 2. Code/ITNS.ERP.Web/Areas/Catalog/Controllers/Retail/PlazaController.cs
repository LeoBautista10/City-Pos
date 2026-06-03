using ITNS.ERP.Controllers;
using ITNS.ERP.Data.Extensions.Catalog;
using ITNS.ERP.Data.Infrastructure;
using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Localization;
using ITNS.ERP.Services.POSServices;
using ITNS.ERP.Web.Helpers;
using ITNS.ERP.Web.Helpers.MappingEntitiesToVM;
using ITNS.ERP.Web.ViewModels.Catalog;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace ITNS.ERP.Web.Areas.Catalog.Controllers
{
    public class PlazaController : BaseController
    {
        // GET: Catalog/Plaza
        #region Propierties
        private readonly IEntityBaseRepository<Model.Plaza> _PlazaRepository;
        private readonly IComboBox _IComboBox;
        private readonly IPagoServiciosConciliacionService _pagoServiciosConciliacionService;
        #endregion

        #region Constructor
        public PlazaController(IEntityBaseRepository<Model.Plaza> PlazaRepository,
            IPagoServiciosConciliacionService pagoServiciosConciliacionService,
            IComboBox ComboBoxExtensions, IUnitOfWork _unitOfWork) : base(_unitOfWork)
        {
            _PlazaRepository = PlazaRepository;
            _IComboBox = ComboBoxExtensions;
            _pagoServiciosConciliacionService = pagoServiciosConciliacionService;
        }
        #endregion

        #region Actions
        public ActionResult Index()
        {
            ICollection<PlazaVM> list = new List<PlazaVM>();
            try
            {

        
                var Data = _PlazaRepository.GetAll().Where(a => a.Cat_CompanyId_FK == CurrentCompanyId);

                foreach (var item in Data)
                    list.Add(new PlazaVM(item));

                string Log = ViewBag.CompanyRFC + " ; " + ViewBag.FullUserName + " ; " + CurrentUserId + " ; " + DateTime.Now
                  + "; Busqueda ; Catalogo  Marca ;";
                Utilities.SaveLogger(Log, CurrentPathFiles + "/" + CurrentCompanyId + "/Bitacora/");

            }
            catch { }

            ViewBag.ActionMenuUrl = "/Catalog/Plaza/Index";
            ViewBag.ActionMenuOperation = "Detail";


            return View("Index", list);

        }

        public ActionResult Create()
        {
            ViewBag.Title = Resource.Catalog + ": " + Resource.Add + " " + Resource.Plaza;
            ViewBag.Action = "Create";
            ViewBag.ActionMenuUrl = "/Catalog/Plaza/Index";
            ViewBag.ActionMenuOperation = "Write";
            ViewBag.Country = _IComboBox.GetCountry(true);


            return View("Create");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(PlazaVM vm)
        {
            ViewBag.Title = Resource.Catalog + ": " + Resource.Add + " " + Resource.Plaza;
            try

            {
                if (_PlazaRepository.CodeExists(vm.Name, null, CurrentCompanyId))
                    ModelState.AddModelError("Name", Resource.CodeExists);


                if (ModelState.IsValid)
                {
                    Model.Plaza newPlaza = new Model.Plaza();
                    newPlaza.UpdatePlaza(vm, CurrentUserId, CurrentCompanyId, true);
                    _PlazaRepository.Add(newPlaza);
                    _unitOfWork.Commit();
                    return RedirectToAction("Index");
                }
            }
            catch { ModelState.AddModelError("", Resource.AnUnexpectedError); }
            ViewBag.Action = "Create";
            ViewBag.ActionMenuUrl = "/Catalog/Plaza/Index";
            ViewBag.ActionMenuOperation = "Write";
            ViewBag.Country = _IComboBox.GetCountry(true);


            return View("Create", vm);
        }

        public ActionResult Edit(int Id)
        {


            ViewBag.Country = _IComboBox.GetCountry(true);
            PlazaVM Model = new PlazaVM();

            try
            {
                var updatePlazaRepository = _PlazaRepository.GetAll().Where(a => a.Id == Id && a.Cat_CompanyId_FK == CurrentCompanyId).FirstOrDefault();
                if (updatePlazaRepository == null)
                    return RedirectToAction("Index");

                Model = new PlazaVM(updatePlazaRepository);
            }
            catch
            {

                return RedirectToAction("Index");
            }


            ViewBag.Title = Resource.Edit + " " + Resource.Plaza + ": " + Model.Name;
            ViewBag.Action = "Edit";

            ViewBag.ActionMenuUrl = "/Catalog/Plaza/Index";
            ViewBag.ActionMenuOperation = "Edit";
            return View("Create", Model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(PlazaVM vm)
        {
            ViewBag.Title = Resource.Edit + " " + Resource.Plaza + ": " + vm.Name;
            ViewBag.Country = _IComboBox.GetCountry(true);
            ViewBag.Action = "Edit";

            try
            {
                var updatePlazaRepository = _PlazaRepository.GetSingle(a => a.Id == vm.Id && a.Cat_CompanyId_FK == CurrentCompanyId);
                if (updatePlazaRepository == null)
                    return RedirectToAction("Index");

                if (_PlazaRepository.CodeExists(vm.Name, vm.Id, CurrentCompanyId))
                    ModelState.AddModelError("Code", Resource.CodeExists);



                if (ModelState.IsValid)
                {
                    updatePlazaRepository.UpdatePlaza(vm, CurrentUserId, CurrentCompanyId, false);
                    _PlazaRepository.Edit(updatePlazaRepository);
                    _unitOfWork.Commit();
                    return RedirectToAction("Index");
                }
            }
            catch { ModelState.AddModelError("", Resource.AnUnexpectedError); }
            ViewBag.ActionMenuUrl = "/Catalog/Plaza/Index";
            ViewBag.ActionMenuOperation = "Edit";
            return View("Create", vm);
        }
        #endregion

        #region Ajax
        [HttpPost]
        public ActionResult GetStatesForCountry(int country)
        {
            return Json(_IComboBox.GetState(country, true));
        }

        [HttpPost]
        public ActionResult GetCitysForState(int state)
        {
            return Json(_IComboBox.GetCity(state, true));
        }
        #endregion
    }
}