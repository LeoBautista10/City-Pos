using ITNS.ERP.Controllers;
using ITNS.ERP.Data.Extensions;
using ITNS.ERP.Data.Infrastructure;
using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Localization;
using ITNS.ERP.Model;
using ITNS.ERP.Web.Helpers;
using ITNS.ERP.Web.Helpers.MappingEntitiesToVM;
using ITNS.ERP.Web.ViewModels.Warehouses.Consolidated;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;

namespace ITNS.ERP.Web.Areas.Warehouses.Controllers
{
    public class ConsolidatedController : BaseController
    {
        #region Properties
        private readonly IEntityBaseRepository<Consolidated> _ConsolidatedRepository;
        private readonly IEntityBaseRepository<Warehouse_LotItem> _Warehouse_LotItemRepository;
        private readonly IEntityBaseRepository<WarehouseItem> _WarehouseItemRepository;
        protected readonly IComboBox _IComboBox;
        #endregion

        #region Constructor 
        public ConsolidatedController(
            IEntityBaseRepository<Consolidated> ConsolidatedRepository
            ,IEntityBaseRepository<Warehouse_LotItem> Warehouse_LotItemRepository
            ,IEntityBaseRepository<WarehouseItem> WarehouseItemRepository
            ,IComboBox IComboBox
            ,IUnitOfWork unitOfWork
            ) : base(unitOfWork)
        {
            _ConsolidatedRepository = ConsolidatedRepository;
            _Warehouse_LotItemRepository = Warehouse_LotItemRepository;
            _WarehouseItemRepository = WarehouseItemRepository;
            _IComboBox = IComboBox;
        }
        #endregion

        #region Actions

        public ActionResult Index()
        {
            ICollection<ConsolidatedVM> Result = new List<ConsolidatedVM>();
            try
            {
                foreach (var item in _ConsolidatedRepository.GetConsolidateds(CurrentCompanyId, null, null, true))
                    Result.Add(new ConsolidatedVM(item));

                string Log = ViewBag.CompanyRFC + " ; " + ViewBag.FullUserName + " ; " + CurrentUserId + " ; " + DateTime.Now
              + "; Busqueda ; Catalogo Consolidated;";
                Utilities.SaveLogger(Log, CurrentPathFiles + "/" + CurrentCompanyId + "/Bitacora/");

            }
            catch { }

            ViewBag.Warehouse = _IComboBox.GetWarehouse(CurrentCompanyId, null);

            return View(Result);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Index(int? Folio, int? Warehouse, bool Active)
        {
            ICollection<ConsolidatedVM> Result = new List<ConsolidatedVM>();
            try
            {
                foreach (var item in _ConsolidatedRepository.GetConsolidateds(CurrentCompanyId, Folio, Warehouse, Active))
                    Result.Add(new ConsolidatedVM(item));
            }
            catch { }

            ViewBag.Warehouse = _IComboBox.GetWarehouse(CurrentCompanyId, null);

            return View(Result);
        }

        public ActionResult Create()
        {
            ViewBag.Action = "Create";
            ViewBag.Title = Resource.New + " " + Resource.Consolidated;
            ViewBag.Warehouse = _IComboBox.GetWarehouse(CurrentCompanyId, true);

            return View("Consolidated");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(ConsolidatedVM vm)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    bool Error = false;
                    int Folio = _ConsolidatedRepository.NextFolio();
                    Consolidated NewConsolidated = new Consolidated();
                    NewConsolidated.AddConsolidated(vm, Folio, CurrentCompanyId, CurrentUserId);

                    #region Change Lot Item to Consolidated
                    if (vm.Item != null)
                    {
                        foreach (var item in vm.Item)
                        {
                            var LotItem = _Warehouse_LotItemRepository.GetSingle(a => a.Id == item.LotItemId);
                            if (LotItem == null)
                                Error = true;

                            LotItem.ConsolidatedLotItem(true, CurrentUserId);
                        }
                    }
                    #endregion

                    _ConsolidatedRepository.Add(NewConsolidated);

                    if (Error)
                        ModelState.AddModelError("", Resource.AnUnexpectedError);
                    else
                        _unitOfWork.Commit();



                    return RedirectToAction("Index");
                }
            }
            catch { ModelState.AddModelError("", Resource.AnUnexpectedError); }

