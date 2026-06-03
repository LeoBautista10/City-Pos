using ITNS.ERP.Controllers;
using ITNS.ERP.Data.Infrastructure;
using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Localization;
using ITNS.ERP.Model;
using ITNS.ERP.Web.Helpers;
using ITNS.ERP.Web.ViewModels.Catalog;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace ITNS.ERP.Web.Areas.Catalog
{
    public class UnitOfMeasureConversionByItemController : BaseController
    {
        #region Properties
        private readonly IEntityBaseRepository<UnitOfMeasureConversion> _UnitOfMeasureConversionRepository;
        private readonly IEntityBaseRepository<UnitOfMeasureConversionByItem> _UnitOfMeasureConversionByItemRepository;
        private readonly IComboBox _ComboBoxExtensions;

        public UnitOfMeasureConversionByItemController(
            IEntityBaseRepository<UnitOfMeasureConversion> UnitOfMeasureConversionRepository,
            IEntityBaseRepository<UnitOfMeasureConversionByItem> UnitOfMeasureConversionByItemRepository,
            IComboBox ComboBoxExtensions,
            IUnitOfWork unitOfWork) : base(unitOfWork)
        {
            _UnitOfMeasureConversionRepository = UnitOfMeasureConversionRepository;
            _UnitOfMeasureConversionByItemRepository = UnitOfMeasureConversionByItemRepository;
            _ComboBoxExtensions = ComboBoxExtensions;

        }
        #endregion

        #region Constructor

        #endregion
        // GET: Catalog/UnitOfMeasureConversionByItem
        public ActionResult Index()
        {
            var Items = _UnitOfMeasureConversionRepository.FindBy(a => a.UnitOfMeasureConversionByItem!=null &&
                                                                        a.UnitOfMeasureConversionByItem.Items.Cat_CompanyId_FK == CurrentCompanyId)
                                                                .AsNoTracking()
                                                                .ToList().Select(a => new UnitOfMeasureConversionByItemVM(a));


            ViewBag.CmbItems = CmbItems();


            return View(Items);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Index(int? ItemId)
        {
            var Items = _UnitOfMeasureConversionRepository.FindBy(a => a.UnitOfMeasureConversionByItem != null &&
                                                                       (ItemId==null || a.UnitOfMeasureConversionByItem.Cat_ItemId_FK==ItemId) &&
                                                                       a.UnitOfMeasureConversionByItem.Items.Cat_CompanyId_FK == CurrentCompanyId)
                                                               .AsNoTracking()
                                                               .ToList().Select(a => new UnitOfMeasureConversionByItemVM(a));



            ViewBag.CmbItems = CmbItems();
            return View(Items);
        }
        
        public ActionResult Create()
        {
            ViewBag.Title = Resource.UnitOfMeasure;
            ViewBag.unitOfMeasure = _ComboBoxExtensions.GetUnitOfMeasure(true);
            ViewBag.Items = _ComboBoxExtensions.GetArticle(CurrentCompanyId, true);
            //ViewBag.ActionMenuUrl = "/Catalog/UnitOfMeasureConversionByItem/Index";
            return View();
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(UnitOfMeasureConversionByItemVM vm)
        {

            if (!ModelState.IsValid)
                goto _return;


           var ConversionExist= _UnitOfMeasureConversionByItemRepository.FindBy(a => a.Cat_ItemId_FK == vm.ItemId &&
                                                                a.UnitOfMeasureConversion.UM_Base_UnitOfMeasureId_FK == vm.UM_BaseId &&
                                                                a.UnitOfMeasureConversion.UM_Convert_UnitOfMeasureId_FK == vm.UM_ConvertId).Any();

            if (ConversionExist)
            {
                ModelState.AddModelError("UM_BaseId", Resource.ItAlreadyExists);
                goto _return;
            }

            List<UnitOfMeasureConversion> Ums = new List<UnitOfMeasureConversion>
            {
                new UnitOfMeasureConversion
                {
                    UM_Base_UnitOfMeasureId_FK = vm.UM_BaseId.Value,
                    UM_Convert_UnitOfMeasureId_FK = vm.UM_ConvertId.Value,
                    Equivalent = vm.Equivalent.Value,
                    Active=vm.Active,
                    Created_Date=DateTime.Now,
                    Created_User=CurrentUserId,
                    UnitOfMeasureConversionByItem=new UnitOfMeasureConversionByItem(){ Cat_ItemId_FK=vm.ItemId.Value}
                },

                new UnitOfMeasureConversion() {
                    UM_Base_UnitOfMeasureId_FK = vm.UM_BaseId_1.Value,
                    UM_Convert_UnitOfMeasureId_FK = vm.UM_ConvertId_1.Value,
                    Equivalent = vm.Equivalent_1.Value,
                    Active=vm.Active,
                    Created_Date=DateTime.Now,
                    Created_User=CurrentUserId,
                    UnitOfMeasureConversionByItem=new UnitOfMeasureConversionByItem(){ Cat_ItemId_FK=vm.ItemId.Value}
                }
            };


            _UnitOfMeasureConversionRepository.AddRange(Ums);
            _unitOfWork.Commit();

            return RedirectToAction("Index");



        _return:
            ViewBag.Title = Resource.UnitOfMeasure;
            ViewBag.unitOfMeasure = _ComboBoxExtensions.GetUnitOfMeasure(true);
            ViewBag.Items = _ComboBoxExtensions.GetArticle(CurrentCompanyId, true);
            //ViewBag.ActionMenuUrl = "/Catalog/UnitOfMeasureConversionByItem/Index";
            return View(vm);
        }


        #region Ajax

        public ActionResult Delete(int Id)
        {
           var UM_Data= _UnitOfMeasureConversionRepository.FindBy(a => a.Id == Id).FirstOrDefault();

            if (UM_Data == null)
                return Json(0);

            if (UM_Data.UnitOfMeasureConversionByItem != null)
                _UnitOfMeasureConversionByItemRepository.Delete(UM_Data.UnitOfMeasureConversionByItem);
            _UnitOfMeasureConversionRepository.Delete(UM_Data);
            _unitOfWork.Commit();

            return Json(1);

        }

        public ActionResult Edit(int Id, decimal NewValue)
        {
            var UM_Data = _UnitOfMeasureConversionRepository.FindBy(a => a.Id == Id).FirstOrDefault();

            if (UM_Data == null)
                return Json(0);

            UM_Data.Equivalent = NewValue;
            _UnitOfMeasureConversionRepository.Edit(UM_Data);
            _unitOfWork.Commit();

            return Json(1);
        }
        #endregion
        #region Private
        private IEnumerable<SelectListItem> CmbItems()
        {

            var Um_data = _UnitOfMeasureConversionByItemRepository.FindBy(a=>a.Items.Cat_CompanyId_FK==CurrentCompanyId)
                                                                .ToList()
                                                                .Select(a => new { Id = a.Cat_ItemId_FK, item = string.Format("{0} {1}", a.Items.Code, a.Items.Name) });

            return Um_data.Distinct().Select(a => new SelectListItem { Text = a.item, Value = a.Id.ToString() }).ToList();




        }

        #endregion

    }
}