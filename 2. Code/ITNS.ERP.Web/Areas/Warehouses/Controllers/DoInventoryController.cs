using ITNS.ERP.Controllers;
using ITNS.ERP.Data.Extensions;
using ITNS.ERP.Data.Infrastructure;
using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Localization;
using ITNS.ERP.Model;
using ITNS.ERP.Services;
using ITNS.ERP.Web.Helpers;
using ITNS.ERP.Web.Helpers.MappingEntitiesToVM;
using ITNS.ERP.Web.ViewModels.Warehouses.Inventory;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Transactions;
using System.Web.Mvc;

namespace ITNS.ERP.Web.Areas.Warehouses.Controllers
{
    public class DoInventoryController : BaseController
    {
        #region Properties
        private readonly IEntityBaseRepository<Inventory> _InventoryRepository;
        private readonly IEntityBaseRepository<InventoryItem> _InventoryItemRepository;
        private readonly IEntityBaseRepository<InventoryCount> _InventoryCountRepository;
        private readonly IEntityBaseRepository<Warehouse> _WarehouseRepository;
        private readonly IEntityBaseRepository<WarehouseItem> _WarehouseItemRepository;
        private readonly IEntityBaseRepository<Warehouse_LotItem> _Warehouse_LotItemRepository;
        private readonly IEntityBaseRepository<Warehouse_Historical> _Warehouse_HistoricalRepository;
        private readonly IEntityBaseRepository<Consolidated> _ConsolidatedRepository;
        private readonly IEntityBaseRepository<Adjust> _AdjustRepository;
        private readonly IEntityBaseRepository<Company> _CompanyRepository;
        private readonly PolicyService _IPolicyService;
        protected readonly IComboBox _IComboBox;
        #endregion

        #region Constructor 
        public DoInventoryController(
            IEntityBaseRepository<Inventory> InventoryRepository
            ,IEntityBaseRepository<InventoryItem> InventoryItemRepository
            ,IEntityBaseRepository<InventoryCount> InventoryCountRepository
            ,IEntityBaseRepository<Warehouse> WarehouseRepository
            ,IEntityBaseRepository<WarehouseItem> WarehouseItemRepository
            ,IEntityBaseRepository<Warehouse_LotItem> Warehouse_LotItemRepository
            ,IEntityBaseRepository<Warehouse_Historical> Warehouse_HistoricalRepository
            ,IEntityBaseRepository<Consolidated> ConsolidatedRepository
            ,IEntityBaseRepository<Adjust> AdjustRepository
            ,IEntityBaseRepository<Company> CompanyRepository
            ,PolicyService IPolicyService
            ,IComboBox IComboBox
            ,IUnitOfWork unitOfWork
            ) : base(unitOfWork)
        {
            _InventoryRepository = InventoryRepository;
            _InventoryItemRepository = InventoryItemRepository;
            _InventoryCountRepository = InventoryCountRepository;
            _WarehouseRepository = WarehouseRepository;
            _WarehouseItemRepository = WarehouseItemRepository;
            _Warehouse_LotItemRepository = Warehouse_LotItemRepository;
            _Warehouse_HistoricalRepository = Warehouse_HistoricalRepository;
            _ConsolidatedRepository = ConsolidatedRepository;
            _AdjustRepository = AdjustRepository;
            _CompanyRepository = CompanyRepository;
            _IPolicyService = IPolicyService;
            _IComboBox = IComboBox;
        }
        #endregion

        #region Actions

        public ActionResult Index()
        {
            ViewBag.Warehouse = _IComboBox.GetWarehouse(CurrentCompanyId, null);
            ViewBag.WarehouseActive = _IComboBox.GetWarehouse(CurrentCompanyId, true);
            ViewBag.TypeInventory = CbmTypeInventory;

            ViewBag.Status = CbmStatus;

            return View();
        }