            ViewBag.Action = "Create";
            ViewBag.Title = Resource.New + " " + Resource.Consolidated;
            ViewBag.Warehouse = _IComboBox.GetWarehouse(CurrentCompanyId, true);

            return View("Consolidated", vm);
        }

        public ActionResult Detail(int Id)
        {
            try
            {
                var Consolidated = _ConsolidatedRepository.FindBy(a => a.Id == Id).FirstOrDefault();
                if (Consolidated == null)
                    return RedirectToAction("Index");

                ConsolidatedVM vm = new ConsolidatedVM(Consolidated);


                ViewBag.Action = "Detail";
                ViewBag.Title = Resource.Detail + " " + Resource.Consolidated;
                ViewBag.Warehouse = _IComboBox.GetWarehouse(CurrentCompanyId, true);

                return View("Consolidated", vm);
            }
            catch { return RedirectToAction("Index"); }
        }

        #endregion

        #region Ajax

        [HttpPost]
        public ActionResult GetArticlesForWarehouse(int WarehouseId)
        {
            try
            {
                ICollection<SelectListItem> Result = new List<SelectListItem>();

                var Articles = _WarehouseItemRepository
                .FindBy(a =>
                    a.Warehouse.Cat_CompanyId_FK == CurrentCompanyId
                    && a.WHS_WarehouseId_FK == WarehouseId
                    && a.Quantity > 0
                    && a.Active == true
                );

                foreach (var item in Articles)
                {
                    Result.Add(new SelectListItem()
                    {
                        Text = string.Format("{0} | {1}", item.Article.Code, item.Article.Name)
                        ,Value = item.Cat_ArticleId_FK.ToString()
                    });
                }

                return Json(Result);
            }
            catch { return Json(0); }
        }

        [HttpPost]
        public ActionResult GetLotItem(int LotItemFolio, int Warehouse, int Article)
        {
            try
            {
                ICollection<int> Folios = new List<int>();

                var LotItemParent = _Warehouse_LotItemRepository.FindBy(a => a.Folio == LotItemFolio).FirstOrDefault();
                var Childrens = _Warehouse_LotItemRepository.GetLotItemChildrens(LotItemParent.Folio, null);
                Folios = Childrens.Select(a => a.Folio).ToList();


                //var LotItem = _Warehouse_LotItemRepository.GetSingle(a => a.Folio == LotItemFolio, a => a.Warehouse_Lot.WarehouseItem.Article);

                var LotItem = _Warehouse_LotItemRepository.GetSingle(a => Folios.Contains(a.Folio) , a => a.Warehouse_Lot.WarehouseItem.Article);

                if (LotItem == null)
                    return Json(2);

                if (LotItem.CurrentQuantity <= 0)
                    return Json(3);

                if (LotItem.Consolidated == true)
                    return Json(4);

                if (LotItem.Warehouse_Lot.WarehouseItem.WHS_WarehouseId_FK != Warehouse)
                    return Json(5);

                if (LotItem.Warehouse_Lot.WarehouseItem.Cat_ArticleId_FK != Article)
                    return Json(7);

                ConsolidatedItemVM vm = new ConsolidatedItemVM(LotItem);

                return Json(vm);
            }
            catch { return Json(0); }
        }

        [HttpPost]
        public ActionResult CancelConsolidated(int Consolidated)
        {
            try
            {
                var _Consolidated = _ConsolidatedRepository.GetSingle(a => a.Id == Consolidated, a => a.ConsolidatedItem);

                if (_Consolidated == null)
                    return Json(0);

                if (!_Consolidated.Active)
                    return Json(0);

                foreach (var item in _Consolidated.ConsolidatedItem)
                {
                    var LotItem = _Warehouse_LotItemRepository.GetSingle(a => a.Id == item.WHS_WarehouseLotItemId_FK);

                    LotItem.ConsolidatedLotItem(null, CurrentUserId);
                }

                _Consolidated.CancelConsolidated(CurrentUserId);

                _unitOfWork.Commit();

                return Json(1);
            }
            catch { return Json(0); }
        }

        #endregion
    }
}