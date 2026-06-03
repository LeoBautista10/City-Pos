using ITNS.ERP.Controllers;
using ITNS.ERP.Data.Extensions;

using ITNS.ERP.Data.Infrastructure;
using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Localization;
using ITNS.ERP.Model;
using ITNS.ERP.Model.System.enums.Warehouse;
using ITNS.ERP.Services;
using ITNS.ERP.Web.Helpers;
using ITNS.ERP.Web.Helpers.MappingEntitiesToVM;
using ITNS.ERP.Web.ViewModels.Purchases.Receptions;
using ITNS.ERP.Web.ViewModels.Warehouses.TransformationMaterial;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Transactions;
using System.Web;
using System.Web.Mvc;

namespace ITNS.ERP.Web.Areas.Warehouses.Controllers
{
    public class ConvertProductClearanceController : BaseController
    {
        private readonly IEntityBaseRepository<ConvertProductClearance> _ConvertProductClearanceRepository;
        private readonly IEntityBaseRepository<Warehouse> _WarehouseRepository;
        private readonly IEntityBaseRepository<WarehouseTypeProduct> _WarehouseTypeProductRepository;
        private readonly IEntityBaseRepository<WarehouseItem> _WarehouseItemRepository;
        private readonly IEntityBaseRepository<Warehouse_Lot> _Warehouse_LotRepository;
        private readonly IEntityBaseRepository<Warehouse_LotItem> _Warehouse_LotItemRepository;
        private readonly IEntityBaseRepository<Article> _ArticleRepository;
        private readonly IEntityBaseRepository<CompanyStartFolio> _CompanyStartFolioRepository;
        private readonly IEntityBaseRepository<Warehouse_Historical> _Warehouse_HistoricalRepository;
        private readonly IEntityBaseRepository<Warehouse_Reserved> _Warehouse_ReservedRepository;
        private readonly IEntityBaseRepository<Company> _CompanyRepository;
        protected readonly IComboBox _IComboBox;
        protected readonly PolicyService _PolicyService;

        public ConvertProductClearanceController(
            IEntityBaseRepository<ConvertProductClearance> ConvertProductClearanceRepository,
            IEntityBaseRepository<Warehouse> warehouseRepository,
            IEntityBaseRepository<WarehouseTypeProduct> warehouseTypeProductRepository,
            IEntityBaseRepository<WarehouseItem> warehouseItemRepository,
            IEntityBaseRepository<Warehouse_Lot> warehouse_LotRepository,
            IEntityBaseRepository<Warehouse_LotItem> warehouse_LotItemRepository,
            IEntityBaseRepository<Article> articleRepository,
            IComboBox iComboBox, PolicyService policyService,
            IEntityBaseRepository<CompanyStartFolio> CompanyStartFolioRepository,
            IEntityBaseRepository<Warehouse_Historical> Warehouse_HistoricalRepository,
            IEntityBaseRepository<Warehouse_Reserved> Warehouse_ReservedRepository,
            IEntityBaseRepository<Company> CompanyRepository,
            IUnitOfWork unitOfWork
            ) : base(unitOfWork)
        {
            _ConvertProductClearanceRepository = ConvertProductClearanceRepository;
            _WarehouseRepository = warehouseRepository;
            _WarehouseTypeProductRepository = warehouseTypeProductRepository;
            _WarehouseItemRepository = warehouseItemRepository;
            _Warehouse_LotRepository = warehouse_LotRepository;
            _Warehouse_LotItemRepository = warehouse_LotItemRepository;
            _ArticleRepository = articleRepository;
            _IComboBox = iComboBox;
            _PolicyService = policyService;
            _CompanyStartFolioRepository = CompanyStartFolioRepository;
            _Warehouse_HistoricalRepository = Warehouse_HistoricalRepository;
            _Warehouse_ReservedRepository = Warehouse_ReservedRepository;
            _CompanyRepository = CompanyRepository;
        }

        // GET: Warehouses/ConvertProductClearance