        public ActionResult Articles(int Id)
        {
            ICollection<InventoryArticleVM> Result = new List<InventoryArticleVM>();
            try
            {
                var InventoryItem = _InventoryItemRepository
                    .FindBy(a => a.Inv_InventoryId_FK == Id && a.Inventory.Warehouse.Cat_CompanyId_FK == CurrentCompanyId)
                    .OrderBy(a => a.Warehouse_LotItem_Original.Warehouse_Lot.WarehouseItem.Cat_ArticleId_FK)
                    .ThenBy(a => a.Warehouse_LotItem_Original.Folio);

                foreach (var item in InventoryItem)
                    if (!Result.Select(a => a.LotItemFolio_Parent).Contains(item.Warehouse_LotItem_Parent.Folio))
                        Result.Add(new InventoryArticleVM(item));

                //var NotRepeated = InventoryItem.GroupBy(a => a.WHS_WarehouseLotItem_ParentId_FK).Where(a => a.Count() > 1).Select(a => a.Key);

                //foreach (var item in InventoryItem.Where(a => !NotRepeated.Contains(a.WHS_WarehouseLotItem_ParentId_FK)))
                //    Result.Add(new InventoryArticleVM(item));

                //ICollection<int> Used = new List<int>();
                //foreach (var item in InventoryItem.Where(a => NotRepeated.Contains(a.WHS_WarehouseLotItem_ParentId_FK)))
                //{
                //    InventoryArticleVM _Item = new InventoryArticleVM(item);

                //    if (!Used.Contains(item.WHS_WarehouseLotItem_ParentId_FK))
                //    {
                //        Used.Add(item.WHS_WarehouseLotItem_ParentId_FK);

                //        _Item.CurrentQuantity = InventoryItem.Where(a => a.Warehouse_LotItem_Parent.Folio == _Item.LotItemFolio_Parent).Sum(a => a.CurrentQuantity);

                //        Result.Add(_Item);
                //    }
                //}

                ViewBag.Title = Resource.Inventory + " " + Resource.Of + " " + Resource.Warehouse + ": " + InventoryItem.FirstOrDefault().Inventory.Warehouse.Name;
               
                string Log = ViewBag.CompanyRFC + " ; " + ViewBag.FullUserName + " ; " + CurrentUserId + " ; " + DateTime.Now
                 + "; Busqueda ; Catalogo DoInventory;";
                Utilities.SaveLogger(Log, CurrentPathFiles + "/" + CurrentCompanyId + "/Bitacora/");
            }
            catch { }

            return View(Result);
        }

        public ActionResult Count(int Id)
        {
            try
            {
                var Inventory = _InventoryRepository.GetSingle(a => a.Id == Id);
                if (Inventory == null || Inventory.Sys_InventoryStatusId_FK > 4)
                    return RedirectToAction("Index");

                ViewBag.Title = Resource.Count + ": " + (Inventory.Sys_InventoryStatusId_FK) + Resource.Of + " " + Resource.Warehouse + Inventory.Warehouse.Name;
                ViewBag.InventoryId = Inventory.Id;
                ViewBag.Count = Inventory.Sys_InventoryStatusId_FK;
                ViewBag.InventoryWithShelf = _CompanyRepository.GetSingle(a => a.Id == CurrentCompanyId).CompanySystemAlteration.InventoryWithShelf;
            }
            catch { return RedirectToAction("Index"); }

            return View();
        }

        public ActionResult ControlDesk(int Id)
        {
            ICollection<ControlDeskVM> Result = new List<ControlDeskVM>();
            try
            {
                var Inventory = _InventoryRepository.GetSingle(a => a.Id == Id && a.Warehouse.Cat_CompanyId_FK == CurrentCompanyId);
                if (Inventory == null)
                    return RedirectToAction("Index");

                ViewBag.Inventory = Inventory.Id;

                ViewBag.Title = Resource.ControlDesk + ": " + Inventory.Warehouse.Name;
                ViewBag.Status = Inventory.Sys_InventoryStatusId_FK;

                ////Datos conteo
                //var _Result = _InventoryCountRepository.FindBy(a => a.Inv_InventoryId_FK == Inventory.Id);
                //foreach (var item in _Result)
                //    Result.Add(new ControlDeskVM(item));

                ////Datos de carga
                //foreach (var item in _InventoryItemRepository.FindBy(a => a.Inv_InventoryId_FK == Inventory.Id))
                //    if (!_Result.Any(a => a.WHS_WarehouseLotItemId_FK == item.WHS_WarehouseLotItemId_FK && a.Shelf == item.Warehouse_LotItem.Shelf))
                //        Result.Add(new ControlDeskVM(item));

                //ViewBag.ShowDetail = true;

                return View(Result);
            }
            catch { return RedirectToAction("Index"); }
        }

