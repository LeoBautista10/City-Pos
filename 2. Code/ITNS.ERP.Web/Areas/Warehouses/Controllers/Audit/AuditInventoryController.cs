using ITNS.ERP.Controllers;
using ITNS.ERP.Data.Extensions;
using ITNS.ERP.Data.Infrastructure;
using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Localization;
using ITNS.ERP.Model;
using ITNS.ERP.Model.System.enums.Warehouse.Audit;
using ITNS.ERP.Web.Helpers;
using ITNS.ERP.Web.Helpers.MappingEntitiesToVM;
using ITNS.ERP.Web.ViewModels.Warehouses.Inventory;
using ITNS.ERP.Web.ViewModels.Warehouses.Inventory.Audit;
using ITNSPDF;
using NPOI.XSSF.UserModel;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.UI;

namespace ITNS.ERP.Web.Areas.Warehouses.Controllers
{
    public class AuditInventoryController : BaseController
    {
        #region Properties
        private readonly IEntityBaseRepository<Inventory> _InventoryRepository;
        private readonly IEntityBaseRepository<InventoryItem> _InventoryItemRepository;
        private readonly IEntityBaseRepository<InventoryCount> _InventoryCountRepository;
        private readonly IEntityBaseRepository<InventoryFile> _InventoryFileRepository;
        private readonly IEntityBaseRepository<Warehouse> _WarehouseRepository;
        private readonly IEntityBaseRepository<Warehouse_LotItem> _Warehouse_LotItemRepository;
        private readonly IEntityBaseRepository<WarehouseItem> _WarehouseItemRepository;
        private readonly IEntityBaseRepository<User> _UserRepository;
        private readonly IEntityBaseRepository<InventoryDifference> _InventoryDifferenceRepository;
        private readonly IEntityBaseRepository<Article> _ItemRepository;
        private readonly IEntityBaseRepository<Group> _GroupRepository;
        private readonly IEntityBaseRepository<AuditInventoryGroups> _AuditInventoryGroupsRepository;
        private readonly IEntityBaseRepository<MassTransfer> _MassTransferRepository;
        protected readonly IComboBox _IComboBox;
        #endregion

        #region Constructor 
        public AuditInventoryController(
            IEntityBaseRepository<Inventory> InventoryRepository
            , IEntityBaseRepository<InventoryItem> InventoryItemRepository
            , IEntityBaseRepository<InventoryCount> InventoryCountRepository
            , IEntityBaseRepository<InventoryFile> InventoryFileRepository
            , IEntityBaseRepository<Warehouse> WarehouseRepository
            , IEntityBaseRepository<Warehouse_LotItem> Warehouse_LotItemRepository
            , IEntityBaseRepository<WarehouseItem> WarehouseItemRepository
            , IEntityBaseRepository<User> UserRepository
            , IEntityBaseRepository<InventoryDifference> InventoryDifferenceRepository
            , IEntityBaseRepository<Article> ItemRepository
            , IEntityBaseRepository<Group> GroupRepository
            , IEntityBaseRepository<AuditInventoryGroups> AuditInventoryGroupsRepository
            , IEntityBaseRepository<MassTransfer> MassTransferRepository
            , IComboBox IComboBox
            , IUnitOfWork unitOfWork
            ) : base(unitOfWork)
        {
            _InventoryRepository = InventoryRepository;
            _InventoryItemRepository = InventoryItemRepository;
            _InventoryCountRepository = InventoryCountRepository;
            _InventoryFileRepository = InventoryFileRepository;
            _WarehouseRepository = WarehouseRepository;
            _Warehouse_LotItemRepository = Warehouse_LotItemRepository;
            _WarehouseItemRepository = WarehouseItemRepository;
            _UserRepository = UserRepository;
            _InventoryDifferenceRepository = InventoryDifferenceRepository;
            _ItemRepository = ItemRepository;
            _IComboBox = IComboBox;
            _GroupRepository = GroupRepository;
            _AuditInventoryGroupsRepository = AuditInventoryGroupsRepository;
            _MassTransferRepository = MassTransferRepository;
        }
        #endregion

        #region Actions

