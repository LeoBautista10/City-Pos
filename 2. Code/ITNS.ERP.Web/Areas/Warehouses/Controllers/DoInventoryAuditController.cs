using ITNS.ERP.Controllers;
using ITNS.ERP.Data.Extensions;
using ITNS.ERP.Data.Extensions.Catalog;
using ITNS.ERP.Data.Infrastructure;
using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Localization;
using ITNS.ERP.Model;
using ITNS.ERP.Services;
using ITNS.ERP.Web.Helpers;
using ITNS.ERP.Web.Helpers.MappingEntitiesToVM;
using ITNS.ERP.Web.ViewModels;
using ITNS.ERP.Web.ViewModels.Admin.CI;
using ITNS.ERP.Web.ViewModels.Catalog;
using ITNS.ERP.Web.ViewModels.Warehouses.Inventory;
using ITNSPDF;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Transactions;
using System.Web;
using System.Web.Mvc;

namespace ITNS.ERP.Web.Areas.Warehouses.Controllers
{
    public class DoInventoryAuditController : BaseController
    {
        #region Properties
        private readonly IEntityBaseRepository<Inventory> _InventoryRepository;
        private readonly IEntityBaseRepository<PreInventoryPorgram_Inventory> _PreInventoryPorgram_InventoryRepository;
        private readonly IEntityBaseRepository<InventoryItem> _InventoryItemRepository;
        private readonly IEntityBaseRepository<InventoryCount> _InventoryCountRepository;
        private readonly IEntityBaseRepository<Warehouse> _WarehouseRepository;
        private readonly IEntityBaseRepository<WarehouseItem> _WarehouseItemRepository;
        private readonly IEntityBaseRepository<Warehouse_LotItem> _Warehouse_LotItemRepository;
        private readonly IEntityBaseRepository<Warehouse_Historical> _Warehouse_HistoricalRepository;
        private readonly IEntityBaseRepository<Consolidated> _ConsolidatedRepository;
        private readonly IEntityBaseRepository<Adjust> _AdjustRepository;
        private readonly IEntityBaseRepository<Company> _CompanyRepository;
        private readonly IEntityBaseRepository<User> _UserRepository;
        private readonly IEntityBaseRepository<InventoryDifference> _InventoryDifferenceRepository;
        private readonly IEntityBaseRepository<InventorySellers> _InventorySellersRepository;
        private readonly IEntityBaseRepository<Missing> _MissingRepository;
        private readonly IEntityBaseRepository<InventoryWHS_Item> _InventoryWHS_ItemRepository;
        private readonly IEntityBaseRepository<Model.Article> _ItemsRepository;
        private readonly IEntityBaseRepository<InventoryFile> _InventoryFileRepository;
        private readonly IEntityBaseRepository<Warehouse_Lot> _Warehouse_LotRepository;
        private readonly IEntityBaseRepository<Article> _ArticleRepository;
        private readonly IEntityBaseRepository<InventoryDifferenceLog> _InventoryDifferenceLogRepository;
        private readonly PolicyService _IPolicyService;
        protected readonly IComboBox _IComboBox;
        #endregion 
        #region Constructor 
        public DoInventoryAuditController(
            IEntityBaseRepository<Inventory> InventoryRepository
            , IEntityBaseRepository<InventoryItem> InventoryItemRepository
            , IEntityBaseRepository<InventoryCount> InventoryCountRepository
            , IEntityBaseRepository<Warehouse> WarehouseRepository
            , IEntityBaseRepository<WarehouseItem> WarehouseItemRepository
            , IEntityBaseRepository<Warehouse_LotItem> Warehouse_LotItemRepository
            , IEntityBaseRepository<Warehouse_Historical> Warehouse_HistoricalRepository
            , IEntityBaseRepository<Consolidated> ConsolidatedRepository
            , IEntityBaseRepository<Adjust> AdjustRepository
            , IEntityBaseRepository<Company> CompanyRepository
            , IEntityBaseRepository<User> UserRepository
            , IEntityBaseRepository<InventoryDifference> InventoryDifferenceRepository
            , IEntityBaseRepository<InventorySellers> InventorySellersRepository
            , IEntityBaseRepository<Missing> MissingRepository
            , IEntityBaseRepository<InventoryWHS_Item> InventoryWHS_ItemRepository
            , IEntityBaseRepository<Model.Article> ItemsRepository
            , IEntityBaseRepository<PreInventoryPorgram_Inventory> PreInventoryPorgram_InventoryRepository
            , IEntityBaseRepository<InventoryFile> InventoryFileRepository
            , IEntityBaseRepository<Article> ArticleRepository
            , IEntityBaseRepository<Warehouse_Lot> Warehouse_LotRepository
            , IEntityBaseRepository<InventoryDifferenceLog> InventoryDifferenceLogRepository
            , PolicyService IPolicyService
            , IComboBox IComboBox
            , IUnitOfWork unitOfWork
            ) : base(unitOfWork)
        {
            _ArticleRepository = ArticleRepository;
            _Warehouse_LotRepository = Warehouse_LotRepository;
            _InventoryRepository = InventoryRepository;
            _PreInventoryPorgram_InventoryRepository = PreInventoryPorgram_InventoryRepository;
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
            _InventoryDifferenceRepository = InventoryDifferenceRepository;
            _UserRepository = UserRepository;
            _InventorySellersRepository = InventorySellersRepository;
            _MissingRepository = MissingRepository;
            _InventoryWHS_ItemRepository = InventoryWHS_ItemRepository;
            _ItemsRepository = ItemsRepository;
            _InventoryFileRepository = InventoryFileRepository;
            _InventoryDifferenceLogRepository = InventoryDifferenceLogRepository;


            _IComboBox = IComboBox;
        }
        #endregion

        #region actions

        // GET: Warehouses/DoInventoryAudit
        public ActionResult Index()
        {

            var DataCompany = _CompanyRepository.GetSingle(x => x.Id == CurrentCompanyId);
            ViewBag.RFC = DataCompany.RFC;
            ViewBag.Admin = false;
            if (User.IsInRole("POS_Auditor"))
            {
                ViewBag.TipoAudit = 1;
                ViewBag.Admin = true;
                ViewBag.Show = true;
            }
            if ((User.IsInRole("POS_Auditor") //&& User.IsInRole("Vendedor")
                ) || User.IsInRole("Admin") || User.IsInRole("POS_Admin"))
            {
                ViewBag.TipoAudit = 3;
                ViewBag.Admin = true;
                ViewBag.Show = true;
            }
            ICollection<InventoryIndexVM> Result = new List<InventoryIndexVM>();
            try
            {
                DateTime today = DateTime.Now;
                int daysSinceMonday = (int)today.DayOfWeek - (int)DayOfWeek.Monday;
                daysSinceMonday = daysSinceMonday < 0 ? daysSinceMonday + 7 : daysSinceMonday;

                DateTime startOfWeek = today.AddDays(-daysSinceMonday);
                DateTime endOfDay = DateTime.Now;

                var InvData = _InventoryRepository.FindBy(a => a.Created_Date >= startOfWeek
                                                              && a.Created_Date < DbFunctions.AddDays(endOfDay, 1));



                foreach (var item in InvData.Where(x => x.Sys_InventoryStatusId_FK != 6))
                {
                    if (User.IsInRole("POS_Auditor") || User.IsInRole("POS_Admin") || User.IsInRole("Admin"))
                    {
                        if (item.Sys_TypeInventoryId_FK == 4)
                            Result.Add(new InventoryIndexVM(item, CurrentUserId));
                    }
                }


            }
            catch (Exception ex)
            {

                throw;
            }

            ViewBag.AdminBtn = User.IsInRole("Admin") || User.IsInRole("POS_AuditorAdmin") || User.IsInRole("POS_Auditor_Exceso");

            ViewBag.Users = _IComboBox.GetUser(CurrentCompanyId);

            GetViewBags();
            return View(Result);


        }

        [HttpPost]
        public ActionResult Index(DateTime DateStart, DateTime DateEnd, int? Warehouse, int? Status,
                                   int? Zone, int? Division, int? State, int? City, int? Plaza)
        {
            var DataCompany = _CompanyRepository.GetSingle(x => x.Id == CurrentCompanyId);
            ViewBag.RFC = DataCompany.RFC;
            ViewBag.Admin = false;
            if (User.IsInRole("POS_Auditor"))
            {
                ViewBag.TipoAudit = 1;
                ViewBag.Admin = true;
                ViewBag.Show = true;
            }
            if (User.IsInRole("POS_Supervisor"))
            {
                ViewBag.TipoAudit = 2;
                ViewBag.Admin = true;
                ViewBag.Show = false;
            }
            if (User.IsInRole("POS_Vendedor"))
            {
                ViewBag.TipoAudit = 2;
                ViewBag.Show = false;
            }
            if ((User.IsInRole("POS_Auditor") //&& User.IsInRole("Vendedor")
                ) || User.IsInRole("Admin") || User.IsInRole("POS_Admin"))
            {
                ViewBag.TipoAudit = 3;
                ViewBag.Admin = true;
                ViewBag.Show = true;
            }
            ICollection<InventoryIndexVM> Result = new List<InventoryIndexVM>();
            try
            {


                var InvData = _InventoryRepository.GetInventories(DateStart, DateEnd, Warehouse, Status, Zone, Division, State, City, Plaza, 4);



                foreach (var item in InvData)
                {
                    if (User.IsInRole("POS_Auditor") || User.IsInRole("POS_Admin") || User.IsInRole("Admin"))
                    {
                        if (item.Sys_TypeInventoryId_FK == 4)
                            Result.Add(new InventoryIndexVM(item, CurrentUserId));
                    }
                    else if (User.IsInRole("Vendedor"))
                    {
                        if (item.Sys_TypeInventoryId_FK == 4 && item.Warehouse.Id == CurrentUserWarehouseId)
                            Result.Add(new InventoryIndexVM(item, CurrentUserId));
                    }
                    else if (User.IsInRole("Supervisor"))
                    {
                        if (item.Sys_TypeInventoryId_FK == 4 && item.Warehouse.Plaza.Id == CurrentUserPlazaId)
                            Result.Add(new InventoryIndexVM(item, CurrentUserId));
                    }
                }
            }
            catch (Exception)
            {

                throw;
            }

            ViewBag.AdminBtn = User.IsInRole("Admin") || User.IsInRole("POS_AuditorAdmin") || User.IsInRole("POS_Auditor_Exceso");
            GetViewBags();

            ViewBag.Users = _IComboBox.GetUser(CurrentCompanyId);

            return View(Result);


        }


        public ActionResult IndexB()
        {
            ViewBag.Admin = false;
            if (User.IsInRole("POS_Auditor"))
            {
                ViewBag.TipoAudit = 1;
                ViewBag.Admin = true;
                ViewBag.Show = true;
            }
            if (User.IsInRole("POS_Supervisor"))
            {
                ViewBag.TipoAudit = 2;
                ViewBag.Admin = true;
                ViewBag.Show = false;
            }
            if (User.IsInRole("POS_Vendedor"))
            {
                ViewBag.TipoAudit = 2;
                ViewBag.Show = false;
            }
            if ((User.IsInRole("POS_Auditor") //&& User.IsInRole("Vendedor")
                ) || User.IsInRole("Admin") || User.IsInRole("POS_Admin"))
            {
                ViewBag.TipoAudit = 3;
                ViewBag.Admin = true;
                ViewBag.Show = true;
            }
            ICollection<InventoryVM> Result = new List<InventoryVM>();
            try
            {
                DateTime DateStart = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1);

                DateTime DateEnd = DateTime.Now;

                var InvData = _InventoryRepository.FindBy(a => a.Created_Date >= DateStart
                               && a.Created_Date < DbFunctions.AddDays(DateEnd, 1));


                int? UserWarehouseId = null, UserPlazaId = null;
                if (User.IsInRole("POS_Vendedor"))
                {
                    UserWarehouseId = CurrentUserWarehouseId;
                }

                if (User.IsInRole("POS_Supervisor"))
                {
                    UserPlazaId = CurrentUserPlazaId;

                }



                var InvData2 = _InventoryRepository.GetInventories(DateStart, DateEnd, null, null, null, null, null, null, null, 5);



                foreach (var item in InvData2.Where(x => x.Sys_InventoryStatusId_FK != 6))
                {
                    Result.Add(new InventoryVM(item, CurrentUserId));
                }


            }
            catch (Exception ex)
            {

                throw;
            }

            GetViewBags();
            return View(Result);


        }
        [HttpPost]
        public ActionResult IndexB(DateTime DateStart, DateTime DateEnd, int? Warehouse, int? Status,
                                  int? Zone, int? Division, int? State, int? City, int? Plaza)
        {
            ViewBag.Admin = false;
            if (User.IsInRole("POS_Auditor"))
            {
                ViewBag.TipoAudit = 1;
                ViewBag.Admin = true;
                ViewBag.Show = true;
            }
            if (User.IsInRole("POS_Supervisor"))
            {
                ViewBag.TipoAudit = 2;
                ViewBag.Admin = true;
                ViewBag.Show = false;
            }
            if (User.IsInRole("POS_Vendedor"))
            {
                ViewBag.TipoAudit = 2;
                ViewBag.Show = false;
            }
            if ((User.IsInRole("POS_Auditor") //&& User.IsInRole("Vendedor")
                ) || User.IsInRole("Admin") || User.IsInRole("POS_Admin"))
            {
                ViewBag.TipoAudit = 3;
                ViewBag.Admin = true;
                ViewBag.Show = true;
            }
            ICollection<InventoryVM> Result = new List<InventoryVM>();
            try
            {


                var InvData = _InventoryRepository.GetInventories(DateStart, DateEnd, Warehouse, Status, Zone, Division, State, City, Plaza, 5);

                foreach (var item in InvData)
                {
                    Result.Add(new InventoryVM(item, CurrentUserId));
                }
            }
            catch (Exception)
            {


            }

            GetViewBags();
            return View(Result);


        }

        public ActionResult Articles(int Id, int TabNumber = 1)
        {
            var DataCompany = _CompanyRepository.GetSingle(x => x.Id == CurrentCompanyId);
            ViewBag.RFC = DataCompany.RFC;
            ViewBag.Admin = false;
            if (User.IsInRole("POS_Auditor"))
            {
                ViewBag.TipoAudit = 1;
                ViewBag.Admin = true;
                ViewBag.Title = Resource.BranchAudit;
            }
            else if (User.IsInRole("POS_Supervisor"))
            {
                ViewBag.TipoAudit = 2;
                ViewBag.Admin = true;
                ViewBag.Title = Resource.PreInventory;
            }
            else if (User.IsInRole("POS_Vendedor"))
            {
                ViewBag.TipoAudit = 2;
                ViewBag.Title = Resource.PreInventory;
            }
            else if (User.IsInRole("POS_Admin") || User.IsInRole("Admin"))
            {
                ViewBag.TipoAudit = 3;
                ViewBag.Admin = true;
                ViewBag.Title = Resource.BranchAudit;
            }

            InventoryVM Result = new InventoryVM();
            try
            {
                var inventory = _InventoryRepository
                    .GetSingle(a => a.Id == Id && a.Warehouse.Cat_CompanyId_FK == CurrentCompanyId);

                if (inventory != null)
                {
                    ViewBag.Title = "Lista Artículos";
                    ViewBag.InventoryId = inventory.Id;
                    ViewBag.Count = inventory.Sys_InventoryStatusId_FK;
                    ViewBag.InventoryWithShelf = _CompanyRepository
                        .GetSingle(a => a.Id == CurrentCompanyId)
                        .CompanySystemAlteration
                        .InventoryWithShelf;

                    // Construir InventoryVM a partir de la entidad Inventory
                    Result = new InventoryVM(inventory, CurrentUserId);
                    Result.TabNumber = TabNumber;



                }
                ViewBag.StatusId = Result.StatusId;
                string Log = ViewBag.CompanyRFC + " ; " + ViewBag.FullUserName + " ; " + CurrentUserId + " ; " + DateTime.Now
                    + "; Busqueda ; Catalogo DoInventory;";
                Utilities.SaveLogger(Log, CurrentPathFiles + "/" + CurrentCompanyId + "/Bitacora/");
            }
            catch (Exception e)
            {
                return RedirectToAction("Index");
                //ModelState.AddModelError("", Resource.AnUnexpectedError);
            }
            ViewBag.RFC = DataCompany.RFC;
            return View(Result);
        }

        public ActionResult Edit(InventoryVM vm)
        {
            var DataCompany = _CompanyRepository.GetSingle(x => x.Id == CurrentCompanyId);
            ViewBag.RFC = DataCompany.RFC;
            var SUMS = vm.LstInventorySellerVM.Sum(x => x.Percentage);

            if (SUMS < 100)
            {
                ModelState.AddModelError("", Resource.Percentage);
            }

            try
            {
                if (ModelState.IsValid)
                {
                    var UpdateSeller = _InventoryRepository.GetSingle(x => x.Id == vm.Id);
                    if (UpdateSeller == null)
                        return RedirectToAction("Index");

                    foreach (var item in vm.LstInventorySellerVM.Where(X => X.UserdId != 0))
                    {
                        var inventorySeller = UpdateSeller.InventorySellers.FirstOrDefault(s => s.UserId_Fk == item.UserdId && s.InventoryId_Fk == item.InventoryId);
                        inventorySeller.Percentage = item.Percentage;
                        inventorySeller.Quantity = item.Quantity;
                        _unitOfWork.Commit();
                    }

                    UpdateSeller.Sys_InventoryStatusId_FK = 9; // Se pasa a subir archivo 
                    _InventoryRepository.Edit(UpdateSeller);
                    _unitOfWork.Commit();


                    return RedirectToAction("Index");
                }
                else
                {

                    return RedirectToAction("Articles", new { Id = vm.Id, TabNumber = 4 });
                }
            }
            catch (Exception)
            {
                ModelState.AddModelError("", Resource.AnUnexpectedError);

                return RedirectToAction("Articles", new { Id = vm.Id, TabNumber = 4 });
            }
        }

        public ActionResult ControlDesk(int Id, int DayCode = 9)
        {
            ViewBag.Day = DayCode;
            var DataCompany = _CompanyRepository.GetSingle(x => x.Id == CurrentCompanyId);
            ViewBag.RFC = DataCompany.RFC;
            InventoryVM vm = new InventoryVM();

            var Inventory = _InventoryRepository.GetSingle(a => a.Id == Id && a.Warehouse.Cat_CompanyId_FK == CurrentCompanyId);

            if (Inventory == null)
                return RedirectToAction("Index");
            vm = new InventoryVM(Inventory, CurrentUserId, true);



            GetViewBags();
            ViewBag.Title = string.Format("{0} {1} {2}", Resource.Count, Inventory.TypeInventory.Name, Inventory.Warehouse.Name);
            ViewBag.Action = "ControlDesk";
            ViewBag.TypeInvntory = Inventory.Sys_TypeInventoryId_FK;
            ViewBag.InventoryId = Inventory.Id;
            ViewBag.StatusId = Inventory.Sys_InventoryStatusId_FK;
            ViewBag.Article = _IComboBox.GetArticleIsSerailized(CurrentCompanyId, true, true);
            return View(vm);
        }