        public ActionResult Reconcile(int Id)
        {
            ICollection<ControlDeskVM> Result = new List<ControlDeskVM>();
            try
            {
                var Inventory = _InventoryRepository.GetSingle(a => a.Id == Id);
                if (Inventory == null || Inventory.Sys_InventoryStatusId_FK == 5)
                    return RedirectToAction("Index");

                ////Count Data
                var _Result = _InventoryCountRepository.FindBy(a => a.Inv_InventoryId_FK == Inventory.Id);
                foreach (var item in _Result)
                    Result.Add(new ControlDeskVM(item));

                ////Load Data
                foreach (var item in _InventoryItemRepository.FindBy(a => a.Inv_InventoryId_FK == Inventory.Id))
                {
                    if (!_Result.Any(a => a.WHS_WarehouseLotItemId_FK == item.WHS_WarehouseLotItem_ParentId_FK && a.Shelf == item.Warehouse_LotItem_Parent.Shelf))
                    {
                        if (!Result.Select(a => a.LoteItemId).Contains(item.WHS_WarehouseLotItem_ParentId_FK))
                            Result.Add(new ControlDeskVM(item));
                    }
                }

                ViewBag.Title = string.Format("{0} {1} {2}: {3}", Resource.Concilation, Resource.Of, Resource.Warehouse, Inventory.Warehouse.Name);
                ViewBag.Status = Inventory.Sys_InventoryStatusId_FK;

                return View(Result);


            }
            catch { return RedirectToAction("Index"); }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Reconcile(List<ControlDeskVM> vm)
        {
            try
            {
                var _InventoryId = vm.FirstOrDefault().InventoryId;

                var Inventory = _InventoryRepository.GetSingle(a => a.Id == _InventoryId);
                if (Inventory == null || Inventory.Sys_InventoryStatusId_FK == 5)
                    ModelState.AddModelError("", Resource.AnUnexpectedError);

                var Warehouse = _WarehouseRepository.GetSingle(a => a.Id == Inventory.WHS_WarehouseId_FK);
                if (Warehouse == null)
                    ModelState.AddModelError("", Resource.AnUnexpectedError);

                if (ModelState.IsValid)
                {
                    using (TransactionScope scope = new TransactionScope(TransactionScopeOption.RequiresNew, new TimeSpan(0, 30, 0)))
                    {
                        foreach (var item in vm)
                        {
                            if (item.Quantity != 0)
                            {
                                var LotItem = _Warehouse_LotItemRepository.GetSingle(a => a.Id == item.LoteItemId);
                                if (LotItem != null)
                                {
                                    decimal AverageCost = LotItem.Warehouse_Lot.WarehouseItem.Article.AverageCost;
                                    var LotItemChildrens = Utilities.GetLotItemChildrens(LotItem, Inventory.WHS_WarehouseId_FK);
                                    decimal CurrentQuantity = LotItemChildrens.Sum(a => a.CurrentQuantity);

                                    #region Add Final Count

                                    var Count = _InventoryCountRepository.GetSingle(a => a.Id == item.CountId);
                                    if (Count == null)
                                    {
                                        InventoryCount NewCount = new InventoryCount();
                                        NewCount.UpdateCount(LotItem, Inventory.Id, item.Shelf, 4, item.CountFinal.Value, CurrentUserId, AverageCost, CurrentQuantity, true, null);
                                        _InventoryCountRepository.Add(NewCount);
                                        _unitOfWork.Commit();
                                    }
                                    else
                                        Count.UpdateCount(LotItem, Inventory.Id, item.Shelf, 4, item.CountFinal.Value, CurrentUserId, AverageCost, CurrentQuantity, false, null);

                                    #endregion

                                    #region Historical, Adjust, Update LotItem, Policy

                                    if (CurrentQuantity != item.CountFinal.Value)
                                    {

                                        decimal Difference = CurrentQuantity - item.CountFinal.Value;

                                        foreach (var Children in LotItemChildrens)
                                        {
                                            if (Difference <= 0)
                                                break;

                                            var WarehouseItem = Children.Warehouse_Lot.WarehouseItem;

                                            decimal Movement = 0;
                                            if (Children.CurrentQuantity > Difference)
                                            {
                                                Movement = Difference;
                                                Difference -= Children.CurrentQuantity;
                                            }   
                                            else
                                            {
                                                Movement = Children.CurrentQuantity;
                                                Difference = 0;
                                            }

                                            bool Sum = Movement > 0 ? false : true;
                                            decimal Movement2 = Movement > 0 ? Movement : -(Movement);

                                            #region Adjust

                                            int Folio = _AdjustRepository.NextFolio(_CompanyRepository, CurrentCompanyId);
                                            //decimal New = item.CountFinal.Value;
                                            decimal New = Children.CurrentQuantity - Movement;

                                            Adjust NewAdjust = new Adjust();
                                            NewAdjust.AddAdjust(Folio, Children, true, AverageCost, New, CurrentCompanyId, CurrentUserId);
                                            _AdjustRepository.Add(NewAdjust);

                                            _unitOfWork.Commit();

                                            #endregion

                                            #region Historical

                                            Warehouse_Historical NewHistorical = new Warehouse_Historical();
                                            NewHistorical.AddWarehouseHistorical(Children, 18, Inventory.Id, Children.CurrentQuantity, Movement2, Sum, CurrentUserId, Inventory.Folio, WarehouseItem.Quantity, AverageCost, AverageCost);
                                            //NewHistorical.AddWarehouseHistorical(LoteItem, 18, Inventory.Id, LoteItem.CurrentQuantity, Movement2, Sum, CurrentUserId, Inventory.Folio, Inventory.Folio.ToString(), WarehouseItem.Quantity, AverageCost, AverageCost);
                                            _Warehouse_HistoricalRepository.Add(NewHistorical);

                                            #endregion

                                            #region Update LotItem

                                            Children.UpdateWarehouseLotItemValue(New, CurrentUserId);
                                            WarehouseItem.Quantity -= Movement;
                                            WarehouseItem.Modified_User = CurrentUserId;
                                            WarehouseItem.Modified_Date = DateTime.Now;

                                            _unitOfWork.Commit();

                                            #endregion

                                            #region Policy

                                            bool Indirect = Children.Warehouse_Lot.WarehouseItem.Article.ArticleTypeProduct.Any(a => a.Sys_TypeProductId_FK == 5);
                                            if (!Indirect)
                                            {
                                                int ERPOperation = 320;
                                                _IPolicyService.CreatePolicy(ERPOperation, NewAdjust.Id, CurrentCompanyId, 3);
                                            }
                                            #endregion
                                        }
                                    }

                                    #endregion
                                }
                            }
                        }

                        Inventory.FinalInventory(CurrentUserId);
                        Warehouse.DoInventoryWarehouse(false, CurrentUserId);

                        _unitOfWork.Commit();

                        scope.Complete();
                    }

                    return RedirectToAction("Index");
                }

                ViewBag.Title = string.Format("{0} {1} {2}: {3}", Resource.Concilation, Resource.Of, Resource.Warehouse, Inventory.Warehouse.Name);
                ViewBag.Status = Inventory.Sys_InventoryStatusId_FK;

                return View(vm);
            }
            catch { ModelState.AddModelError("", Resource.AnUnexpectedError); }

            return View(vm);
        }

        public ActionResult ListReconcile(int Id)
        {
            ICollection<ControlDeskVM> Result = new List<ControlDeskVM>();
            try
            {
                //var Inventory = _InventoryRepository.GetSingle(a => a.Id == Id);
                //if (Inventory == null || Inventory.Sys_InventoryStatusId_FK == 5)
                //    return RedirectToAction("Index");

                //ViewBag.Title = string.Format("{0} {1} {2}: {3}", Resource.Concilation, Resource.Of, Resource.Warehouse, Inventory.Warehouse.Name);
                //ViewBag.Status = Inventory.Sys_InventoryStatusId_FK;

                //var InventoryItems = _InventoryItemRepository
                //    .FindBy(a => a.Inv_InventoryId_FK == Inventory.Id)
                //    .OrderBy(a => a.Warehouse_LotItem.Shelf)
                //    .ThenBy(a => a.Warehouse_LotItem.Warehouse_Lot.WarehouseItem.Cat_ArticleId_FK)
                //    .ThenBy(a => a.Warehouse_LotItem.Folio);

                //foreach (var item in InventoryItems)
                //{
                //    ControlDeskVM _Item = new ControlDeskVM(item);
                //    _Item.CountFinal = item.CurrentQuantity;
                //    _Item.New = item.CurrentQuantity == item.Warehouse_LotItem.Quantity ? true : false;

                //    var Count = item.Inventory.InventoryCount.FirstOrDefault(a => a.WHS_WarehouseLotItemId_FK == item.WHS_WarehouseLotItemId_FK);
                //    if (Count != null)
                //        _Item.CountFinal = Count.CountFinal;

                //    Result.Add(_Item);
                //}

                return View(Result);
            }
            catch { return RedirectToAction("Index"); }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult ListReconcile(List<ControlDeskVM> vm)
        {
            try
            {
                var _InventoryId = vm.FirstOrDefault().InventoryId;

                var Inventory = _InventoryRepository.GetSingle(a => a.Id == _InventoryId);
                if (Inventory == null || Inventory.Sys_InventoryStatusId_FK == 5)
                    ModelState.AddModelError("", Resource.AnUnexpectedError);

                var Warehouse = _WarehouseRepository.GetSingle(a => a.Id == Inventory.WHS_WarehouseId_FK);
                if (Warehouse == null)
                    ModelState.AddModelError("", Resource.AnUnexpectedError);

                if (ModelState.IsValid)
                {
                    using (TransactionScope scope = new TransactionScope(TransactionScopeOption.RequiresNew, new TimeSpan(0, 30, 0)))
                    {
                        foreach (var item in vm)
                        {
                            if (item.Quantity != 0)
                            {
                                var LoteItem = _Warehouse_LotItemRepository.GetSingle(a => a.Id == item.LoteItemId);
                                if (LoteItem != null)
                                {
                                    #region Add Final Count

                                    var Count = _InventoryCountRepository.GetSingle(a => a.Id == item.CountId);
                                    if (Count == null)
                                    {
                                        InventoryCount NewCount = new InventoryCount();
                                        NewCount.UpdateCount(LoteItem, Inventory.Id, item.Shelf, 4, item.CountFinal.Value, CurrentUserId, null, null, true,null);
                                        _InventoryCountRepository.Add(NewCount);
                                        _unitOfWork.Commit();
                                    }
                                    else
                                        Count.FinalCount(item.CountFinal.Value, CurrentUserId);


                                    #endregion

                                    #region Historical and Update LotItem

                                    decimal AverageCost = LoteItem.Warehouse_Lot.WarehouseItem.Article.AverageCost;

                                    if (LoteItem.CurrentQuantity != item.CountFinal.Value)
                                    {
                                        var WarehouseItem = LoteItem.Warehouse_Lot.WarehouseItem;
                                        decimal Movement = LoteItem.CurrentQuantity - item.CountFinal.Value;

                                        bool Sum = Movement > 0 ? false : true;
                                        decimal Movement2 = Movement > 0 ? Movement : -(Movement);

                                        Warehouse_Historical NewHistorical = new Warehouse_Historical();
                                        NewHistorical.AddWarehouseHistorical(LoteItem, 18, Inventory.Id, LoteItem.CurrentQuantity, Movement2, Sum, CurrentUserId, Inventory.Folio, WarehouseItem.Quantity, AverageCost, AverageCost);
                                        //NewHistorical.AddWarehouseHistorical(LoteItem, 6, Inventory.Id, LoteItem.CurrentQuantity, Movement2, Sum, CurrentUserId, Inventory.Folio, Inventory.Folio.ToString(), WarehouseItem.Quantity, AverageCost, AverageCost);
                                        _Warehouse_HistoricalRepository.Add(NewHistorical);

                                        LoteItem.UpdateWarehouseLotItemValue(item.CountFinal.Value, CurrentUserId);
                                        WarehouseItem.Quantity -= Movement;
                                        WarehouseItem.Modified_User = CurrentUserId;
                                        WarehouseItem.Modified_Date = DateTime.Now;
                                    }

                                    #endregion
                                }
                            }
                        }

                        Inventory.FinalInventory(CurrentUserId);
                        Warehouse.DoInventoryWarehouse(false, CurrentUserId);

                        _unitOfWork.Commit();

                        scope.Complete();
                    }

                    return RedirectToAction("Index");
                }

                ViewBag.Title = string.Format("{0} {1} {2}: {3}", Resource.Concilation, Resource.Of, Resource.Warehouse, Inventory.Warehouse.Name);
                ViewBag.Status = Inventory.Sys_InventoryStatusId_FK;
            }
            catch { ModelState.AddModelError("", Resource.AnUnexpectedError); }

            return View(vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult ListReconcileSave(List<ControlDeskVM> vm)
        {
            try
            {
                
                var _InventoryId = vm.FirstOrDefault().InventoryId;

                var Inventory = _InventoryRepository.GetSingle(a => a.Id == _InventoryId);
                if (Inventory == null || Inventory.Sys_InventoryStatusId_FK == 5)
                    ModelState.AddModelError("", Resource.AnUnexpectedError);

                var Warehouse = _WarehouseRepository.GetSingle(a => a.Id == Inventory.WHS_WarehouseId_FK);
                if (Warehouse == null)
                    ModelState.AddModelError("", Resource.AnUnexpectedError);

                ViewBag.Title = string.Format("{0} {1} {2}: {3}", Resource.Concilation, Resource.Of, Resource.Warehouse, Inventory.Warehouse.Name);
                ViewBag.Status = Inventory.Sys_InventoryStatusId_FK;

                using (TransactionScope scope = new TransactionScope(TransactionScopeOption.RequiresNew, new TimeSpan(0, 30, 0)))
                {
                    foreach (var item in vm)
                    {
                        if (item.Quantity != 0)
                        {
                            var LoteItem = _Warehouse_LotItemRepository.GetSingle(a => a.Id == item.LoteItemId);
                            if (LoteItem != null)
                            {
                                #region Add Final Count

                                var Count = _InventoryCountRepository.GetSingle(a => a.Id == item.CountId);
                                if (Count == null)
                                {
                                    InventoryCount NewCount = new InventoryCount();
                                    NewCount.UpdateCount(LoteItem, Inventory.Id, item.Shelf, 4, item.CountFinal.Value, CurrentUserId, null, null, true,null);
                                    _InventoryCountRepository.Add(NewCount);
                                    _unitOfWork.Commit();
                                }
                                else
                                {
                                    Count.FinalCount(item.CountFinal.Value, CurrentUserId);
                                    _unitOfWork.Commit();
                                }

                                #endregion
                            }
                        }
                    }

                    scope.Complete();

                    return RedirectToAction("Index");
                }
            }
            catch { ModelState.AddModelError("", Resource.AnUnexpectedError); }

            return View("ListReconcile", vm);
        }

        #endregion

        #region Ajax

        [HttpPost]
        public ActionResult GetInventories(DateTime DateStart, DateTime DateEnd, int? Warehouse, int? Status)
        {
            ICollection<InventoryVM> Result = new List<InventoryVM>();
            try
            {
                var inventory = _InventoryRepository.GetInventories(DateStart, DateEnd, Warehouse, Status,null,null,null,null,null,null);
                foreach (var item in inventory.Where(x=>x.Sys_TypeInventoryId_FK!=4&& x.Sys_TypeInventoryId_FK != 5))
                    Result.Add(new InventoryVM(item,null));

                if (Result == null || Result.Count < 1)
                    return Json(1);

                return PartialView("dtToInventory", Result);
            }
            catch { return Json(0); }
        }

        [HttpPost]
        public ActionResult GetWarehouseToInventory()
        {
            try
            {
                return Json(_IComboBox.GetWarehouse(CurrentCompanyId, true));
            }
            catch { return Json(0); }
        }

        public ActionResult OpenInventory(int Warehouse, int TypeInventory)
        {
            try
            {
                var _Warehouse = _WarehouseRepository.GetSingle(a => a.Id == Warehouse);
                if (_Warehouse == null)
                    return Json(0);

                if (_InventoryRepository.CountingInventory(Warehouse))
                    return Json(2);

                var Warehouse_LotItem = new List<Warehouse_LotItem>();

                if (TypeInventory == 1)
                    Warehouse_LotItem = _Warehouse_LotItemRepository.FindBy(a => a.Warehouse_Lot.WarehouseItem.WHS_WarehouseId_FK == Warehouse && !a.Finished).ToList();
                else
                {
                    DateTime DateStart = DateTime.Now;
                    DateTime DateEnd = DateTime.Now;

                    switch (TypeInventory)
                    {
                        case 2:
                            DateStart = DateTime.Now.AddDays(-7);
                            break;
                        case 3:
                            DateStart = DateTime.Now.AddDays(-1);
                            break;
                    }

                    var ArticlesIds = _Warehouse_HistoricalRepository
                        .FindBy(a =>
                            a.Created_Date >= DateStart
                            && a.Created_Date < DbFunctions.AddDays(DateEnd, 1)
                            && a.Warehouse_LotItem.Warehouse_Lot.WarehouseItem.WHS_WarehouseId_FK == Warehouse
                        )
                        .GroupBy(a => a.Warehouse_LotItem.Warehouse_Lot.WarehouseItem.Cat_ArticleId_FK)
                        .Select(a => a.Key)
                        .ToList();

                    Warehouse_LotItem = _Warehouse_LotItemRepository
                        .FindBy(a => 
                            a.Warehouse_Lot.WarehouseItem.WHS_WarehouseId_FK == Warehouse
                            && !a.Finished
                            && ArticlesIds.Contains(a.Warehouse_Lot.WarehouseItem.Cat_ArticleId_FK)
                        ).ToList();
                }

                if (Warehouse_LotItem == null || Warehouse_LotItem.Count() < 1)
                    return Json(3);

                int Folio = _InventoryRepository.NextFolio(_Warehouse.Id);

                Inventory NewInventory = new Inventory();
                NewInventory.AddInventory(Warehouse_LotItem, Warehouse, Folio, TypeInventory, CurrentUserId);

                if (TypeInventory == 1)
                    _Warehouse.DoInventoryWarehouse(true, CurrentUserId);

                _InventoryRepository.Add(NewInventory);
                _unitOfWork.Commit();

                return Json(1);
            }
            catch { return Json(0); }
        }

        public ActionResult GetControlDesk(int Inventory, bool ShowDetail)
        {
            ICollection<ControlDeskVM> Result = new List<ControlDeskVM>();
            try
            {
                var _Inventory = _InventoryRepository.GetSingle(a => a.Id == Inventory);
                if (_Inventory == null)
                    return RedirectToAction("Index");

                ////Count Data
                var _Result = _InventoryCountRepository.FindBy(a => a.Inv_InventoryId_FK == _Inventory.Id);
                foreach (var item in _Result)
                    Result.Add(new ControlDeskVM(item));

                ////Load Data
                foreach (var item in _InventoryItemRepository.FindBy(a => a.Inv_InventoryId_FK == _Inventory.Id))
                {
                    if (!_Result.Any(a => a.WHS_WarehouseLotItemId_FK == item.WHS_WarehouseLotItem_ParentId_FK && a.Shelf == item.Warehouse_LotItem_Parent.Shelf))
                    {
                        if (!Result.Select(a => a.LoteItemId).Contains(item.WHS_WarehouseLotItem_ParentId_FK))
                            Result.Add(new ControlDeskVM(item));
                    }   
                }   

                ViewBag.ShowDetail = ShowDetail;// == 1 ? true : false;
                ViewBag.Status = _Inventory.Sys_InventoryStatusId_FK;

                return PartialView("dtControlDesk", Result.OrderByDescending(a=>a.Article));
            }
            catch { return Json(0); }
        }

        public ActionResult GetArticle(int Inventory, int LotItemFolio)
        {
            try
            {
                var _Inventory = _InventoryRepository.GetSingle(a => a.Id == Inventory);
                if (_Inventory == null)
                    return Json(0);

                if (LotItemFolio > 0)
                {
                    #region Not Consolidated

                    ICollection<int> Folios = new List<int>();

                    var LotItemParent = _Warehouse_LotItemRepository.FindBy(a => a.Folio == LotItemFolio).FirstOrDefault();
                    var Childrens = _Warehouse_LotItemRepository.GetLotItemChildrens(LotItemParent.Folio, null);
                    Folios = Childrens.Select(a => a.Folio).ToList();
                    var LotItem = _Warehouse_LotItemRepository.GetSingle(a =>Folios.Contains( a.Folio), a => a.Warehouse_Lot.WarehouseItem.Article);
                    // var LotItem = _Warehouse_LotItemRepository.GetSingle(a => a.Folio == LotItemFolio, a => a.Warehouse_Lot.WarehouseItem.Article);

                    //if (LotItem == null || LotItem.Warehouse_LotItem_Parent != null)
                    if(LotItem==null)
                        return Json(2);

                    //if (_Inventory.Sys_TypeInventoryId_FK != 1)
                    //    if (!_InventoryItemRepository.FindBy(a => a.Inv_InventoryId_FK == _Inventory.Id && a.WHS_WarehouseLotItem_ParentId_FK == LotItem.Id).Any())
                    //        return Json(3);

                    int Lot = LotItem.Warehouse_Lot.Lot;
                    string Article = string.Format("{0} | {1}"
                        ,LotItem.Warehouse_Lot.WarehouseItem.Article.Code
                        ,LotItem.Warehouse_Lot.WarehouseItem.Article.Name
                        );

                    return Json(new { Lot, Article, Consolidated = false });

                    #endregion
                }
                else
                {
                    #region Consolidated

                    var Consolidated = _ConsolidatedRepository.GetSingle(a => a.Folio == LotItemFolio && a.Active, a => a.ConsolidatedItem);
                    if (Consolidated == null)
                        return Json(4);

                    if (_Inventory.Sys_TypeInventoryId_FK != 1)
                    {
                        var LotItemsIds = Consolidated.ConsolidatedItem.Select(a => a.WHS_WarehouseLotItemId_FK);

                        //if (!_InventoryItemRepository.FindBy(a => a.Inv_InventoryId_FK == _Inventory.Id && LotItemsIds.Contains(a.WHS_WarehouseLotItemId_FK)).Any())
                        //    return Json(5);
                    }

                    string Lot = Resource.Consolidated;
                    string Article = string.Format("{0} | {1}"
                        ,Consolidated.Article.Code
                        ,Consolidated.Article.Name
                        );

                    decimal CurrentQuantity = Consolidated.ConsolidatedItem.Select(a => a.Warehouse_LotItem.CurrentQuantity).Sum();

                    return Json(new { Lot, Article, Consolidated = true, CurrentQuantity });

                    #endregion
                }
            }
            catch { return Json(0); }
        }

        public ActionResult AddCount(int Inventory, int Count, string Shelf, int LotItemFolio, decimal Quantity)
        {
            try
            {
                var _Inventory = _InventoryRepository.GetSingle(a => a.Id == Inventory);
                if (_Inventory == null)
                    return Json(0);

                if (_Inventory.Sys_InventoryStatusId_FK != Count)
                    return Json(6);

                if (LotItemFolio > 0)
                {
                    #region Not Consolidated

                    var LotItem = _Warehouse_LotItemRepository.GetSingle(a => a.Folio == LotItemFolio, a => a.Warehouse_Lot.WarehouseItem.Article);
                    if (LotItem == null || LotItem.Warehouse_LotItem_Parent != null)
                        return Json(2);

                    if (_Inventory.Sys_TypeInventoryId_FK != 1)
                        if (!_InventoryItemRepository.FindBy(a => a.Inv_InventoryId_FK == _Inventory.Id && a.WHS_WarehouseLotItem_ParentId_FK == LotItem.Id).Any())
                            return Json(3);

                    string _Shelf = Shelf;
                    bool InventoryWithShelf = _CompanyRepository.GetSingle(a => a.Id == CurrentCompanyId).CompanySystemAlteration.InventoryWithShelf;
                    if (InventoryWithShelf)
                    {
                        if (Shelf == "")
                            return Json(7);
                    }
                    else
                        _Shelf = LotItem.Shelf;

                    var _Count = _InventoryCountRepository
                        .GetSingle(a =>
                            a.WHS_WarehouseLotItemId_FK == LotItem.Id
                            && a.Inv_InventoryId_FK == _Inventory.Id
                            && a.Shelf == _Shelf
                        );

                    if (_Count == null)
                    {
                        InventoryCount NewCount = new InventoryCount();
                        NewCount.UpdateCount(LotItem, _Inventory.Id, _Shelf, Count, Quantity, CurrentUserId, null, null, true,null);
                        _InventoryCountRepository.Add(NewCount);
                        _unitOfWork.Commit();
                    }
                    else
                        _Count.UpdateCount(LotItem, _Inventory.Id, _Shelf, Count, Quantity, CurrentUserId, null, null, false,null);

                    _unitOfWork.Commit();

                    return Json(1);

                    #endregion
                }
                else
                {
                    #region Consolidated

                    var Consolidated = _ConsolidatedRepository.GetSingle(a => a.Folio == LotItemFolio && a.Active, a => a.ConsolidatedItem);
                    if (Consolidated == null)
                        return Json(4);

                    if (_Inventory.Sys_TypeInventoryId_FK != 1)
                    {
                        var LotItemsIds = Consolidated.ConsolidatedItem.Select(a => a.WHS_WarehouseLotItemId_FK);

                        //if (!_InventoryItemRepository.FindBy(a => a.Inv_InventoryId_FK == _Inventory.Id && LotItemsIds.Contains(a.WHS_WarehouseLotItemId_FK)).Any())
                        //    return Json(5);
                    }

                    foreach (var item in Consolidated.ConsolidatedItem)
                    {
                        var LotItem = _Warehouse_LotItemRepository.GetSingle(a => a.Id == item.WHS_WarehouseLotItemId_FK, a => a.Warehouse_Lot.WarehouseItem.Article);
                        string _Shelf = LotItem.Shelf;

                        var _Count = _InventoryCountRepository
                            .GetSingle(a =>
                                a.WHS_WarehouseLotItemId_FK == LotItem.Id
                                && a.Inv_InventoryId_FK == _Inventory.Id
                                && a.Shelf == _Shelf
                            );

                        var CurrentQuantity = LotItem.CurrentQuantity;

                        if (_Count == null)
                        {
                            InventoryCount NewCount = new InventoryCount();
                            NewCount.UpdateCount(LotItem, _Inventory.Id, _Shelf, Count, CurrentQuantity, CurrentUserId, null, null, true, null);
                            _InventoryCountRepository.Add(NewCount);
                            _unitOfWork.Commit();
                        }
                        else
                            _Count.UpdateCount(LotItem, _Inventory.Id, _Shelf, Count, CurrentQuantity, CurrentUserId, null, null, false, null);
                    }

                    _unitOfWork.Commit();

                    #endregion

                    return Json(1);
                }
            }
            catch { return Json(0); }
            //catch (DbEntityValidationException z)
            //{
            //    foreach (var eve in z.EntityValidationErrors)
            //    {
            //        Console.WriteLine("Entity of type \"{0}\" in state \"{1}\" has the following validation errors:",
            //            eve.Entry.Entity.GetType().Name, eve.Entry.State);
            //        foreach (var ve in eve.ValidationErrors)
            //        {
            //            Console.WriteLine("- Property: \"{0}\", Error: \"{1}\"",
            //                ve.PropertyName, ve.ErrorMessage);
            //            ModelState.AddModelError("", string.Format("{0} {1}", ve.PropertyName, ve.ErrorMessage));
            //        }
            //    }
            //    return Json(0);
            //}
        }

        public ActionResult CloseCount(int Inventory, int Count)
        {
            try
            {
                var _Inventory = _InventoryRepository.GetSingle(a => a.Id == Inventory);
                if (_Inventory == null)
                    return Json(0);

                if (_Inventory.Sys_InventoryStatusId_FK != Count)
                    return Json(2);

                _Inventory.CloseCount(Count, CurrentUserId);

                _unitOfWork.Commit();

                return Json(1);
            }
            catch { return Json(0); }
        }

        public ActionResult CancelInventory(int Inventory)
        {
            try
            {
                var _Inventory = _InventoryRepository.GetSingle(a => a.Id == Inventory);
                if (_Inventory == null)
                    return Json(0);

                if (_Inventory.Sys_InventoryStatusId_FK > 4)
                    return Json(0);

                _Inventory.Sys_InventoryStatusId_FK = 6;
                _Inventory.Warehouse.DoingInventory = false;
                _Inventory.Modified_User = CurrentUserId;
                _Inventory.Modified_Date = DateTime.Now;

                _unitOfWork.Commit();

                return Json(1);
            }
            catch { return Json(0); }
        }

        #endregion

        #region Private

        private IEnumerable<SelectListItem> CbmStatus
        {
            get
            {
                yield return new SelectListItem { Text = Resource.Initiated, Value = "1" };
                yield return new SelectListItem { Text = Resource.Count + " 1", Value = "2" };
                yield return new SelectListItem { Text = Resource.Count + " 2", Value = "3" };
                yield return new SelectListItem { Text = Resource.Count + " 3", Value = "4" };
                yield return new SelectListItem { Text = Resource.Reconcile, Value = "5" };
                yield return new SelectListItem { Text = Resource.Cancel, Value = "6" };
            }
        }

        private IEnumerable<SelectListItem> CbmTypeInventory
        {
            get
            {
                yield return new SelectListItem { Text = Resource.Full, Value = "1" };
                yield return new SelectListItem { Text = Resource.Weekly, Value = "2" };
                yield return new SelectListItem { Text = Resource.Diary, Value = "3" };
            }
        }

        #endregion
    }
}