using ITNS.ERP.Controllers;
using ITNS.ERP.Data.Extensions.Catalog;
using ITNS.ERP.Data.Infrastructure;
using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Localization;
using ITNS.ERP.Model;
using ITNS.ERP.Web.Helpers;
using ITNS.ERP.Web.Helpers.MappingEntitiesToVM;
using ITNS.ERP.Web.ViewModels.Catalog.Insaurce;
using ITNS.ERP.Web.ViewModels.Catalog.POS;
using ITNS.ERP.Web.ViewModels.Catalog.SpecialOffers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace ITNS.ERP.Web.Areas.Catalog.Controllers.POS
{
    public class PayJoy_Discount_TabController : BaseController
    {


        #region Properties
        private readonly IEntityBaseRepository<PayJoy_Discount_Tab > _PayJoy_Discount_TabRepository;
        private readonly IComboBox _IComboBox;
        #endregion

        #region Constructor
        public PayJoy_Discount_TabController(
            IEntityBaseRepository<PayJoy_Discount_Tab > PayJoy_Discount_TabRepository,
             IComboBox IComboBox,
            IUnitOfWork _unitOfWork)
            : base(_unitOfWork)
        {
            _PayJoy_Discount_TabRepository = PayJoy_Discount_TabRepository;
            _IComboBox = IComboBox;
        }
        #endregion

        #region Operations

        // GET: Catalog/PayJoy_Discount_Tab 

        public ActionResult Index()
        {
            List<PayJoy_Discount_TabVM> Items = new List<PayJoy_Discount_TabVM>();
            _PayJoy_Discount_TabRepository.FindBy(a => a.Cat_CompanyId_FK == CurrentCompanyId)
                                         .ToList()
                                         .ForEach(item => Items.Add(new PayJoy_Discount_TabVM(item)));

            ViewBag.ActionMenuUrl = "/Catalog/PayJoy_Discount_Tab/Index";
            ViewBag.ActionMenuOperation = "Detail";
            return View(Items);        
        }

        public ActionResult Create()
        {


            ViewBag.Title = string.Format("{0} {1}", Resource.Create, Resource.Hitch);
            ViewBag.Action = "Create";

            ViewBag.ActionMenuUrl = "/Catalog/PayJoy_Discount_Tab/Index";
            ViewBag.ActionMenuOperation = "Write";

            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(PayJoy_Discount_TabVM vm)
        {
            try
            {
                if (!ModelState.IsValid)
                    goto _return;

                Model.PayJoy_Discount_Tab  newHitch = new Model.PayJoy_Discount_Tab ();

                newHitch.UpdateHitchVM(vm, CurrentUserId, CurrentCompanyId, true);



                _PayJoy_Discount_TabRepository.Add(newHitch);
                _unitOfWork.Commit();
                return RedirectToAction("Index");

            }
            catch (Exception e)
            {

                ModelState.AddModelError("", Resource.AnUnexpectedError);
            }




        _return:
            ViewBag.Title = string.Format("{0} {1}", Resource.New2, Resource.Hitch);
            ViewBag.Action = "Create";

            ViewBag.ActionMenuUrl = "/Catalog/PayJoy_Discount_Tab/Index";
            ViewBag.ActionMenuOperation = "Write";

            return View(vm);
        }


        public ActionResult Edit(int Id)
        {
            var Data = _PayJoy_Discount_TabRepository.GetSingle(a => a.Id == Id && a.Cat_CompanyId_FK == CurrentCompanyId);

            if (Data == null)
                return RedirectToAction("Index");

            var vm = new PayJoy_Discount_TabVM(Data);
            ViewBag.Title = string.Format("{0} {1}", Resource.Edit, Resource.Hitch);
            ViewBag.Action = "Edit";

            ViewBag.ActionMenuUrl = "/Catalog/PayJoy_Discount_Tab/Index";
            ViewBag.ActionMenuOperation = "Edit";

            return View("Create", vm);

        }


        [ValidateAntiForgeryToken]
        [HttpPost]
        public ActionResult Edit(PayJoy_Discount_TabVM vm)
        {


            try
            {
                if (!ModelState.IsValid)
                    goto _return;

                var Data = _PayJoy_Discount_TabRepository.GetSingle(a => a.Id == vm.Id && a.Cat_CompanyId_FK == CurrentCompanyId);
                if (Data == null)
                    return RedirectToAction("Index");



                Data.UpdateHitchVM(vm, CurrentUserId, CurrentCompanyId, false);
                _PayJoy_Discount_TabRepository.Edit(Data);
                _unitOfWork.Commit();

                return RedirectToAction("Index");
            }
            catch (Exception e)
            {
                ModelState.AddModelError("", Resource.AnUnexpectedError);
            }


        _return:
            ViewBag.Title = string.Format("{0} {1}", Resource.Edit, Resource.Hitch);
            ViewBag.Action = "Edit";

            ViewBag.ActionMenuUrl = "/Catalog/PayJoy_Discount_Tab/Index";
            ViewBag.ActionMenuOperation = "Edit";

            return View("Create", vm);
        }



        #endregion



    }
}