        public ActionResult Reconcile(int Id)
        {
            var DataCompany = _CompanyRepository.GetSingle(x => x.Id == CurrentCompanyId);
            ViewBag.RFC = DataCompany.RFC;
            ViewBag.Admin = false;
            if (User.IsInRole("POS_Auditor"))
            {
                ViewBag.TipoAudit = 1;
                ViewBag.Admin = true;
                ViewBag.Title = Resource.BranchAudit;
            }
            else if (User.IsInRole("POS_Supervisor"))
            {
                ViewBag.TipoAudit = 2;
                ViewBag.Admin = true;
                ViewBag.Title = Resource.PreInventory;
            }
            else if (User.IsInRole("POS_Vendedor"))
            {
                ViewBag.TipoAudit = 2;
                ViewBag.Title = Resource.PreInventory;
            }
            else if (User.IsInRole("POS_Admin") || User.IsInRole("Admin"))
            {
                ViewBag.TipoAudit = 3;
                ViewBag.Admin = true;
                ViewBag.Title = Resource.BranchAudit;
            }

            InventoryVM Result = new InventoryVM();
            try
            {
                var inventory = _InventoryRepository
                    .GetSingle(a => a.Id == Id && a.Warehouse.Cat_CompanyId_FK == CurrentCompanyId);

                if (inventory != null)
                {
                    ViewBag.Title = "Lista Artículos";
                    ViewBag.InventoryId = inventory.Id;
                    ViewBag.Count = inventory.Sys_InventoryStatusId_FK;
                    ViewBag.InventoryWithShelf = _CompanyRepository
                        .GetSingle(a => a.Id == CurrentCompanyId)
                        .CompanySystemAlteration
                        .InventoryWithShelf;

                    // Construir InventoryVM a partir de la entidad Inventory
                    Result = new InventoryVM(inventory, CurrentUserId);




                }
                ViewBag.StatusId = Result.StatusId;
                string Log = ViewBag.CompanyRFC + " ; " + ViewBag.FullUserName + " ; " + CurrentUserId + " ; " + DateTime.Now
                    + "; Busqueda ; Catalogo DoInventory;";
                Utilities.SaveLogger(Log, CurrentPathFiles + "/" + CurrentCompanyId + "/Bitacora/");
            }
            catch
            {
                ModelState.AddModelError("", Resource.AnUnexpectedError);
            }
            return View(Result);
        }

        /// <summary>
        /// Concilicion save 
        /// </summary>
        /// <param name="Id">InventoryAuditId</param>
        /// <returns>bool</returns>
        public ActionResult recoSave(int Id)
        {

            try
            {

                var Inventory = _InventoryRepository.GetSingle(a => a.Id == Id && a.Sys_InventoryStatusId_FK == 5);

                if (Inventory == null)
                    return Json(0);

                Inventory.Modified_User = CurrentUserId;
                Inventory.Modified_Date = DateTime.Now;
                Inventory.Sys_InventoryStatusId_FK = 10; // sinfica que ya se concilio 

                var Result = new InventoryVM(Inventory, CurrentUserId);

                var ListArt = Result.LstInventoryArticleVM.Where(a => a.CurrentQuantity != a.Count && a.SeriesFoundInAnotherWarehouse != true).ToList();
                var WarehouseItemId = ListArt.Where(w => w.WarehouseItemId != null).Select(s => s.WarehouseItemId.Value).ToList();
                var WarehouseItemList = _WarehouseItemRepository.FindBy(a => WarehouseItemId.Contains(a.Id)).ToList();
                var Warehouse_LotItem_Id = ListArt.Where(w => w.Warehouse_LotItem_Id != null).Select(s => s.Warehouse_LotItem_Id.Value).ToList();
                var Warehouse_LotItem_IdList = _Warehouse_LotItemRepository.GetAll().Where(a => Warehouse_LotItem_Id.Contains(a.Id)).ToList();


                List<Adjust> Ajust = new List<Adjust>();
                using (TransactionScope scope = new TransactionScope(TransactionScopeOption.RequiresNew, new TimeSpan(1, 0, 0)))
                {





                    int Folio = _AdjustRepository.NextFolio(_CompanyRepository, CurrentCompanyId);
                    int NextLot = _Warehouse_LotRepository.NextLot(CurrentCompanyId);
                    int NextLotItem = _Warehouse_LotItemRepository.NextFolio();



                    var Adjust = new List<Adjust>();
                    var Warehouse_Historical = new List<Warehouse_Historical>();

                    var ArticleId = ListArt.Select(s => s.ArticleId).ToList();
                    var ArticleList = _ArticleRepository.FindBy(a => ArticleId.Contains(a.Id))
                                                                  .ToList();
                    var InventoryCountList = _InventoryCountRepository.FindBy(w => w.Inv_InventoryId_FK == Id)
                                                                                       .ToList();

                    foreach (var item in ListArt)
                    {
                        var count = item.CurrentQuantity - (item.Count == null ? 0 : item.Count);
                        if (count == 0)
                            continue;


                        var LotItem = _Warehouse_LotItemRepository.GetSingle(a => a.Folio == item.LotItemFolio, a => a.Warehouse_Lot.WarehouseItem.Article);

                        var Inv_Count = InventoryCountList.Where(s =>
                        s.WHS_WarehouseItemId_FK == item.WarehouseItemId
                        && (s.WHS_WarehouseLotItemId_FK == item.Warehouse_LotItem_Id || s.WHS_WarehouseLotItemId_FK == LotItem?.Id)).FirstOrDefault();


                        if (count < 0)
                        {
                            try
                            {
                                Warehouse_Lot Lot = new Warehouse_Lot();
                                List<CI_InventoryVM> lst_dataCI = new List<CI_InventoryVM>();
                                Model.Article Article = ArticleList.Single(a => a.Id == item.ArticleId);
                                lst_dataCI.Add(new CI_InventoryVM()
                                {
                                    Index = 1,
                                    Article = Article,
                                    Lot = NextLot,
                                    Quantity = Convert.ToDecimal(count * -1),
                                    UnitCost = item.UnitPrice,
                                    Shelf = "A1",
                                    ExpirationDate = null,
                                    NoSerie = item.Serie,

                                });
                                foreach (var item_CI in lst_dataCI.AsParallel())
                                {
                                    if (item.WarehouseItemId != null && item.Warehouse_LotItem_Id == null)
                                    {
                                        #region WarehouseItem  
                                        var WarehouseItem = WarehouseItemList.Where(a => a.Id == item.WarehouseItemId.Value).FirstOrDefault();
                                        var aftherQuantity = WarehouseItem.Quantity;
                                        var NewQuantity = WarehouseItem.Quantity + item_CI.Quantity;
                                        WarehouseItem.ChangeQuantityWarehouseItem(NewQuantity, CurrentUserId);
                                        #endregion

                                        #region Lot an LotItem

                                        Lot = new Warehouse_Lot()
                                        {
                                            WHS_WarehouseItemId_FK = WarehouseItem.Id
                                            ,
                                            Lot = item_CI.Lot
                                            ,
                                            TemporaryImport = false
                                            ,
                                            UnitCost = item_CI.UnitCost
                                            ,
                                            IntegratedCost = true
                                            ,
                                            Created_User = CurrentUserId
                                            ,
                                            Created_Date = DateTime.Now
                                        };

                                        Warehouse_LotItem NewLotItem = new Warehouse_LotItem()
                                        {
                                            Folio = NextLotItem
                                            ,
                                            Quantity = item_CI.Quantity
                                            ,
                                            CurrentQuantity = item_CI.Quantity
                                            ,
                                            ExpireDate = item_CI.ExpirationDate
                                            ,
                                            Shelf = item_CI.Shelf
                                            ,
                                            Finished = false
                                            ,
                                            Created_User = CurrentUserId
                                            ,
                                            Created_Date = DateTime.Now,
                                            NoSerie = item_CI.NoSerie,
                                        };
                                        Lot.WHS_WarehouseItemId_FK = WarehouseItem.Id;
                                        Lot.Warehouse_LotItem.Add(NewLotItem);

                                        #endregion

                                        #region AverageCost

                                        decimal CurrentAverageCost = item_CI.Article.AverageCost;

                                        decimal AllCurrentQuantity = WarehouseItem.Quantity;

                                        decimal RealAllCurrentQuantity = AllCurrentQuantity - item_CI.Quantity;
                                        decimal CurrentCallAverageCost = item_CI.Article.AverageCost * RealAllCurrentQuantity;

                                        var AverageCost = item_CI.UnitCost * item_CI.Quantity;

                                        decimal NewAverageCost = (AverageCost + CurrentCallAverageCost) / (RealAllCurrentQuantity + item_CI.Quantity);

                                        item_CI.Article.AverageCost = NewAverageCost;
                                        item_CI.Article.Modified_User = CurrentUserId;
                                        item_CI.Article.Modified_Date = DateTime.Now;
                                        #endregion

                                        #region Historical 
                                        Adjust NewAdjust = new Adjust();
                                        NewAdjust.AddAdjust(Folio, Lot.Warehouse_LotItem.FirstOrDefault(), true, item.UnitPrice, Convert.ToDecimal(count * -1), CurrentCompanyId, CurrentUserId);
                                        NewAdjust.Inv_InventoryCountId_Fk = Inv_Count.Id;
                                        Lot.Warehouse_LotItem.FirstOrDefault().Adjust.Add(NewAdjust);
                                        WarehouseItem.Warehouse_Lot.Add(Lot);
                                        var GeneralQuantity = WarehouseItem.Quantity - item_CI.Quantity;
                                        Warehouse_Historical NewHistorical = new Warehouse_Historical();
                                        NewHistorical.AddWarehouseHistorical(NewLotItem, 4, NewAdjust.Id, aftherQuantity, item_CI.Quantity, true, CurrentUserId, NewAdjust.Folio, GeneralQuantity, CurrentAverageCost, item_CI.Article.AverageCost);
                                        NewHistorical.Created_Date = DateTime.Now;
                                        Lot.Warehouse_LotItem.FirstOrDefault().Warehouse_Historical.Add(NewHistorical);
                                        Folio++;
                                        #endregion
                                    }
                                    else if (item.Warehouse_LotItem_Id != null)
                                    {
                                        var WarehouseLotItem = Warehouse_LotItem_IdList.Single(a => a.Id == item.Warehouse_LotItem_Id.Value);

                                        #region WarehouseItem 
                                        var WarehouseItem = WarehouseLotItem.Warehouse_Lot.WarehouseItem;
                                        var aftherQuantity = WarehouseItem.Quantity;
                                        var NewQuantity = WarehouseItem.Quantity + item_CI.Quantity;
                                        WarehouseItem.ChangeQuantityWarehouseItem(NewQuantity, CurrentUserId);
                                        #endregion

                                        #region Lot an LotItem
                                        WarehouseLotItem.CurrentQuantity = item_CI.Quantity;
                                        WarehouseLotItem.Finished = false;
                                        #endregion

                                        #region AverageCost

                                        decimal CurrentAverageCostLI = item_CI.Article.AverageCost;

                                        decimal AllCurrentQuantityLI = WarehouseItem.Quantity;


                                        decimal RealAllCurrentQuantityLI = AllCurrentQuantityLI - item_CI.Quantity;
                                        decimal CurrentCallAverageCostLI = item_CI.Article.AverageCost * RealAllCurrentQuantityLI;

                                        var AverageCostLI = item_CI.UnitCost * item_CI.Quantity;

                                        decimal NewAverageCostLI = (AverageCostLI + CurrentCallAverageCostLI) / (RealAllCurrentQuantityLI + item_CI.Quantity);

                                        item_CI.Article.AverageCost = NewAverageCostLI;
                                        item_CI.Article.Modified_User = CurrentUserId;
                                        item_CI.Article.Modified_Date = DateTime.Now;

                                        #endregion

                                        #region Historical  
                                        Adjust NewAdjust = new Adjust();
                                        NewAdjust.AddAdjust(Folio, Lot.Warehouse_LotItem.FirstOrDefault(), true, item.UnitPrice, Convert.ToDecimal(count * -1), CurrentCompanyId, CurrentUserId);
                                        NewAdjust.Inv_InventoryCountId_Fk = Inv_Count.Id;
                                        WarehouseLotItem.Adjust.Add(NewAdjust);

                                        var GeneralQuantityLI = WarehouseItem.Quantity - item_CI.Quantity;
                                        Warehouse_Historical NewHistoricalLI = new Warehouse_Historical();
                                        NewHistoricalLI.AddWarehouseHistorical(WarehouseLotItem, 4, NewAdjust.Id, aftherQuantity, item_CI.Quantity, true, CurrentUserId, 0, GeneralQuantityLI, CurrentAverageCostLI, item_CI.Article.AverageCost);
                                        NewHistoricalLI.Created_Date = DateTime.Now;
                                        WarehouseLotItem.Warehouse_Historical.Add(NewHistoricalLI);
                                        Folio++;

                                        #endregion
                                    }
                                }
                                NextLot++;
                                NextLotItem++;
                            }
                            catch (Exception e)
                            {

                            }
                        }
                        else
                        {
                            bool Sum = false;
                            decimal Movement = Convert.ToDecimal(count);
                            decimal RemainingMovement = 0;

                            if (item.WarehouseItemId != null && item.Warehouse_LotItem_Id == null)
                            {
                                //var WarehouseItem = _WarehouseItemRepository.GetSingle(s => s.Id == item.WarehouseItemId.Value, i => i.Warehouse_Lot.Select(s => s.Warehouse_LotItem));
                                var WarehouseItem = WarehouseItemList.Where(s => s.Id == item.WarehouseItemId.Value).FirstOrDefault();
                                if (WarehouseItem.Warehouse_Lot.Where(w => w.Warehouse_LotItem.Any(a => a.Finished == false)).Count() != 0)
                                {
                                    decimal remainingToDiscount = Convert.ToDecimal(count);

                                    foreach (var Lot in WarehouseItem.Warehouse_Lot
                                        .Where(w => w.Warehouse_LotItem.Any(a => a.Finished == false)))
                                    {
                                        if (remainingToDiscount <= 0)
                                            break;

                                        var LotAdjust = Lot.Warehouse_LotItem.FirstOrDefault();
                                        var afterCurrent = LotAdjust.CurrentQuantity;

                                        decimal currentMovement = Math.Min(LotAdjust.CurrentQuantity, remainingToDiscount);
                                        decimal newCurrentQuantity = LotAdjust.CurrentQuantity - currentMovement;

                                        // Ajuste
                                        Adjust NewAdjust = new Adjust();
                                        NewAdjust.AddAdjust(
                                            Folio,
                                            LotAdjust,
                                            true,
                                            WarehouseItem.Article.AverageCost,
                                            newCurrentQuantity,
                                            CurrentCompanyId,
                                            CurrentUserId
                                        );
                                        NewAdjust.Inv_InventoryCountId_Fk = Inv_Count.Id;
                                        Adjust.Add(NewAdjust);

                                        // Histórico
                                        Warehouse_Historical NewHistorical = new Warehouse_Historical();
                                        NewHistorical.AddWarehouseHistorical(
                                            LotAdjust,
                                            4,
                                            NewAdjust.Id,
                                            afterCurrent,
                                            currentMovement,
                                            false,
                                            CurrentUserId,
                                            NewAdjust.Folio,
                                            WarehouseItem.Quantity,
                                            WarehouseItem.Article.AverageCost,
                                            WarehouseItem.Article.AverageCost
                                        );
                                        Warehouse_Historical.Add(NewHistorical);

                                        // Actualizar cantidades
                                        WarehouseItem.ChangeQuantityWarehouseItem(
                                            WarehouseItem.Quantity - currentMovement,
                                            CurrentUserId
                                        );

                                        LotAdjust.UpdateWarehouseLotItemValue(newCurrentQuantity, CurrentUserId);

                                        remainingToDiscount -= currentMovement;
                                        Folio++;
                                    }

                                }
                            }
                            else if (item.Warehouse_LotItem_Id != null)
                            {
                                var LotAdjust = Warehouse_LotItem_IdList
                                    .Single(s => s.Id == item.Warehouse_LotItem_Id.Value);

                                var WarehouseItem = LotAdjust.Warehouse_Lot.WarehouseItem;

                                decimal remainingToDiscount = Convert.ToDecimal(count);

                                decimal currentMovement = Math.Min(LotAdjust.CurrentQuantity, remainingToDiscount);
                                decimal afterCurrent = LotAdjust.CurrentQuantity;
                                decimal newCurrentQuantity = LotAdjust.CurrentQuantity - currentMovement;
                                decimal averageCost = WarehouseItem.Article.AverageCost;

                                Adjust NewAdjust = new Adjust();
                                NewAdjust.AddAdjust(
                                    Folio,
                                    LotAdjust,
                                    true,
                                    averageCost,
                                    newCurrentQuantity,
                                    CurrentCompanyId,
                                    CurrentUserId
                                );
                                NewAdjust.Inv_InventoryCountId_Fk = Inv_Count.Id;
                                Adjust.Add(NewAdjust);

                                Warehouse_Historical NewHistorical = new Warehouse_Historical();
                                NewHistorical.AddWarehouseHistorical(
                                    LotAdjust,
                                    4,
                                    NewAdjust.Id,
                                    afterCurrent,
                                    currentMovement,
                                    false,
                                    CurrentUserId,
                                    NewAdjust.Folio,
                                    WarehouseItem.Quantity,
                                    averageCost,
                                    averageCost
                                );
                                Warehouse_Historical.Add(NewHistorical);

                                WarehouseItem.ChangeQuantityWarehouseItem(
                                    WarehouseItem.Quantity - currentMovement,
                                    CurrentUserId
                                );

                                LotAdjust.UpdateWarehouseLotItemValue(newCurrentQuantity, CurrentUserId);

                                Folio++;
                            }

                        }
                    }
                    _AdjustRepository.AddRange(Adjust);
                    _Warehouse_HistoricalRepository.AddRange(Warehouse_Historical);
                    _InventoryRepository.Edit(Inventory);
                    _unitOfWork.Commit();

                    Ajust = _InventoryCountRepository.FindBy(w => w.Inv_InventoryId_FK == Id)
                                                     .SelectMany(s => s.Adjust)
                                                     .ToList();

                    var Warehouse_Historicallist = _Warehouse_HistoricalRepository.FindBy(w => w.Sys_HistoricalTypeMovementId_FK == 4 && w.OperationId == 0);
                    foreach (var a in Warehouse_Historicallist)
                    {
                        if (Ajust.Any(w => w.Folio == a.Folio))
                        {
                            var ad = Ajust.Where(w => w.Folio == a.Folio).FirstOrDefault();
                            a.OperationId = ad.Id;
                        }
                    }
                    _unitOfWork.Commit();
                    scope.Complete();
                }
                //foreach (var ad in Ajust)
                //{ 
                //    int ERPOperation = 320;
                //    _IPolicyService.CreatePolicy(ERPOperation, ad.Id, CurrentCompanyId);
                //}

                return Json(1);

            }
            catch (Exception e)
            {
                return Json(0);
            }




        }

        public ActionResult Resume(int Id)
        {
            var DataCompany = _CompanyRepository.GetSingle(x => x.Id == CurrentCompanyId);
            ViewBag.RFC = DataCompany.RFC;
            InventoryVM Result = new InventoryVM();

            var inventory = _InventoryRepository
                .GetSingle(a => a.Id == Id && a.Warehouse.Cat_CompanyId_FK == CurrentCompanyId);

            if (inventory != null)
            {
                ViewBag.Title = "Lista Artículos";
                ViewBag.InventoryId = inventory.Id;
                ViewBag.Count = inventory.Sys_InventoryStatusId_FK;
                ViewBag.InventoryWithShelf = _CompanyRepository
                    .GetSingle(a => a.Id == CurrentCompanyId)
                    .CompanySystemAlteration
                    .InventoryWithShelf;

                // Construir InventoryVM a partir de la entidad Inventory
                Result = new InventoryVM(inventory, CurrentUserId);




            }
            ViewBag.StatusId = Result.StatusId;
            string Log = ViewBag.CompanyRFC + " ; " + ViewBag.FullUserName + " ; " + CurrentUserId + " ; " + DateTime.Now
                + "; Busqueda ; Catalogo DoInventory;";
            Utilities.SaveLogger(Log, CurrentPathFiles + "/" + CurrentCompanyId + "/Bitacora/");

            return View("pvResumeConteo", Result);
        }

