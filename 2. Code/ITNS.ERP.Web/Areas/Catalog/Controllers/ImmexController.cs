using ITNS.ERP.Controllers;
using ITNS.ERP.Data.Infrastructure;
using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Localization;
using ITNS.ERP.Model;
using ITNS.ERP.Web.Helpers.MappingEntitiesToVM;
using ITNS.ERP.Web.ViewModels.Catalog;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.Mvc;

namespace ITNS.ERP.Web.Areas.Catalog.Controllers
{
    public class ImmexController : BaseController
    {
        // GET: Catalog/Immex

  
        #region Properties
        private readonly IEntityBaseRepository<CustomsRegime> _CustomerIMMEXRepository;
        private Dictionary<string, string> Errors;
        #endregion

        #region Constructor
        public ImmexController(IEntityBaseRepository<CustomsRegime> CustomerIMMEXRepository
            , IUnitOfWork _iunitOfWork) : base(_iunitOfWork)
        {
            _CustomerIMMEXRepository = CustomerIMMEXRepository;
        }
        #endregion


        #region Actions
        public ActionResult Index()
        {
            ViewBag.ActionView = "/Catalog/Immex/Index";
            ViewBag.Edit = true;
            return View();
        }

        #endregion

        #region Ajax
        [HttpPost]
        public ActionResult Create(GenericCatalogVM vm)
        {
            try
            {
                StringBuilder errors;
                if (ModelState.IsValid)
                {

                    CustomsRegime NewImmex = new CustomsRegime();
                    NewImmex.UpdateCustomsRegime(vm, CurrentUserId, true,CurrentCompanyId);
                    _CustomerIMMEXRepository.Add(NewImmex);
                    _unitOfWork.Commit();

                    return Json(new { success = true });
                }
                else
                {
                    Errors = new Dictionary<string, string>();
                    foreach (KeyValuePair<string, ModelState> state in ModelState)
                    {
                        if (state.Value.Errors.Count > 0)
                        {
                            errors = new StringBuilder();
                            foreach (ModelError err in state.Value.Errors)
                            {
                                errors.AppendLine(err.ErrorMessage);
                            }
                            this.Errors.Add(state.Key, errors.ToString());
                        }
                    }
                    return Json(new { success = false, issue = vm, errors = Errors });
                }
            }
            catch
            {
                ModelState.AddModelError("", Resource.AnUnexpectedError);
            }

            return Json(new { success = true });
        }

        [HttpPost]
        public ActionResult GetData()
        {
            ICollection<GenericCatalogVM> result = new List<GenericCatalogVM>();
            try
            {
                foreach (var item in _CustomerIMMEXRepository.GetAll())
                    result.Add(new GenericCatalogVM(item));
            }
            catch { }

            return Json(result);
        }

        [HttpPost]
        public ActionResult Edit(GenericCatalogVM vm)
        {
            try
            {
                var UpdateImmex = _CustomerIMMEXRepository.GetAll().FirstOrDefault(a => a.Id == vm.Id);
                if (UpdateImmex == null)
                    return Json(new { success = false, issue = vm, errors = Errors });

                StringBuilder errors;
                if (ModelState.IsValid)
                {

                    UpdateImmex.UpdateCustomsRegime(vm, CurrentUserId, true,CurrentCompanyId);

                    _CustomerIMMEXRepository.Edit(UpdateImmex);
                    _unitOfWork.Commit();

                    return Json(new { success = true });
                }
                else
                {
                    Errors = new Dictionary<string, string>();
                    foreach (KeyValuePair<string, ModelState> state in ModelState)
                    {
                        if (state.Value.Errors.Count > 0)
                        {
                            errors = new StringBuilder();
                            foreach (ModelError err in state.Value.Errors)
                            {
                                errors.AppendLine(err.ErrorMessage);
                            }
                            this.Errors.Add(state.Key, errors.ToString());
                        }
                    }
                    return Json(new { success = false, issue = vm, errors = Errors });
                }
            }
            catch
            {
                ModelState.AddModelError("", Resource.AnUnexpectedError);
            }
            return Json(new { success = true });
        }
        #endregion
    }
}