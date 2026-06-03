using ITNS.ERP.Controllers;
using ITNS.ERP.Data.Infrastructure;
using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Localization;
using ITNS.ERP.Model;
using ITNS.ERP.Web.Helpers.MappingEntitiesToVM;
using ITNS.ERP.Web.ViewModels.Catalog;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Web.Mvc;

namespace ITNS.ERP.Web.Areas.Catalog.Controllers
{
    public class CountryController : BaseController
    {
        #region Properties
        private readonly IEntityBaseRepository<Country> _countryRepository;
        private Dictionary<string, string> Errors;
        #endregion

        #region Constructor
        public CountryController(IEntityBaseRepository<Country> countryRepository
                                , IUnitOfWork _unitOfWork) : base(_unitOfWork)
        {
            _countryRepository = countryRepository;
        }
        #endregion

        #region Actions
        public ActionResult Index()
        {
            ViewBag.ActionView = "/Catalog/Country/Index";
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
                   
                    //if (vm.Code.Length < 3)
                    //{
                    //    ModelState.AddModelError("Code", "El código debe tener al menos 3 caracteres.");
                    //    return Json(new { success = false, issue = vm, errors = Errors });
                    //}

                    Country NewCountry = new Country();
                    NewCountry.UpdateCountry(vm, CurrentUserId, true);
                    _countryRepository.Add(NewCountry);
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
                foreach (var item in _countryRepository.GetAll())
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
                var UpdateSealType = _countryRepository.GetAll().FirstOrDefault(a => a.Id == vm.Id);
                if (UpdateSealType == null)
                    return Json(new { success = false, issue = vm, errors = Errors });

                StringBuilder errors;
                if (ModelState.IsValid)
                {

                    UpdateSealType.UpdateCountry(vm, CurrentUserId, true);

                    _countryRepository.Edit(UpdateSealType);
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