        public ActionResult DeleteImage(int Id)
        {
            try
            {
                var DataImage = _InventoryFileRepository.GetSingle(a => a.Id == Id);

                if (DataImage == null)
                    return Json(0);

                string pathString = Path.Combine(CurrentPathFiles, CurrentCompanyId.ToString(), "InventoryAudit", DataImage.InventoryId_FK.ToString());
                string fullPath = Path.Combine(pathString, DataImage.Name);

                if (!System.IO.File.Exists(fullPath))
                    return Content(Resource.NotFound);

                System.IO.File.Delete(fullPath);

                _InventoryFileRepository.Delete(DataImage);
                _unitOfWork.Commit();
                return Json(1);

            }
            catch
            {

                return Json(0);
            }

        }


        public ActionResult DeleteSeller(int Id)
        {


            InventoryVM Model = new InventoryVM();

            try
            {
                var updateBrandRepository = _InventoryRepository.GetSingle(a => a.Id == Id && a.Warehouse.Cat_CompanyId_FK == CurrentCompanyId);
                if (updateBrandRepository == null)
                    return RedirectToAction("Index");

                Model = new InventoryVM(updateBrandRepository, CurrentUserId);
            }
            catch
            {

                return RedirectToAction("Index");
            }


            ViewBag.Title = Resource.Delete + " " + Resource.User + ": " + Model.FolioS;
            ViewBag.Action = "DeleteSeller";

            //ViewBag.ActionMenuUrl = "/Catalog/Brand/Index";
            //ViewBag.ActionMenuOperation = "Edit";

            ViewBag.Users = _IComboBox.GetUser(CurrentCompanyId);
            return View("DeleteSeller", Model);
        }


        [HttpPost]
        public ActionResult DeleteSeller(InventoryVM vm)
        {


            InventoryVM Model = new InventoryVM();

            try
            {
                var updateBrandRepository = _InventoryRepository.GetSingle(a => a.Id == vm.Id && a.Warehouse.Cat_CompanyId_FK == CurrentCompanyId);
                if (updateBrandRepository == null)
                    return RedirectToAction("Index");

                _InventorySellersRepository.DeleteWhere(a => a.InventoryId_Fk == vm.Id);

                foreach (var item in vm.UserInCharge)
                {
                    var newSeller = new InventorySellers
                    {
                        InventoryId_Fk = vm.Id,
                        UserId_Fk = item
                    };

                    _InventorySellersRepository.Add(newSeller);
                }

                _unitOfWork.Commit();
                return RedirectToAction("Index");

            }
            catch
            {

                ModelState.AddModelError("", Resource.AnUnexpectedError);
            }


            ViewBag.Title = Resource.Delete + " " + Resource.User + ": " + Model.FolioS;
            ViewBag.Action = "DeleteSeller";

            //ViewBag.ActionMenuUrl = "/Catalog/Brand/Index";
            //ViewBag.ActionMenuOperation = "Edit";

            ViewBag.Users = _IComboBox.GetUser(CurrentCompanyId);
            return View("DeleteSeller", Model);
        }


        #region RH

