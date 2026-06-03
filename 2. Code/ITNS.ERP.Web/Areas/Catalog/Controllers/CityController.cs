using ITNS.ERP.Controllers;
using ITNS.ERP.Data.Extensions.Catalog;
using ITNS.ERP.Data.Infrastructure;
using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Localization;
using ITNS.ERP.Model;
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
    public class CityController : BaseController
    {
        // GET: Catalog/City

        #region Properties
        private readonly IEntityBaseRepository<City> _CityRepository;
        private readonly IComboBox _ComboBoxExtensions;
        #endregion

        #region Constructor
        public CityController(
            IEntityBaseRepository<City> CityRepository,
            IComboBox ComboBoxExtensions,
            IUnitOfWork _unitOfWork) : base(_unitOfWork)
        {
            _CityRepository = CityRepository;
            _ComboBoxExtensions = ComboBoxExtensions;
        }
        #endregion

        #region Action
        public ActionResult Index()
        {
            List<CityVM> vm = new List<CityVM>();
            ViewBag.Country = _ComboBoxExtensions.GetCountry(true);
            ViewBag.ActionView = "/Catalog/City/Index";
            return View("Index",vm);

        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Index(int CountryId, int? StateId)
        {
            List<CityVM> vm = new List<CityVM>();
            try
            {
                var data = _CityRepository.FindBy(a => a.State.Cat_CountryId_FK == CountryId && (StateId == null || a.Cat_StateId_FK == StateId));

                foreach (var item in data)
                    vm.Add(new CityVM(item));


            }
            catch (Exception)
            {

            }

            ViewBag.Country = _ComboBoxExtensions.GetCountry(true);
            ViewBag.ActionView = "/Catalog/City/Index";
            return View("Index", vm);
        }

        public ActionResult Create()
        {
            ViewBag.Title = Resource.Catalog + ": " + Resource.Add + " " + Resource.City;
            ViewBag.Action = "Create";
            ViewBag.Return = null;
            ViewBag.Country = _ComboBoxExtensions.GetCountry(true);
            ViewBag.ActionView = "/Catalog/City/Index";
            return View("City");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(CityVM vm)
        {


            try
            {
                if (_CityRepository.CodeExists(vm.Code, null, vm.StateId))
                    ModelState.AddModelError("Code", Resource.CodeExists);

                if (ModelState.IsValid)
                {
                    City NewCity = new City();
                    NewCity.UpdateCity(vm, CurrentUserId, true);

                    _CityRepository.Add(NewCity);
                    _unitOfWork.Commit();

                    return RedirectToAction("Index");
                }

                string Log = ViewBag.CompanyRFC + " ; " + ViewBag.FullUserName + " ; " + CurrentUserId + " ; " + DateTime.Now
               + "; Busqueda ; Catalogo  Ciudad ;";
                Utilities.SaveLogger(Log, CurrentPathFiles + "/" + CurrentCompanyId + "/Bitacora/");
            }
            catch
            {
                ModelState.AddModelError("", Resource.AnUnexpectedError);
            }
            ViewBag.Title = Resource.Catalog + ": " + Resource.Add + " " + Resource.City;
            ViewBag.Action = "Create";
            ViewBag.Return = null;
            ViewBag.Country = _ComboBoxExtensions.GetCountry(true);
            ViewBag.ActionView = "/Catalog/City/Index";
            return View("City", vm);
        }

        public ActionResult Edit(int Id)
        {
            var City = _CityRepository.GetSingle(a => a.Id == Id);
            if (City == null)
                return RedirectToAction("Index");

            CityVM vm = new CityVM(City);

            ViewBag.Title = Resource.Edit + " " + Resource.City + ": " + vm.Name;
            ViewBag.Action = "Edit";
            ViewBag.Country = _ComboBoxExtensions.GetCountry(true);
            ViewBag.ActionView = "/Catalog/City/Index";
            return View("City", vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(CityVM vm)
        {
            try
            {
                var UpdateCity = _CityRepository.GetAll().FirstOrDefault(a => a.Id == vm.Id);
                if (UpdateCity == null)
                    return RedirectToAction("Index");

                if (_CityRepository.CodeExists(vm.Code, vm.Id, vm.StateId))
                    ModelState.AddModelError("Code", Resource.CodeExists);

                if (ModelState.IsValid)
                {
                    UpdateCity.UpdateCity(vm, CurrentUserId,false);

                    _CityRepository.Edit(UpdateCity);
                    _unitOfWork.Commit();

                    return RedirectToAction("Index");
                }
            }
            catch
            {
                ModelState.AddModelError("", Resource.AnUnexpectedError);
            }
            ViewBag.ActionView = "/Catalog/City/Index";
            ViewBag.Title = Resource.Edit + " " + Resource.City + ": " + vm.Name;
            ViewBag.Action = "Edit";
            ViewBag.Country = _ComboBoxExtensions.GetCountry(true);

            return View("City", vm);
        }
        #endregion

        #region Ajax
        [HttpPost]
        public ActionResult GetStatesForCountry(int country)
        {
            try
            {
                return Json(_ComboBoxExtensions.GetState(country, true));
            }
            catch
            {
                return Json(0);
            }
        }

        public ActionResult GetCityForState(int state)
        {
            try
            {
                return Json(_ComboBoxExtensions.GetCity(state, true));
            }
            catch
            {
                return Json(0);
            }
        }

        #endregion
    }
}