        #region Actions
        public ActionResult Index()
        {
            DateTime DateStart = DateTime.Now.AddDays(-15), DateEnd = DateTime.Now;

            List<ConvertProductClearanceVM> lst = new List<ConvertProductClearanceVM>();
            _ConvertProductClearanceRepository.FindBy(a => a.Created_Date >= DateStart &&
                                                            a.Created_Date < DbFunctions.AddDays(DateEnd, 1))
                                                .AsNoTracking()
                                                .ToList()
                                                .ForEach(a => lst.Add(new ConvertProductClearanceVM(a)));
            ViewBag.ActionMenuUrl = "/Warehouses/ConvertProductClearance";
            ViewBag.ActionMenuOperation = "Detail";

            return View(lst);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Index(DateTime DateStart, DateTime DateEnd)
        {
            

            List<ConvertProductClearanceVM> lst = new List<ConvertProductClearanceVM>();
            _ConvertProductClearanceRepository.FindBy(a => a.Created_Date >= DateStart &&
                                                            a.Created_Date < DbFunctions.AddDays(DateEnd, 1))
                                                .AsNoTracking()
                                                .ToList()
                                                .ForEach(a => lst.Add(new ConvertProductClearanceVM(a)));
            ViewBag.ActionMenuUrl = "/Warehouses/ConvertProductClearance";
            ViewBag.ActionMenuOperation = "Detail";

            return View(lst);
        }

        public ActionResult Create()
        {
            ViewBag.Items = _IComboBox.GetArticleByTypeProduct(CurrentCompanyId, new List<int>() { 2 }, true);
            ViewBag.Action = "Create";
            ViewBag.ActionMenuUrl = "/Warehouses/ConvertProductClearance";
            ViewBag.ActionMenuOperation = "Write";
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(ConvertProductClearanceVM vm)
        {
            try
            {
                var ItemDataOrigin = _ArticleRepository.GetSingle(a => a.Id == vm.ItemId && a.Cat_CompanyId_FK == CurrentCompanyId);
                var ItemDataDestination = _ArticleRepository.GetSingle(a => a.Id == vm.ConvertToItemId && a.Cat_CompanyId_FK == CurrentCompanyId);

                var LotsToConvert = _Warehouse_LotItemRepository.FindBy(a => a.Warehouse_Lot.WarehouseItem.Cat_ArticleId_FK == vm.ItemId &&
                                                         a.Warehouse_Lot.WarehouseItem.Warehouse.Cat_CompanyId_FK == CurrentCompanyId &&
                                                         a.Finished == false && a.CurrentQuantity > 0
                                                        ).ToList();
                var ComoanySystemAlteration = _CompanyRepository.GetSingle(a => a.Id == CurrentCompanyId).CompanySystemAlteration;
                bool InEnglish = ComoanySystemAlteration.DefaultLanguaje == ITNS.ERP.Model.System.enums.Languages.en_us;

                if (ItemDataOrigin == null || LotsToConvert.Count() == 0)
                {
                    ModelState.AddModelError("", Resource.AnUnexpectedError);
                    goto _return;
                }


                var Warehouses = LotsToConvert.GroupBy(a => a.Warehouse_Lot.WarehouseItem.WHS_WarehouseId_FK);
                int CurrentFolio = _ConvertProductClearanceRepository.NextFolio(_CompanyStartFolioRepository, CurrentCompanyId);


                decimal ItemAverageCost = ItemDataOrigin.AverageCost;

                ConvertProductClearance NewProductClearance = new ConvertProductClearance
                {
                    Folio = CurrentFolio,
                    CompanyId_FK = CurrentCompanyId,
                    ItemOriginId_FK = vm.ItemId.Value,
                    ItemDestinationId_FK = vm.ConvertToItemId.Value,
                    Comments = vm.Comments,
                    TotalItems = LotsToConvert.Sum(a => a.CurrentQuantity),
                    NewAverageCost = vm.NewAverageCost ?? 0,
                    Created_Date = DateTime.Now,
                    Created_User = CurrentUserId
                };
                using (TransactionScope scope = new TransactionScope(TransactionScopeOption.RequiresNew, new TimeSpan(0, 5, 0)))
                {
                    _ConvertProductClearanceRepository.Add(NewProductClearance);
                    _unitOfWork.Commit();

                    int FolioLotItem = _Warehouse_LotItemRepository.NextFolio();
                    int NextLot = _Warehouse_LotRepository.NextLot(CurrentCompanyId);

                    foreach (var warehouse in Warehouses.AsParallel())
                    {
                        //var ItemDataDestination = _ArticleRepository.GetSingle(a => a.Id == vm.ConvertToItemId);
                        var LotsToConvertBYWarehouse = LotsToConvert.Where(a => a.Warehouse_Lot.WarehouseItem.WHS_WarehouseId_FK == warehouse.Key).ToList();

                        decimal ToReceive = LotsToConvertBYWarehouse.Sum(a => a.CurrentQuantity);


                        foreach (var Lots in LotsToConvertBYWarehouse)
                        {

                            #region Origen
                            decimal LotItem_initial = Lots.CurrentQuantity;
                            decimal GralQuantity = Lots.Warehouse_Lot.WarehouseItem.Quantity;

                            Lots.UpdateWarehouseLotItemValue((Lots.CurrentQuantity - Lots.CurrentQuantity), CurrentUserId);
                            Lots.Warehouse_Lot.WarehouseItem.ChangeQuantityWarehouseItem(0, CurrentUserId);
                            
                            _Warehouse_LotItemRepository.Edit(Lots);
                            _WarehouseItemRepository.Edit(Lots.Warehouse_Lot.WarehouseItem);
                            #region Historical
                            Warehouse_Historical NewLotHistorical = new Warehouse_Historical();
                            NewLotHistorical.AddWarehouseHistorical(Lots,(int)Enum_Sys_HistoricalTypeMovement.Remates, NewProductClearance.Id, LotItem_initial, LotItem_initial, false, CurrentUserId, NewProductClearance.Folio, GralQuantity, ItemAverageCost, ItemAverageCost);
                            _Warehouse_HistoricalRepository.Add(NewLotHistorical);
                            #endregion
                            #endregion



                        }

                        #region Destination


                        #region WarehouseItem


                        decimal AllCurrentQuantity = _Warehouse_LotItemRepository
                                    .FindBy(a =>
                                        a.Warehouse_Lot.WarehouseItem.Cat_ArticleId_FK == vm.ConvertToItemId
                                        && a.Warehouse_Lot.WarehouseItem.Warehouse.Cat_CompanyId_FK == CurrentCompanyId
                                    )
                                    .Select(a => a.CurrentQuantity)
                                    .DefaultIfEmpty(0)
                                    .Sum();

                        decimal Reserved = _Warehouse_ReservedRepository
                            .FindBy(a =>
                                a.Warehouse_LotItem.Warehouse_Lot.WarehouseItem.Cat_ArticleId_FK == vm.ConvertToItemId
                                && a.Warehouse_LotItem.Warehouse_Lot.WarehouseItem.Warehouse.Cat_CompanyId_FK == CurrentCompanyId
                            )
                            .Select(a => a.Quantity)
                            .DefaultIfEmpty(0)
                            .Sum();

                        decimal CurrentCalAverageCost = ItemDataDestination.AverageCost * (AllCurrentQuantity + Reserved);
                        decimal CurrentAverageCost = ItemDataDestination.AverageCost;





                        var WarehouseItem = _WarehouseItemRepository.GetSingle(a =>
                                                                                 a.Cat_ArticleId_FK == vm.ConvertToItemId &&
                                                                                 a.WHS_WarehouseId_FK == warehouse.Key
                                                                             );


                        if (WarehouseItem == null)
                        {
                            WarehouseItem = new WarehouseItem();
                            WarehouseItem.AddWarehouseItem(warehouse.Key, vm.ConvertToItemId.Value, ToReceive, CurrentUserId);
                            _WarehouseItemRepository.Add(WarehouseItem);
                        }
                        else
                        {
                            decimal NewQuantity = WarehouseItem.Quantity + ToReceive;
                            WarehouseItem.ChangeQuantityWarehouseItem(NewQuantity, CurrentUserId);
                        }

                        _unitOfWork.Commit();
                        #endregion


                        List<ReceptionItemVM> Items = new List<ReceptionItemVM>
                    {
                        new ReceptionItemVM()
                        {
                            ToReceive = ToReceive,

                        }
                    };
                        #region Warehouse_Lot

                        Warehouse_Lot NewWarehouseLot = new Warehouse_Lot();
                        if (!ItemDataDestination.Lot && !ItemDataDestination.Serialized)
                        {
                            if (WarehouseItem.Warehouse_Lot != null && WarehouseItem.Warehouse_Lot.Count > 0)
                            {
                                NewWarehouseLot = WarehouseItem.Warehouse_Lot.FirstOrDefault();
                                if (NewWarehouseLot != null && NewWarehouseLot.Warehouse_LotItem != null)
                                {
                                    var LotItem = NewWarehouseLot.Warehouse_LotItem.FirstOrDefault();
                                    LotItem.Warehouse_Lot.UnitCost = ItemDataDestination.AverageCost;
                                    LotItem.Quantity += ToReceive;
                                    LotItem.CurrentQuantity += ToReceive;
                                    LotItem.Finished = false;
                                }
                            }
                            else
                            {
                                NewWarehouseLot.AddWarehouseLot(Items, false, false, WarehouseItem.Id, 0, FolioLotItem, CurrentUserId);


                                _Warehouse_LotRepository.Add(NewWarehouseLot);
                            }
                        }
                        else
                        {

                            bool IntegratedCost = false;
                            if (ItemDataDestination.Lot)
                                NewWarehouseLot.AddWarehouseLot(Items, false, IntegratedCost, WarehouseItem.Id, NextLot, FolioLotItem, CurrentUserId);
                            else
                                NewWarehouseLot.AddWarehouseLot(Items, false, IntegratedCost, WarehouseItem.Id, 0, FolioLotItem, CurrentUserId);

                            _Warehouse_LotRepository.Add(NewWarehouseLot);
                        }


                        _unitOfWork.Commit();
                        #endregion

                        #region Article AverageCost

                        //decimal InvActual = WarehouseItem.Quantity * WarehouseItem.Article.AverageCost;

                        //decimal NewAverageCost = WarehouseItem.Article.AverageCost;

                        //decimal UnitCost = ItemDataOrigin.AverageCost;
                        //decimal AddQuantity = LotsToConvertBYWarehouse.Sum(a => a.CurrentQuantity);
                        //var AverageCost = UnitCost * AddQuantity;
                        //NewAverageCost = (AverageCost + InvActual) / (WarehouseItem.Quantity + AddQuantity);
                        decimal NewAverageCost = vm.NewAverageCost ?? 0;
                        //WarehouseItem.Article.AverageCost = vm.NewAverageCost??0;// NewAverageCost;




                        #region Warehouse_Historical
                        foreach (var item2 in NewWarehouseLot.Warehouse_LotItem)
                        {
                            if (!ItemDataDestination.Lot && !ItemDataDestination.Serialized)
                            {
                                Warehouse_Historical NewHistorical = new Warehouse_Historical();
                                decimal CurrentQuantity = item2.CurrentQuantity - ToReceive;
                                decimal GeneralCurrentQuantity = item2.Warehouse_Lot.WarehouseItem.Quantity - ToReceive;
                                NewHistorical.AddWarehouseHistorical(item2, (int)Enum_Sys_HistoricalTypeMovement.Remates, NewProductClearance.Id, CurrentQuantity, ToReceive, true, CurrentUserId, NewProductClearance.Folio, GeneralCurrentQuantity, CurrentAverageCost, NewAverageCost);
                                _Warehouse_HistoricalRepository.Add(NewHistorical);
                            }
                            else
                            {
                                decimal GeneralCurrentQuantity = item2.Warehouse_Lot.WarehouseItem.Quantity - ToReceive;
                                Warehouse_Historical NewHistorical = new Warehouse_Historical();
                                NewHistorical.AddWarehouseHistorical(item2, (int)Enum_Sys_HistoricalTypeMovement.Remates, NewProductClearance.Id, 0, item2.Quantity, true, CurrentUserId, NewProductClearance.Folio, GeneralCurrentQuantity, CurrentAverageCost, NewAverageCost);
                                _Warehouse_HistoricalRepository.Add(NewHistorical);
                            }
                        }
                        #endregion


                        FolioLotItem = _Warehouse_LotItemRepository.NextFolio();

                        _unitOfWork.Commit();

                        #endregion
                        #endregion

                    }

                    ItemDataDestination.AverageCost = vm.NewAverageCost ?? 0;
                    ItemDataDestination.Modified_Date = DateTime.Now;
                    ItemDataDestination.Modified_User = CurrentUserId;
                    _ArticleRepository.Edit(ItemDataDestination);
                    scope.Complete();
                    return RedirectToAction("Create");
                }



            }
            catch (Exception e)
            {

                ModelState.AddModelError("", Resource.AnUnexpectedError);
            }
        _return:
            ViewBag.Items = _IComboBox.GetArticleByTypeProduct(CurrentCompanyId, new List<int>() { 2 }, true);
            ViewBag.Action = "Create";
            ViewBag.ActionMenuUrl = "/Warehouses/ConvertProductClearance";
            ViewBag.ActionMenuOperation = "Write";
            return View(vm);
        }

        public  ActionResult Detail(int Id)
        {
            var Data = _ConvertProductClearanceRepository.GetSingle(a => a.Id == Id && a.CompanyId_FK == CurrentCompanyId);
            ConvertProductClearanceVM vm = new ConvertProductClearanceVM(Data);

            ViewBag.Items = _IComboBox.GetArticleByTypeProduct(CurrentCompanyId, new List<int>() { 2 }, true);
            ViewBag.Action = "Detail";
            ViewBag.ActionMenuUrl = "/Warehouses/ConvertProductClearance";
            ViewBag.ActionMenuOperation = "Detail";
            return View("Create", vm);
            
        }
        #endregion
        #region Ajax
        [HttpPost]
        public ActionResult GetLocationItemsByItemId(int ItemOriginId, int ItemDestinationId)
        {
            try
            {
                List<ConvertProductClearanceItems> Items = new List<ConvertProductClearanceItems>();
                var ItemOriginData = _ArticleRepository.GetSingle(a => a.Id == ItemOriginId && a.Cat_CompanyId_FK==CurrentCompanyId);
                var ItemDestinationData = _ArticleRepository.GetSingle(a => a.Id == ItemDestinationId && a.Cat_CompanyId_FK == CurrentCompanyId);

                if (ItemOriginData == null || ItemDestinationData==null)
                    return Json(0);


              var AnyReserved=  _Warehouse_LotItemRepository.FindBy(a => a.Warehouse_Lot.WarehouseItem.Cat_ArticleId_FK == ItemOriginId &&
                                                         a.Warehouse_Lot.WarehouseItem.Warehouse.Cat_CompanyId_FK == CurrentCompanyId)
                                                        .Any(a => a.Warehouse_Reserved.Quantity > 0);

                if (AnyReserved)
                    return Json(1);
                


                _WarehouseItemRepository.FindBy(a => a.Cat_ArticleId_FK == ItemOriginId &&
                                                         a.Warehouse.Cat_CompanyId_FK == CurrentCompanyId &&
                                                         a.Quantity > 0 )
                                            .AsNoTracking()
                                            .ToList()
                                            .ForEach(a => Items.Add(new ConvertProductClearanceItems()
                                            {
                                                WarehouseId = a.WHS_WarehouseId_FK,
                                                Warehouse = string.Format("{0}|{1}", a.Warehouse.Code, a.Warehouse.Name),
                                                Quantity = a.Quantity
                                            }));

                decimal CurrentQuantity = Items.Sum(a => a.Quantity);
                decimal DestinationQuantity = ItemDestinationData.WarehouseItem.Sum(a => a.Quantity);
                decimal InvActual = DestinationQuantity * ItemDestinationData.AverageCost;



                decimal NewAverageCost = 0;

                decimal UnitCost = ItemOriginData.AverageCost;
                decimal AddQuantity = CurrentQuantity;
                var AverageCost = UnitCost * AddQuantity;
                NewAverageCost = (AverageCost + InvActual) / (CurrentQuantity + DestinationQuantity);
                


                ConvertProductClearanceVM vm = new ConvertProductClearanceVM
                {
                    TotalItems= CurrentQuantity,
                    NewAverageCost = NewAverageCost,
                    Lst_ConvertProductClearanceItems = Items
                };


                

                return PartialView("pvTBody", vm);
            }
            catch
            {

                return Json(0);
            }
        }
        #endregion
    }
}