        public ActionResult IndexRH()
        {
            ViewBag.Admin = false;

            if ((User.IsInRole("POS_Auditor") //&& User.IsInRole("Vendedor")
                ) || User.IsInRole("Admin") || User.IsInRole("POS_Admin") || User.IsInRole("POS_RH"))
            {
                ViewBag.TipoAudit = 3;
                ViewBag.Admin = true;
                ViewBag.Show = true;
            }
            ICollection<InventoryIndexVM> Result = new List<InventoryIndexVM>();
            try
            {
                DateTime DateStart = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1);


                DateTime DateEnd = DateTime.Now;

                DateTime today = DateTime.Now;
                int daysSinceMonday = (int)today.DayOfWeek - (int)DayOfWeek.Monday;
                daysSinceMonday = daysSinceMonday < 0 ? daysSinceMonday + 7 : daysSinceMonday;

                DateTime startOfWeek = today.AddDays(-daysSinceMonday);
                DateTime endOfDay = DateTime.Now;

                var InvData = _InventoryRepository.FindBy(a => a.Created_Date >= startOfWeek
                                                              && a.Created_Date < DbFunctions.AddDays(endOfDay, 1));


                foreach (var item in InvData.Where(x => x.Sys_InventoryStatusId_FK == 10))
                {
                    if (User.IsInRole("POS_Auditor") || User.IsInRole("POS_Admin") || User.IsInRole("Admin") || User.IsInRole("POS_RH"))
                    {
                        if (item.Sys_TypeInventoryId_FK == 4)
                            Result.Add(new InventoryIndexVM(item, CurrentUserId));
                    }
                }


            }
            catch (Exception ex)
            {

                throw;
            }
            ViewBag.ActionMenuUrl = "/Warehouses/DoInventoryAudit/IndexRH";
            ViewBag.ActionMenuOperation = "Detail";
            GetViewBags();
            return View(Result);


        }




        [HttpPost]
        public ActionResult IndexRH(DateTime DateStart, DateTime DateEnd, int? Warehouse, int? Status,
                                  int? Zone, int? Division, int? State, int? City, int? Plaza)
        {
            ViewBag.Admin = false;
            if ((User.IsInRole("POS_Auditor") //&& User.IsInRole("Vendedor")
                ) || User.IsInRole("Admin") || User.IsInRole("POS_Admin") || User.IsInRole("POS_RH"))
            {
                ViewBag.TipoAudit = 3;
                ViewBag.Admin = true;
                ViewBag.Show = true;
            }
            ICollection<InventoryIndexVM> Result = new List<InventoryIndexVM>();
            try
            {


                var InvData = _InventoryRepository.GetInventories(DateStart, DateEnd, Warehouse, 10, Zone, Division, State, City, Plaza, 4);




                foreach (var item in InvData.Where(x => x.Sys_InventoryStatusId_FK == 10))
                {
                    if (User.IsInRole("POS_Auditor") || User.IsInRole("POS_Admin") || User.IsInRole("Admin") || User.IsInRole("POS_RH"))
                    {
                        if (item.Sys_TypeInventoryId_FK == 4)
                            Result.Add(new InventoryIndexVM(item, CurrentUserId));
                    }
                }
            }
            catch (Exception)
            {

                throw;
            }
            ViewBag.ActionMenuUrl = "/Warehouses/DoInventoryAudit/IndexRH";
            ViewBag.ActionMenuOperation = "Detail";
            GetViewBags();
            return View(Result);


        }


        #endregion


        [Authorize(Roles = "Admin")]
        public ActionResult AdjustAfterClose(int Id)
        {

            InventoryVM Result = new InventoryVM();
            try
            {
                var inventory = _InventoryRepository.GetSingle(a => a.Id == Id &&
                                                                    a.Sys_InventoryStatusId_FK == 10 &&
                                                                    a.Warehouse.Cat_CompanyId_FK == CurrentCompanyId);
                if (inventory == null)
                    return RedirectToAction("Index");


                ViewBag.Title = "Lista Artículos";
                ViewBag.InventoryId = inventory.Id;
                ViewBag.Count = inventory.Sys_InventoryStatusId_FK;
                ViewBag.InventoryWithShelf = _CompanyRepository.GetSingle(a => a.Id == CurrentCompanyId)
                                                                .CompanySystemAlteration
                                                                .InventoryWithShelf;

                // Construir InventoryVM a partir de la entidad Inventory
                Result = new InventoryVM(inventory, CurrentUserId)
                {
                    TabNumber = 1
                };


                ViewBag.Admin = true;
                ViewBag.Title = Resource.BranchAudit;

                ViewBag.StatusId = Result.StatusId;
                string Log = ViewBag.CompanyRFC + " ; " + ViewBag.FullUserName + " ; " + CurrentUserId + " ; " + DateTime.Now
                    + "; Busqueda ; Catalogo DoInventory;";
                Utilities.SaveLogger(Log, CurrentPathFiles + "/" + CurrentCompanyId + "/Bitacora/");
            }
            catch
            {
                ModelState.AddModelError("", Resource.AnUnexpectedError);
            }
            ViewBag.Action = "AdjustAfterClose";
            return View("Articles", Result);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public ActionResult AdjustAfterClose(InventoryVM vm)
        {
            if (vm.LstInventoryDifferenceVM == null || vm.LstInventoryDifferenceVM.Count == 0)
                goto _return;

            try
            {
                var inventory = _InventoryRepository.GetSingle(a => a.Id == vm.Id &&
                                                        a.Sys_InventoryStatusId_FK == 10 &&
                                                        a.Warehouse.Cat_CompanyId_FK == CurrentCompanyId);

                if (inventory == null)
                    ModelState.AddModelError("", Resource.AnUnexpectedError);



                var Adjusted = vm.LstInventoryDifferenceVM.Where(a => a.Adjuted).ToList();
                if (Adjusted.Count() == 0)
                    return RedirectToAction("Index");

                foreach (var item in Adjusted)
                {
                    // _InventoryDifferenceRepository.GetSingle(a=>a.Id==item.Id &&)

                }

            }
            catch (Exception)
            {


            }

        _return:
            ViewBag.Action = "AdjustAfterClose";
            return View("Articles", vm);
        }

        public ActionResult GetExcelAudit(DateTime DateStart, DateTime DateEnd, int? Warehouse, int? Status,
                                   int? Zone, int? Division, int? State, int? City, int? Plaza)
        {


            ICollection<InventoryIndexVM> Result = new List<InventoryIndexVM>();
            try
            {
                DataTable DT = new DataTable();

                DT.Columns.Add(Resource.Folio, typeof(string));
                DT.Columns.Add(Resource.Status, typeof(string));
                DT.Columns.Add(Resource.Type, typeof(string));
                DT.Columns.Add(Resource.Warehouse, typeof(string));
                DT.Columns.Add(Resource.Division, typeof(string));
                DT.Columns.Add(Resource.State, typeof(string));
                DT.Columns.Add(Resource.City, typeof(string));
                DT.Columns.Add(Resource.Plaza, typeof(string));
                DT.Columns.Add(Resource.OpeningDate, typeof(DateTime));
                DT.Columns.Add("Auditor", typeof(string));


                var InvData = _InventoryRepository.GetInventories(DateStart, DateEnd, Warehouse, Status, Zone, Division, State, City, Plaza, 4);

                foreach (var item in InvData)
                {
                    if (User.IsInRole("POS_Auditor") || User.IsInRole("POS_Admin") || User.IsInRole("Admin"))
                    {
                        if (item.Sys_TypeInventoryId_FK == 4)
                            Result.Add(new InventoryIndexVM(item, CurrentUserId));
                    }
                    else if (User.IsInRole("Vendedor"))
                    {
                        if (item.Sys_TypeInventoryId_FK == 4 && item.Warehouse.Id == CurrentUserWarehouseId)
                            Result.Add(new InventoryIndexVM(item, CurrentUserId));
                    }
                    else if (User.IsInRole("Supervisor"))
                    {
                        if (item.Sys_TypeInventoryId_FK == 4 && item.Warehouse.Plaza.Id == CurrentUserPlazaId)
                            Result.Add(new InventoryIndexVM(item, CurrentUserId));
                    }

                    var Data = new InventoryIndexVM(item, CurrentUserId);

                    string GetStatus(int? statusId)
                    {
                        switch (statusId)
                        {
                            case 1: return "Iniciado";
                            case 2:
                            case 3:
                            case 4: return "Conteo";
                            case 5: return Resource.Conciliate;
                            case 6: return Resource.Cancelled;
                            case 7: return Resource.Resume;
                            case 8: return Resource.Authorize;
                            case 9: return Resource.UploadFiles;
                            case 10: return Resource.Finalized;
                            case 11: return Resource.CapturePercentage;
                            default: return "Desconocido";
                        }
                    }


                    DT.Rows.Add(
                        Data.FolioS,
                        GetStatus(Data.StatusId),
                        Data.TypeInventory,
                        Data.Warehouse,
                        Data.Division,
                        Data.State,
                        Data.City,
                        Data.Plaza,
                        Data.Date,
                        Data.User_Created
                        );
                }


                string FileName = string.Format("{0}", "Auditoría");
                var FileBytes = Utilities.DataTableToExcel(DT, FileName, true);

                if (FileBytes == null)
                    return Content("No file name provided");
                else
                    return File(FileBytes, System.Net.Mime.MediaTypeNames.Application.Octet, string.Format("{0}.xlsx", FileName));
            }
            catch (Exception e)
            {
                return Content(e.Message);
            }
        }

        #endregion

        #region ajax



        public ActionResult AddUser(int Id, List<int> sellersId)
        {
            var Data = _InventoryRepository.GetSingle(x => x.Id == Id);
            if (Data == null)
                return Json(new { success = false, message = "El inventario no existe." });

            var errores = new List<string>(); // Lista para almacenar errores

            try
            {
                foreach (var userId in sellersId)
                {

                    var exists = _InventorySellersRepository.GetSingle(x => x.InventoryId_Fk == Data.Id && x.UserId_Fk == userId);
                    if (exists != null)
                    {

                        var userName = _UserRepository.GetSingle(u => u.Id == userId)?.FullName;
                        errores.Add($"El usuario {userName ?? userId.ToString()} ya está asociado con este inventario.");
                        continue;
                    }


                    InventorySellers seller = new InventorySellers
                    {
                        InventoryId_Fk = Data.Id,
                        UserId_Fk = userId
                    };
                    _InventorySellersRepository.Add(seller);
                }


                _unitOfWork.Commit();


                return Json(new
                {
                    success = true,
                    message = "Usuarios procesados correctamente.",
                    errors = errores
                });
            }
            catch (Exception ex)
            {
                return Json(new
                {
                    success = false,
                    message = "Ocurrió un error al procesar los usuarios.",
                    exception = ex.Message
                });
            }
        }


        [HttpPost]
        public ActionResult UpdateCheckboxState(int Id, bool isChecked)
        {
            try
            {

                var inventoryItem = _InventoryRepository.GetSingle(x => x.Id == Id);
                if (inventoryItem != null)
                {

                    inventoryItem.IsCkecked = isChecked;
                    _unitOfWork.Commit();
                }
                return Json(1);
            }
            catch (Exception)
            {
                return Json(0);
            }
        }


        public ActionResult GetSubgroupByGroup(int GroupId)
        {
            try
            {
                return Json(_IComboBox.GetSubGroup(GroupId, true));
            }
            catch { return Json(0); }
        }

        public ActionResult GetThirdGroupBySubGroup(int SubGroupId)
        {
            try
            {
                return Json(_IComboBox.GetThirdGroup(CurrentCompanyId, SubGroupId, true));
            }
            catch { return Json(0); }
        }


        //public ActionResult Count(List<Dictionary<string, object>> model)
        //{
        //    try
        //    {

        //        if (model == null)
        //            return Json(3);

        //        foreach (var conteo in model)
        //        {

        //            int Inventory = Convert.ToInt32(conteo["Inventory"]);
        //            int Count = 1;
        //            string Shelf = "A1";
        //            int? LotItemFolio = conteo["LotItemFolio"] != null && !string.IsNullOrEmpty(conteo["LotItemFolio"].ToString()) ? Convert.ToInt32(conteo["LotItemFolio"]) : (int?)null;
        //            decimal Quantity = Convert.ToDecimal(conteo["Quantity"]);
        //            decimal Price = Convert.ToDecimal(conteo["Price"]);
        //            int? WarehouseItem= !string.IsNullOrEmpty(conteo["WarehouseItem"].ToString()) ? Convert.ToInt32(conteo["WarehouseItem"]) : (int?)null;


        //            var _Inventory = _InventoryRepository.GetSingle(a => a.Id == Inventory);
        //            if (_Inventory == null)
        //                return Json(0);

        //            //if (_Inventory.Sys_InventoryStatusId_FK != Count)
        //            //    return Json(6);

        //            if (LotItemFolio !=null )
        //            {
        //                //var LotItems = Utilities.GetLotItemChildrens();


        //                    var LotItem = _Warehouse_LotItemRepository.GetSingle(a => LotItemFolio==null || a.Folio == LotItemFolio, a => a.Warehouse_Lot.WarehouseItem.Article );
        //                    if (LotItem == null || LotItem.Warehouse_LotItem_Parent != null)
        //                        return Json(2);

        //                    if (_Inventory.Sys_TypeInventoryId_FK != 1)
        //                        if (!_InventoryItemRepository.FindBy(a => a.Inv_InventoryId_FK == _Inventory.Id && a.WHS_WarehouseLotItem_ParentId_FK == LotItem.Id).Any())
        //                            return Json(3);

        //                    string _Shelf = Shelf;
        //                    bool InventoryWithShelf = _CompanyRepository.GetSingle(a => a.Id == CurrentCompanyId).CompanySystemAlteration.InventoryWithShelf;
        //                    if (InventoryWithShelf)
        //                    {
        //                        if (Shelf == "")
        //                            return Json(7);
        //                    }
        //                    else
        //                        _Shelf = LotItem.Shelf;

        //                    var _Count = _InventoryCountRepository.GetSingle(a =>
        //                        a.WHS_WarehouseLotItemId_FK == LotItem.Id
        //                        && a.Inv_InventoryId_FK == _Inventory.Id
        //                        && a.Shelf == _Shelf
        //                    );

        //                    if (_Count == null)
        //                    {
        //                        InventoryCount NewCount = new InventoryCount();
        //                        NewCount.UpdateCountPOS(_Inventory.Id, _Shelf, Count, Quantity, CurrentUserId, null, null, true, Price, null, LotItem);
        //                        _InventoryCountRepository.Add(NewCount);
        //                        _unitOfWork.Commit();
        //                    }
        //                    else
        //                        _Count.UpdateCountPOS( _Inventory.Id, _Shelf, Count, Quantity, CurrentUserId, null, null, false, Price, null, LotItem);

        //            }
        //            else
        //            {
        //                var Whs_Item = _WarehouseItemRepository.GetSingle(a => a.Id == WarehouseItem, a => a.Article);
        //                if (Whs_Item == null) 
        //                    return Json(2);

        //                if (_Inventory.Sys_TypeInventoryId_FK != 1)
        //                    if (!_InventoryItemRepository.FindBy(a => a.Inv_InventoryId_FK == _Inventory.Id).Any())
        //                        return Json(3);

        //                string _Shelf = Shelf;
        //                bool InventoryWithShelf = _CompanyRepository.GetSingle(a => a.Id == CurrentCompanyId).CompanySystemAlteration.InventoryWithShelf;

        //                var _Count = _InventoryCountRepository.GetSingle(a =>
        //                       a.WHS_WarehouseItemId_FK == WarehouseItem
        //                       && a.Inv_InventoryId_FK == _Inventory.Id
        //                   );

        //                if (_Count == null)
        //                {
        //                    InventoryCount NewCount = new InventoryCount();
        //                    NewCount.UpdateCountPOS( _Inventory.Id, _Shelf, Count, Quantity, CurrentUserId, null, null, true, Price, WarehouseItem, null);
        //                    _InventoryCountRepository.Add(NewCount);
        //                    _unitOfWork.Commit();
        //                }
        //                else
        //                    _Count.UpdateCountPOS( _Inventory.Id, _Shelf, Count, Quantity, CurrentUserId, null, null, false, Price, WarehouseItem, null);




        //            }



        //        }



        //        var inventoryId = model.Select(a => Convert.ToInt32(a["Inventory"])).FirstOrDefault();
        //        var _InventoryId = _InventoryRepository.GetSingle(a => a.Id == inventoryId);
        //        if (_InventoryId != null)
        //        {
        //            //Actualizar el estado del inventario a 2 // en conteo
        //            _InventoryId.Sys_InventoryStatusId_FK = 2;
        //            _InventoryRepository.Edit(_InventoryId);
        //            _unitOfWork.Commit();
        //        }


        //        return Json(new { success = true, message = "Conteo guardado exitosamente" });
        //    }
        //    catch
        //    {

        //        return Json(new { success = false, message = "Hubo un error al procesar el conteo" });
        //    }
        //}


        public ActionResult Count(List<Dictionary<string, object>> model)
        {
            try
            {
                if (model == null || !model.Any())
                    return Json(8);


                const int LoteLNT = 50;
                var lotes = model.Select((item, index) => new { Item = item, Index = index })
                                  .GroupBy(x => x.Index / LoteLNT)
                                  .Select(g => g.Select(x => x.Item).ToList())
                                  .ToList();

                foreach (var lote in lotes)
                {
                    foreach (var conteo in lote)
                    {
                        int Inventory = Convert.ToInt32(conteo["Inventory"]);
                        int Count = 1;
                        string Shelf = "A1";
                        int? LotItemFolio = conteo["LotItemFolio"] != null && !string.IsNullOrEmpty(conteo["LotItemFolio"].ToString()) ? Convert.ToInt32(conteo["LotItemFolio"]) : (int?)null;
                        decimal Quantity = Convert.ToDecimal(conteo["Quantity"]);
                        decimal Price = Convert.ToDecimal(conteo["Price"]);
                        int? WarehouseItem = !string.IsNullOrEmpty(conteo["WarehouseItem"].ToString()) ? Convert.ToInt32(conteo["WarehouseItem"]) : (int?)null;

                        var _Inventory = _InventoryRepository.GetSingle(a => a.Id == Inventory);
                        if (_Inventory == null)
                            return Json(0);

                        if (LotItemFolio != null)
                        {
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

                            var _Count = _InventoryCountRepository.GetSingle(a =>
                                a.WHS_WarehouseLotItemId_FK == LotItem.Id
                                && a.Inv_InventoryId_FK == _Inventory.Id
                                && a.Shelf == _Shelf
                            );

                            if (_Count == null)
                            {
                                InventoryCount NewCount = new InventoryCount();
                                NewCount.UpdateCountPOS(_Inventory.Id, _Shelf, Count, Quantity, CurrentUserId, null, null, true, Price, null, LotItem);
                                _InventoryCountRepository.Add(NewCount);
                            }
                            else
                                _Count.UpdateCountPOS(_Inventory.Id, _Shelf, Count, Quantity, CurrentUserId, null, null, false, Price, null, LotItem);
                        }
                        else
                        {
                            var Whs_Item = _WarehouseItemRepository.GetSingle(a => a.Id == WarehouseItem, a => a.Article);
                            if (Whs_Item == null)
                                return Json(2);

                            if (_Inventory.Sys_TypeInventoryId_FK != 1)
                                if (!_InventoryItemRepository.FindBy(a => a.Inv_InventoryId_FK == _Inventory.Id).Any())
                                    return Json(3);

                            string _Shelf = Shelf;
                            bool InventoryWithShelf = _CompanyRepository.GetSingle(a => a.Id == CurrentCompanyId).CompanySystemAlteration.InventoryWithShelf;

                            var _Count = _InventoryCountRepository.GetSingle(a =>
                                a.WHS_WarehouseItemId_FK == WarehouseItem
                                && a.Inv_InventoryId_FK == _Inventory.Id
                            );

                            if (_Count == null)
                            {
                                InventoryCount NewCount = new InventoryCount();
                                NewCount.UpdateCountPOS(_Inventory.Id, _Shelf, Count, Quantity, CurrentUserId, null, null, true, Price, WarehouseItem, null);
                                _InventoryCountRepository.Add(NewCount);
                            }
                            else
                                _Count.UpdateCountPOS(_Inventory.Id, _Shelf, Count, Quantity, CurrentUserId, null, null, false, Price, WarehouseItem, null);
                        }
                    }
                    _unitOfWork.Commit(); // Realizar el commit después de cada lote
                }

                var inventoryId = model.Select(a => Convert.ToInt32(a["Inventory"])).FirstOrDefault();
                var _InventoryId = _InventoryRepository.GetSingle(a => a.Id == inventoryId);
                if (_InventoryId != null)
                {
                    _InventoryId.Sys_InventoryStatusId_FK = 2;
                    _InventoryRepository.Edit(_InventoryId);
                    _unitOfWork.Commit();
                }

                return Json(new { success = true, message = "Conteo guardado exitosamente" });
            }
            catch
            {
                return Json(new { success = false, message = "Hubo un error al procesar el conteo" });
            }
        }


        public ActionResult VerifyInventory(int Warehouse, int TypeInventory)
        {
            if (_InventoryRepository.CountingInventoryAudit(Warehouse, TypeInventory))
                return Json(1);
            else
                return Json(0);
        }

        public ActionResult OpenInventory(int Warehouse, int TypeInventory, int? ArqueoId, List<int> SellersId)
        {
            try
            {
                var W = _WarehouseRepository.GetSingle(s => s.Id == Warehouse);
                DateTime time = Date_Now(W.TimeZoneId).Date;
                DateTime now = Date_Now(W.TimeZoneId);




                var _Warehouse = _WarehouseRepository.GetSingle(a => a.Id == Warehouse);
                if (_Warehouse == null)
                    return Json(0);

                if (_InventoryRepository.CountingInventoryAudit(Warehouse, TypeInventory))
                    return Json(2);

                ///Buscar Item no series


                //var WhsNoSeries = new List<Warehouse_LotItem>();
                var singleWarehouse = new int[] { Warehouse };


                var WhsNoSeries = _Warehouse_LotItemRepository.GetWarehouse_LotItemsV2(CurrentCompanyId, singleWarehouse, null, null, null, null,
                   null, null, null, true, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null)
                    .Where(a => a.Warehouse_Lot.WarehouseItem.Article.Serialized == false).ToList();



                // Buscar ItemSeries
                var Warehouse_LotItem = new List<Warehouse_LotItem>();


                DateTime fechaHaceUnMes = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1);

                Warehouse_LotItem = _Warehouse_LotItemRepository.GetWarehouse_LotItemsV2(CurrentCompanyId, singleWarehouse, null, null, null, null,
                   null, null, null, true, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null)
                    .Where(a => a.Warehouse_Lot.WarehouseItem.Article.Serialized == true).ToList();


                //Termina ItemSeries

                if ((Warehouse_LotItem == null || Warehouse_LotItem.Count() == 0) && (WhsNoSeries == null || WhsNoSeries.Count() == 0))
                    return Json(3);

                int Folio = _InventoryRepository.NextFolioAudit(_Warehouse.Id, TypeInventory);

                // Crear un nuevo inventario
                Inventory NewInventory = new Inventory();
                NewInventory.AddInventoryPOS(Warehouse_LotItem, Warehouse, Folio, TypeInventory, CurrentUserId, true, now);
                NewInventory.ArqueoInicioId_FK = ArqueoId;


                if (WhsNoSeries != null && WhsNoSeries.Any())
                {
                    var TempItems = NewInventory.InventoryItem.ToList();

                    List<InventoryItem> Items = new List<InventoryItem>();
                    foreach (var group in WhsNoSeries.GroupBy(x => x.Warehouse_Lot.WarehouseItem.Id))
                    {
                        var totalQuantity = WhsNoSeries.Where(a => a.Warehouse_Lot.WarehouseItem.Id == group.Key)?
                                                        .Sum(a => a.CurrentQuantity + (a.Warehouse_Reserved?.Quantity ?? 0));//group.Sum(x => x.CurrentQuantity);

                        Items.Add(new InventoryItem()
                        {
                            Inv_InventoryId_FK = NewInventory.Id,
                            WHS_WarehouseItemId_FK = group.Key,
                            CurrentQuantity = totalQuantity ?? -100,
                            Created_User = CurrentUserId,
                            Created_Date = now
                        });
                    }

                    if (TempItems.Any())
                    {
                        TempItems.AddRange(Items);
                        NewInventory.InventoryItem = TempItems;
                    }
                    else
                    {
                        NewInventory.InventoryItem = Items;
                    }
                }





                _InventoryRepository.Add(NewInventory);


                if (TypeInventory == 5 && (SellersId == null || SellersId.Count == 0))
                {
                    var users = _UserRepository.FindBy(x => x.WHS_WarehouseId_FK == Warehouse &&
                        (x.UserRole.Any(r => r.Role.Name == "POS_Vendedor") ||
                         x.UserRole.Any(r => r.Role.Name == "POS_Supervisor")));


                    // Vincular usuarios al nuevo inventario
                    foreach (var user in users)
                    {
                        InventorySellers seller = new InventorySellers
                        {
                            InventoryId_Fk = NewInventory.Id,
                            UserId_Fk = user.Id
                        };
                        _InventorySellersRepository.Add(seller);
                    }

                }
                else
                {
                    // Vincular usuarios al nuevo inventario
                    foreach (var user in SellersId)
                    {
                        InventorySellers seller = new InventorySellers
                        {
                            InventoryId_Fk = NewInventory.Id,
                            UserId_Fk = user
                        };
                        _InventorySellersRepository.Add(seller);
                    }

                }




                _unitOfWork.Commit();

                return Json(1);
            }
            catch (Exception e) { return Json(0); }
        }

        [HttpPost]
        public ActionResult GetInventories(DateTime DateStart, DateTime DateEnd, int? Warehouse, int? Status,
                                   int? Zone, int? Division, int? State, int? City, int? Plaza)
        {
            ViewBag.Admin = false;
            if (User.IsInRole("POS_Auditor"))
            {
                ViewBag.TipoAudit = 1;
                ViewBag.Admin = true;
            }
            if (User.IsInRole("POS_Supervisor"))
            {
                ViewBag.TipoAudit = 2;
                ViewBag.Admin = true;
            }
            if (User.IsInRole("POS_Vendedor"))
            {
                ViewBag.TipoAudit = 2;
            }
            if ((User.IsInRole("POS_Auditor") //&& User.IsInRole("Vendedor")
                ) || User.IsInRole("Admin") || User.IsInRole("POS_Admin"))
            {
                ViewBag.TipoAudit = 3;
                ViewBag.Admin = true;
            }

            ICollection<InventoryVM> Result = new List<InventoryVM>();
            try
            {


                int? UserWarehouseId = null, UserPlazaId = null;
                if (User.IsInRole("POS_Vendedor"))
                {
                    UserWarehouseId = CurrentUserWarehouseId;
                }

                if (User.IsInRole("POS_Supervisor"))
                {
                    UserPlazaId = CurrentUserPlazaId;

                }

                var inventory = _InventoryRepository.GetInventories(DateStart, DateEnd, Warehouse, Status, Zone, Division, State, City, Plaza, null);

                // Si el estado (Status) es null, traer inventarios con estado diferente de 6
                if (!Status.HasValue)
                {
                    foreach (var item in inventory.Where(x => x.Sys_InventoryStatusId_FK != 6))
                    {
                        if (User.IsInRole("POS_Auditor") || User.IsInRole("POS_Admin"))
                        {
                            if (item.Sys_TypeInventoryId_FK == 4 || item.Sys_TypeInventoryId_FK == 5)
                                Result.Add(new InventoryVM(item, CurrentUserId));
                        }
                        else if (User.IsInRole("POS_Vendedor"))
                        {
                            if (item.Sys_TypeInventoryId_FK == 5 && item.Warehouse.Id == CurrentUserWarehouseId)
                                Result.Add(new InventoryVM(item, CurrentUserId));
                        }
                        else if (User.IsInRole("POS_Supervisor"))
                        {
                            if (item.Sys_TypeInventoryId_FK == 5 && item.Warehouse.Plaza.Id == CurrentUserPlazaId)
                                Result.Add(new InventoryVM(item, CurrentUserId));
                        }
                    }
                }
                // Si el estado (Status) tiene valor, filtrar por ese estado
                else
                {
                    foreach (var item in inventory.Where(x => x.Sys_InventoryStatusId_FK == Status))
                    {
                        if (User.IsInRole("POS_Auditor") || User.IsInRole("POS_Admin"))
                        {
                            if (item.Sys_TypeInventoryId_FK == 4 || item.Sys_TypeInventoryId_FK == 5)
                                Result.Add(new InventoryVM(item, CurrentUserId));
                        }
                        else if (User.IsInRole("POS_Vendedor"))
                        {
                            if (item.Sys_TypeInventoryId_FK == 5 && item.Warehouse.Id == CurrentUserWarehouseId)
                                Result.Add(new InventoryVM(item, CurrentUserId));
                        }
                        else if (User.IsInRole("POS_Supervisor"))
                        {
                            if (item.Sys_TypeInventoryId_FK == 5 && item.Warehouse.Plaza.Id == CurrentUserPlazaId)
                                Result.Add(new InventoryVM(item, CurrentUserId));
                        }
                    }
                }

                if (Result == null || Result.Count < 1)
                    return Json(1);

                return PartialView("dtToInventoryAudit", Result);
            }
            catch { return Json(0); }
        }
        public ActionResult CancelInventory(int Id)
        {
            try
            {
                var _Inventory = _InventoryRepository.GetSingle(a => a.Id == Id);
                if (_Inventory == null)
                    return Json(0);

                //if (_Inventory.Sys_InventoryStatusId_FK > 4)
                //    return Json(0);

                _Inventory.Sys_InventoryStatusId_FK = 6;
                _Inventory.Warehouse.DoingInventory = false;
                _Inventory.Modified_User = CurrentUserId;
                _Inventory.Modified_Date = DateTime.Now;

                _unitOfWork.Commit();

                return Json(1);



            }
            catch { return Json(0); }
        }


        public ActionResult VerifiyItem(int WarehouseId, int InventoryId, string CodeItem)
        {

            try
            {
                var Item = _ItemsRepository.GetSingle(x => x.Code == CodeItem);
                var WHS_Item = _WarehouseItemRepository.GetSingle(x => x.WHS_WarehouseId_FK == WarehouseId && x.Cat_ArticleId_FK == Item.Id);
                var _Warehouse = _WarehouseRepository.GetSingle(a => a.Id == WarehouseId);

                if (WHS_Item == null)
                    return Json(0);




                var itemAudit = _InventoryItemRepository.GetSingle(x => x.Inventory.WHS_WarehouseId_FK == WarehouseId && x.Inv_InventoryId_FK == InventoryId && x.WHS_WarehouseItemId_FK == WHS_Item.Id);
                if (itemAudit != null)
                    return Json(1);

                return Json(0);
            }
            catch (Exception)
            {

                return Json(0);
            }



        }

        public ActionResult SearchAndAddItemMaster(int WarehouseId, int InventoryId, string CodeItem)
        {
            ///CodeItem -->si caratcteres<=7 es codigo 
            //////CodeItem -->si caratcteres>=8 es serie 

            try
            {
                var _Warehouse = _WarehouseRepository.GetSingle(a => a.Id == WarehouseId);

                int? ListPrice = _Warehouse.PriceList?.Id;
                decimal? LastPurchaseCost = null;
                int ItemId = 0;
                string Grupo1 = "";
                string Grupo2 = "";
                string Grupo3 = "";
                string Code = "";
                string ItenName = "";
                string ItemDescription = "";
                decimal? PriceFromPriceList = null;
                int? Grupo1Id = null;
                int? Grupo2Id = null;
                int? Grupo3Id = null;
                string ItemSerie = "";
                int? LotItemFolio = null;
                int? WarehouseItemId = null;
                bool IsSerie = false;


                var ItemSerilized = _ItemsRepository.GetSingle(x => x.Code == CodeItem);
                if (ItemSerilized == null)
                    return Json(3);

                if (ItemSerilized.Serialized)
                    return Json(10);

                DateTime time = Date_Now(_Warehouse.TimeZoneId).Date;
                DateTime now = Date_Now(_Warehouse.TimeZoneId);
                if (_Warehouse == null)
                    return Json(0); // el almacen no existe

                if (CodeItem.Trim().Length <= 7)
                {
                    var WHS_Item = _WarehouseItemRepository.GetSingle(x => x.WHS_WarehouseId_FK == WarehouseId && x.Article.Code == CodeItem);
                    if (WHS_Item == null)
                    {
                        var Item = _ItemsRepository.GetSingle(x => x.Code == CodeItem && x.Cat_CompanyId_FK==CurrentCompanyId);

                        if (Item != null)
                        {

                            LastPurchaseCost = Item.RequisitionItem.Count() == 0 ? null : Item.RequisitionItem.OrderByDescending(x => x.Created_Date).ToList().FirstOrDefault().UnitCost;// .Select(a => a.UnitCost).FirstOrDefault();
                            ItemId = Item.Id;
                            Grupo1 = Item.SubGroup.Group.Name;
                            Grupo2 = Item.SubGroup.Name;
                            Grupo3 = Item.ThirdGroup == null ? "" : Item.ThirdGroup?.Name;
                            Code = Item.Code;
                            ItenName = string.Format("{0}|{1}", Item.Code, Item.Name);
                            ItemDescription = Item.Description;


                            PriceFromPriceList = _Warehouse.PriceList?.PriceListItems?
                           .Where(x => x.Cat_ItemId_FK == Item.Id)
                           .FirstOrDefault()?.Price;

                            Grupo1Id = Item.SubGroup.Cat_GroupId_FK;
                            Grupo2Id = Item.Cat_SubgroupId_FK;
                            Grupo3Id = Item.Cat_ThirdGroupId_FK;


                            decimal Price = PriceFromPriceList.HasValue ? PriceFromPriceList.Value : (LastPurchaseCost.HasValue ? LastPurchaseCost.Value : Item.AverageCost);
                            IsSerie = Item.Serialized;
                            //decimal Price = _Warehouse.PriceList.PriceListItems.Where(x => x.Cat_ItemId_FK == Item.Id).FirstOrDefault()?.Price??Item.AverageCost;

                            WarehouseItem WarehouseItem = new WarehouseItem()
                            {
                                WHS_WarehouseId_FK = WarehouseId,
                                Cat_ArticleId_FK = ItemId,
                                Quantity = 0,
                                Active = true,
                                Created_User = CurrentUserId,
                                Created_Date = now
                            };

                            _WarehouseItemRepository.Add(WarehouseItem);

                            InventoryItem InventoryItem = new InventoryItem()
                            {
                                Inv_InventoryId_FK = InventoryId,
                                WHS_WarehouseItemId_FK = WarehouseItem.Id,
                                CurrentQuantity = 0,
                                Created_User = CurrentUserId,
                                Created_Date = now
                            };
                            _InventoryItemRepository.Add(InventoryItem);
                            _unitOfWork.Commit();

                            InventoryCount InventoryCount = new InventoryCount()
                            {
                                Inv_InventoryId_FK = InventoryId,
                                WHS_WarehouseItemId_FK = WarehouseItem.Id,
                                Count1 = 1,
                                Price = Price,
                                Date_Count1 = now,
                                UserId_FK_Count1 = CurrentUserId,
                                Created_User = CurrentUserId,
                                Created_Date = now
                            };

                            _InventoryCountRepository.Add(InventoryCount);
                            _unitOfWork.Commit();





                            return Json(new { ItemId, Grupo1, Grupo2, Grupo3, Code, ItenName, ItemDescription, Quantity = 1, Price, ItemSerie, Grupo1Id, Grupo2Id, Grupo3Id, LotItemFolio, WarehouseItemId = WarehouseItem.Id, IsSerie });
                        }
                        else
                        {
                            return Json(3); // el articulo no EXISTE



                        }
                    }
                    else
                    {
                        var itemAudit = _InventoryItemRepository.GetSingle(x => x.Inventory.WHS_WarehouseId_FK == WarehouseId && x.Inv_InventoryId_FK == InventoryId && x.WHS_WarehouseItemId_FK == WHS_Item.Id);

                        if (WHS_Item.Quantity > 0)
                        {


                            if (itemAudit != null)
                                return Json(155);///existe en el inventario

                        }


                        // validamos que exita en la auditroia

                        if (itemAudit != null)
                            return Json(155);///existe en el inventario

                        LastPurchaseCost = WHS_Item.Article.RequisitionItem.Count() == 0 ? null : WHS_Item.Article.RequisitionItem.OrderByDescending(x => x.Created_Date).ToList().FirstOrDefault().UnitCost;// .Select(a => a.UnitCost).FirstOrDefault();
                        ItemId = WHS_Item.Article.Id;
                        Grupo1 = WHS_Item.Article.SubGroup.Group.Name;
                        Grupo2 = WHS_Item.Article.SubGroup.Name;
                        Code = WHS_Item.Article.Code;
                        Grupo3 = WHS_Item.Article.ThirdGroup == null ? "" : WHS_Item.Article.ThirdGroup?.Name;
                        ItenName = string.Format("{0}|{1}", WHS_Item.Article.Code, WHS_Item.Article.Name);
                        ItemDescription = WHS_Item.Article.Description;


                        PriceFromPriceList = _Warehouse.PriceList?.PriceListItems
                       .Where(x => x.Cat_ItemId_FK == WHS_Item.Article.Id)
                       .FirstOrDefault()?.Price;

                        Grupo1Id = WHS_Item.Article.SubGroup?.Cat_GroupId_FK;
                        Grupo2Id = WHS_Item.Article.Cat_SubgroupId_FK;
                        Grupo3Id = WHS_Item.Article.Cat_ThirdGroupId_FK;


                        decimal Price = PriceFromPriceList.HasValue ? PriceFromPriceList.Value : (LastPurchaseCost.HasValue ? LastPurchaseCost.Value : WHS_Item.Article.AverageCost);
                        IsSerie = WHS_Item.Article.Serialized;


                        InventoryItem InventoryItem = new InventoryItem()
                        {
                            Inv_InventoryId_FK = InventoryId,
                            WHS_WarehouseItemId_FK = WHS_Item.Id,
                            CurrentQuantity = 0,
                            Created_User = CurrentUserId,
                            Created_Date = now
                        };
                        _InventoryItemRepository.Add(InventoryItem);
                        _unitOfWork.Commit();

                        InventoryCount InventoryCount = new InventoryCount()
                        {
                            Inv_InventoryId_FK = InventoryId,
                            WHS_WarehouseItemId_FK = WHS_Item.Id,
                            Count1 = 1,
                            Price = Price,
                            Date_Count1 = now,
                            UserId_FK_Count1 = CurrentUserId,
                            Created_User = CurrentUserId,
                            Created_Date = now
                        };

                        _InventoryCountRepository.Add(InventoryCount);
                        _unitOfWork.Commit();

                        return Json(new { ItemId, Grupo1, Grupo2, Grupo3, Code, ItenName, ItemDescription, Quantity = 1, Price, ItemSerie, Grupo1Id, Grupo2Id, Grupo3Id, LotItemFolio, WarehouseItemId = WHS_Item.Id, IsSerie });



                    }
                }
                else
                {

                    return Json(3);
                }
                return Json(3);


            }
            catch (Exception e)
            {

                return Json(new { success = false, message = "ERROR" });
            }
        }




        public ActionResult SearchSerie(int WarehouseId, int InventoryId, string CodeItem)
        {
            var sw = System.Diagnostics.Stopwatch.StartNew();

            CodeItem = CodeItem?.Trim();
            if (string.IsNullOrWhiteSpace(CodeItem) || CodeItem.Length < 8)
                return Json(3); // No es serie válida

            if (CodeItem.Length > 18)
                CodeItem = CodeItem.Substring(0, 18);

            try
            {

                // Verificar si la serie está en la auditoría actual
                var SerieINAuditoria = _InventoryItemRepository.GetSingle(x =>
                    x.Inv_InventoryId_FK == InventoryId &&
                    (
                        (x.Warehouse_LotItem_Original != null && x.Warehouse_LotItem_Original.NoSerie.StartsWith(CodeItem)) ||  //CodeItem.StartsWith(x.Warehouse_LotItem_Original.NoSerie)) ||
                        (x.Warehouse_LotItem_Parent != null && x.Warehouse_LotItem_Parent.NoSerie.StartsWith(CodeItem))  // CodeItem.StartsWith(x.Warehouse_LotItem_Parent.NoSerie))
                        || x.NoSerie == CodeItem
                    ));
                if (SerieINAuditoria != null)
                    return Json(1); // Está en la auditoría actual


                // Buscar si la serie ya existe activa en algún almacén
                var serieInfo = _Warehouse_LotItemRepository
                    .FindBy(x => x.NoSerie.StartsWith(CodeItem) && !x.Finished)
                    .Select(x => new
                    {
                        WHS = x.Warehouse_Lot.WarehouseItem.Warehouse.Name,
                        WarehouseId = x.Warehouse_Lot.WarehouseItem.Warehouse.Id
                    })
                    .FirstOrDefault();

                if (serieInfo != null)
                {
                    if (serieInfo.WarehouseId != WarehouseId)
                        return Json(new { data = 7, WHS = serieInfo.WHS }); // Está en otro almacén

                    return Json(1); // Está en el almacén de la auditoría
                }




                return Json(5); // Abrir modal para agregar serie
            }
            catch (Exception)
            {
                return Json(new { success = false, message = "ERROR" });
            }
            finally
            {
                sw.Stop();
                System.Diagnostics.Debug.WriteLine($"[SearchSerie] Tiempo total: {sw.ElapsedMilliseconds} ms");
            }
        }




        public ActionResult SaveSerie(int WarehouseId, int InventoryId, int CodeItem, string Serie)
        {
            var stopwatch = Stopwatch.StartNew(); // Inicia el cronómetro

            try
            {
                var warehouse = _WarehouseRepository.GetSingle(a => a.Id == WarehouseId);
                if (warehouse == null)
                    return Json(0);

                var now = Date_Now(warehouse.TimeZoneId);
                int? listPriceId = warehouse.PriceList?.Id;

                Article article;
                WarehouseItem warehouseItem = _WarehouseItemRepository
                    .GetSingle(x => x.WHS_WarehouseId_FK == WarehouseId && x.Cat_ArticleId_FK == CodeItem);

                if (warehouseItem != null)
                {
                    article = warehouseItem.Article;
                }
                else
                {
                    article = _ItemsRepository.GetSingle(x => x.Id == CodeItem);
                    warehouseItem = new WarehouseItem
                    {
                        WHS_WarehouseId_FK = WarehouseId,
                        Cat_ArticleId_FK = article.Id,
                        Quantity = 0,
                        Active = true,
                        Created_User = CurrentUserId,
                        Created_Date = now
                    };
                    _WarehouseItemRepository.Add(warehouseItem);
                }

                decimal? lastPurchaseCost = article.RequisitionItem
                    .OrderByDescending(x => x.Created_Date)
                    .Select(x => (decimal?)x.UnitCost)
                    .FirstOrDefault();

                decimal? priceFromList = listPriceId != null
                    ? warehouse.PriceList.PriceListItems
                        .Where(x => x.Cat_ItemId_FK == article.Id)
                        .Select(x => (decimal?)x.Price)
                        .FirstOrDefault()
                    : null;

                decimal finalPrice = priceFromList ?? lastPurchaseCost ?? article.AverageCost;

                var inventoryItem = new InventoryItem
                {
                    Inv_InventoryId_FK = InventoryId,
                    WHS_WarehouseItemId_FK = warehouseItem.Id,
                    CurrentQuantity = 0,
                    Created_User = CurrentUserId,
                    Created_Date = now,
                    NoSerie = Serie,
                    IsAddSerie = true
                };
                _InventoryItemRepository.Add(inventoryItem);

                var inventoryCount = new InventoryCount
                {
                    Inv_InventoryId_FK = InventoryId,
                    WHS_WarehouseItemId_FK = warehouseItem.Id,
                    Count1 = 1,
                    Price = finalPrice,
                    Date_Count1 = now,
                    UserId_FK_Count1 = CurrentUserId,
                    Created_User = CurrentUserId,
                    Created_Date = now
                };
                _InventoryCountRepository.Add(inventoryCount);

                _unitOfWork.Commit();

                stopwatch.Stop(); // Detén el cronómetro
                var elapsedMs = stopwatch.ElapsedMilliseconds;
                System.Diagnostics.Debug.WriteLine($"⏱️ Tiempo total SaveSerie: {elapsedMs} ms");

                return Json(new
                {
                    ItemId = article.Id,
                    Grupo1 = article.SubGroup.Group.Name,
                    Grupo2 = article.SubGroup.Name,
                    Grupo3 = article.ThirdGroup?.Name ?? "",
                    Code = article.Code,
                    ItenName = $"{article.Code}|{article.Name}",
                    ItemDescription = article.Description,
                    Quantity = 1,
                    Price = finalPrice,
                    ItemSerie = Serie,
                    Grupo1Id = article.SubGroup.Cat_GroupId_FK,
                    Grupo2Id = article.Cat_SubgroupId_FK,
                    Grupo3Id = article.Cat_ThirdGroupId_FK,
                    LotItemFolio = (int?)null,
                    WarehouseItemId = warehouseItem.Id,
                    IsSerie = article.Serialized,
                    TiempoMs = elapsedMs
                });
            }
            catch (Exception ex)
            {
                stopwatch.Stop(); // Asegúrate de detener el cronómetro en caso de excepción también
                System.Diagnostics.Debug.WriteLine($"⛔ Excepción en SaveSerie tras {stopwatch.ElapsedMilliseconds} ms: {ex.Message}");
                return Json(0);
            }
        }
        public ActionResult GetCityForState(int StateId)
        {
            try
            {
                return Json(_IComboBox.GetCity(StateId, true));
            }
            catch { return Json(0); }
        }

        public ActionResult GetPlazaForCity(int CityId)
        {
            try
            {
                return Json(_IComboBox.GetPlaza(CurrentCompanyId, true));
            }
            catch { return Json(0); }
        }

        public ActionResult GetControlDesk(int Inventory, int? Group, int? SubGroup, int? ThirdGroup)
        {

            ViewBag.Admin = false;
            if (User.IsInRole("POS_Auditor"))
            {
                ViewBag.TipoAudit = 1;
                ViewBag.Admin = true;
                ViewBag.Title = Resource.BranchAudit;
            }
            else if (User.IsInRole("POS_Supervisor"))
            {
                ViewBag.TipoAudit = 2;
                ViewBag.Admin = true;
                ViewBag.Title = Resource.PreInventory;
            }
            else if (User.IsInRole("POS_Vendedor"))
            {
                ViewBag.TipoAudit = 2;
                ViewBag.Title = Resource.PreInventory;
            }
            if ((User.IsInRole("POS_Auditor") //&& User.IsInRole("Vendedor")
                ) || User.IsInRole("Admin"))
            {
                ViewBag.TipoAudit = 3;
                ViewBag.Admin = true;
            }

            try
            {
                var _Inventory = _InventoryRepository.GetSingle(a => a.Id == Inventory);
                if (_Inventory == null)
                    return Json(0);


                var _Result = _InventoryCountRepository.FindBy(a => a.Inv_InventoryId_FK == _Inventory.Id

                    && (Group == null || a.Warehouse_LotItem.Warehouse_Lot.WarehouseItem.Article.SubGroup.Cat_GroupId_FK == Group)
                    && (SubGroup == null || a.Warehouse_LotItem.Warehouse_Lot.WarehouseItem.Article.Cat_SubgroupId_FK == SubGroup)
                );

                //Count data
                ICollection<ControlDeskVM> Result = new List<ControlDeskVM>();

                foreach (var item in _Result)
                    Result.Add(new ControlDeskVM(item));

                //Load Data

                var xxx = _InventoryItemRepository.FindBy(a => (a.Inv_InventoryId_FK == _Inventory.Id)

                      && (Group == null || a.Warehouse_LotItem_Parent.Warehouse_Lot.WarehouseItem.Article.SubGroup.Cat_GroupId_FK == Group)
                      && (SubGroup == null || a.Warehouse_LotItem_Parent.Warehouse_Lot.WarehouseItem.Article.Cat_SubgroupId_FK == SubGroup));

                foreach (var item in xxx)
                {
                    if (!_Result.Any(a => a.WHS_WarehouseLotItemId_FK == item.WHS_WarehouseLotItem_ParentId_FK && a.Shelf == item.Warehouse_LotItem_Parent.Shelf))
                    {
                        if (!Result.Select(a => a.LoteItemId).Contains(item.WHS_WarehouseLotItem_ParentId_FK))
                            Result.Add(new ControlDeskVM(item));
                    }
                }


                ViewBag.TypeInventoy = _Inventory.Sys_TypeInventoryId_FK;

                return PartialView("dtControlDeskAudit", Result.OrderByDescending(a => a.CurrentQuantity));
            }
            catch
            {
                return Json(0);
            }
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


        public ActionResult SaveResults(List<Dictionary<string, object>> model)
        {
            try
            {

                var inventoryId = model.Select(a => Convert.ToInt32(a["InventoryId"])).FirstOrDefault();



                decimal? totalNegativeToPay = model
                .Where(item => Convert.ToDecimal(item["TotalDifference"]) < 0)
                    .Sum(item => Convert.ToDecimal(item["TotalDifference"]));


                ADDFALTANTESCOUNT(inventoryId);

                decimal totalToPay = model.Sum(item => Convert.ToDecimal(item["TotalDifference"]));


                foreach (var group in model)
                {
                    int Inventory = Convert.ToInt32(group["InventoryId"]);
                    int? GroupId = group["GroupId"] != null ? Convert.ToInt32(group["GroupId"]) : (int?)null;

                    int? SubGroupId = group["SubGroupId"] != null ? Convert.ToInt32(group["SubGroupId"]) : (int?)null;

                    decimal MissingMoney = Convert.ToDecimal(group["MissingMoney"]);
                    decimal SpareMoney = Convert.ToDecimal(group["SpareMoney"]);
                    decimal ToPay = Convert.ToDecimal(group["TotalDifference"]);
                    decimal? Count = group["Count"] != null ? Convert.ToDecimal(group["Count"]) : (decimal?)null;





                    var _Inventory = _InventoryRepository.GetSingle(a => a.Id == Inventory);
                    if (_Inventory == null)
                        return Json(0);




                    InventoryDifference NewCount = new InventoryDifference();
                    NewCount.UpdateInventoryDifference(Inventory, GroupId, SubGroupId, MissingMoney, SpareMoney, ToPay, CurrentUserId, true, null, Count);
                    _InventoryDifferenceRepository.Add(NewCount);
                    //_unitOfWork.Commit();

                }


                var ArqueoFinId = model.Any(a => a.ContainsKey("ArqueoId")) ? model.Select(a => Convert.ToInt32(a["ArqueoId"])).FirstOrDefault() : (int?)null;


                var _InventoryId = _InventoryRepository.GetSingle(a => a.Id == inventoryId);
                if (_InventoryId != null)
                {
                    //Actualizar el estado del inventario a 2
                    _InventoryId.Sys_InventoryStatusId_FK = _InventoryId.Sys_TypeInventoryId_FK == 4 ? 7 : 9;
                    _InventoryId.ArqueoFinId_FK = ArqueoFinId;
                    _InventoryId.PriceTotalOrginal = totalNegativeToPay ?? 0;
                    _InventoryRepository.Edit(_InventoryId);
                }
                _unitOfWork.Commit();
                return Json(new { success = true, message = "Guardado exitosamente" });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "ERROR" });
            }
        }

        public ActionResult Authorize(int Inventory)
        {
            try
            {
                var _Inventory = _InventoryRepository.GetSingle(a => a.Id == Inventory);


                var imageExtensions = new[] { ".jpg", ".jpeg", ".png", ".gif", ".bmp", ".tiff" };
                bool hasImageFile = _Inventory.InventoryFile.Any(item =>
                    imageExtensions.Contains(System.IO.Path.GetExtension(item.Name).ToLower()));

                if (!hasImageFile)
                    return Json(2);

                if (_Inventory == null)
                    return Json(0);


                if (_Inventory != null)
                {
                    //Actualizar el estado del inventario a 8 // autorizado
                    _Inventory.Sys_InventoryStatusId_FK = 5;
                    _InventoryRepository.Edit(_Inventory);
                    _unitOfWork.Commit();
                }
                return Json(1);
            }
            catch (Exception)
            {

                return Json(0);
            }

        }


        public ActionResult GetSellers(int? companyId, int BranchId)
        {
            companyId = CurrentCompanyId;

            //var PlazaId = _WarehouseRepository.GetSingle(x => x.Id == BranchId).Cat_PlazaId_FK;

            try
            {
                return Json(_IComboBox.GetUserSellersAndSupervisor(companyId, BranchId));
            }
            catch { return Json(0); }
        }

        public ActionResult GetMissing()
        {
            try
            {
                ICollection<GenericCatalogVM> Lst = new List<GenericCatalogVM>();



                var data = _MissingRepository.FindBy(x => x.Active == true && x.Cat_CompanyId_FK == CurrentCompanyId);
                if (data == null)
                    return Json(0);

                foreach (var item in data)
                    Lst.Add(new GenericCatalogVM(item));

                return Json(Lst);

            }
            catch (Exception wex)
            {

                return Json(0);
            }
        }


        public ActionResult SaveMissing(int InventoryId, List<Dictionary<string, object>> model)
        {
            try
            {
                foreach (var group in model)
                {
                    int Inventory = InventoryId;
                    int catMissingId = Convert.ToInt32(group["id"]); // Obtener el ID del elemento faltante
                    decimal quantity = Convert.ToDecimal(group["quantity"]); // Obtener la cantidad del elemento faltante


                    var _Inventory = _InventoryRepository.GetSingle(a => a.Id == Inventory);
                    if (_Inventory == null)
                        return Json(0);

                    var Data = _InventoryDifferenceRepository.GetSingle(x => x.Inv_InventoryId_FK == InventoryId && x.Cat_MissingId_FK == catMissingId);
                    InventoryDifference NewCount = new InventoryDifference();
                    if (Data == null)
                    {
                        NewCount.UpdateInventoryDifference(Inventory, null, null, null, null, quantity, CurrentUserId, true, catMissingId, null);
                        _InventoryDifferenceRepository.Add(NewCount);
                    }
                    else
                    {
                        Data.ToPay = quantity;
                        Data.Modified_Date = DateTime.Now;
                        Data.Modified_User = CurrentUserId;
                        _InventoryDifferenceRepository.Edit(Data);
                    }







                    _unitOfWork.Commit();




                }

                var _DataInventory = _InventoryRepository.GetSingle(a => a.Id == InventoryId);
                _DataInventory.Sys_InventoryStatusId_FK = 11;
                _DataInventory.Modified_Date = DateTime.Now;
                _DataInventory.Modified_User = CurrentUserId;
                _InventoryRepository.Edit(_DataInventory);
                _unitOfWork.Commit();

                return Json(1);

            }
            catch (Exception ex)
            {

                return Json(0);
            }
        }



        public ActionResult UpdateStock(int Id)
        {
            try
            {
                var WarehouseId = _InventoryRepository.GetSingle(x => x.Id == Id).WHS_WarehouseId_FK;
                var TableAudit = _InventoryItemRepository.FindBy(x => x.Inv_InventoryId_FK == Id).ToList();
                var Ids = new int[] { WarehouseId };

                //no seriados
                var WhsNoSeries = _Warehouse_LotItemRepository.GetWarehouse_LotItemsV2(CurrentCompanyId, Ids, null, null, null, null,
                   null, null, null, true, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null)
                    .Where(a => !a.Warehouse_Lot.WarehouseItem.Article.Serialized).ToList();


                var prduct = WhsNoSeries.Where(x => x.ArticleCode == "66297");

                List<InventoryItem> Items = new List<InventoryItem>();

                if (WhsNoSeries.Any())
                {
                    var noSeriesDict = new Dictionary<int, int>();

                    foreach (var item in WhsNoSeries)
                    {
                        if (noSeriesDict.ContainsKey(item.Warehouse_Lot.WarehouseItem.Id))
                        {
                            noSeriesDict[item.Warehouse_Lot.WarehouseItem.Id] += (int)(item.CurrentQuantity + (item.Warehouse_Reserved?.Quantity ?? 0));
                        }
                        else
                        {
                            noSeriesDict[item.Warehouse_Lot.WarehouseItem.Id] = (int)(item.CurrentQuantity + (item.Warehouse_Reserved?.Quantity ?? 0));
                        }
                    }

                    foreach (var kvp in noSeriesDict)
                    {
                        Items.Add(new InventoryItem()
                        {
                            Inv_InventoryId_FK = Id,
                            WHS_WarehouseItemId_FK = kvp.Key,
                            CurrentQuantity = kvp.Value,
                            Created_User = CurrentUserId,
                            Created_Date = DateTime.Now
                        });
                    }
                }

                ///seiados
                var Warehouse_LotItem = _Warehouse_LotItemRepository.GetWarehouse_LotItemsV2(CurrentCompanyId, Ids, null, null, null, null,
                    null, null, null, true, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null)
                    .Where(a => a.Warehouse_Lot.WarehouseItem.Article.Serialized).ToList();


                foreach (var item in Warehouse_LotItem)
                {
                    var lotItemParent = Utilities.GetLotItemParent(item);
                    Items.Add(new InventoryItem()
                    {
                        WHS_WarehouseLotItem_OriginalId_FK = item.Id,
                        WHS_WarehouseLotItem_ParentId_FK = lotItemParent.Id,
                        CurrentQuantity = item.CurrentQuantity + (item.Warehouse_Reserved?.Quantity ?? 0),
                        Created_User = CurrentUserId,
                        Created_Date = DateTime.Now,
                        NoSerie = item.NoSerie
                    });
                }

                var processedItemIds = new HashSet<int>();

                foreach (var item in Items)
                {
                    var auditItems = TableAudit.Where(x =>
                        (item.WHS_WarehouseLotItem_OriginalId_FK == null || x.WHS_WarehouseLotItem_OriginalId_FK == item.WHS_WarehouseLotItem_OriginalId_FK
                        || x.WHS_WarehouseLotItem_ParentId_FK == item.WHS_WarehouseLotItem_ParentId_FK) &&
                        (item.WHS_WarehouseItemId_FK == null || x.WHS_WarehouseItemId_FK == item.WHS_WarehouseItemId_FK) &&
                        x.Inv_InventoryId_FK == Id).ToList();


                    if (auditItems != null && auditItems.Any())
                    {
                        foreach (var auditItem in auditItems)
                        {
                            auditItem.CurrentQuantity = item.CurrentQuantity;
                            auditItem.WHS_WarehouseLotItem_OriginalId_FK = item.WHS_WarehouseLotItem_OriginalId_FK;
                            auditItem.Modified_User = CurrentUserId;
                            auditItem.Modified_Date = DateTime.Now;
                            _InventoryItemRepository.Edit(auditItem);
                            processedItemIds.Add(auditItem.Id);
                        }
                    }
                    else
                    {
                        InventoryItem newItem = new InventoryItem
                        {
                            Inv_InventoryId_FK = Id,
                            WHS_WarehouseItemId_FK = item.WHS_WarehouseItemId_FK,
                            WHS_WarehouseLotItem_OriginalId_FK = item.WHS_WarehouseLotItem_OriginalId_FK,
                            WHS_WarehouseLotItem_ParentId_FK = item.WHS_WarehouseLotItem_ParentId_FK,
                            CurrentQuantity = item.CurrentQuantity,
                            Created_User = CurrentUserId,
                            Created_Date = DateTime.Now,
                        };
                        _InventoryItemRepository.Add(newItem);
                        _unitOfWork.Commit();
                    }
                }

                foreach (var auditItem in TableAudit)
                {
                    if (!processedItemIds.Contains(auditItem.Id))
                    {
                        auditItem.CurrentQuantity = 0;
                        auditItem.Modified_User = CurrentUserId;
                        auditItem.Modified_Date = DateTime.Now;
                        _InventoryItemRepository.Edit(auditItem);
                    }
                }

                _unitOfWork.Commit();
                return Json(1);
            }
            catch (Exception ex)
            {

                return Json(0);
            }
        }

        //[HttpPost]
        //public ActionResult GetSuggestions(int id)
        //{
        //    try
        //    {
        //        var dataSerie = _InventoryItemRepository.FindBy(x => x.Inv_InventoryId_FK == id && x.Warehouse_LotItem_Original.Warehouse_Lot.WarehouseItem.Article.Serialized == true).ToList();
        //        var dataNoSerie = _InventoryItemRepository.FindBy(x => x.Inv_InventoryId_FK == id && x.WarehouseItem.Article.Serialized == false).ToList();

        //        if (dataSerie == null || dataNoSerie == null)
        //            return Json(0, JsonRequestBehavior.AllowGet);

        //        List<object> Lst_Items = new List<object>();

        //        foreach (var item in dataSerie)
        //        {
        //            var ItemUnique = item.Warehouse_LotItem_Original.ArticleFullName;
        //            var Code = item.Warehouse_LotItem_Original.ArticleCode;
        //            Lst_Items.Add(ItemUnique);
        //        }

        //        foreach (var item in dataNoSerie)
        //        {

        //            var namedataNoSerie = string.Format("{0}-{1}-{2}-{3}-{4}-{5}",
        //                                                            item.WarehouseItem.Article.Code,
        //                                                            item.WarehouseItem.Article.Name,
        //                                                            item.WarehouseItem.Article.Classification_1?.Name,
        //                                                            item.WarehouseItem.Article.Classification_2?.Name,
        //                                                            item.WarehouseItem.Article.Description,
        //                                                            item.WarehouseItem.Article.Cat_Brand?.Name
        //                                                            );
        //            var code = item.WarehouseItem.Article.Code;


        //            Lst_Items.Add(namedataNoSerie, code);
        //        }

        //        return Json(Lst_Items);
        //    }
        //    catch (Exception)
        //    {
        //        return Json(0, JsonRequestBehavior.AllowGet);
        //    }
        //}

        public ActionResult GetSuggestions(int id)
        {
            try
            {
                var dataSerie = _InventoryItemRepository.FindBy(x => x.Inv_InventoryId_FK == id && x.Warehouse_LotItem_Original.Warehouse_Lot.WarehouseItem.Article.Serialized == true).ToList();
                var dataNoSerie = _InventoryItemRepository.FindBy(x => x.Inv_InventoryId_FK == id && x.WarehouseItem.Article.Serialized == false).ToList();

                if (dataSerie == null || dataNoSerie == null)
                    return Json(0, JsonRequestBehavior.AllowGet);

                List<object> Lst_Items = new List<object>();

                foreach (var item in dataSerie)
                {
                    var ItemUnique = item.Warehouse_LotItem_Original.ArticleFullName;
                    var Code = item.Warehouse_LotItem_Original.ArticleCode;

                    var resultItem = new
                    {
                        namedataNoSerie = ItemUnique,
                        code = Code
                    };

                    Lst_Items.Add(resultItem);
                }

                foreach (var item in dataNoSerie)
                {
                    var namedataNoSerie = string.Format("{0}-{1}-{2}-{3}-{4}-{5}",
                                                            item.WarehouseItem.Article.Code,
                                                            item.WarehouseItem.Article.Name,
                                                            item.WarehouseItem.Article.Classification_1?.Name,
                                                            item.WarehouseItem.Article.Classification_2?.Name,
                                                            item.WarehouseItem.Article.Description,
                                                            item.WarehouseItem.Article.Cat_Brand?.Name
                                                            );
                    var code = item.WarehouseItem.Article.Code;

                    var resultItem = new
                    {
                        namedataNoSerie = namedataNoSerie,
                        code = code
                    };

                    Lst_Items.Add(resultItem);
                }

                return Json(Lst_Items, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                // Manejo de la excepción (puedes agregar logging aquí si es necesario)
                return Json(new { error = ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }

        //public ActionResult ExportToCsv(string csvData, string fileName)
        //{
        //    var fileNameWithExtension = $"{fileName}.csv";
        //    var byteArray = Encoding.UTF8.GetBytes(csvData);
        //    var stream = new MemoryStream(byteArray);
        //    return File(stream, "text/csv", fileNameWithExtension);
        //}


        public ActionResult ExportToExcel(string[][] data, string fileName)
        {
            var fileNameWithExtension = $"{fileName}.xls";
            var sb = new StringBuilder();

            sb.AppendLine("<html>");
            sb.AppendLine("<head><meta charset=\"UTF-8\"></head>");
            sb.AppendLine("<body>");
            sb.AppendLine("<table border='1' cellpadding='5' cellspacing='0'>");

            foreach (var row in data)
            {
                sb.AppendLine("<tr>");
                foreach (var cell in row)
                {

                    sb.AppendLine($"<td>{System.Web.HttpUtility.HtmlEncode(cell)}</td>");
                }
                sb.AppendLine("</tr>");
            }

            sb.AppendLine("</table>");
            sb.AppendLine("</body>");
            sb.AppendLine("</html>");

            var byteArray = Encoding.UTF8.GetBytes(sb.ToString());
            var stream = new MemoryStream(byteArray);

            return File(stream, "application/vnd.ms-excel", fileNameWithExtension);
        }

        #endregion

        #region PDF


        public ActionResult Resume_PDF(int Id)
        {
            PDFResumeVM VM = new PDFResumeVM();
            try
            {
                var data = _InventoryRepository.GetSingle(a => a.Id == Id);

                if (data == null)
                    return RedirectToAction("Index");
                VM = new PDFResumeVM(data);
                VM.Img = false;
            }
            catch { return RedirectToAction("Index"); }

            var Builder = new PDFResult(this, "PDFResume", VM, false, "");
            return Builder.GetPdf();
        }

        #endregion

        public ActionResult Upload()
        {
            List<string> result = new List<string>();
            int ID = Convert.ToInt32(Request.Form["ID"]);
            Inventory BC = _InventoryRepository.GetSingle(s => s.Id == ID);

            try
            {
                for (int i = 0; i < Request.Files.Count; i++)
                {
                    HttpPostedFileBase file = Request.Files[i];
                    int fileSize = file.ContentLength;
                    string fileName = file.FileName;
                    string mimeType = file.ContentType;
                    System.IO.Stream fileStream = file.InputStream;

                    string FileDirect = CurrentPathFiles + CurrentCompanyId + @"\InventoryAudit\" + BC.Id + @"\";

                    if (!Directory.Exists(FileDirect))
                    {
                        Directory.CreateDirectory(FileDirect);
                    }

                    file.SaveAs(FileDirect + fileName);

                    InventoryFile NewFiles = new InventoryFile();
                    NewFiles.Created_User = CurrentUserId;
                    NewFiles.Created_Date = DateTime.Now;
                    NewFiles.Name = fileName;
                    BC.InventoryFile.Add(NewFiles);


                    if (mimeType != "image/jpeg" && mimeType != "image/png")
                    {
                        BC.Sys_InventoryStatusId_FK = 8;
                    }

                }
                BC.Modified_Date = DateTime.Now;
                BC.Modified_User = CurrentUserId;
                _InventoryRepository.Edit(BC);

                _unitOfWork.Commit();
                return Content("1", "text/plain");
            }
            catch
            {
                return Content(Resource.Error, "text/plain");
            }
        }


        #region Prvate

        private void GetViewBags()
        {

            ViewBag.Warehouse = _IComboBox.GetWarehouse(CurrentCompanyId, null);
            ViewBag.WarehouseActive = _IComboBox.GetWarehouse(CurrentCompanyId, true);
            ViewBag.TypeInventory = CbmTypeInventory;
            ViewBag.Status = CbmStatus;



            ViewBag.Zone = _IComboBox.GetZone(CurrentCompanyId, true);
            ViewBag.Division = _IComboBox.GetDivision(CurrentCompanyId, true);
            ViewBag.Plaza = _IComboBox.GetPlaza(CurrentCompanyId, true);
            ViewBag.BranchClassification = _IComboBox.GetBranchClassification(CurrentCompanyId, true);
            ViewBag.BranchType = _IComboBox.GetBranchType(CurrentCompanyId, true);
            ViewBag.State = _IComboBox.GetState(1, true);


            ViewBag.Group = _IComboBox.GetGroup(CurrentCompanyId, true);
            //ViewBag.SubGroup = _IComboBox.GetSubGroup(null, true);
            //ViewBag.ThirdGroup = _IComboBox.GetThirdGroup(null, true);

            ViewBag.GroupDays = _IComboBox.GetGroupDays();
            ViewBag.Semaforo = CbmSemaforo;
            ViewBag.Analisis_AuditInventarios = (User.IsInRole("POS_AuditoriaAnalisis") || User.IsInRole("Admin"));
        }

        private IEnumerable<SelectListItem> CbmStatus
        {
            get
            {
                yield return new SelectListItem { Text = Resource.Initiated, Value = "1" };
                yield return new SelectListItem { Text = "Conteo", Value = "2" };
                yield return new SelectListItem { Text = Resource.Resume, Value = "7" };
                yield return new SelectListItem { Text = Resource.Authorized, Value = "8" };
                yield return new SelectListItem { Text = Resource.UploadFiles, Value = "9" };
                yield return new SelectListItem { Text = Resource.Conciliate, Value = "5" };
                yield return new SelectListItem { Text = Resource.Cancelled, Value = "6" };

            }
        }
        private IEnumerable<SelectListItem> CbmTypeInventory
        {
            get
            {
                yield return new SelectListItem { Text = Resource.Audit, Value = "4" };
                yield return new SelectListItem { Text = "Pre " + Resource.Inventory, Value = "5" };
            }
        }


        private IEnumerable<SelectListItem> CbmSemaforo
        {
            get
            {
                yield return new SelectListItem { Text = "A", Value = "0" };
                yield return new SelectListItem { Text = "C", Value = "1" };
                yield return new SelectListItem { Text = "X", Value = "2" };
            }
        }



        private List<InventoryArticleVM> GetItemsLocal(int? Type, int? Class, int? Brand, int? GroupId, int? SubgroupId, int? Cl1, int? Cl2, int? Cl3, int? Cl4, int? Cl5, int? Group3Id)
        {



            var PriceListItems = new List<InventoryArticleVM>();
            List<int> TypeP = new List<int>
                {
                    2,7
                };

            _ItemsRepository.GetArticles(CurrentCompanyId, Type, Class, GroupId, SubgroupId, TypeP, Brand, null, Cl1, Cl2, Cl3, Cl4, Cl5, true, Group3Id)
                            .ToList()
                            .ForEach(item => PriceListItems.Add(new InventoryArticleVM()
                            {
                                ArticleId = item.Id,
                                ArticleDescription = string.Format("{0} || {1} || {1}", item.Code, item.Name, item.Description),
                            }));
            return PriceListItems;
        }


        #endregion

        #region helpers
        int numeroSemana(DateTime time)
        {
            DayOfWeek day = CultureInfo.InvariantCulture.Calendar.GetDayOfWeek(time);
            if (day >= DayOfWeek.Monday && day <= DayOfWeek.Wednesday)
            {
                time = time.AddDays(3);
            }
            return CultureInfo.InvariantCulture.Calendar.GetWeekOfYear(time, CalendarWeekRule.FirstFourDayWeek, DayOfWeek.Monday);
        }
        static DateTime primerDíaSemana(int year, int weekOfYear, System.Globalization.CultureInfo ci)
        {
            DateTime jan1 = new DateTime(year, 1, 1);
            int daysOffset = (int)ci.DateTimeFormat.FirstDayOfWeek - (int)jan1.DayOfWeek;
            DateTime firstWeekDay = jan1.AddDays(daysOffset);
            int firstWeek = ci.Calendar.GetWeekOfYear(jan1, ci.DateTimeFormat.CalendarWeekRule, ci.DateTimeFormat.FirstDayOfWeek);
            if ((firstWeek <= 1 || firstWeek >= 52) && daysOffset >= -3)
            {
                weekOfYear -= 1;
            }
            return firstWeekDay.AddDays(weekOfYear * 7);
        }
        DateTime getMonday(DateTime fecha)
        {
            var noSemana = numeroSemana(fecha);
            var semana = primerDíaSemana(noSemana == 52 ? fecha.AddYears(-1).Year : fecha.Year, noSemana, CultureInfo.CurrentCulture);
            var lunes = semana.AddDays(1);
            return lunes;
            //return string.Format("Semana {0} de {1} = {2}-{3}", noSemana, fecha.Year, lunes.ToShortDateString(), domingo.ToShortDateString());
        }
        DateTime getSunday(DateTime fecha)
        {
            var noSemana = numeroSemana(fecha);
            var semana = primerDíaSemana(noSemana == 52 ? fecha.AddYears(-1).Year : fecha.Year, noSemana, CultureInfo.CurrentCulture);
            var domingo = semana.AddDays(7);
            return domingo;
        }
        #endregion


        #region Reporte

        public ActionResult ReportInventory()
        {

            ViewBag.Warehouse = _IComboBox.GetWarehouse(CurrentCompanyId, true);
            var Inventory = new List<Inventory>();
            List<ReportInventoryVM> Result = new List<ReportInventoryVM>();
            ViewBag.Zone = _IComboBox.GetZone(CurrentCompanyId, true);
            ViewBag.Division = _IComboBox.GetDivision(CurrentCompanyId, true);
            ViewBag.Plaza = _IComboBox.GetPlaza(CurrentCompanyId, true);
            ViewBag.State = _IComboBox.GetState(1, true);
            ViewBag.CityId = "";
            ViewBag.PlazaId = "";
            try
            {
                DateTime StartDate = getMonday(DateTime.Now);
                DateTime EndDate = getSunday(DateTime.Now);

                if (User.IsInRole("POS_Supervisor"))
                {
                    Inventory = _InventoryRepository.GetAll()
                     .Where(w => (w.Created_Date >= StartDate && w.Created_Date <= EndDate)
                       && w.Warehouse.Cat_PlazaId_FK == CurrentUserPlazaId).ToList();

                    ViewBag.Plaza = _IComboBox.GetPlaza(CurrentCompanyId, true).Where(w => w.Value == CurrentUserPlazaId + "");

                    List<ViewModels.Warehouses.WarehouseVM> WVM = new List<ViewModels.Warehouses.WarehouseVM>();
                    foreach (var w in _WarehouseRepository.GetAll().Where(w => w.Cat_PlazaId_FK == CurrentUserPlazaId && w.Active == true && w.Cat_CompanyId_FK == CurrentCompanyId && w.BranchType.Code == "2"))
                    {
                        WVM.Add(new ViewModels.Warehouses.WarehouseVM(w));
                    }
                    ViewBag.Warehouse = WVM.OrderBy(x => x.Code);
                }
                else
                {
                    Inventory = _InventoryRepository.GetAll()
                     .Where(w => (w.Created_Date >= StartDate && w.Created_Date <= EndDate)).ToList();

                    List<ViewModels.Warehouses.WarehouseVM> WVM = new List<ViewModels.Warehouses.WarehouseVM>();
                    foreach (var w in _WarehouseRepository.GetAll().Where(w => w.Active == true && w.Cat_CompanyId_FK == CurrentCompanyId && w.BranchType.Code == "2"))
                    {
                        WVM.Add(new ViewModels.Warehouses.WarehouseVM(w));
                    }
                    ViewBag.Warehouse = WVM;
                }

                for (int i = 0; i < 7; i++)
                {
                    ReportInventoryVM RB = new ReportInventoryVM();
                    var dayOfWeek = StartDate.AddDays(i).DayOfWeek;
                    var dayOfWeekCode = ((int)dayOfWeek == 0) ? 7 : (int)dayOfWeek;
                    RB.DayWeek = StartDate.AddDays(i);
                    RB.Inventory = new List<InventoryVM>();
                    DateTime EndDateW = RB.DayWeek.AddHours(23).AddMinutes(59);

                    foreach (var I in Inventory.Where(w => (w.InventoryItem.Any(b =>
                       ((b.Warehouse_LotItem_Parent.Warehouse_Lot.WarehouseItem.Article.SubGroup.Group.PreInventory == true)
                        &&
                        (b.Warehouse_LotItem_Parent.Warehouse_Lot.WarehouseItem.Article.SubGroup.Group.Cat_SysGroupDaysId_FK == dayOfWeekCode)
                        ||
                        (b.Warehouse_LotItem_Parent.Warehouse_Lot.WarehouseItem.Article.SubGroup.PreInventory == true)
                        &&
                        (b.Warehouse_LotItem_Parent.Warehouse_Lot.WarehouseItem.Article.SubGroup.Cat_SysGroupDaysId_FK == dayOfWeekCode)


                        )
                    )) && w.Sys_TypeInventoryId_FK == 5 && w.Sys_InventoryStatusId_FK != 6))
                    {
                        RB.Inventory.Add(new InventoryVM(I, null));
                    }
                    Result.Add(RB);
                }


            }
            catch { }

            return View(Result);

        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult ReportInventory(DateTime Week, int? Zone, int? Division,
            int? State, int? City,
            int? Plaza)
        {

            ViewBag.Warehouse = _IComboBox.GetWarehouse(CurrentCompanyId, true);
            var Inventory = new List<Inventory>();
            List<ReportInventoryVM> Result = new List<ReportInventoryVM>();
            ViewBag.Zone = _IComboBox.GetZone(CurrentCompanyId, true);
            ViewBag.Division = _IComboBox.GetDivision(CurrentCompanyId, true);
            ViewBag.Plaza = _IComboBox.GetPlaza(CurrentCompanyId, true);
            ViewBag.BranchClassification = _IComboBox.GetBranchClassification(CurrentCompanyId, true);
            ViewBag.BranchType = _IComboBox.GetBranchType(CurrentCompanyId, true);
            ViewBag.State = _IComboBox.GetState(1, true);

            ViewBag.CityId = City;
            ViewBag.PlazaId = Plaza;
            try
            {
                DateTime StartDate = getMonday(Week);
                DateTime EndDate = getSunday(Week);

                if (User.IsInRole("POS_Supervisor"))
                {
                    Inventory = _InventoryRepository.GetAll()
                     .Where(w => (w.Created_Date >= StartDate && w.Created_Date <= EndDate)
                       && w.Warehouse.Cat_PlazaId_FK == CurrentUserPlazaId).ToList();

                    ViewBag.Plaza = _IComboBox.GetPlaza(CurrentCompanyId, true).Where(w => w.Value == CurrentUserPlazaId + "");

                    List<ViewModels.Warehouses.WarehouseVM> WVM = new List<ViewModels.Warehouses.WarehouseVM>();
                    foreach (var w in _WarehouseRepository.GetAll().Where(w => w.Cat_PlazaId_FK == CurrentUserPlazaId && w.Active == true && w.Cat_CompanyId_FK == CurrentCompanyId
                     && (Zone == null || w.Cat_ZoneId_FK == Zone)
                    && (Division == null || w.Cat_DivisionId_FK == Division)
                    && (State == null || w.City.Cat_StateId_FK == State)
                    && (City == null || w.Cat_CityId_FK == City)))
                    {
                        WVM.Add(new ViewModels.Warehouses.WarehouseVM(w));
                    }
                    ViewBag.Warehouse = WVM.OrderBy(x => x.Code);
                }
                else
                {
                    Inventory = _InventoryRepository.GetAll()
                     .Where(w => (w.Created_Date >= StartDate && w.Created_Date <= EndDate)).ToList();

                    List<ViewModels.Warehouses.WarehouseVM> WVM = new List<ViewModels.Warehouses.WarehouseVM>();
                    foreach (var w in _WarehouseRepository.GetAll().Where(w => w.Active == true && w.Cat_CompanyId_FK == CurrentCompanyId
                     && (Zone == null || w.Cat_ZoneId_FK == Zone)
                    && (Division == null || w.Cat_DivisionId_FK == Division)
                    && (Plaza == null || w.Cat_PlazaId_FK == Plaza)
                    && (State == null || w.City.Cat_StateId_FK == State)
                    && (City == null || w.Cat_CityId_FK == City)))
                    {
                        WVM.Add(new ViewModels.Warehouses.WarehouseVM(w));
                    }
                    ViewBag.Warehouse = WVM;
                }

                for (int i = 0; i < 7; i++)
                {
                    ReportInventoryVM RB = new ReportInventoryVM();
                    var dayOfWeek = StartDate.AddDays(i).DayOfWeek;
                    var dayOfWeekCode = ((int)dayOfWeek == 0) ? 7 : (int)dayOfWeek;
                    RB.DayWeek = StartDate.AddDays(i);
                    RB.Inventory = new List<InventoryVM>();
                    DateTime EndDateW = RB.DayWeek.AddHours(23).AddMinutes(59);

                    foreach (var I in Inventory.Where(w => (w.InventoryItem.Any(b =>
                       ((b.Warehouse_LotItem_Parent.Warehouse_Lot.WarehouseItem.Article.SubGroup.Group.PreInventory == true)
                        &&
                        (b.Warehouse_LotItem_Parent.Warehouse_Lot.WarehouseItem.Article.SubGroup.Group.Cat_SysGroupDaysId_FK == dayOfWeekCode)
                        ||
                        (b.Warehouse_LotItem_Parent.Warehouse_Lot.WarehouseItem.Article.SubGroup.PreInventory == true)
                        &&
                        (b.Warehouse_LotItem_Parent.Warehouse_Lot.WarehouseItem.Article.SubGroup.Cat_SysGroupDaysId_FK == dayOfWeekCode)


                        )
                    )) && w.Sys_TypeInventoryId_FK == 5 && w.Sys_InventoryStatusId_FK != 6))  /// && w.Created_Date>=RB.DayWeek && w.Created_Date<=EndDate
                    {
                        RB.Inventory.Add(new InventoryVM(I, null));
                    }
                    Result.Add(RB);
                }


            }
            catch { }

            return View(Result);

        }


        #endregion



        public void ADDFALTANTESCOUNT(int Inventory)
        {
            try
            {

                var ListSeriados = _InventoryItemRepository
                    .FindBy(x => x.Inv_InventoryId_FK == Inventory && x.WHS_WarehouseItemId_FK == null)
                    .Select(c => c.Warehouse_LotItem_Parent.Folio)
                    .ToList();

                var ListNoSeriados = _InventoryItemRepository
                    .FindBy(x => x.Inv_InventoryId_FK == Inventory && x.WHS_WarehouseItemId_FK != null)
                    .Select(c => c.WHS_WarehouseItemId_FK)
                    .ToList();


                var existingCounts = _InventoryCountRepository
                    .FindBy(x => x.Inv_InventoryId_FK == Inventory)
                    .ToList();


                var lotItemDict = existingCounts
                    .Where(x => x.WHS_WarehouseLotItemId_FK != null)
                .Select(a => a.WHS_WarehouseLotItemId_FK.Value);
                //.Where(x => x.WHS_WarehouseLotItemId_FK != null)
                //.ToDictionary(x => x.WHS_WarehouseLotItemId_FK.Value);

                //var warehouseItemDict = existingCounts
                //    .Where(x => x.WHS_WarehouseItemId_FK != null)
                //    .ToDictionary(x => x.WHS_WarehouseItemId_FK.Value);



                var warehouseItemDict = existingCounts
                    .Where(x => x.WHS_WarehouseItemId_FK != null)
                    .Select(a => a.WHS_WarehouseItemId_FK.Value);
                //.Where(x => x.WHS_WarehouseItemId_FK != null)
                //.GroupBy(x => x.WHS_WarehouseItemId_FK.Value)
                //.ToDictionary(g => g.Key, g => g.First());


                List<Warehouse_LotItem> LotItemsList = new List<Warehouse_LotItem>();



                List<InventoryCount> NewInventoryCount = new List<InventoryCount>();

                NewInventoryCount = _Warehouse_LotItemRepository.FindBy(a => ListSeriados.Contains(a.Folio) && !lotItemDict.Contains(a.Id))
                                              .ToList()
                                              .Select(LotItem => new InventoryCount()
                                              {
                                                  Inv_InventoryId_FK = Inventory,
                                                  WHS_WarehouseLotItemId_FK = LotItem.Id,
                                                  Count1 = 0,
                                                  Price = LotItem.Warehouse_Lot.WarehouseItem.Warehouse.PriceList?.PriceListItems?.Where(l => l.Cat_ItemId_FK == LotItem.Warehouse_Lot.WarehouseItem.Cat_ArticleId_FK)
                                                                                                 .Select(c => c.Price)
                                                                                                 .DefaultIfEmpty(0).FirstOrDefault(),
                                                  Created_User = CurrentUserId,
                                                  Created_Date = DateTime.UtcNow,
                                                  UserId_FK_Count1 = CurrentUserId,
                                                  Date_Count1 = DateTime.UtcNow,
                                                  Shelf = "A1",
                                              }).ToList();



                var warehouseItem = _WarehouseItemRepository.FindBy(w => ListNoSeriados.Contains(w.Id) && !warehouseItemDict.Contains(w.Id))
                                                            .ToList()
                                                            .Select(a => new InventoryCount()
                                                            {
                                                                Inv_InventoryId_FK = Inventory,
                                                                WHS_WarehouseItemId_FK = a.Id,
                                                                Count1 = 0,
                                                                Price = a.Warehouse.PriceList?.PriceListItems?.Where(l => l.Cat_ItemId_FK == a.Cat_ArticleId_FK)
                                                                                                 .Select(c => c.Price)
                                                                                                 .DefaultIfEmpty(0).FirstOrDefault(),
                                                                Created_User = CurrentUserId,
                                                                Created_Date = DateTime.UtcNow,
                                                                UserId_FK_Count1 = CurrentUserId,
                                                                Date_Count1 = DateTime.UtcNow,
                                                                Shelf = "A1"
                                                            }).ToList();

                if (warehouseItem.Count > 0)
                    NewInventoryCount.AddRange(warehouseItem);


                _InventoryCountRepository.AddRange(NewInventoryCount);



                _unitOfWork.Commit();
            }
            catch (Exception ex)
            {
                // Manejo de excepciones
                throw;
            }
        }



        //#region AddInventory
        //public int EntryVale(int? WarehouseItemId,int? WarehouseLotItemId, int ArticleId, decimal Quantity, decimal UnitCost, string Shelf, string Serie, DateTime? ExpirationDate, int Inv_CountId)
        //{ 
        //    Warehouse_Lot Lot = new Warehouse_Lot();
        //    Adjust NewAdjust = new Adjust();
        //    try
        //    { 
        //        List<CI_InventoryVM> lst_dataCI = new List<CI_InventoryVM>();
        //        Model.Article Article = _ArticleRepository.GetSingle(a => a.Id == ArticleId);  
        //        int NextLot = _Warehouse_LotRepository.NextLot(CurrentCompanyId); 
        //        lst_dataCI.Add(new CI_InventoryVM()
        //        {
        //            Index = 1,
        //            Article = Article,
        //            Lot = NextLot,
        //            Quantity = Quantity,
        //            UnitCost = UnitCost,
        //            Shelf = Shelf,
        //            ExpirationDate = ExpirationDate,
        //            NoSerie = Serie,

        //        });

        //        using (TransactionScope scope = new TransactionScope(TransactionScopeOption.RequiresNew, new TimeSpan(1, 0, 0)))
        //        {
        //            foreach (var item_CI in lst_dataCI.AsParallel())
        //            {
        //                try
        //                {
        //                    if (WarehouseItemId != null)
        //                    {
        //                        #region WarehouseItem

        //                        var WarehouseItem = _WarehouseItemRepository.GetSingle(a => a.Id == WarehouseItemId.Value);

        //                        var aftherQuantity = WarehouseItem.Quantity;
        //                        var NewQuantity = WarehouseItem.Quantity + item_CI.Quantity;
        //                        WarehouseItem.ChangeQuantityWarehouseItem(NewQuantity, CurrentUserId);
        //                        #endregion

        //                        #region Lot an LotItem

        //                        Lot = new Warehouse_Lot()
        //                        {
        //                            WHS_WarehouseItemId_FK = WarehouseItem.Id
        //                            ,
        //                            Lot = item_CI.Lot
        //                            ,
        //                            TemporaryImport = false
        //                            ,
        //                            UnitCost = item_CI.UnitCost
        //                            ,
        //                            IntegratedCost = true
        //                            ,
        //                            Created_User = CurrentUserId
        //                            ,
        //                            Created_Date = DateTime.Now
        //                        };

        //                        Warehouse_LotItem NewLotItem = new Warehouse_LotItem()
        //                        {
        //                            Folio = _Warehouse_LotItemRepository.NextFolio()
        //                            ,
        //                            Quantity = item_CI.Quantity
        //                            ,
        //                            CurrentQuantity = item_CI.Quantity
        //                            ,
        //                            ExpireDate = item_CI.ExpirationDate
        //                            ,
        //                            Shelf = item_CI.Shelf
        //                            ,
        //                            Finished = false
        //                            ,
        //                            Created_User = CurrentUserId
        //                            ,
        //                            Created_Date = DateTime.Now,
        //                            NoSerie = item_CI.NoSerie,
        //                        };

        //                        Lot.WHS_WarehouseItemId_FK = WarehouseItem.Id;
        //                        Lot.Warehouse_LotItem.Add(NewLotItem);

        //                        #endregion

        //                        #region AverageCost

        //                        decimal CurrentAverageCost = item_CI.Article.AverageCost;

        //                        decimal AllCurrentQuantity = WarehouseItem.Quantity;

        //                        decimal RealAllCurrentQuantity = AllCurrentQuantity - item_CI.Quantity;
        //                        decimal CurrentCallAverageCost = item_CI.Article.AverageCost * RealAllCurrentQuantity;

        //                        var AverageCost = item_CI.UnitCost * item_CI.Quantity;

        //                        decimal NewAverageCost = (AverageCost + CurrentCallAverageCost) / (RealAllCurrentQuantity + item_CI.Quantity);

        //                        item_CI.Article.AverageCost = NewAverageCost;
        //                        item_CI.Article.Modified_User = CurrentUserId;
        //                        item_CI.Article.Modified_Date = DateTime.Now;

        //                        _ArticleRepository.Edit(item_CI.Article);

        //                        #endregion

        //                        #region Historical


        //                        int FolioAj = _AdjustRepository.NextFolio(_CompanyRepository, CurrentCompanyId);
        //                        NewAdjust.AddAdjust(FolioAj, Lot.Warehouse_LotItem.FirstOrDefault(), true, UnitCost, Quantity, CurrentCompanyId, CurrentUserId);
        //                        NewAdjust.Inv_InventoryCountId_Fk = Inv_CountId;
        //                        Lot.Warehouse_LotItem.FirstOrDefault().Adjust.Add(NewAdjust); 
        //                        WarehouseItem.Warehouse_Lot.Add(Lot);
        //                        _unitOfWork.Commit();

        //                        var GeneralQuantity = WarehouseItem.Quantity - item_CI.Quantity;
        //                        Warehouse_Historical NewHistorical = new Warehouse_Historical();
        //                        NewHistorical.AddWarehouseHistorical(NewLotItem, 4, NewAdjust.Id, aftherQuantity, item_CI.Quantity, true, CurrentUserId, NewAdjust.Folio, GeneralQuantity, CurrentAverageCost, item_CI.Article.AverageCost);
        //                        NewHistorical.Created_Date = DateTime.Now; 
        //                        Lot.Warehouse_LotItem.FirstOrDefault().Warehouse_Historical.Add(NewHistorical);

        //                        #endregion
        //                    }
        //                    else if (WarehouseLotItemId != null)
        //                    { 
        //                        var WarehouseLotItem = _Warehouse_LotItemRepository.GetSingle(a => a.Id == WarehouseLotItemId.Value);

        //                        #region WarehouseItem

        //                        var WarehouseItem = WarehouseLotItem.Warehouse_Lot.WarehouseItem;
        //                        var aftherQuantity = WarehouseItem.Quantity;
        //                        var NewQuantity = WarehouseItem.Quantity + item_CI.Quantity;
        //                        WarehouseItem.ChangeQuantityWarehouseItem(NewQuantity, CurrentUserId);
        //                        #endregion

        //                        #region Lot an LotItem
        //                        WarehouseLotItem.CurrentQuantity = item_CI.Quantity;
        //                        WarehouseLotItem.Finished = false;
        //                        #endregion 

        //                        #region AverageCost

        //                        decimal CurrentAverageCostLI = item_CI.Article.AverageCost;

        //                        decimal AllCurrentQuantityLI = WarehouseItem.Quantity;


        //                        decimal RealAllCurrentQuantityLI = AllCurrentQuantityLI - item_CI.Quantity;
        //                        decimal CurrentCallAverageCostLI = item_CI.Article.AverageCost * RealAllCurrentQuantityLI;

        //                        var AverageCostLI = item_CI.UnitCost * item_CI.Quantity;

        //                        decimal NewAverageCostLI = (AverageCostLI + CurrentCallAverageCostLI) / (RealAllCurrentQuantityLI + item_CI.Quantity);

        //                        item_CI.Article.AverageCost = NewAverageCostLI;
        //                        item_CI.Article.Modified_User = CurrentUserId;
        //                        item_CI.Article.Modified_Date = DateTime.Now;

        //                        _ArticleRepository.Edit(item_CI.Article);

        //                        #endregion

        //                        #region Historical


        //                        int FolioAjLI = _AdjustRepository.NextFolio(_CompanyRepository, CurrentCompanyId);
        //                        NewAdjust.AddAdjust(FolioAjLI, Lot.Warehouse_LotItem.FirstOrDefault(), true, UnitCost, Quantity, CurrentCompanyId, CurrentUserId);
        //                        NewAdjust.Inv_InventoryCountId_Fk = Inv_CountId;
        //                        WarehouseLotItem.Adjust.Add(NewAdjust);

        //                        _unitOfWork.Commit();

        //                        var GeneralQuantityLI = WarehouseItem.Quantity - item_CI.Quantity;
        //                        Warehouse_Historical NewHistoricalLI = new Warehouse_Historical();
        //                        NewHistoricalLI.AddWarehouseHistorical(WarehouseLotItem, 4, NewAdjust.Id, aftherQuantity, item_CI.Quantity, true, CurrentUserId, 0, GeneralQuantityLI, CurrentAverageCostLI, item_CI.Article.AverageCost);
        //                        NewHistoricalLI.Created_Date = DateTime.Now; 
        //                        WarehouseLotItem.Warehouse_Historical.Add(NewHistoricalLI);


        //                        #endregion
        //                    }
        //                    else
        //                    {
        //                        return 0;
        //                    }
        //                }
        //                catch (Exception ex)
        //                {
        //                    return 0;
        //                }

        //            }

        //            if (ModelState.IsValid)
        //            { 
        //                _unitOfWork.Commit();
        //                scope.Complete();
        //                ViewBag.Success = true;
        //            }
        //        }

        //        return NewAdjust.Id;
        //    }
        //    catch (Exception e) 
        //    { return 0; }


        //}

        //public int ExitVale(int? WarehouseItemId, int? WarehouseLotItemId, bool National, decimal ToDiscount, decimal NewQuantity, int Inv_CountId)
        //{
        //    try
        //    {  
        //        bool Sum = false;
        //        decimal Movement = ToDiscount;
        //        decimal RemainingMovement = 0;
        //        Adjust NewAdjust = new Adjust();

        //        using (TransactionScope scope = new TransactionScope())
        //        {

        //            if (WarehouseItemId != null)
        //            {
        //                var WarehouseItem = _WarehouseItemRepository.GetSingle(s => s.Id == WarehouseItemId.Value,i=> i.Warehouse_Lot.Select(s=> s.Warehouse_LotItem));
        //                if (WarehouseItem.Warehouse_Lot.Where(w => w.Warehouse_LotItem.Any(a => a.Finished == false)).Count() == 0)
        //                    return 0;
        //                decimal Discount = 0;
        //                foreach (var Lot in WarehouseItem.Warehouse_Lot.Where(w => w.Warehouse_LotItem.Any(a => a.Finished == false)))
        //                {
        //                    Movement = Movement - Discount;

        //                    if (Movement <= 0)
        //                        return 0;

        //                    var LotAdjust = Lot.Warehouse_LotItem.FirstOrDefault();
        //                    var AftherCurrent = LotAdjust.CurrentQuantity;
        //                    decimal CurrentMovement = 0, NewCurrentQuantity = 0; ;
        //                    int Folio = _AdjustRepository.NextFolio(_CompanyRepository, CurrentCompanyId);
        //                    decimal AverageCost = WarehouseItem.Article.AverageCost;

        //                    if (!Sum)
        //                    {
        //                        if (RemainingMovement > 0)
        //                        {
        //                            Movement = RemainingMovement;
        //                            RemainingMovement = 0;
        //                        }

        //                        decimal RestanteTentativo = (Movement - LotAdjust.CurrentQuantity);
        //                        if (RestanteTentativo <= 0)
        //                        {

        //                            CurrentMovement = Movement;
        //                            RemainingMovement = 0;
        //                        }
        //                        else
        //                        {
        //                            CurrentMovement = Movement - RestanteTentativo;
        //                            RemainingMovement = RestanteTentativo;

        //                        }

        //                        NewCurrentQuantity = LotAdjust.CurrentQuantity - CurrentMovement;

        //                    }

        //                    Discount += CurrentMovement;

        //                    NewAdjust.AddAdjust(Folio, LotAdjust, National, AverageCost, NewCurrentQuantity, CurrentCompanyId, CurrentUserId);
        //                    NewAdjust.Inv_InventoryCountId_Fk = Inv_CountId;
        //                    _AdjustRepository.Add(NewAdjust);

        //                    _unitOfWork.Commit();

        //                    #region Warehouse_Historical

        //                    Warehouse_Historical NewHistorical = new Warehouse_Historical();
        //                    NewHistorical.AddWarehouseHistorical(LotAdjust, 4, NewAdjust.Id, AftherCurrent, CurrentMovement, Sum, CurrentUserId, NewAdjust.Folio, LotAdjust.Warehouse_Lot.WarehouseItem.Quantity, AverageCost, AverageCost);
        //                    _Warehouse_HistoricalRepository.Add(NewHistorical);

        //                    #endregion

        //                    #region Update LotItem and WarehouseItem

        //                    if (Sum)
        //                        WarehouseItem.ChangeQuantityWarehouseItem(WarehouseItem.Quantity + CurrentMovement, CurrentUserId);
        //                    else
        //                        WarehouseItem.ChangeQuantityWarehouseItem(WarehouseItem.Quantity - CurrentMovement, CurrentUserId);


        //                    LotAdjust.UpdateWarehouseLotItemValue(NewCurrentQuantity, CurrentUserId);

        //                    _unitOfWork.Commit();

        //                    #endregion

        //                    #region Policy

        //                    bool Indirect = LotAdjust.Warehouse_Lot.WarehouseItem.Article.ArticleTypeProduct.Any(a => a.Sys_TypeProductId_FK == 5);
        //                    if (!Indirect)
        //                    {
        //                        int ERPOperation = 320;
        //                        _IPolicyService.CreatePolicy(ERPOperation, NewAdjust.Id, CurrentCompanyId);
        //                    }
        //                    #endregion

        //                    _unitOfWork.Commit();
        //                }
        //            }
        //            else if(WarehouseLotItemId!=null)
        //            {  
        //                var LotAdjust = _Warehouse_LotItemRepository.GetSingle(s => s.Id == WarehouseLotItemId);
        //                var WarehouseItem = LotAdjust.Warehouse_Lot.WarehouseItem;

        //                decimal CurrentMovement = 0, NewCurrentQuantity = 0; ;
        //                int Folio = _AdjustRepository.NextFolio(_CompanyRepository, CurrentCompanyId);
        //                decimal AverageCost = WarehouseItem.Article.AverageCost;

        //                if (!Sum)
        //                {
        //                    if (RemainingMovement > 0)
        //                    {
        //                        Movement = RemainingMovement;
        //                        RemainingMovement = 0;
        //                    }

        //                    decimal RestanteTentativo = (Movement - LotAdjust.CurrentQuantity);
        //                    if (RestanteTentativo <= 0)
        //                    {

        //                        CurrentMovement = Movement;
        //                        RemainingMovement = 0;
        //                    }
        //                    else
        //                    {
        //                        CurrentMovement = Movement - RestanteTentativo;
        //                        RemainingMovement = RestanteTentativo;

        //                    }

        //                    NewCurrentQuantity = LotAdjust.CurrentQuantity - CurrentMovement;

        //                }
        //                else
        //                {
        //                    CurrentMovement = Movement;
        //                    NewCurrentQuantity = LotAdjust.CurrentQuantity + CurrentMovement;
        //                    RemainingMovement = 0;
        //                }
        //                NewAdjust.AddAdjust(Folio, LotAdjust, National, AverageCost, NewCurrentQuantity, CurrentCompanyId, CurrentUserId);
        //                NewAdjust.Inv_InventoryCountId_Fk = Inv_CountId;
        //                _AdjustRepository.Add(NewAdjust);

        //                _unitOfWork.Commit();

        //                #region Warehouse_Historical

        //                Warehouse_Historical NewHistorical = new Warehouse_Historical();
        //                NewHistorical.AddWarehouseHistorical(LotAdjust, 4, NewAdjust.Id, LotAdjust.CurrentQuantity, CurrentMovement, Sum, CurrentUserId, NewAdjust.Folio, LotAdjust.Warehouse_Lot.WarehouseItem.Quantity, AverageCost, AverageCost);
        //                _Warehouse_HistoricalRepository.Add(NewHistorical);

        //                #endregion

        //                #region Update LotItem and WarehouseItem

        //                if (Sum)
        //                    WarehouseItem.ChangeQuantityWarehouseItem(WarehouseItem.Quantity + CurrentMovement, CurrentUserId);
        //                else
        //                    WarehouseItem.ChangeQuantityWarehouseItem(WarehouseItem.Quantity - CurrentMovement, CurrentUserId);


        //                LotAdjust.UpdateWarehouseLotItemValue(NewCurrentQuantity, CurrentUserId);

        //                _unitOfWork.Commit();

        //                #endregion

        //                #region Policy

        //                bool Indirect = LotAdjust.Warehouse_Lot.WarehouseItem.Article.ArticleTypeProduct.Any(a => a.Sys_TypeProductId_FK == 5);
        //                if (!Indirect)
        //                {
        //                    int ERPOperation = 320;
        //                    _IPolicyService.CreatePolicy(ERPOperation, NewAdjust.Id, CurrentCompanyId);
        //                }
        //                #endregion

        //                _unitOfWork.Commit();
        //            }

        //            scope.Complete();
        //        }
        //        return NewAdjust.Id;
        //    }
        //    catch { return 0; }
        //}
        //#endregion




        #region editar resumen 


        public ActionResult EditResume(int Id)
        {

            InventoryVM Result = new InventoryVM();
            try
            {



                var inventory = _InventoryRepository
                    .GetSingle(a => a.Id == Id && a.Warehouse.Cat_CompanyId_FK == CurrentCompanyId);

                if (inventory != null)
                {
                    ViewBag.Title = "Lista Artículos";
                    ViewBag.InventoryId = inventory.Id;
                    ViewBag.Count = inventory.Sys_InventoryStatusId_FK;
                    ViewBag.InventoryWithShelf = _CompanyRepository
                        .GetSingle(a => a.Id == CurrentCompanyId)
                        .CompanySystemAlteration
                        .InventoryWithShelf;


                    Result = new InventoryVM(inventory, CurrentUserId);




                }
                ViewBag.StatusId = Result.StatusId;
                string Log = ViewBag.CompanyRFC + " ; " + ViewBag.FullUserName + " ; " + CurrentUserId + " ; " + DateTime.Now
                    + "; Busqueda ; Catalogo DoInventory;";
                Utilities.SaveLogger(Log, CurrentPathFiles + "/" + CurrentCompanyId + "/Bitacora/");

            }
            catch (Exception)
            {

                throw;
            }

            ViewBag.Limit = _CompanyRepository.GetSingle(x => x.Id == CurrentCompanyId).CompanyConfigPOS.MaximumAdjust_Audit;
            ViewBag.Admin = User.IsInRole("Admin") || User.IsInRole("POS_Auditor_Exceso");
            ViewBag.Auditor = User.IsInRole("POS_AuditorAdmin");
            return View("EditResume", Result);
        }

        [HttpPost]
        public ActionResult EditResume(InventoryVM vm)
        {
            try
            {
                var Data = _InventoryRepository.GetSingle(x => x.Id == vm.Id);


                decimal NewTotal = vm.LstInventoryDifferenceVM.Where(i => i.ToPay < 0).Sum(x => x.ToPay) ?? 0;



                var updatedDifferences = vm.LstInventoryDifferenceVM;

                foreach (var item in updatedDifferences)
                {

                    var inventoryDifference = _InventoryDifferenceRepository.GetSingle(i => i.Id == item.Id);

                    if (inventoryDifference != null)
                    {
                        //sinfic QUE HUIBO UN CAMBIO SE IMPACTA EL REGSITRO Y SE VA AIMPACTAR EL LOG
                        if (item.MissingMoney != inventoryDifference.MissingMoney || item.SpareMoney != inventoryDifference.SpareMoney)
                        {
                            if (string.IsNullOrWhiteSpace(item.Comments))
                            {
                                ModelState.AddModelError("", "El campo de comentarios no puede estar vacío cuando hay cambios en Faltantes o Sobrantes.");
                                ViewBag.Limit = _CompanyRepository.GetSingle(x => x.Id == CurrentCompanyId).CompanyConfigPOS.MaximumAdjust_Audit;
                                ViewBag.Admin = User.IsInRole("Admin") || User.IsInRole("POS_Auditor_Exceso");
                                ViewBag.Auditor = User.IsInRole("POS_AuditorAdmin");
                                return View(vm);
                            }


                            //// se llena el log 

                            InventoryDifferenceLog IDL = new InventoryDifferenceLog
                            {
                                InventoryDifferenceId_Fk = inventoryDifference.Id,
                                OldMissing = inventoryDifference.MissingMoney.Value,
                                NewMissing = item.MissingMoney.Value,
                                OldSpare = inventoryDifference.SpareMoney.Value,
                                NewSpare = item.SpareMoney.Value,
                                Comments = item.Comments,
                                Created_User = CurrentUserId,
                                Created_Date = DateTime.Now
                            };

                            _InventoryDifferenceLogRepository.Add(IDL);


                            inventoryDifference.MissingMoney = item.MissingMoney;
                            inventoryDifference.SpareMoney = item.SpareMoney;
                            inventoryDifference.ToPay = item.SpareMoney - (-1) * item.MissingMoney;
                            inventoryDifference.Modified_Date = DateTime.Now;
                            inventoryDifference.Modified_User = CurrentUserId;
                            inventoryDifference.Comments = item.Comments;


                            _InventoryDifferenceRepository.Edit(inventoryDifference);
                        }


                    }
                }
                ///entra solamente cuando ya se han llenado los porcentajes de los vendedores
                //if (Data.Sys_InventoryStatusId_FK == 9)
                //{

                //    var seller = _InventorySellersRepository.GetSingle(f => f.InventoryId_Fk == vm.Id);

                //    seller.Percentage = 100 / Data.InventorySellers.Count();
                //    seller.Quantity= vm.ToPayInventory<0? vm.ToPayInventory / Data.InventorySellers.Count():0;


                //}

                Data.PriceTotalNew = NewTotal;
                Data.Modified_Date = DateTime.Now;
                Data.MaximumAdjust_Audit = (Data.MaximumAdjust_Audit ?? 0) + vm.MaximumAdjust_Audit;
                Data.Modified_User = CurrentUserId;
                _InventoryRepository.Edit(Data);

                RedirectToAction("Index");
                _unitOfWork.Commit();

            }
            catch (Exception ex)
            {
            }
            ViewBag.Limit = _CompanyRepository.GetSingle(x => x.Id == CurrentCompanyId).CompanyConfigPOS.MaximumAdjust_Audit;
            ViewBag.Admin = User.IsInRole("Admin") || User.IsInRole("POS_Auditor_Exceso");
            ViewBag.Auditor = User.IsInRole("POS_AuditorAdmin");
            return RedirectToAction("Index");
        }


        public ActionResult RecalcSeller(int Id, decimal ToPay)
        {
            try
            {

                var sellers = _InventorySellersRepository.FindBy(f => f.InventoryId_Fk == Id).ToList();


                if (sellers.Any())
                {

                    decimal percentagePerSeller = 100m / sellers.Count;


                    decimal quantityPerSeller = (ToPay < 0 ? ToPay / sellers.Count : 0);


                    foreach (var seller in sellers)
                    {
                        seller.Percentage = percentagePerSeller;
                        seller.Quantity = quantityPerSeller;
                    }


                    _unitOfWork.Commit();
                }
                else
                {

                    return Json(new { success = false, message = "No se encontraron vendedores para este inventario." });
                }

                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                // Manejar la excepción
                return Json(new { success = false, message = ex.Message });
            }
        }



        public ActionResult EditArqueo(int Id)
        {
            InventoryVM Result = new InventoryVM();
            try
            {



                var inventory = _InventoryRepository
                    .GetSingle(a => a.Id == Id && a.Warehouse.Cat_CompanyId_FK == CurrentCompanyId);

                if (inventory != null)
                {
                    ViewBag.Title = "Lista Artículos";
                    ViewBag.InventoryId = inventory.Id;
                    ViewBag.Count = inventory.Sys_InventoryStatusId_FK;
                    ViewBag.InventoryWithShelf = _CompanyRepository
                        .GetSingle(a => a.Id == CurrentCompanyId)
                        .CompanySystemAlteration
                        .InventoryWithShelf;


                    Result = new InventoryVM(inventory, CurrentUserId);




                }
                ViewBag.StatusId = Result.StatusId;
                string Log = ViewBag.CompanyRFC + " ; " + ViewBag.FullUserName + " ; " + CurrentUserId + " ; " + DateTime.Now
                    + "; Busqueda ; Catalogo DoInventory;";
                Utilities.SaveLogger(Log, CurrentPathFiles + "/" + CurrentCompanyId + "/Bitacora/");

            }
            catch (Exception)
            {

                throw;
            }
            return View("EditArqueo", Result);
        }


        #endregion



        #region LOG


        public ActionResult InventoryDifferenceLog()
        {
            ICollection<InventoryDifferenceLogVM> Result = new List<InventoryDifferenceLogVM>();
            try
            {

                DateTime endDate = DateTime.Now;
                DateTime startDate = DateTime.Now.Date.AddDays(-1);


                var Data = _InventoryDifferenceLogRepository
                    .FindBy(w => (w.Created_Date >= startDate && w.Created_Date <= endDate) && w.InventoryDifference.Inventory.Warehouse.Cat_CompanyId_FK == CurrentCompanyId)
                    .ToList();


                foreach (var item in Data.OrderByDescending(x => x.Created_Date))
                {
                    Result.Add(new InventoryDifferenceLogVM(item));
                }
            }
            catch (Exception ex)
            {
                throw;
            }
            ViewBag.ActionMenuUrl = "/Warehouses/DoInventoryAudit/InventoryDifferenceLog";
            ViewBag.ActionMenuOperation = "Detail";
            return View(Result);
        }

        [HttpPost]
        public ActionResult InventoryDifferenceLog(DateTime DateStart, DateTime DateEnd, int? Folio)
        {
            ICollection<InventoryDifferenceLogVM> Result = new List<InventoryDifferenceLogVM>();
            try
            {
                var Data = _InventoryDifferenceLogRepository
                    .FindBy(w => (w.Created_Date >= DateStart && w.Created_Date <= DbFunctions.AddDays(DateEnd, 1))
                    && w.InventoryDifference.Inventory.Warehouse.Cat_CompanyId_FK == CurrentCompanyId
                    && (Folio == null || w.InventoryDifference.Inv_InventoryId_FK == Folio)
                    )
                    .ToList();


                foreach (var item in Data.OrderByDescending(x => x.Created_Date))
                {
                    Result.Add(new InventoryDifferenceLogVM(item));
                }
            }
            catch (Exception ex)
            {
                throw;
            }
            ViewBag.ActionMenuUrl = "/Warehouses/DoInventoryAudit/InventoryDifferenceLog";
            ViewBag.ActionMenuOperation = "Detail";
            return View(Result);
        }



        #endregion


    }
}