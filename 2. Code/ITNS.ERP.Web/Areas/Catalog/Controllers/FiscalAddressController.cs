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
    public class FiscalAddressController : BaseController
    {

        #region Properties
        private readonly IEntityBaseRepository<FiscalAddress> _FiscalAddressRepository;
        private readonly IComboBox _ComboBoxExtensions;
        #endregion
        #region Constructor
        public FiscalAddressController(
            IEntityBaseRepository<FiscalAddress> FiscalAddressRepository
            , IComboBox ComboBoxExtensions
            , IUnitOfWork unitOfWork) : base(unitOfWork)
        {
            _FiscalAddressRepository = FiscalAddressRepository;
            _ComboBoxExtensions = ComboBoxExtensions;
        }
        #endregion

        // GET: Catalog/FiscalAddress
        public ActionResult Index()
        {
            ICollection<FiscalAddressVM> lst_Fiscal = new List<FiscalAddressVM>();

            _FiscalAddressRepository.FindBy(a => a.Cat_CompanyId_FK == CurrentCompanyId)
                                  .ToList()
                                  .ForEach(_Financial => lst_Fiscal.Add(new FiscalAddressVM(_Financial)));

            ViewBag.Title = string.Format("{0}: {1}", Resource.Catalog, Resource.FiscalAddress);


            return View("Index", lst_Fiscal);
        }


        public ActionResult Create()
        {
            ViewBag.Title = string.Format("{0}: {1}", Resource.New, Resource.FiscalAddress);
            ViewBag.Action = "Create";
            ViewBag.Country = _ComboBoxExtensions.GetCountry(true);
            return View();
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(FiscalAddressVM vm)
        {
            try
            {
                if (ModelState.IsValid)
                    if (_FiscalAddressRepository.RFCExists(vm.RFC, null, CurrentCompanyId))
                        ModelState.AddModelError("RFC", Resource.RFCExists);

                if (ModelState.IsValid)
                {
                    FiscalAddress NewFiscal = new FiscalAddress();
                    NewFiscal.UpdateFiscalAddress(vm, CurrentUserId, CurrentCompanyId, true);
                    _FiscalAddressRepository.Add(NewFiscal);
                    _unitOfWork.Commit();
                    return RedirectToAction("Index");
                }
            }
            catch
            {

                ModelState.AddModelError("", Resource.AnUnexpectedError);
            }
            ViewBag.Title = string.Format("{0}: {1}", Resource.New, Resource.FiscalAddress);
            ViewBag.Action = "Create";
            ViewBag.Country = _ComboBoxExtensions.GetCountry(true);
            return View(vm);
        }

        public ActionResult Edit(int Id)
        {
            FiscalAddressVM vm = new FiscalAddressVM();
            try
            {
                var Data = _FiscalAddressRepository.GetSingle(a => a.Id == Id && a.Cat_CompanyId_FK == CurrentCompanyId);

                if (Data == null)
                    return RedirectToAction("Index");
                vm = new FiscalAddressVM(Data);
            }
            catch
            {
            }
            ViewBag.Title = string.Format("{0}: {1}", Resource.Edit, Resource.FiscalAddress);
            ViewBag.Country = _ComboBoxExtensions.GetCountry(true);
            ViewBag.Action = "Edit";

            return View("Create", vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(FiscalAddressVM vm)
        {
            try
            {
                var Data = _FiscalAddressRepository.GetSingle(a => a.Id == vm.Id && a.Cat_CompanyId_FK == CurrentCompanyId);
                if (Data == null)
                    ModelState.AddModelError("", Resource.NoDataFound);

                if (ModelState.IsValid)
                    if (_FiscalAddressRepository.RFCExists(vm.RFC, vm.Id, CurrentCompanyId))
                        ModelState.AddModelError("RFC", Resource.RFCExists);

                if (ModelState.IsValid)
                {
                    Data.UpdateFiscalAddress(vm, CurrentUserId, CurrentCompanyId, false);
                    _FiscalAddressRepository.Edit(Data);
                    _unitOfWork.Commit();
                    return RedirectToAction("Index");
                }
            }
            catch (Exception)
            {
                ModelState.AddModelError("", Resource.AnUnexpectedError);
            }
            ViewBag.Title = string.Format("{0}: {1}", Resource.Edit, Resource.FiscalAddress);
            ViewBag.Country = _ComboBoxExtensions.GetCountry(true);
            ViewBag.Action = "Edit";

            return View("Create", vm);
        }


        #region ajax

        public ActionResult GetStatesForCountry(int country)
        {
            return Json(_ComboBoxExtensions.GetState(country, true));
        }

        [HttpPost]
        public ActionResult GetCitysForState(int state)
        {
            return Json(_ComboBoxExtensions.GetCity(state, true));
        }


        #endregion

    }
}