        public ActionResult Index()
        {
            ViewBag.DateStart = DateTime.Now.AddDays(-5);
            ViewBag.DateEnd = DateTime.Now;
            ViewBag.Warehouse = _IComboBox.GetWarehouse(CurrentCompanyId, null);
            ViewBag.Auditors = _IComboBox.GetUserByCompanyAndRol(CurrentCompanyId, "POS_Auditor_Inventarios", null);
            ViewBag.AuditorAdmin = (User.IsInRole("POS_AuditorAdmin_Inventarios") || User.IsInRole("Admin"));
            ViewBag.Status = CbmStatus;
            ViewBag.ItemsSerialized = _IComboBox.GetArticleIsSerailized(CurrentCompanyId, true, true);
            ViewBag.Analisis_AuditInventarios = (User.IsInRole("POS_AuditoriaAnalisis") || User.IsInRole("Admin"));
            ViewBag.GroupsEnableAudit= _IComboBox.GetGroup(CurrentCompanyId, true, true);


            return View();

        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Index(DateTime DateStart, DateTime DateEnd, int? FolioId, int? WarehouseId, List<int> Status)
        {
            var _AuditsData = _InventoryRepository.GetInventories(DateStart, DateEnd, WarehouseId, Status, null, null, null, null, null, null, null)
                .OrderByDescending(a=>a.Id)
                 .ToList();
            var AuditsData = new List<AuditVM>();
            foreach (var item in _AuditsData)
                AuditsData.Add(new AuditVM(item, CurrentUserId, ""));

            ViewBag.Warehouse = _IComboBox.GetWarehouse(CurrentCompanyId, null);
            ViewBag.Auditors = _IComboBox.GetUserByCompanyAndRol(CurrentCompanyId, "POS_Auditor_Inventarios", null);
            ViewBag.AuditorAdmin = (User.IsInRole("POS_AuditorAdmin_Inventarios") || User.IsInRole("Admin"));
            ViewBag.DateStart = DateStart;
            ViewBag.DateEnd = DateEnd;
            ViewBag.Status = CbmStatus;
            ViewBag.ItemsSerialized = _IComboBox.GetArticleIsSerailized(CurrentCompanyId, true, true);
            ViewBag.Analisis_AuditInventarios = (User.IsInRole("POS_AuditAnalisis") || User.IsInRole("Admin"));
            ViewBag.GroupsEnableAudit = _IComboBox.GetGroup(CurrentCompanyId, true, true);

            return View(AuditsData);
        }

        public ActionResult ItemCount(int Id)
        {

            int? UserId = null;

            if (!User.IsInRole("Admin"))
                UserId = CurrentUserId;
            var dataAudit = _InventoryRepository.FindBy(a => a.Id == Id &&
                                                             a.Warehouse.Cat_CompanyId_FK == CurrentCompanyId &&
                                                             (a.Sys_InventoryStatusId_FK == 1 || a.Sys_InventoryStatusId_FK == 2) &&
                                                             (UserId == null || a.InventoryAuditorUsers.Any(b => b.UserAuditorId_FK == UserId))
                                                        ).AsNoTracking()
                                                         .FirstOrDefault();

            if (dataAudit == null)
                return RedirectToAction("Index");



            var vm = new AuditVM(dataAudit, CurrentUserId, CurrentUserFullName);

            ViewBag.Action = "ItemCount";
            ViewBag.Title = string.Format("{0} {1}", Resource.Working, Resource.BranchAudit);
            ViewBag.Warehouse = _IComboBox.GetWarehouse(CurrentCompanyId, true);
            ViewBag.Groups = dataAudit.AuditInventoryGroups.Select(group => new SelectListItem() { Value = group.Cat_GroupId_FK.ToString(), Text = group.Group.Name });// _IComboBox.GetGroup(CurrentCompanyId, true, true);
            ViewBag.UserId = CurrentUserId;

            return View(vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult ItemCount(AuditVM vm)
        {

            //var errors = ModelState.Values.Where(a => a.Errors.Count > 0);
            //foreach (var error in errors)
            //{
            //    Console.WriteLine(error.Errors);

            //}
            ViewBag.Groups = _IComboBox.GetGroup(CurrentCompanyId, true, true);
            if (!ModelState.IsValid)
                goto _return;






            var AuditData = _InventoryRepository.GetSingle(a => a.Id == vm.Id &&
                                                             a.Warehouse.Cat_CompanyId_FK == CurrentCompanyId &&
                                                             (a.Sys_InventoryStatusId_FK == 1 || a.Sys_InventoryStatusId_FK == 2));



            if (AuditData == null)
            {
                ModelState.AddModelError("", "No se ha encontrado datos de la auditoria, favor de verificar que no este cerrado y que usted este en la lista de auditores");
                goto _return;
            }


            ViewBag.Groups = AuditData.AuditInventoryGroups.Select(group => new SelectListItem() { Value = group.Cat_GroupId_FK.ToString(), Text = group.Group.Name });

            var ItemsToSave = vm.Items.Where(a => a.QuantityRead > 0);
            var AuditItems_Data = _InventoryCountRepository.FindBy(a => a.Inv_InventoryId_FK == vm.Id)
                                                           .ToList();

            if (AuditItems_Data.Any() && AuditItems_Data.Count() > 0)
            {
                var Whs_WarehouseLotItemIds = ItemsToSave.Where(a => a.IsSerial == true && a.Whs_WarehouseLotItemId != null)
                                                         .Select(a => a.Whs_WarehouseLotItemId);
                var SeriesSaved = AuditItems_Data.Where(a => Whs_WarehouseLotItemIds.Contains(a.WHS_WarehouseLotItemId_FK)).
                                            ToList();


                if (SeriesSaved.Any())
                {
                    foreach (var serieId in SeriesSaved)
                    {
                        int Index = vm.Items.FindIndex(a => a.Whs_WarehouseLotItemId == serieId.WHS_WarehouseLotItemId_FK);
                        ModelState.AddModelError("Items[" + Index + "].Serie_Txt", "Esta serie ya fue scaneada, no es posible guardarla!!");

                    }
                }

                if (!ModelState.IsValid)
                    goto _return;
            }
            else
            {
                var ItemsToSaveCOmpleteData = ItemsToSave.Where(a => a.Whs_WarehouseLotItemId != null || a.Whs_WarehouseItemId != null).ToList();
                AddNewItemsReadAudit(ItemsToSaveCOmpleteData, vm.Id.Value);
                AuditData.Sys_InventoryStatusId_FK = 2;
                AuditData.Modified_Date = DateTime.Now;
                AuditData.Modified_User = CurrentUserId;
                _InventoryRepository.Edit(AuditData);

                _unitOfWork.Commit();

                var ANyUndifedData = ItemsToSave.Where(a => a.Whs_WarehouseLotItemId == null && a.Whs_WarehouseItemId == null).Any();

                if (ANyUndifedData)
                    goto ReadwitOutCompleteData;


                return RedirectToAction("Index");
            }

            var ItemsWithCompleteData = ItemsToSave.Where(a => a.Whs_WarehouseItemId != null || a.Whs_WarehouseLotItemId != null);
            ProcessReadItemsWithCompleteData(ItemsWithCompleteData, AuditData.Id);
            _unitOfWork.Commit();

        ReadwitOutCompleteData:
            var ItemsWithOutCompleteData = ItemsToSave.Where(a => a.Whs_WarehouseItemId == null && a.Whs_WarehouseLotItemId == null);
            if (ItemsWithOutCompleteData.Count() > 0)
                ProcessReadItemsWithOutCompleteData(ItemsWithOutCompleteData, AuditData.Id, AuditData.WHS_WarehouseId_FK);



            AuditData.Sys_InventoryStatusId_FK = 2;
            AuditData.Modified_Date = DateTime.Now;
            AuditData.Modified_User = CurrentUserId;

            _InventoryRepository.Edit(AuditData);
            _unitOfWork.Commit();
            return RedirectToAction("Index");







        _return:
            ViewBag.Action = "ItemCount";
            ViewBag.Title = string.Format("{0} {1}", Resource.Working, Resource.BranchAudit);
            ViewBag.Warehouse = _IComboBox.GetWarehouse(CurrentCompanyId, true);
            
            
            ViewBag.UserId = CurrentUserId;


            return View(vm);
        }

        public ActionResult ScanningDamageLosses(int Id)
        {
            int? UserId = null;

            if (!User.IsInRole("Admin"))
                UserId = CurrentUserId;

            var dataAudit = _InventoryRepository.FindBy(a => a.Id == Id &&
                                                             a.Warehouse.Cat_CompanyId_FK == CurrentCompanyId &&
                                                             (a.Sys_InventoryStatusId_FK == 1 || a.Sys_InventoryStatusId_FK == 2) &&
                                                             (UserId == null || a.InventoryAuditorUsers.Any(b => b.UserAuditorId_FK == UserId))
                                                        ).AsNoTracking()
                                                         .FirstOrDefault();

            if (dataAudit == null)
                return RedirectToAction("Index");



            var vm = new AuditVM(dataAudit, CurrentUserId, CurrentUserFullName);


            ViewBag.Action = "ScanningDamageLosses";
            ViewBag.Title = string.Format("{0} {1}", "Mermas", Resource.BranchAudit);
            ViewBag.Warehouse = _IComboBox.GetWarehouse(CurrentCompanyId, true);
            ViewBag.Groups = _IComboBox.GetGroup(CurrentCompanyId, true, true);
            ViewBag.UserId = CurrentUserId;

            return View("ItemCount", vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult ScanningDamageLosses(AuditVM vm)
        {

            if (!ModelState.IsValid)
                goto _return;






            var AuditData = _InventoryRepository.GetSingle(a => a.Id == vm.Id &&
                                                             a.Warehouse.Cat_CompanyId_FK == CurrentCompanyId &&
                                                             a.Sys_InventoryStatusId_FK == 2);



            if (AuditData == null)
            {
                ModelState.AddModelError("", "No se ha encontrado datos de la auditoria, favor de verificar que no este cerrado y que usted este en la lista de auditores");
                goto _return;
            }




            var ItemsToSave = vm.Items.Where(a => a.QuantityRead > 0 && a.Whs_WarehouseItemId != null);
            var ItemsToSave_WHS_ItemIds = ItemsToSave.Select(a => a.Whs_WarehouseItemId.Value).ToList().Distinct();

            var AuditItemsDataToEdit = _InventoryCountRepository.FindBy(a => a.Inv_InventoryId_FK == vm.Id &&
                                                                        ItemsToSave_WHS_ItemIds.Contains(a.WHS_WarehouseItemId_FK.Value))
                                                           .ToList();



            List<InventoryCount> NewCountItems = new List<InventoryCount>();
            foreach (var item in ItemsToSave)
            {
                var DataToEdit = AuditItemsDataToEdit.Where(a => a.WHS_WarehouseItemId_FK == item.Whs_WarehouseItemId).FirstOrDefault();
                if (DataToEdit == null)
                {
                    NewCountItems.Add(new InventoryCount() {

                        Inv_InventoryId_FK = vm.Id.Value,
                        WHS_WarehouseItemId_FK = item.Whs_WarehouseItemId,
                        Count1 = 0,
                        Price = item.UnitPrice,
                        Created_User = CurrentUserId,
                        Created_Date = DateTime.Now,
                        UserId_FK_Count1 = CurrentUserId,
                        Date_Count1 = DateTime.Now,
                        Shelf = "A1",
                        Amount_DefectiveItem = item.QuantityRead
                    });

                    continue;
                }
                DataToEdit.Amount_DefectiveItem = item.QuantityRead;


            }

            if (NewCountItems.Count > 0)
                _InventoryCountRepository.AddRange(NewCountItems);


            _unitOfWork.Commit();
            return RedirectToAction("Index");







        _return:
            ViewBag.Action = "ScanningDamageLosses";
            ViewBag.Title = string.Format("{0} {1}", "Mermas", Resource.BranchAudit);
            ViewBag.Warehouse = _IComboBox.GetWarehouse(CurrentCompanyId, true);
            ViewBag.Groups = _IComboBox.GetGroup(CurrentCompanyId, true, true);
            ViewBag.UserId = CurrentUserId;


            return View("ItemCount", vm);

        }

        public ActionResult ItemCounValidation(int Id)
        {
            var dataAudit = _InventoryRepository.FindBy(a => a.Id == Id &&
                                                              a.Warehouse.Cat_CompanyId_FK == CurrentCompanyId &&
                                                               a.Sys_InventoryStatusId_FK == 3
                                                         ).AsNoTracking()
                                                          .FirstOrDefault();

            if (dataAudit == null)
                return RedirectToAction("Index");



            var vm = new AuditVM(dataAudit, CurrentUserId, CurrentUserFullName);

            var Diferences = InventoryItemDiferences(Id);

            if (Diferences.Count() > 0)
            {
                vm.Items = Diferences.Select(a => new AuditItemsVM()
                {
                    Id = a.Id,
                    Whs_WarehouseItemId = a.WarehouseItemId,
                    Whs_WarehouseLotItemId = a.Warehouse_LotItem_Id,
                    ItemId = a.ArticleId,
                    ItemCode = a.Code,
                    ItemName = a.ArticleName,
                    Quantity = (int)a.CurrentQuantity,
                    QuantityRead = (int)(a.Count ?? 0),
                    QuantityRead_backup = (int)(a.Count ?? 0),
                    IsSerial = a.IsSerie,
                    Serie_Txt = a.Serie,

                }).ToList();
            }

            ViewBag.Action = "ItemCounValidation";
            ViewBag.Title = string.Format("{0}-{1}", "Analisis", Resource.BranchAudit);
            ViewBag.Warehouse = _IComboBox.GetWarehouse(CurrentCompanyId, true);
            ViewBag.Groups = _IComboBox.GetGroup(CurrentCompanyId, true, true);
            ViewBag.UserId = CurrentUserId;
            vm.SaveSend = false;

            return View("ItemCount", vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult ItemCounValidation(AuditVM vm)
        {

            try
            {
                var InventoryData = _InventoryRepository.GetSingle(a => a.Id == vm.Id && a.Sys_InventoryStatusId_FK == 3 && a.Warehouse.Cat_CompanyId_FK==CurrentCompanyId);
                if (InventoryData == null)
                    return RedirectToAction("Index");

                if(vm.Items==null || vm.Items.Count==0)
                    goto InventoryDifferences; 

                var ItemsToSave = vm.Items.Where(a => a.Id != null && a.QuantityRead != a.QuantityRead_backup);
                if (ItemsToSave.Count() == 0)
                    goto InventoryDifferences;
                    //return RedirectToAction("Index");

                var AuditItems_Data = _InventoryCountRepository.FindBy(a => a.Inv_InventoryId_FK == vm.Id).ToList();

                #region Manejo de lecturas no series
                var ItemsLot = ItemsToSave.Where(a => a.IsSerial == false && a.Whs_WarehouseItemId != null);

                if (ItemsLot.Count() > 0)
                {
                    var ItemLotIdsToSave = ItemsLot.Select(a => a.Whs_WarehouseItemId).ToList();

                    var ItemToEdit = AuditItems_Data.Where(a => ItemLotIdsToSave.Contains(a.WHS_WarehouseItemId_FK));

                    var ItemIdSaved = ItemToEdit.Where(a => a.WHS_WarehouseItemId_FK != null)
                                             .Select(a => a.WHS_WarehouseItemId_FK.Value);

                    foreach (var item in ItemToEdit)
                    {
                        item.Count2 = item.Count1;
                        item.Date_Count2 = DateTime.Now;
                        item.UserId_FK_Count2 = CurrentUserId;

                        item.Count1 = (ItemsLot.Where(a => a.Whs_WarehouseItemId == item.WHS_WarehouseItemId_FK)
                                                         .FirstOrDefault()
                                                         .QuantityRead.Value);

                    }



                }

                #endregion

                #region Manejo de lecturas Series
                var ItemsLotSerie = ItemsToSave.Where(a => a.IsSerial == true && a.Whs_WarehouseLotItemId != null);

                if (ItemsLotSerie.Count() > 0)
                {
                    var ItemLotIdsToSave = ItemsLotSerie.Select(a => a.Whs_WarehouseLotItemId).ToList();

                    var ItemToEdit = AuditItems_Data.Where(a => ItemLotIdsToSave.Contains(a.WHS_WarehouseLotItemId_FK));

                    var ItemIdSaved = ItemToEdit.Where(a => a.WHS_WarehouseItemId_FK != null)
                                             .Select(a => a.WHS_WarehouseLotItemId_FK.Value);

                    foreach (var item in ItemToEdit)
                    {
                        item.Count2 = item.Count1;
                        item.Date_Count2 = DateTime.Now;
                        item.UserId_FK_Count2 = CurrentUserId;
                        var conteo = ItemsLotSerie.Where(a => a.Whs_WarehouseLotItemId == item.WHS_WarehouseLotItemId_FK)
                                                         .FirstOrDefault()?
                                                         .QuantityRead;
                        item.Count1 = conteo??0;

                    }



                }

                #endregion


                InventoryDifferences:
                var InventoryDiffToDelete = _InventoryDifferenceRepository.FindBy(a => a.Inv_InventoryId_FK == vm.Id)
                                                                          .ToList();

                if (InventoryDiffToDelete.Count > 0)
                    _InventoryDifferenceRepository.RemoveRange(InventoryDiffToDelete);


                _unitOfWork.Commit();

                
                if(vm.SaveSend==true)
                    InventoryData.Sys_InventoryStatusId_FK = 12;
                //InventoryData.Sys_InventoryStatusId_FK = 7;

                InventoryData.Modified_Date = DateTime.Now;
                InventoryData.Modified_User = CurrentUserId;
                _InventoryRepository.Edit(InventoryData);

                SaveAuditSummary(vm.Id.Value);

                _unitOfWork.Commit();
                return RedirectToAction("Index");
            }
            catch (Exception e)
            {

                ModelState.AddModelError("", Resource.AnUnexpectedError);
            }

            ViewBag.Action = "ItemCounValidation";
            ViewBag.Title = string.Format("{0}-{1}", "Analisis", Resource.BranchAudit);
            ViewBag.Warehouse = _IComboBox.GetWarehouse(CurrentCompanyId, true);
            ViewBag.Groups = _IComboBox.GetGroup(CurrentCompanyId, true, true);
            ViewBag.UserId = CurrentUserId;

            return View("ItemCount", vm);

        }


        public ActionResult LoadFromExcelItemCounValidation(int Id, HttpPostedFileBase fileToUpload)
        {

            var dataAudit = _InventoryRepository.FindBy(a => a.Id == Id &&
                                                              a.Warehouse.Cat_CompanyId_FK == CurrentCompanyId &&
                                                               a.Sys_InventoryStatusId_FK == 3
                                                         ).AsNoTracking()
                                                          .FirstOrDefault();

            if (dataAudit == null)
                return Json(0);

            if (fileToUpload == null)
                return Json(0);

            var vm = new AuditVM();

           string FileExtension = Path.GetExtension(fileToUpload.FileName);

            if (FileExtension != ".xls" && FileExtension != ".xlsx")
                return Json(0);

            if (!ModelState.IsValid)
                goto _Return;


            XSSFWorkbook hssfwb = new XSSFWorkbook(fileToUpload.InputStream); 

            var sheetRead = hssfwb.GetSheetAt(0);
            Dictionary<string,int> Lectura = new Dictionary<string, int>();
            int LastRowReadIndex = sheetRead.LastRowNum + 1;
            for (int row = 1; row < LastRowReadIndex; row++)
            {
                var Code = Utilities.ValidateTextCellNPOI(sheetRead.GetRow(row).GetCell(0));
                var QuantityTxt = Utilities.ValidateTextCellNPOI(sheetRead.GetRow(row).GetCell(1));

                if (string.IsNullOrEmpty(Code))
                    break;
                int.TryParse(QuantityTxt, out int  Quantity);
                Lectura.Add(Code.Trim().ToUpper(),Quantity);
            }


             vm = new AuditVM(dataAudit, CurrentUserId, CurrentUserFullName);

            var Diferences = InventoryItemDiferences(Id);

            if (Diferences.Count() > 0)
            {
                vm.Items = Diferences.Select(a => new AuditItemsVM()
                {
                    Id = a.Id,
                    Whs_WarehouseItemId = a.WarehouseItemId,
                    Whs_WarehouseLotItemId = a.Warehouse_LotItem_Id,
                    ItemId = a.ArticleId,
                    ItemCode = a.Code.Trim().ToUpper(),
                    ItemName = a.ArticleName,
                    Quantity = (int)a.CurrentQuantity,
                    QuantityRead = (int)(a.Count ?? 0),
                    QuantityRead_backup = (int)(a.Count ?? 0),
                    IsSerial = a.IsSerie,
                    Serie_Txt = a.Serie,

                }).ToList();
            }

            var NoFOund = new Dictionary<string, int>();
            foreach(var item in Lectura)
            {
                if(vm.Items.Any(a => a.ItemCode.Equals(item.Key, StringComparison.OrdinalIgnoreCase)))
                {
                    vm.Items.Where(a => a.ItemCode.Equals(item.Key, StringComparison.OrdinalIgnoreCase)).First().QuantityRead = item.Value;
                }
                else
                {
                    NoFOund.Add(item.Key,item.Value);
                }
            }

           vm.Items= vm.Items.OrderByDescending(a => a.QuantityRead).ToList();
            ViewBag.NofoundItems = NoFOund;

        _Return:



            ViewBag.Action = "ItemCounValidation";
            ViewBag.Title = string.Format("{0}-{1}", "Analisis", Resource.BranchAudit);
            ViewBag.Warehouse = _IComboBox.GetWarehouse(CurrentCompanyId, true);
            ViewBag.Groups = _IComboBox.GetGroup(CurrentCompanyId, true, true);
            ViewBag.UserId = CurrentUserId;

            return PartialView("_pvItemCountTBody", vm);

        }
        public ActionResult Detail(int Id)
        {
            var dataAudit = _InventoryRepository.FindBy(a => a.Id == Id &&
                                                        a.Warehouse.Cat_CompanyId_FK == CurrentCompanyId
                                                   ).AsNoTracking()
                                                    .FirstOrDefault();

            if (dataAudit == null)
                return RedirectToAction("Index");

            var vm = new AuditVM(dataAudit);

            ViewBag.Action = "Detail";
            ViewBag.Title = string.Format("{0} {1}", Resource.Detail, Resource.BranchAudit);
            ViewBag.Warehouse = _IComboBox.GetWarehouse(CurrentCompanyId, true);
            ViewBag.Groups = _IComboBox.GetGroup(CurrentCompanyId, true);

            return View("ItemCount", vm);

        }


        public ActionResult GetBarCode()
        {
            var Items = _WarehouseItemRepository.FindBy(a => a.WHS_WarehouseId_FK == 1332 && a.Quantity > 0)
                   .Select(a => new ViewModels.Catalog.ArticleVM() { Name = a.Article.Name, Id = a.Cat_ArticleId_FK, Code = a.Article.Code })
                   .Take(10)
                   .ToList();
            string FullPath = "";
            string PathTemp = CurrentPathFiles + "/ItemsBarcode";
            if (!Directory.Exists(PathTemp))
                Directory.CreateDirectory(PathTemp);

            foreach (var item in Items)
            {
                Image ImgArticleCode = BarCode.BarCode128(item.Code.ToString(), 60);
                FullPath = Path.Combine(PathTemp, item.Code + ".png");
                ImgArticleCode.Save(FullPath);
                item.DescriptionUS = FullPath;
            }

            //var Builder = new PDFResult(this, "GetBarCode", Items, true,null, null, 0, 0, 3, 3);
            var Builder = new PDFResult(this, "GetBarCode", Items, false, 200, 120, 5, 1, 7, 0);
            FileContentResult pdf = Builder.GetPdfLabels();


            try
            {
                Directory.Delete(PathTemp, true);
            }
            catch
            {


            }


            return pdf;//Builder.GetPdfLabels();

            //return View(Items);
        }

        public ActionResult LoadFromExcel(int Id)
        {
            var AuditData = _InventoryRepository.GetSingle(a => a.Id == Id &&
                                           a.Warehouse.Cat_CompanyId_FK == CurrentCompanyId &&
                                           (a.Sys_InventoryStatusId_FK == 1 || a.Sys_InventoryStatusId_FK == 2));

            if (AuditData == null)
            {
                return RedirectToAction("Index");

            }

            ViewBag.AuditInventoryId = Id;



            return View();
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult LoadFromExcel(int AuditInventoryId, HttpPostedFileBase fileToUpload)
        {

            try
            {
                var AuditData = _InventoryRepository.GetSingle(a => a.Id == AuditInventoryId &&
                                               a.Warehouse.Cat_CompanyId_FK == CurrentCompanyId &&
                                               (a.Sys_InventoryStatusId_FK == 1 || a.Sys_InventoryStatusId_FK == 2));

                if (AuditData == null)
                {
                    ModelState.AddModelError("", "No se ha encontrado la auditoria indicada");

                }

                AuditData.Sys_InventoryStatusId_FK = 2;
                   
                int BranchOfficeId = AuditData.WHS_WarehouseId_FK;
                var GroupsToAuditId = _GroupRepository.FindBy(a => a.Auditoria).Select(a => a.Id).ToList();


                string FileExtension = "";

                FileExtension = Path.GetExtension(fileToUpload.FileName);

                var AuditItems = new AuditItemsVM();

                XSSFWorkbook hssfwb = new XSSFWorkbook(fileToUpload.InputStream); //XSSFWorkBook will read 2007 Excel format 

                var sheetRead = hssfwb.GetSheetAt(0);
                var sheetMermaRead = hssfwb.GetSheetAt(1);
                HashSet<string> Lectura = new HashSet<string>();
                int LastRowReadIndex = sheetRead.LastRowNum + 1;
                for (int row = 0; row < LastRowReadIndex; row++)
                {
                    var LecturaBuenos = Utilities.ValidateTextCellNPOI(sheetRead.GetRow(row).GetCell(0));

                    if (string.IsNullOrEmpty(LecturaBuenos))
                        break;
                    Lectura.Add(LecturaBuenos.ToUpper());
                }

                var ItemsGroup = Lectura.GroupBy(a => a);
                var ItemsGroupValues = ItemsGroup.Select(a => a.Key);

                List<AuditItemsVM> AuditItemsData = new List<AuditItemsVM>();

                foreach (var item in ItemsGroup)
                {
                 
                    var QuantityRead = Lectura.Where(a => a == item.Key).Count();
                    AuditItemsData.Add(new AuditItemsVM()
                    {
                        QuantityRead = QuantityRead,
                        ItemCode = item.Key.Trim().ToUpper(),
                        ItemName = item.Key.Trim().ToUpper(),
                        IsSerial = false,
                        DefectiveItem = false
                    });
                }


                //buscar info DB en inventario alamcen
                var CurrentItemsInDB = _WarehouseItemRepository.FindBy(a => a.WHS_WarehouseId_FK == BranchOfficeId &&
                                                       a.Warehouse.Cat_CompanyId_FK == CurrentCompanyId &&
                                                      GroupsToAuditId.Contains(a.Article.SubGroup.Cat_GroupId_FK) &&
                                                       a.Active  &&
                                                       a.Article.Serialized == false &&
                                                       ItemsGroupValues.Contains(a.Article.Code)

                                           ).Select(a => new ItemsVM()
                                           {
                                               ItemId = a.Cat_ArticleId_FK,
                                               Whs_WarehouseItemId = a.Id,
                                               ItemCode = a.Article.Code.ToUpper(),
                                               ItemName = a.Article.Name,
                                               Quantity = (int)a.Quantity,
                                               IsSerial = a.Article.Serialized,
                                               //SeriesData = a.Warehouse_Lot
                                               //                                .SelectMany(b => b.Warehouse_LotItem.Where(c => c.Finished == false && c.CurrentQuantity > 0))
                                               //                                .Select(d => new SerialData() { Whs_WarehouseLotItemId = d.Id, Serial = d.NoSerie }),
                                               UnitPrice = a.Warehouse.PriceList.PriceListItems.Where(l => l.Cat_ItemId_FK == a.Cat_ArticleId_FK)
                                                                                                      .Select(c => c.Price)
                                                                                                      .DefaultIfEmpty(0).FirstOrDefault()

                                           }).AsNoTracking().ToList();

                var CurrentItemsCOde = CurrentItemsInDB.Select(a => a.ItemCode.ToUpper());

                var CurrentItemsWitoutCompleteData = ItemsGroupValues.Except(CurrentItemsCOde);

                var LecturasSinDatos = AuditItemsData.Where(a => CurrentItemsWitoutCompleteData.Contains(a.ItemCode)).ToList();


                var ReadCompleteData = new List<AuditItemsVM>();
               foreach(var item in CurrentItemsInDB)
                {
                 
                    var QuantityRead=  AuditItemsData.Where(a => a.ItemCode == item.ItemCode.ToUpper()).FirstOrDefault().QuantityRead??0;
                    var read = new AuditItemsVM()
                    {
                        Whs_WarehouseItemId=item.Whs_WarehouseItemId,
                        ItemId=item.ItemId,
                        QuantityRead = QuantityRead,
                        ItemCode = item.ItemCode,
                        ItemName = item.ItemName,
                        IsSerial = false,
                        DefectiveItem = false
                    };

                    ReadCompleteData.Add(read);
                }

                ProcessReadItemsWithCompleteData(ReadCompleteData, AuditInventoryId);


                var ReadWithOutCompleteData= new List<AuditItemsVM>();

                foreach(var item in LecturasSinDatos)
                {
                 
                    var QuantityRead = AuditItemsData.Where(a => a.ItemCode == item.ItemCode).FirstOrDefault().QuantityRead ?? 0;

                    ReadWithOutCompleteData.Add(new AuditItemsVM()
                    {

                        QuantityRead = QuantityRead,
                        ItemCode = item.ItemCode,
                        ItemName = item.ItemName,
                        IsSerial = false,
                        DefectiveItem = false
                    });

                }
                ProcessReadItemsWithOutCompleteData(ReadWithOutCompleteData, AuditInventoryId, BranchOfficeId);
                _unitOfWork.Commit();
                return RedirectToAction("Index");
            }
            catch (Exception e)
            {
                ModelState.AddModelError("", "ocurrio un erro inesperado" + e.InnerException?.Message);

            }


            //int LastRowMermaReadIndex = sheetMermaRead.LastRowNum + 1;
            //for (int row = 0; row < LastRowMermaReadIndex; row++)
            //{

            //}
            ViewBag.AuditInventoryId = AuditInventoryId;
            return View("LoadFromExcel");

        }

        

        #endregion

        #region Ajax

        [OutputCache(Duration = 60, VaryByParam = "BranchId", Location = OutputCacheLocation.Server)]
        public ActionResult GetSellers(int BranchId)
        {
            return Json(_IComboBox.GetUserSellersAndSupervisor(CurrentCompanyId, BranchId));
        }

        // [OutputCache(Duration = 60, VaryByParam = "*",Location =OutputCacheLocation.Server)]
        public ActionResult GetItemsByBranchOffice(int BranchOfficeId, List<int> GroupsId, int PageNumber = 1)
        {

            IEnumerable<ItemsVM> Lst_Items = new List<ItemsVM>();
            if (GroupsId == null || GroupsId.Count == 0)
                return Json(new { Data = Lst_Items, ToTalPages = 0 });


            int ToTalPages = 0, pageSize = 1000;

            List<int> TypeItemsId = new List<int>() { 1, 2 };
            if (PageNumber == 1)
            {
                var TotalLots = _WarehouseItemRepository.FindBy(a => a.WHS_WarehouseId_FK == BranchOfficeId &&
                                                       a.Warehouse.Cat_CompanyId_FK == CurrentCompanyId &&
                                                      GroupsId.Contains(a.Article.SubGroup.Cat_GroupId_FK) &&
                                                       a.Active && a.Quantity > 0 //&&
                                                                                  //a.Article.ArticleTypeProduct.Any(b => TypeItemsId.Contains(b.Sys_TypeProductId_FK))
                                           ).Count();


                ToTalPages = Utilities.GetPaggingCount(TotalLots, pageSize);
            }



            Lst_Items = _WarehouseItemRepository.FindBy(a => a.WHS_WarehouseId_FK == BranchOfficeId &&
                                                               a.Warehouse.Cat_CompanyId_FK == CurrentCompanyId &&
                                                               GroupsId.Contains(a.Article.SubGroup.Cat_GroupId_FK) &&
                                                               a.Active && a.Quantity > 0 //&&
                                                                                          //a.Article.ArticleTypeProduct.Any(b => TypeItemsId.Contains(b.Sys_TypeProductId_FK)))
                                                               )
                                                   .OrderBy(a => a.Article.Id)
                                                   .Skip((PageNumber - 1) * pageSize)
                                                   .Take(pageSize)
                                                   .ToList()
                                                   .Select(a => new ItemsVM()
                                                   {
                                                       ItemId = a.Cat_ArticleId_FK,
                                                       Whs_WarehouseItemId = a.Id,
                                                       ItemCode = a.Article.Code.ToUpper(),
                                                       ItemName = a.ArticleFullName.ToUpper(),
                                                       Quantity = (int)a.Quantity,
                                                       IsSerial = a.Article.Serialized,
                                                       SeriesData = a.Warehouse_Lot?
                                                                               .SelectMany(b => b.Warehouse_LotItem.Where(c => c.Finished == false && c.CurrentQuantity > 0))
                                                                               .Select(d => new SerialData() { Whs_WarehouseLotItemId = d.Id, Serial = d.NoSerie }),
                                                       UnitPrice = a.Warehouse?.PriceList?.PriceListItems?.Where(l => l.Cat_ItemId_FK == a.Cat_ArticleId_FK)
                                                                                                      .Select(c => c.Price)
                                                                                                      .DefaultIfEmpty(0).FirstOrDefault()

                                                   });

            //a.Warehouse_Reserved != null ? a.Warehouse_Reserved.Quantity : 0


            return Json(new { Data = Lst_Items, ToTalPages });

        }

        public ActionResult OpenInventory(int WarehouseId, List<int> Auditors, List<int> Sellers,List<int> GroupsToAudit, List<HttpPostedFileBase> FilesOpen)
        {
            if (!Auditors.Any() || !Auditors.Any() || !FilesOpen.Any()  || !GroupsToAudit.Any())
                return Json(3);


            //bool IsTransfer = _MassTransferRepository.FindBy(x => (x.WHS_Start_WarehouseId_FK == WarehouseId || x.WHS_End_WarehouseId_FK == WarehouseId)
            //&& x.Sys_MassTransferStatusId_FK != 2 && x.Sys_MassTransferStatusId_FK != 4 && x.Sys_MassTransferStatusId_FK != 6).Any();

            //if (IsTransfer)
            //    return Json(9);

            var _Warehouse = _WarehouseRepository.GetSingle(a => a.Id == WarehouseId && a.Cat_CompanyId_FK == CurrentCompanyId);
            if (_Warehouse == null)
                return Json(0);


            if (_InventoryRepository.CountingInventory(WarehouseId))
                return Json(2);

            var Warehouse_LotItem = new List<Warehouse_LotItem>();

            DateTime time = Date_Now(_Warehouse.TimeZoneId).Date;
            DateTime DateNow = Date_Now(_Warehouse.TimeZoneId);

            int Folio = _InventoryRepository.NextFolio(_Warehouse.Id);

            Inventory NewInventory = new Inventory();
            NewInventory.AddInventory(Warehouse_LotItem, WarehouseId, Folio, (int)Emun_TypeAudit.Auditoria, CurrentUserId);



            var Auditores = Auditors.Select(a => new Model.InventoryAuditorUsers()
            {
                UserAuditorId_FK = a,
                Created_Date = DateTime.Now,
                Created_User = CurrentUserId
            })
                                    .ToList();

            NewInventory.InventoryAuditorUsers = Auditores;
            var SellersToAudit = Sellers.Select(a => new Model.InventorySellers() { UserId_Fk = a }).ToList();
            NewInventory.InventorySellers = SellersToAudit;

            

            _Warehouse.DoInventoryWarehouse(true, CurrentUserId);
            _InventoryRepository.Add(NewInventory);
            _unitOfWork.Commit();

            var NewGroupsToAudit = GroupsToAudit.Select(a => new AuditInventoryGroups()
                                                        {
                                                            Cat_GroupId_FK = a,
                                                            Inv_InventoryId_FK = NewInventory.Id
                                                        });

            _AuditInventoryGroupsRepository.AddRange(NewGroupsToAudit);
            _unitOfWork.Commit();

            #region AuditItems
            var ItemsNoSerie = _Warehouse_LotItemRepository.FindBy(a => a.Warehouse_Lot.WarehouseItem.WHS_WarehouseId_FK == WarehouseId &&
                                                                      a.Warehouse_Lot.WarehouseItem.Article.Serialized == false &&
                                                                      GroupsToAudit.Contains(a.Warehouse_Lot.WarehouseItem.Article.SubGroup.Cat_GroupId_FK)&&
                                                                      a.Finished == false &&
                                                                      (a.CurrentQuantity > 0 || (a.Warehouse_Reserved != null && a.Warehouse_Reserved.Quantity > 0)))
                                                          .Select(a => new {
                                                              WarehouseItemId = a.Warehouse_Lot.WHS_WarehouseItemId_FK,
                                                              a.CurrentQuantity,
                                                              ReservedQuantity = a.Warehouse_Reserved != null ? a.Warehouse_Reserved.Quantity : 0
                                                          })
                                                          .ToList()
                                                          .GroupBy(a => a.WarehouseItemId)
                                                          .Select(group => new InventoryItem
                                                          {
                                                              Inv_InventoryId_FK = NewInventory.Id,
                                                              WHS_WarehouseItemId_FK = group.Key,
                                                              CurrentQuantity = group.Sum(x => x.CurrentQuantity + x.ReservedQuantity),
                                                              Created_Date = DateNow,
                                                              Created_User = CurrentUserId
                                                          });




            var ItemsSeries = _Warehouse_LotItemRepository.FindBy(a => a.Warehouse_Lot.WarehouseItem.WHS_WarehouseId_FK == WarehouseId &&
                                                        a.Warehouse_Lot.WarehouseItem.Article.Serialized == true &&
                                                        a.Finished == false &&
                                                          GroupsToAudit.Contains(a.Warehouse_Lot.WarehouseItem.Article.SubGroup.Cat_GroupId_FK) &&
                                                        //a.Warehouse_Lot.WarehouseItem.Article.SubGroup.Group.Auditoria == true &&
                                                        (a.CurrentQuantity > 0 || (a.Warehouse_Reserved != null && a.Warehouse_Reserved.Quantity > 0)))
                                         .Select(a => new
                                         {
                                             WarehouseLotItemId = a.Id,
                                             a.CurrentQuantity,
                                             ReservedQuantity = a.Warehouse_Reserved != null ? a.Warehouse_Reserved.Quantity : 0,
                                             WarehouseItemId = a.Warehouse_Lot.WHS_WarehouseItemId_FK
                                         })
                                         .ToList()
                                         .Select(a => new InventoryItem()
                                         {
                                             Inv_InventoryId_FK = NewInventory.Id,
                                             WHS_WarehouseLotItem_OriginalId_FK = a.WarehouseLotItemId,
                                             WHS_WarehouseItemId_FK = a.WarehouseItemId,
                                             CurrentQuantity = a.CurrentQuantity + a.ReservedQuantity,
                                             Created_Date = DateNow,
                                             Created_User = CurrentUserId
                                         });



            if (ItemsNoSerie == null)
                ItemsNoSerie = new List<InventoryItem>();
            if (ItemsSeries == null)
                ItemsSeries = new List<InventoryItem>();


            var AllItemsToSave = ItemsNoSerie.Union(ItemsSeries);

            if (AllItemsToSave.Count() > 0)
            {
                _InventoryItemRepository.AddRange(AllItemsToSave);
                _unitOfWork.Commit();
            }

            #endregion


            SaveFilesAudit(NewInventory.Id, FilesOpen, true);


            return Json(1);




        }

        public ActionResult ItsPossibleToCloseTheAudit(int InventoryAuditId)
        {
            var AnySerieAdd = _InventoryItemRepository
                             .FindBy(a => a.IsAddSerie == true && a.WHS_WarehouseItemId_FK == null && a.Inv_InventoryId_FK == InventoryAuditId)
                             .Select(a => new
                             {
                                 a.Id,
                                 Serie = a.NoSerie,
                                 WarehouseId = a.Inventory.WHS_WarehouseId_FK
                             }).ToList();

            if (AnySerieAdd.Any())
                return Json(new { Status = 3, SeriesToReassign = AnySerieAdd });

            return Json(true);
        }

        public ActionResult FinishInventoryAudit(int InventoryId, List<HttpPostedFileBase> FilesClose)
        {

            if (FilesClose == null || FilesClose.Count == 0)
                return Json(3);

            var InventoryData = _InventoryRepository.GetSingle(a => a.Id == InventoryId);
            var _Warehouse = _WarehouseRepository.GetSingle(a => a.Id == InventoryData.WHS_WarehouseId_FK && a.Cat_CompanyId_FK == CurrentCompanyId);
            AddNotCount(InventoryId);
            SaveAuditSummary(InventoryId);
            InventoryData.Sys_InventoryStatusId_FK = 3;
            InventoryData.Modified_Date = DateTime.Now;
            InventoryData.Modified_User = CurrentUserId;
            _InventoryRepository.Edit(InventoryData);
            _Warehouse.DoInventoryWarehouse(false, CurrentUserId);
            _unitOfWork.Commit();

            SaveFilesAudit(InventoryId, FilesClose, false);
           
            var Diferences = InventoryItemDiferences(InventoryId);
            if (Diferences.Count() == 0)
            {
                var InventoryDataToClose = _InventoryRepository.GetSingle(a => a.Id == InventoryId);
                InventoryDataToClose.Sys_InventoryStatusId_FK = 12;
                //InventoryDataToClose.Sys_InventoryStatusId_FK = 7;
                InventoryDataToClose.Modified_Date = DateTime.Now;
                InventoryDataToClose.Modified_User = CurrentUserId;
                _InventoryRepository.Edit(InventoryDataToClose);
                _unitOfWork.Commit();
            }


            return Json(1);
        }

        public ActionResult ReassignmentSerie(IEnumerable<SerieReassignmentVM> Listseries)
        {
            var WarehouseId = Listseries.First().WarehouseId;
            try
            {
                foreach (var item in Listseries)
                {
                    var dataEdit = _InventoryItemRepository.GetSingle(x => x.Id == item.SerieId);
                    var WHSItem = _WarehouseItemRepository.GetSingle(x => x.WHS_WarehouseId_FK == WarehouseId
                    && x.Cat_ArticleId_FK == item.ArticleId);

                    if (WHSItem == null)
                    {
                        WHSItem = new WarehouseItem
                        {
                            WHS_WarehouseId_FK = WarehouseId,
                            Cat_ArticleId_FK = item.ArticleId,
                            Quantity = 0,
                            Active = true,
                            Created_Date = DateTime.Now,
                            Created_User = CurrentUserId
                        };
                        _WarehouseItemRepository.Add(WHSItem);
                        _unitOfWork.Commit();
                    }

                    dataEdit.WHS_WarehouseItemId_FK = WHSItem.Id;

                    var WHSItem2 = _WarehouseItemRepository.FindBy(x => x.Id == WHSItem.Id).Include(s => s.Warehouse.PriceList.PriceListItems).First();

                    var articleId = WHSItem.Cat_ArticleId_FK;

                    var unitPrice = WHSItem2
                        .Warehouse
                        .PriceList
                        .PriceListItems
                        .Where(l => l.Cat_ItemId_FK == articleId)
                        .Select(c => c.Price)
                        .DefaultIfEmpty(0)
                        .FirstOrDefault();

                    var newInventoryCount = new InventoryCount()
                    {
                        Inv_InventoryId_FK = dataEdit.Inv_InventoryId_FK,
                        WHS_WarehouseItemId_FK = WHSItem2.Id,
                        Count1 = 1,
                        Price = unitPrice,
                        Created_User = CurrentUserId,
                        Created_Date = DateTime.UtcNow,
                        UserId_FK_Count1 = CurrentUserId,
                        Date_Count1 = DateTime.UtcNow,
                        Shelf = "A1"
                    };
                    _InventoryCountRepository.Add(newInventoryCount);

                }
                _unitOfWork.Commit();
                return Json(1);
            }
            catch (Exception)
            {

                return Json(0);
            }
        }

        public ActionResult DownloadLayoudSecondCount()
        {
            try
            {
                string DefaultFolder = "~/App_Data";
                string FilePath = DefaultFolder + "/Layout_segundo_conteo.xlsx";
                string FullPath = Server.MapPath(FilePath);
                byte[] FileBytes = System.IO.File.ReadAllBytes(FullPath);
                return File(FileBytes, System.Net.Mime.MediaTypeNames.Application.Octet, "Layout_segundo_conteo.xlsx");
            }
            catch
            {
                return Content("No file name provided");
            }
        }
        #endregion

        #region Private
        private IEnumerable<SelectListItem> CbmStatus
        {
            get
            {
                yield return new SelectListItem { Text = Resource.Initiated, Value = "1" };
                yield return new SelectListItem { Text = "Conteo", Value = "2" };
                yield return new SelectListItem { Text = "Conteo 2", Value = "3" };
                yield return new SelectListItem { Text = Resource.Resume, Value = "7" };
                yield return new SelectListItem { Text = Resource.Authorized, Value = "8" };
                yield return new SelectListItem { Text = Resource.UploadFiles, Value = "9" };
                yield return new SelectListItem { Text = Resource.Conciliate, Value = "5" };
                yield return new SelectListItem { Text = Resource.Cancelled, Value = "6" };

            }
        }

        private void ProcessReadItemsWithCompleteData(IEnumerable<AuditItemsVM> ItemsToSave, int InventoryId)
        {

            var AuditItems_Data = _InventoryCountRepository.FindBy(a => a.Inv_InventoryId_FK == InventoryId).ToList();

            #region Manejo de lecturas no series
            var ItemsLot = ItemsToSave.Where(a => a.IsSerial == false && a.Whs_WarehouseItemId != null);

            if (ItemsLot.Count() > 0)
            {
                var ItemLotIdsToSave = ItemsLot.Select(a => a.Whs_WarehouseItemId).ToList();

                var ItemToEdit = AuditItems_Data.Where(a => ItemLotIdsToSave.Contains(a.WHS_WarehouseItemId_FK));

                var ItemIdSaved = ItemToEdit.Where(a => a.WHS_WarehouseItemId_FK != null)
                                         .Select(a => a.WHS_WarehouseItemId_FK.Value);

                foreach (var item in ItemToEdit)
                {
                    item.Count1 += (ItemsLot.Where(a => a.Whs_WarehouseItemId == item.WHS_WarehouseItemId_FK)
                                                     .FirstOrDefault()
                                                     .QuantityRead.Value);
                    item.CurrentQuantity += (ItemsLot.Where(a => a.Whs_WarehouseItemId == item.WHS_WarehouseItemId_FK)
                                                     .FirstOrDefault()
                                                     .Quantity.Value);
                }

                if (ItemIdSaved.Count() > 0)
                {
                    var ItemWhsIdWitOutNUll = ItemLotIdsToSave.Where(a => a != null).Select(a => a.Value);
                    var ItemsIdsToSave = ItemWhsIdWitOutNUll.Except(ItemIdSaved);
                    var ItemsToSave2 = ItemsToSave.Where(a => ItemsIdsToSave.Contains(a.Whs_WarehouseItemId.Value));
                    AddNewItemsReadAudit(ItemsToSave2, InventoryId);

                }
                else
                {
                    AddNewItemsReadAudit(ItemsToSave, InventoryId);
                }

            }

            #endregion

            #region Series

            var ItemsSeries = ItemsToSave.Where(a => a.IsSerial == true && a.Whs_WarehouseLotItemId!=null);
            var NewInventorySeriesItems = ItemsSeries.Select(a => new InventoryCount()
            {

                Inv_InventoryId_FK = InventoryId,
                WHS_WarehouseItemId_FK = a.Whs_WarehouseItemId,
                WHS_WarehouseLotItemId_FK = a.Whs_WarehouseLotItemId,
                CurrentQuantity = a.Quantity,
                Price = a.UnitPrice,
                Count1 = 1,
                Created_Date = DateTime.Now,
                Created_User = CurrentUserId,
                Date_Count1 = DateTime.Now,
            });
            _InventoryCountRepository.AddRange(NewInventorySeriesItems);
           
            #endregion
        



        }

        private void ProcessReadItemsWithOutCompleteData(IEnumerable<AuditItemsVM> ItemsToSave,  int InventoryId, int WarehouseId)
        {
            var AuditItems_Data = _InventoryCountRepository.FindBy(a => a.Inv_InventoryId_FK == InventoryId).ToList();
            List<AuditItemsVM> NewItemsToSave = new List<AuditItemsVM>();

            if (ItemsToSave.Where(a => a.IsSerial).Any())
            {
                var Series = ItemsToSave.Where(a => a.IsSerial).Select(a => a.Serie_Txt).ToList();

                var SeriesInInventory = _Warehouse_LotItemRepository.FindBy(a => Series.Contains(a.NoSerie) &&
                                                                     a.Warehouse_Lot.WarehouseItem.WHS_WarehouseId_FK == WarehouseId &&
                                                                     a.Warehouse_Lot.WarehouseItem.Article.Serialized == true && a.Finished==false && a.CurrentQuantity>0)
                                                            .ToList()
                                                            .Select(a => new ItemsVM()
                                                            {
                                                                Whs_WarehouseLotItemId=a.Id,
                                                                Whs_WarehouseItemId = a.Warehouse_Lot.WHS_WarehouseItemId_FK,
                                                                ItemCode = a.Warehouse_Lot.WarehouseItem.Article.Code,
                                                                ItemName = a.ArticleFullName,
                                                                Quantity = (int)a.Quantity,
                                                                IsSerial = a.Warehouse_Lot.WarehouseItem.Article.Serialized,
                                                                Serie_Txt = a.NoSerie,
                                                                UnitPrice = a.Warehouse_Lot.WarehouseItem.Warehouse.PriceList.PriceListItems.Where(l => l.Cat_ItemId_FK == a.Warehouse_Lot.WarehouseItem.Cat_ArticleId_FK && l.PriceList.Active)
                                                                                                           .Select(c => c.Price)
                                                                                                           .DefaultIfEmpty(0).FirstOrDefault()

                                                            })
                                                            .ToList();

                if (SeriesInInventory.Count() > 0)
                {
                    var Whs_WarehouseLotItemIds = SeriesInInventory.Select(a => a.Whs_WarehouseLotItemId);
                    var AUdit_SeriesSaved = AuditItems_Data.Where(a => Whs_WarehouseLotItemIds.Contains(a.WHS_WarehouseLotItemId_FK))
                                                        .Select(a => a.WHS_WarehouseLotItemId_FK)
                                                        .ToList();

                    var SeriesIdTosave = Whs_WarehouseLotItemIds.Except(AUdit_SeriesSaved);

                    var SeriesDataToSave = SeriesInInventory.Where(a => SeriesIdTosave.Contains(a.Whs_WarehouseLotItemId));

                    if (SeriesDataToSave.Count() > 0)
                    {
                        ProcessReadItemsWithCompleteData(SeriesDataToSave, InventoryId);
                        _unitOfWork.Commit();
                    }


                }

                var SeriesWitOudData = Series.Except(SeriesInInventory.Select(a => a.Serie_Txt));//serires sobrantes
                var NewItems = ItemsToSave.Where(a => SeriesWitOudData.Contains(a.Serie_Txt));
                if(NewItems.Count()>0)
                    NewItemsToSave.AddRange(NewItems);
            }


            var itemNOSeries = ItemsToSave.Where(a => a.IsSerial == false);

            if (itemNOSeries.Count() > 0)
            {
                var ItemCodesToFind = itemNOSeries.Select(a => a.ItemCode.ToUpper().Trim()).ToList();

                var ItemCodesFound= _WarehouseItemRepository.FindBy(a => ItemCodesToFind.Contains(a.Article.Code.ToUpper().Trim()) &&
                                                    a.WHS_WarehouseId_FK == WarehouseId &&
                                                    a.Article.Serialized == false)
                                        .AsNoTracking()
                                        .ToList()
                                        .Select(a => a.Article.Code.ToUpper().Trim());
                var ItemCodesNoFound = ItemCodesToFind.Except(ItemCodesFound);
                if (ItemCodesNoFound.Any())
                {
                    
                    if (ItemCodesNoFound.Count() > 0)
                    {
                        var ItemsAdd = _ItemRepository.FindBy(a => ItemCodesNoFound.Contains(a.Code.ToUpper().Trim()) &&
                                                                  a.Cat_CompanyId_FK == CurrentCompanyId).ToList();

                        var NewItems = ItemsAdd.Select(a => new WarehouseItem()
                        {
                            WHS_WarehouseId_FK = WarehouseId,
                            Cat_ArticleId_FK = a.Id,
                            Quantity = 0,
                            Active = true,
                            Created_Date = DateTime.Now,
                            Created_User = CurrentUserId
                        }).ToList();

                        if (NewItems.Count() > 0)
                        {
                            _WarehouseItemRepository.AddRange(NewItems);
                            _unitOfWork.Commit();
                        }

                        
                    }
                }





                var DataItemsinInventory = _WarehouseItemRepository.FindBy(a => ItemCodesToFind.Contains(a.Article.Code.Trim().ToUpper()) &&
                                                     a.WHS_WarehouseId_FK == WarehouseId &&
                                                     a.Article.Serialized == false)
                     .Include(a => a.Article)
                    .Include(a => a.Warehouse.PriceList.PriceListItems)
                    .ToList()
                                            .Select(a => new ItemsVM()
                                            {
                                                Whs_WarehouseItemId = a.Id,
                                                ItemCode = a.Article.Code,
                                                ItemName = a.ArticleFullName,
                                                Quantity = (int)a.Quantity,
                                                IsSerial = a.Article.Serialized,
                                                Serie_Txt = "",
                                                UnitPrice = a.Warehouse.PriceList?.PriceListItems?.Where(l => l.Cat_ItemId_FK == a.Cat_ArticleId_FK)
                                                                                           .Select(c => c.Price)
                                                                                           .DefaultIfEmpty(0).FirstOrDefault()

                                            })
                                            .ToList();
                if(DataItemsinInventory.Count>0)
                {



                    foreach(var item in DataItemsinInventory)
                    {
                       var read= itemNOSeries.Where(a => a.ItemCode.Trim().ToUpper() == item.ItemCode.Trim().ToUpper()).First();
                        item.QuantityRead = read.QuantityRead;
                    }
                    AddNewItemsReadInventoryItem(DataItemsinInventory, InventoryId);
                    ProcessReadItemsWithCompleteData(DataItemsinInventory, InventoryId);
                    _unitOfWork.Commit();
                }

                var DataItemsinInventory_Codes = DataItemsinInventory.Select(a => a.ItemCode.ToUpper().Trim());

                var NewDataReadNoData = ItemCodesToFind.Except(DataItemsinInventory_Codes);

                if (NewDataReadNoData.Count() > 0)
                    NewItemsToSave.AddRange(itemNOSeries.Where(a => NewDataReadNoData.Contains(a.ItemCode.ToUpper().Trim())));
            }



            if(NewItemsToSave.Count>0)
            {
                List<InventoryItem> NewInventoryItemS = new List<InventoryItem>();


                var SeriesToFind = NewItemsToSave.Where(a => a.IsSerial == true).Select(a => a.Serie_Txt.Trim());

               var SeriesFoundAnotherWHS= _Warehouse_LotItemRepository.FindBy(a => a.Finished == false &&
                                                       SeriesToFind.Contains(a.NoSerie))
                                            .AsNoTracking()
                                            .ToList();

                if (SeriesFoundAnotherWHS.Any())
                {
                    var SeriesTxtFound = SeriesFoundAnotherWHS.Select(a => a.NoSerie);

                    NewInventoryItemS = SeriesFoundAnotherWHS.Select(a => new InventoryItem()
                    {
                        Inv_InventoryId_FK = InventoryId,
                        IsAddSerie = false,
                        CurrentQuantity = 0,
                        NoSerie = a.NoSerie,
                        WHS_WarehouseLotItem_OriginalId_FK = a.Id,
                        WHS_WarehouseItemId_FK = a.Warehouse_Lot.WarehouseItem.Id,
                        SeriesFoundInAnotherWarehouse=true,
                        Created_Date = DateTime.Now,
                        Created_User = CurrentUserId
                    }).ToList();

                    var SeriesTxtToSave= SeriesToFind.Except(SeriesTxtFound);
                    NewItemsToSave = NewItemsToSave.Where(a =>a.IsSerial==true && SeriesTxtToSave.Contains(a.Serie_Txt)).ToList();
                }


              var NewItemsToAdd=  NewItemsToSave.Where(a=>a.IsSerial==true).Select(a => new InventoryItem() {
                  
                    Inv_InventoryId_FK = InventoryId,
                    IsAddSerie=true,
                    CurrentQuantity=0,
                    NoSerie=a.Serie_Txt,
                    Created_Date=DateTime.Now,
                    Created_User=CurrentUserId
                });
                NewInventoryItemS.AddRange(NewItemsToAdd);
                _InventoryItemRepository.AddRange(NewInventoryItemS);
                _unitOfWork.Commit();

            }
        }

       
        private void AddNewItemsReadInventoryItem(IEnumerable<AuditItemsVM> ItemsToSave, int InventoryId)
        {

            var AuditItem = _InventoryItemRepository
                .FindBy(x => x.Inv_InventoryId_FK == InventoryId)
                .AsNoTracking()
                .Select(x => x.WHS_WarehouseItemId_FK)
                .ToList();

            
            var newItems = ItemsToSave
                .Where(a => !AuditItem.Contains(a.Whs_WarehouseItemId))
                .Select(a => new InventoryItem()
                {
                    Inv_InventoryId_FK = InventoryId,
                    IsAddSerie = false,
                    CurrentQuantity = 0,
                    Created_Date = DateTime.Now,
                    Created_User = CurrentUserId,
                    WHS_WarehouseItemId_FK = a.Whs_WarehouseItemId,
                });

            
            _InventoryItemRepository.AddRange(newItems);
        }

        private void AddNewItemsReadAudit(IEnumerable<AuditItemsVM> ItemsToSave, int InventoryId)
        {
            var NewInventoryItems = ItemsToSave.Select(a => new InventoryCount()
            {
                Inv_InventoryId_FK = InventoryId,
                WHS_WarehouseItemId_FK = a.Whs_WarehouseItemId,
                WHS_WarehouseLotItemId_FK = a.IsSerial ? a.Whs_WarehouseLotItemId : null,
                Count1 = a.QuantityRead.Value,
                Price=a.UnitPrice,
                CurrentQuantity=a.Quantity,
                //IsAddSerie = (a.IsSerial && a.Whs_WarehouseLotItemId == null),
                //NoSerie = a.Serie_Txt,
                Created_Date = DateTime.Now,
                Created_User = CurrentUserId,
                Date_Count1=DateTime.Now,
                UserId_FK_Count1=CurrentUserId
                
            });

            _InventoryCountRepository.AddRange(NewInventoryItems);
        }

        public void AddNotCount(int InventoryId)
        {
            

                var ListSeriados = _InventoryItemRepository
                    .FindBy(x => x.Inv_InventoryId_FK == InventoryId && 
                                 x.WHS_WarehouseLotItem_OriginalId_FK!=null && 
                                 x.WHS_WarehouseItemId_FK != null &&
                                 x.SeriesFoundInAnotherWarehouse!=true)
                    .Select(c => c.Warehouse_LotItem_Original.Folio)
                    .ToList();

                var ListNoSeriados = _InventoryItemRepository
                    .FindBy(x => x.Inv_InventoryId_FK == InventoryId && x.WHS_WarehouseItemId_FK != null &&
                                 x.SeriesFoundInAnotherWarehouse != true)
                    .Select(c => c.WHS_WarehouseItemId_FK.Value)
                    .ToList();


                var existingCounts = _InventoryCountRepository
                    .FindBy(x => x.Inv_InventoryId_FK == InventoryId)
                    .ToList();


            var LotItemDictionary = existingCounts
                .Where(x => x.WHS_WarehouseLotItemId_FK != null)
                .Select(a => a.WHS_WarehouseLotItemId_FK.Value);
            //.ToDictionary(x => x.WHS_WarehouseLotItemId_FK.Value);

            var WarehouseItemDictionary = existingCounts
                    .Where(x => x.WHS_WarehouseItemId_FK != null)
                    .Select(a => a.WHS_WarehouseItemId_FK.Value);
                        //.GroupBy(x => x.WHS_WarehouseItemId_FK.Value)
                        //.ToDictionary(g => g.Key, g => g.First());


                
                List<InventoryCount> NewInventoryCount = new List<InventoryCount>();

            NewInventoryCount = _Warehouse_LotItemRepository.FindBy(a => ListSeriados.Contains(a.Folio) && !LotItemDictionary.Contains(a.Id))
                                          .ToList()
                                          .Select(LotItem => new InventoryCount()
                                          {
                                              Inv_InventoryId_FK = InventoryId,
                                              WHS_WarehouseLotItemId_FK = LotItem.Id,
                                              WHS_WarehouseItemId_FK = LotItem.Warehouse_Lot.WHS_WarehouseItemId_FK,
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

            

            var warehouseItem = _WarehouseItemRepository.FindBy(w => ListNoSeriados.Contains(w.Id) && !WarehouseItemDictionary.Contains(w.Id))
                                                        .ToList()
                                                        .Select(a => new InventoryCount()
                                                        {
                                                            Inv_InventoryId_FK = InventoryId,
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

        public void SaveAuditSummary(int InventoryId)
        {
            var now = DateTime.Now;

            var inventoryItems = _InventoryItemRepository
                                                        .FindBy(i => i.Inv_InventoryId_FK == InventoryId && 
                                                                     i.SeriesFoundInAnotherWarehouse!=true)
                                                        .ToList();

            var inventoryCounts = _InventoryCountRepository
                .FindBy(c => c.Inv_InventoryId_FK == InventoryId)
                .ToList();


            var serialResults = inventoryItems
                .Where(i => i.WHS_WarehouseLotItem_OriginalId_FK != null )
                .Join(
                    inventoryCounts.Where(c => c.WHS_WarehouseLotItemId_FK != null),
                    item => new
                    {
                        item.Inv_InventoryId_FK,
                        LotId = item.WHS_WarehouseLotItem_OriginalId_FK
                    },
                    count => new
                    {
                        count.Inv_InventoryId_FK,
                        LotId = count.WHS_WarehouseLotItemId_FK
                    },
                    (item, count) => new
                    {
                        item,
                        count,
                        GroupId = count.WarehouseItem.Article.SubGroup.Cat_GroupId_FK
                    }
                );


            var nonSerialResults = inventoryItems
                .Where(i => i.WHS_WarehouseLotItem_OriginalId_FK == null)
                .Join(
                    inventoryCounts.Where(c => c.WHS_WarehouseLotItemId_FK == null),
                    item => new
                    {
                        item.Inv_InventoryId_FK,
                        ItemId = item.WHS_WarehouseItemId_FK
                    },
                    count => new
                    {
                        count.Inv_InventoryId_FK,
                        ItemId = count.WHS_WarehouseItemId_FK
                    },
                    (item, count) => new
                    {
                        item,
                        count,
                        GroupId = count.WarehouseItem.Article.SubGroup.Cat_GroupId_FK
                    }
                );


            var allResults = serialResults.Concat(nonSerialResults);


            var results = allResults
                .GroupBy(x => x.GroupId)
                .Select(g => new InventoryDifference
                {
                    GroupId_FK = g.Key,
                    Inv_InventoryId_FK = InventoryId,
                    MissingMoney = g.Sum(x => (x.count.Count1 < x.item.CurrentQuantity)
                        ? -1 * (x.item.CurrentQuantity - x.count.Count1.GetValueOrDefault()) * (x.count.Price ?? 0)
                        : 0),
                    SpareMoney = g.Sum(x => (x.count.Count1 > x.item.CurrentQuantity)
                        ? (x.count.Count1.GetValueOrDefault() - x.item.CurrentQuantity) * (x.count.Price ?? 0)
                        : 0),
                    ToPay = g.Sum(x => (x.count.Count1.GetValueOrDefault() - x.item.CurrentQuantity) * (x.count.Price ?? 0)),
                    Created_User = CurrentUserId,
                    Created_Date = now
                })
                .ToList();

            _InventoryDifferenceRepository.AddRange(results);
          
        }

        private void SaveFilesAudit(int InventoryId, List<HttpPostedFileBase> FilesToSave, bool OpenAuditInventory)
        {
            #region Files
            string FullPath = Path.Combine(CurrentPathFiles, CurrentCompanyId.ToString(), "InventoryAudit", InventoryId.ToString());
            if (!Directory.Exists(FullPath))
                Directory.CreateDirectory(FullPath);
            
            List<InventoryFile> NewFiles = new List<InventoryFile>();
            foreach (var FileToSave in FilesToSave)
            {
                try
                {
                    string fileName = OpenAuditInventory?"Apertura_":"Cierre_";
                    fileName += FileToSave.FileName;
                    string FullPathFile = Path.Combine(FullPath, fileName);
                    FileToSave.SaveAs(FullPathFile);

                    NewFiles.Add(new InventoryFile
                    {
                        InventoryId_FK= InventoryId,
                        Created_User = CurrentUserId,
                        Created_Date = DateTime.Now,
                        Name = fileName
                    });
                }
                catch 
                {

                    
                }
            }

            _InventoryFileRepository.AddRange(NewFiles);
            _unitOfWork.Commit();
            #endregion
        }

        private IEnumerable<InventoryArticleVM> InventoryItemDiferences(int AuditInventoryId)
        {
          
                return _InventoryItemRepository.FindBy(a => a.Inv_InventoryId_FK == AuditInventoryId &&
                                              a.Inventory.Warehouse.Cat_CompanyId_FK == CurrentCompanyId &&
                                              a.Inventory.Sys_InventoryStatusId_FK == 3 &&
                                              a.SeriesFoundInAnotherWarehouse != true
                                              )
                           .ToList()
                           .Select(audit => new InventoryArticleVM(audit, ""))
                           .Where(a => a.CurrentQuantity != a.Count);
          
        }



        #endregion


        #region Excel

        public ActionResult GetFileExcel(int InventoryId, bool Complete)
        {
            try
            {
                DataTable dt = new DataTable();
                dt.Columns.Add(Resource.Code, typeof(string));
                dt.Columns.Add(Resource.Article, typeof(string));
                dt.Columns.Add(Resource.Group, typeof(string));
                dt.Columns.Add(Resource.Serie, typeof(string));
                dt.Columns.Add("Stock", typeof(int));
                dt.Columns.Add(Resource.Count, typeof(int));
                dt.Columns.Add(Resource.Difference, typeof(int));

                for (int i = 0; i < dt.Columns.Count; i++)
                    dt.Columns[i].AllowDBNull = true;

                var inventoryItems = _InventoryItemRepository
                    .FindBy(x => x.Inv_InventoryId_FK == InventoryId)
                    .Select(x => new
                    {
                        ArticleCode = x.Warehouse_LotItem_Original == null ? x.WarehouseItem.Article.Code : x.Warehouse_LotItem_Original.Warehouse_Lot.WarehouseItem.Article.Code,
                        ArticleName = x.Warehouse_LotItem_Original == null ? x.WarehouseItem.Article.Name : x.Warehouse_LotItem_Original.Warehouse_Lot.WarehouseItem.Article.Name,
                        Group = x.Warehouse_LotItem_Original == null ? x.WarehouseItem.Article.SubGroup.Group.Name : x.Warehouse_LotItem_Original.Warehouse_Lot.WarehouseItem.Article.SubGroup.Group.Name,
                        Serie = x.IsAddSerie == true ? x.NoSerie : x.Warehouse_LotItem_Original.NoSerie,
                        Stock = x.CurrentQuantity,
                        LotItemId = x.WHS_WarehouseLotItem_OriginalId_FK,
                        WHSItem = x.WHS_WarehouseItemId_FK,
                        IsSerial = x.Warehouse_LotItem_Original == null ? x.WarehouseItem.Article.Serialized : x.Warehouse_LotItem_Original.Warehouse_Lot.WarehouseItem.Article.Serialized
                    })
                    .ToList();

                var inventoryCounts = _InventoryCountRepository
                    .FindBy(x => x.Inv_InventoryId_FK == InventoryId)
                    .Select(x => new
                    {
                        Count = x.Count1,
                        LotItemId = x.WHS_WarehouseLotItemId_FK,
                        WHSItem = x.WHS_WarehouseItemId_FK
                    })
                    .ToList();

                var result = from item in inventoryItems
                             join count in inventoryCounts
                                 on new { item.LotItemId, item.WHSItem }
                                 equals new { count.LotItemId, count.WHSItem }
                                 into gj
                             from subcount in gj.DefaultIfEmpty()
                             let counted = subcount?.Count ?? 0
                             where Complete || item.Stock != counted  
                             select new
                             {
                                 item.ArticleCode,
                                 item.ArticleName,
                                 item.Serie,
                                 item.Stock,
                                 Count = counted,
                                 item.Group
                             };

                foreach (var row in result)
                {
                    decimal difference = row.Stock - row.Count;
                    dt.Rows.Add(row.ArticleCode,row.ArticleName, row.Group, row.Serie, row.Stock, row.Count, difference);
                }

                string fileName = string.Format("{0}_{1}", Resource.Detail, Resource.Inventory);
                var fileBytes = Utilities.DataTableToExcel(dt, fileName, true);

                if (fileBytes == null)
                    return Content("No file name provided");
                else
                    return File(fileBytes, System.Net.Mime.MediaTypeNames.Application.Octet, string.Format("{0}.xlsx", fileName));
            }
            catch (Exception e)
            {
                return Content(Resource.AnUnexpectedError);
            }
        }

        #endregion
    }
}