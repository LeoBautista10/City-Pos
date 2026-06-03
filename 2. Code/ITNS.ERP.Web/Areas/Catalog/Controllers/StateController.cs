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
    public class StateController : BaseController
    {
        // GET: Catalog/State
        #region Properties
        private readonly IEntityBaseRepository<State> _StateRepository;
        private readonly IComboBox _ComboBoxExtensions;
        private readonly IEntityBaseRepository<Country> _CountryRepository;
        #endregion

        #region Constructor
        public StateController(
            IEntityBaseRepository<State> StateRepository,
            IEntityBaseRepository<Country> CountryRepository,
        IComboBox ComboBoxExtensions, IUnitOfWork _unitOfWork) : base(_unitOfWork)
        {
            _StateRepository = StateRepository;
            _ComboBoxExtensions = ComboBoxExtensions;
            _CountryRepository = CountryRepository;
        }


        #endregion

        #region Action
        public ActionResult Index()
        {
            ICollection<StateVM> result = new List<StateVM>();

            try
            {
                foreach (var item in _StateRepository.FindBy(a=>a.Cat_CountryId_FK==1) )
                    result.Add(new StateVM(item));

                string Log = ViewBag.CompanyRFC + " ; " + ViewBag.FullUserName + " ; " + CurrentUserId + " ; " + DateTime.Now
                + "; Busqueda ; Catalogo Estado;";
                Utilities.SaveLogger(Log, CurrentPathFiles + "/" + CurrentCompanyId + "/Bitacora/");

            }
            catch { }
            
            ViewBag.Country = GetCountry(true);
            ViewBag.ActionView = "/Catalog/State/Index";
            return View(result);
        }

        [HttpPost]
        public ActionResult Index(int? CountryId)
        {
            ICollection<StateVM> result = new List<StateVM>();

            try
            {
                foreach (var item in _StateRepository.FindBy( a =>(CountryId == null || a.Cat_CountryId_FK == CountryId)))
                    result.Add(new StateVM(item));
            }
            catch { }
            ViewBag.Country = _ComboBoxExtensions.GetCountry(true);
            ViewBag.ActionView = "/Catalog/State/Index";
            return View(result);
        }
        public ActionResult Create()
        {
            ViewBag.Title = Resource.Catalog + ": " + Resource.Add + " " + Resource.State;
            ViewBag.Action = "Create";
            ViewBag.Country = _ComboBoxExtensions.GetCountry(true);
            ViewBag.ActionView = "/Catalog/State/Index";
            return View("State");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(StateVM Model)
        {
            ViewBag.Title = Resource.Catalog + ": " + Resource.Add + " " + Resource.State;
            ViewBag.Action = "Create";

            ViewBag.Country = _ComboBoxExtensions.GetCountry(true);

            try
            {
                if (_StateRepository.CodeExists(Model.Code, Model.ID, Model.CountryID))
                    ModelState.AddModelError("Code", Resource.CodeExists);

                if (ModelState.IsValid)
                {
                    State NewState = new State();
                    NewState.UpdateState(Model, CurrentUserId, true);

                    _StateRepository.Add(NewState);
                    _unitOfWork.Commit();

                    return RedirectToAction("Index");
                }
                else
                    return View("State", Model);
            }
            catch
            {
                ModelState.AddModelError("", Resource.AnUnexpectedError);
            }
            ViewBag.ActionView = "/Catalog/State/Index";
            return View("State", Model);
        }

        public ActionResult Edit(int ID)
        {
            var UpdateState = _StateRepository.GetAll().FirstOrDefault(a => a.Id == ID);
            if (UpdateState == null)
                return RedirectToAction("Index");

            StateVM Model = new StateVM(UpdateState);

            ViewBag.Title = Resource.Edit + " " + Resource.State + ": " + Model.Name;
            ViewBag.Action = "Edit";
            ViewBag.Country = _ComboBoxExtensions.GetCountry(true);
            ViewBag.ActionView = "/Catalog/State/Index";
            return View("State", Model);
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(StateVM Model)
        {
            ViewBag.Title = Resource.Edit + " " + Resource.State + ": " + Model.Name;
            ViewBag.Action = "Edit";

            ViewBag.Country = _ComboBoxExtensions.GetCountry(true);

            try
            {
                var UpdateState = _StateRepository.GetAll().FirstOrDefault(a => a.Id == Model.ID);
                if (UpdateState == null)
                    return RedirectToAction("Index");

                if (_StateRepository.CodeExists(Model.Code, Model.ID, Model.CountryID))
                    ModelState.AddModelError("Code", Resource.CodeExists);

                if (ModelState.IsValid)
                {
                    UpdateState.UpdateState(Model, CurrentUserId, false);

                    _StateRepository.Edit(UpdateState);
                    _unitOfWork.Commit();

                    return RedirectToAction("Index");
                }
                else
                    return View("State", Model);
            }
            catch
            {
                ModelState.AddModelError("", Resource.AnUnexpectedError);
            }
            ViewBag.ActionView = "/Catalog/State/Index";
            return View("State", Model);
        }

        #endregion

        #region private
        public IEnumerable<SelectListItem> GetCountry(bool? Active)
        {
            foreach (var item in _CountryRepository.FindBy(a => (Active == null || a.Active == Active)))
            {
                yield return new SelectListItem
                {
                    Text = string.Format("{0}-{1}", item.Code, item.Name)
                    , Value = item.Id.ToString()
                    , Selected = item.Id == 1 ? true : false
                };
            }
        }
        #endregion
    }
}