using ITNS.ERP.Controllers;
using ITNS.ERP.Data.Infrastructure;
using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Localization;
using ITNS.ERP.Model;
using ITNS.ERP.Web.Helpers;
using ITNS.ERP.Web.Helpers.MappingEntitiesToVM;
using ITNS.ERP.Web.ViewModels.Catalog.Retail;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace ITNS.ERP.Web.Areas.Catalog.Controllers.Retail
{
    public class RetailDownPaymentRangesController : BaseController
    {
        #region Properties
        private readonly IEntityBaseRepository<Model.Retail_DownPaymentRanges> _Retail_DownPaymentRangesRepository;
        private readonly IComboBox _IComboBox;

        #endregion

        #region Costructor
        public RetailDownPaymentRangesController(IEntityBaseRepository<Model.Retail_DownPaymentRanges> Retail_DownPaymentRangesRepository,
             IComboBox ComboBoxExtensions,
            IUnitOfWork unitOfWork) : base(unitOfWork)
        {
            _Retail_DownPaymentRangesRepository = Retail_DownPaymentRangesRepository;
            _IComboBox = ComboBoxExtensions;
        }
        #endregion

        // GET: Catalog/RetailDownPaymentRanges
        #region Actions

        public ActionResult Index()
        {
            ViewBag.ActionMenuUrl = "/Catalog/RetailDownPaymentRanges/Index";
            ViewBag.ActionMenuOperation = "Detail";

            var DownPaymentRanges_Data= _Retail_DownPaymentRangesRepository.FindBy(a => a.Cat_CompanyId_FK == CurrentCompanyId)
                                               .AsNoTracking()
                                               .ToList()
                                               .Select(a => new Retail_DownPaymentRangesVM(a));

                                               
            return View(DownPaymentRanges_Data);
        }

        public ActionResult Create()
        {
            ViewBag.ActionMenuUrl = "/Catalog/RetailDownPaymentRanges/Index";
            ViewBag.ActionMenuOperation = "Write";

            ViewBag.Title =string.Format("{0}: {1} {2}", Resource.Catalog , Resource.Add , Resource.DownPaymentPercentage);
            ViewBag.Action = "Create";
            return View();
        }

        [ValidateAntiForgeryToken]
        [HttpPost]
        public ActionResult Create(Retail_DownPaymentRangesVM vm)
        {

            ViewBag.ActionMenuUrl = "/Catalog/RetailDownPaymentRanges/Index";
            ViewBag.ActionMenuOperation = "Write";

            try
            {
                if (!ModelState.IsValid)
                    goto _return;


                Retail_DownPaymentRanges NewRetail_downP = new Retail_DownPaymentRanges();
                NewRetail_downP.UpdateRetail_DownPaymentRanges(vm, CurrentCompanyId, CurrentCompanyId, true);
                _Retail_DownPaymentRangesRepository.Add(NewRetail_downP);
                _unitOfWork.Commit();
                return RedirectToAction("Index");
            }
            catch (Exception)
            {
                ModelState.AddModelError("", Resource.AnUnexpectedError);
            }


          
            
            _return:
            ViewBag.Title = string.Format("{0}: {1} {2}", Resource.Catalog, Resource.Add, Resource.Machine);
            ViewBag.Action = "Create";
            return View();

        }

        public ActionResult Edit(int Id)
        {
            var DataToEdit = _Retail_DownPaymentRangesRepository.GetSingle(a => a.Id == Id && a.Cat_CompanyId_FK == CurrentCompanyId);

            if (DataToEdit == null)
                return RedirectToAction("Index");

            ViewBag.ActionMenuUrl = "/Catalog/RetailDownPaymentRanges/Index";
            ViewBag.ActionMenuOperation = "Edit";

            ViewBag.Title = string.Format("{0}: {1} {2}", Resource.Catalog, Resource.Edit, Resource.DownPaymentPercentage);
            ViewBag.Action = "Edit";
            return View("Create", new Retail_DownPaymentRangesVM(DataToEdit));
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(Retail_DownPaymentRangesVM vm)
        {

            if (!ModelState.IsValid)
                goto _Return;

            var DataToEdit = _Retail_DownPaymentRangesRepository.GetSingle(a => a.Id == vm.Id && a.Cat_CompanyId_FK == CurrentCompanyId);

            if (DataToEdit == null)
                return RedirectToAction("Index");

            ViewBag.ActionMenuUrl = "/Catalog/RetailDownPaymentRanges/Index";
            ViewBag.ActionMenuOperation = "Edit";

            try
            {

                DataToEdit.UpdateRetail_DownPaymentRanges(vm, CurrentUserId, CurrentCompanyId, false);
                _Retail_DownPaymentRangesRepository.Edit(DataToEdit);
                _unitOfWork.Commit();
                return RedirectToAction("Index");

            }
            catch 
            {

                ModelState.AddModelError("", Resource.AnUnexpectedError);
            }

        _Return:
            ViewBag.Title = string.Format("{0}: {1} {2}", Resource.Catalog, Resource.Edit, Resource.DownPaymentPercentage);
            ViewBag.Action = "Edit";
            return View("Create",vm);
        }


        #endregion
    }
}