using ITNS.ERP.Controllers;
using ITNS.ERP.Data.Extensions;
using ITNS.ERP.Data.Infrastructure;
using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Localization;
using ITNS.ERP.Model;
using ITNS.ERP.Web.Helpers;
using ITNS.ERP.Web.ViewModels.Warehouses;
using ITNS.ERP.Web.ViewModels.Warehouses.Report;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;
using System.Data;
using System.Security.Cryptography.X509Certificates;
using System.Security.AccessControl;
using System.Data.Entity;
using System.Data.Entity.Validation;

namespace ITNS.ERP.Web.Areas.Warehouses.Controllers
{
    public class ReportController : BaseController
    {
        #region Properties
        private readonly IEntityBaseRepository<Warehouse> _WarehouseRepository;
        private readonly IEntityBaseRepository<WarehouseItem> _WarehouseItemRepository;
        private readonly IEntityBaseRepository<Warehouse_Lot> _Warehouse_LotRepository;
        private readonly IEntityBaseRepository<Warehouse_LotItem> _Warehouse_LotItemRepository;
        private readonly IEntityBaseRepository<Warehouse_Historical> _Warehouse_HistoricalRepository;
        private readonly IEntityBaseRepository<Warehouse_Reserved_Historical> _Warehouse_Reserved_HistoricalRepository;
        private readonly IEntityBaseRepository<WarehouseItem_Historical> _WarehouseItem_HistoricalRepository;
        private readonly IEntityBaseRepository<Company> _CompanyRepository;
        private readonly IEntityBaseRepository<DocumentWarehouseItemLot> _DocumentWarehouseItemLotRepository;
        private readonly IEntityBaseRepository<PurchaseOrder> _PurchaseOrderRepository;
        private readonly IEntityBaseRepository<WarehousePOItem_Historical> _WarehousePOItem_HistoricalRepository;
        private readonly IEntityBaseRepository<SPGetPCI> _SPGetPCIRepository;
        private readonly IEntityBaseRepository<UserGroup> _UserGroupRepository;
        protected readonly IComboBox _IComboBox;
        #endregion

        #region Constructor 
        public ReportController(
            IEntityBaseRepository<Warehouse> WarehouseRepository
            ,IEntityBaseRepository<WarehouseItem> WarehouseItemRepository
            ,IEntityBaseRepository<Warehouse_Lot> Warehouse_LotRepository
            ,IEntityBaseRepository<Warehouse_LotItem> Warehouse_LotItemRepository
            ,IEntityBaseRepository<Warehouse_Historical> Warehouse_HistoricalRepository
            ,IEntityBaseRepository<Warehouse_Reserved_Historical> Warehouse_Reserved_HistoricalRepository
            ,IEntityBaseRepository<WarehouseItem_Historical> WarehouseItem_HistoricalRepository
            ,IEntityBaseRepository<Company> CompanyRepository
            ,IEntityBaseRepository<DocumentWarehouseItemLot> DocumentWarehouseItemLotRepository
            , IEntityBaseRepository<PurchaseOrder> PurchaseOrderRepository
            , IEntityBaseRepository<WarehousePOItem_Historical> WarehousePOItem_HistoricalRepository
            , IEntityBaseRepository<SPGetPCI> SPGetPCIRepository
            , IEntityBaseRepository<UserGroup> UserGroupRepository
            , IComboBox IComboBox
            ,IUnitOfWork unitOfWork
            ) : base(unitOfWork)
        {
            _WarehouseRepository = WarehouseRepository;
            _WarehouseItemRepository = WarehouseItemRepository;
            _Warehouse_LotRepository = Warehouse_LotRepository;
            _Warehouse_LotItemRepository = Warehouse_LotItemRepository;
            _Warehouse_HistoricalRepository = Warehouse_HistoricalRepository;
            _Warehouse_Reserved_HistoricalRepository = Warehouse_Reserved_HistoricalRepository;
            _WarehouseItem_HistoricalRepository = WarehouseItem_HistoricalRepository;
            _CompanyRepository = CompanyRepository;
            _DocumentWarehouseItemLotRepository = DocumentWarehouseItemLotRepository;
            _PurchaseOrderRepository = PurchaseOrderRepository;
            _WarehousePOItem_HistoricalRepository = WarehousePOItem_HistoricalRepository;
            _SPGetPCIRepository = SPGetPCIRepository;
            _UserGroupRepository = UserGroupRepository;
            _IComboBox = IComboBox;
        }
        #endregion

        #region Actions

        public ActionResult GetExcelHistoricWarehouse(DateTime Date, int? Warehouse, int? Article)
        {
            try
            {
                //DataTable DT = new DataTable();
                //DT.Columns.Add(Resource.Date, typeof(DateTime));
                //DT.Columns.Add(Resource.Warehouse, typeof(string));
                //DT.Columns.Add(Resource.Code, typeof(string));
                //DT.Columns.Add(Resource.Name, typeof(string));
                //DT.Columns.Add(Resource.UnitOfMeasure, typeof(string));
                //DT.Columns.Add(Resource.Quantity, typeof(decimal));
                //DT.Columns.Add(Resource.Reserved, typeof(decimal));
                //DT.Columns.Add(Resource.Total + " " + Resource.Quantity, typeof(decimal));
                //DT.Columns.Add(Resource.AverageCost, typeof(decimal));
                //DT.Columns.Add(Resource.TotalCost, typeof(decimal));

                var users = _UserGroupRepository.GetSingle(z => z.Admin_UserId_FK == CurrentUserId)?.Admin_UserId_FK;
                var HistoricWarehouse = _WarehouseItem_HistoricalRepository.GetWarehouseItem_Historicals(CurrentCompanyId, Date, Warehouse, Article, users).ToList();

                //foreach (var item in HistoricWarehouse)
                //{
                //    HistoricWarehouseVM Datavm = new HistoricWarehouseVM(item);

                //    DT.Rows.Add(
                //        string.Format("{0: yyyy-MM-dd}", Datavm.Date),
                //        Datavm.Warehouse,
                //        Datavm.ArticleCode,
                //        Datavm.ArticleName,
                //        Datavm.UM,
                //        Datavm.Quantity,
                //        Datavm.Reserved,
                //        Datavm.Total,
                //        Datavm.AverageCost,
                //        Datavm.Amount
                //        );
                //}

                string FileName = string.Format("{0}_{1}", Resource.Historical + "_" + Resource.Warehouse, Date.ToString("yyyy_MM_dd"));
                //var FileBytes = Utilities.DataTableToExcel(DT, FileName, true);

                var FileBytes = Helpers.DownloadReports.Warehouse.HistoricWarehouseReports.GetExcelHistoricWarehouse(HistoricWarehouse);
                if (FileBytes == null)
                    return Content("No file name provided");
                else
                    return File(FileBytes, System.Net.Mime.MediaTypeNames.Application.Octet, string.Format("{0}.xlsx", FileName));

            }
            catch(Exception e)
            {
                return Content(Resource.AnUnexpectedError);
            }
        }

        public ActionResult HistoricWarehouse()
        {
            ViewBag.ActionMenuUrl = "/Warehouses/Report/HistoricWarehouse";
            ICollection<HistoricWarehouseVM> Result = new List<HistoricWarehouseVM>();
            ViewBag.SPGetPCI = 0;

            ViewBag.Warehouse = _IComboBox.GetWarehouse(CurrentCompanyId, true);
            ViewBag.Article = _IComboBox.GetArticle(CurrentCompanyId, true);
            ViewBag.HistoricGeneral = _CompanyRepository.GetSingle(a => a.Id == CurrentCompanyId).CompanySystemAlteration.HistoricGeneral;
            
            return View(Result);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult HistoricWarehouse(DateTime Date, int? Warehouse, int? Article)
        {
            ViewBag.ActionMenuUrl = "/Warehouses/Report/HistoricWarehouse";
            ICollection<HistoricWarehouseVM> Result = new List<HistoricWarehouseVM>();
            ViewBag.SPGetPCI = 0;
            try
            {
                try
                {
                    Dictionary<string, object> Pa = new Dictionary<string, object>();
                    Pa.Add("Date", Date);
                    Pa.Add("CompanyID", CurrentCompanyId);
                    List<SPGetPCI> R = _SPGetPCIRepository.ExecuteStoreProcedure("SP_Get_PCI", Pa).ToList();
                    if(R.Count!=0)
                    ViewBag.SPGetPCI = R.FirstOrDefault().DETIMPORTE;
                }
                catch
                { }

                var users = _UserGroupRepository.GetSingle(z => z.Admin_UserId_FK == CurrentUserId)?.Admin_UserId_FK;
                foreach (var itemHistoric in _WarehouseItem_HistoricalRepository.GetWarehouseItem_Historicals(CurrentCompanyId, Date, Warehouse, Article, users))
                {
                    HistoricWarehouseVM _Item = new HistoricWarehouseVM(itemHistoric);
                    if (Result.Count() > 0) 
                    {

                        if (Result.Any(a => a.ID_Lot == _Item.ID_Lot && a.WarehouseId == _Item.WarehouseId) && !_CompanyRepository.GetSingle(a => a.Id == CurrentCompanyId).CompanySystemAlteration.HistoricGeneral)
                        {
                            var ItemLot = Result.Where(a => a.ID_Lot == _Item.ID_Lot && a.WarehouseId == _Item.WarehouseId).FirstOrDefault();

                            ItemLot.Quantity += _Item.Quantity;
                            ItemLot.Total += _Item.Total;
                            ItemLot.Reserved += _Item.Reserved;
                            ItemLot.Subtotal += _Item.Subtotal;

                        }else
                        if (Result.Any(a => a.ArticleCode == _Item.ArticleCode && a.WarehouseId == _Item.WarehouseId) && _CompanyRepository.GetSingle(a => a.Id == CurrentCompanyId).CompanySystemAlteration.HistoricGeneral)
                        {
                            var ItemLot = Result.Where(a => a.ID_Lot == _Item.ID_Lot && a.WarehouseId == _Item.WarehouseId).FirstOrDefault();

                            ItemLot.Quantity += _Item.Quantity;
                            ItemLot.Total += _Item.Total;
                            ItemLot.Reserved += _Item.Reserved;
                            ItemLot.Subtotal += _Item.Subtotal;

                        }
                        else
                            Result.Add(_Item);

                    }
                    else
                        Result.Add(_Item);


                }
            }
            catch(Exception e) { }

            ViewBag.HistoricGeneral = _CompanyRepository.GetSingle(a => a.Id == CurrentCompanyId).CompanySystemAlteration.HistoricGeneral;
            ViewBag.Warehouse = _IComboBox.GetWarehouse(CurrentCompanyId, true);
            ViewBag.Article = _IComboBox.GetArticle(CurrentCompanyId, true);

            return View(Result);
        }

        public ActionResult CyclicGeneral()
        {
            ViewBag.ActionMenuUrl = "/Warehouses/Report/CyclicGeneral";
            ICollection<InventoryVM> Result = new List<InventoryVM>();

            ViewBag.Warehouse = _IComboBox.GetWarehouse(CurrentCompanyId, true);
            ViewBag.HistoricalTypeMovement = CbmHistoricalTypeMovement;

            return View(Result);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult CyclicGeneral(DateTime DateStart, DateTime DateEnd, int? Warehouse, int? TypeMovement)
        {
            ViewBag.ActionMenuUrl = "/Warehouses/Report/CyclicGeneral";

            ICollection<InventoryVM> Result = new List<InventoryVM>();
            List<int> WarehouseL = new List<int>();
            try
            {
                if (Warehouse != null)
                    WarehouseL.Add(Warehouse.Value);
                //
                var HistoricalArticlesIds = _Warehouse_HistoricalRepository.GetWarehouse_Historicals(DateStart, DateEnd, CurrentCompanyId, WarehouseL, null, TypeMovement, null, false,null)
                    .Where(a => a.Sys_HistoricalTypeMovementId_FK != 1)
                    .GroupBy(a => a.Warehouse_LotItem.Warehouse_Lot.WarehouseItem.Cat_ArticleId_FK)
                    .Select(a => a.Key);

                var ReservedArticlesIds = _Warehouse_Reserved_HistoricalRepository.GetWarehouse_Reserved_Historicals(DateStart, DateEnd, CurrentCompanyId, Warehouse, null, TypeMovement, null,null)
                    .Where(a => a.Sys_HistoricalTypeMovementId_FK == 2)
                    .GroupBy(a => a.Warehouse_Reserved.Warehouse_LotItem.Warehouse_Lot.WarehouseItem.Cat_ArticleId_FK)
                    .Select(a => a.Key);

                var ArticlesIds = HistoricalArticlesIds.Union(ReservedArticlesIds);

                var Items = _WarehouseItemRepository.GetWarehouses(CurrentCompanyId, Warehouse, null, null, null, true, null, null, null, null, null, null, null,null)
                    .Where(a => ArticlesIds.Contains(a.Cat_ArticleId_FK));

                foreach (var item in Items)
                    Result.Add(new InventoryVM(item));
            }
            catch { }

            ViewBag.Warehouse = _IComboBox.GetWarehouse(CurrentCompanyId, true);
            ViewBag.HistoricalTypeMovement = CbmHistoricalTypeMovement;

            return View(Result);
        }

        public ActionResult CyclicDetail()
        {
            ViewBag.ActionMenuUrl = "/Warehouses/Report/CyclicDetail";


            ICollection<WarehouseLotVM> Result = new List<WarehouseLotVM>();

            ViewBag.Warehouse = _IComboBox.GetWarehouse(CurrentCompanyId, true);
            ViewBag.HistoricalTypeMovement = CbmHistoricalTypeMovement;

            return View(Result);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult CyclicDetail(DateTime DateStart, DateTime DateEnd, int? Warehouse, int? TypeMovement)
        {
            ViewBag.ActionMenuUrl = "/Warehouses/Report/CyclicDetail";

            ICollection<WarehouseLotVM> Result = new List<WarehouseLotVM>();
            try
            {

                List<int> WarehouseL = new List<int>();
                if (Warehouse != null)
                    WarehouseL.Add(Warehouse.Value); 

                var HistoricalArticlesIds = _Warehouse_HistoricalRepository.GetWarehouse_Historicals(DateStart, DateEnd, CurrentCompanyId, WarehouseL, null, TypeMovement, null, false,null)
                    .Where(a => a.Sys_HistoricalTypeMovementId_FK != 1)
                    .GroupBy(a => a.Warehouse_LotItem.Warehouse_Lot.WarehouseItem.Cat_ArticleId_FK)
                    .Select(a => a.Key);

                var ReservedArticlesIds = _Warehouse_Reserved_HistoricalRepository.GetWarehouse_Reserved_Historicals(DateStart, DateEnd, CurrentCompanyId, Warehouse, null, TypeMovement, null,null)
                    .Where(a => a.Sys_HistoricalTypeMovementId_FK == 2)
                    .GroupBy(a => a.Warehouse_Reserved.Warehouse_LotItem.Warehouse_Lot.WarehouseItem.Cat_ArticleId_FK)
                    .Select(a => a.Key);

                var ArticlesIds = HistoricalArticlesIds.Union(ReservedArticlesIds);

                var LotItems = _Warehouse_LotItemRepository.GetWarehouse_LotItems(CurrentCompanyId, Warehouse, null, null, null, null, null, null, null, true, null)
                    .Where(a => ArticlesIds.Contains(a.Warehouse_Lot.WarehouseItem.Cat_ArticleId_FK));

                foreach (var item in LotItems.OrderBy(a => a.Warehouse_Lot.WarehouseItem.Cat_ArticleId_FK))
                    Result.Add(new WarehouseLotVM(item));
            }
            catch { }

            ViewBag.Warehouse = _IComboBox.GetWarehouse(CurrentCompanyId, true);
            ViewBag.HistoricalTypeMovement = CbmHistoricalTypeMovement;

            return View(Result);
        }

        public ActionResult CyclicGeneralReportToExcel(DateTime DateStart, DateTime DateEnd, int? Warehouse, int? TypeMovement)
        {
            try
            {
                DataTable DT = new DataTable();
                DT.Columns.Add(Resource.Warehouse, typeof(string));
                DT.Columns.Add(Resource.Article, typeof(string));
                DT.Columns.Add(Resource.UnitOfMeasure, typeof(string));
                DT.Columns.Add(Resource.Balance, typeof(decimal));
                DT.Columns.Add(Resource.Reserved, typeof(decimal));
                DT.Columns.Add(string.Format("{0} {1}", Resource.Quantity, Resource.Total), typeof(decimal));

                for (int i = 0; i < DT.Columns.Count; i++)
                    DT.Columns[i].AllowDBNull = true;


                List<int> WarehouseL = new List<int>();
                if (Warehouse != null)
                    WarehouseL.Add(Warehouse.Value); 

                //var users = _UserGroupRepository.GetSingle(z => z.Admin_UserId_FK == CurrentUserId)?.Admin_UserId_FK;
                var HistoricalArticlesIds = _Warehouse_HistoricalRepository.GetWarehouse_Historicals(DateStart, DateEnd, CurrentCompanyId, WarehouseL, null, TypeMovement, null, false,null)
                    .Where(a => a.Sys_HistoricalTypeMovementId_FK != 1)
                    .GroupBy(a => a.Warehouse_LotItem.Warehouse_Lot.WarehouseItem.Cat_ArticleId_FK)
                    .Select(a => a.Key);

                var ReservedArticlesIds = _Warehouse_Reserved_HistoricalRepository.GetWarehouse_Reserved_Historicals(DateStart, DateEnd, CurrentCompanyId, Warehouse, null, TypeMovement, null,null)
                    .Where(a => a.Sys_HistoricalTypeMovementId_FK == 2)
                    .GroupBy(a => a.Warehouse_Reserved.Warehouse_LotItem.Warehouse_Lot.WarehouseItem.Cat_ArticleId_FK)
                    .Select(a => a.Key);

                var ArticlesIds = HistoricalArticlesIds.Union(ReservedArticlesIds);

                var Items = _WarehouseItemRepository.GetWarehouses(CurrentCompanyId, Warehouse, null, null, null, true, null, null, null, null, null, null, null,null)
                    .Where(a => ArticlesIds.Contains(a.Cat_ArticleId_FK));

                foreach (var item in Items)
                {
                    InventoryVM general = new InventoryVM(item);
                    DT.Rows.Add(
                        general.Warehouse,
                        general.Article,
                        general.UM,
                        general.Quantity,
                        general.Reserved,
                        general.TotalQuantity
                        );
                }
                
                
                string fileName = string.Format("{0}_{1}_{2}", Resource.General, Resource.Cyclic, DateStart.ToString("yyyy_MM_dd"), DateEnd.ToString("yyyy_MM_dd"));
                var FileBytes = Utilities.DataTableToExcel(DT, fileName, true);

                if (FileBytes == null)
                    return Content("No file name provided");
                else
                    return File(FileBytes, System.Net.Mime.MediaTypeNames.Application.Octet, string.Format("{0}.xlsx", fileName));

            }
            catch (Exception e)
            {
                return Content("No file name provided");
            }
        }

        public ActionResult CyclicDetailReportToExcel(DateTime DateStart, DateTime DateEnd, int? Warehouse, int? TypeMovement)
        {
            try
            {                
                DataTable DT = new DataTable();
                DT.Columns.Add(Resource.Warehouse, typeof(string));
                DT.Columns.Add(Resource.Article, typeof(string));
                DT.Columns.Add(Resource.UnitOfMeasure, typeof(string));
                DT.Columns.Add(Resource.Id, typeof(string));
                DT.Columns.Add(Resource.Shelf, typeof(string));
                DT.Columns.Add(Resource.Lot, typeof(int));
                DT.Columns.Add(string.Format("{0} {1}", Resource.Parent, Resource.Id), typeof(decimal));
                DT.Columns.Add(Resource.ExpirationDate, typeof(DateTime));
                DT.Columns.Add(Resource.Initial, typeof(decimal));
                DT.Columns.Add(Resource.Balance, typeof(decimal));
                DT.Columns.Add(Resource.Reserved, typeof(decimal));
                DT.Columns.Add(string.Format("{0} {1}", Resource.Quantity, Resource.Total), typeof(decimal));                

                for (int i = 0; i < DT.Columns.Count; i++)
                    DT.Columns[i].AllowDBNull = true;
                //var users = _UserGroupRepository.GetSingle(z => z.Admin_UserId_FK == CurrentUserId)?.Admin_UserId_FK;


                List<int> WarehouseL = new List<int>();
                if (Warehouse != null)
                    WarehouseL.Add(Warehouse.Value); 

                var HistoricalArticlesIds = _Warehouse_HistoricalRepository.GetWarehouse_Historicals(DateStart, DateEnd, CurrentCompanyId, WarehouseL, null, TypeMovement, null, false,null)
                    .Where(a => a.Sys_HistoricalTypeMovementId_FK != 1)
                    .GroupBy(a => a.Warehouse_LotItem.Warehouse_Lot.WarehouseItem.Cat_ArticleId_FK)
                    .Select(a => a.Key);

                var ReservedArticlesIds = _Warehouse_Reserved_HistoricalRepository.GetWarehouse_Reserved_Historicals(DateStart, DateEnd, CurrentCompanyId, Warehouse, null, TypeMovement, null,null)
                    .Where(a => a.Sys_HistoricalTypeMovementId_FK == 2)
                    .GroupBy(a => a.Warehouse_Reserved.Warehouse_LotItem.Warehouse_Lot.WarehouseItem.Cat_ArticleId_FK)
                    .Select(a => a.Key);

                var ArticlesIds = HistoricalArticlesIds.Union(ReservedArticlesIds);

                var LotItems = _Warehouse_LotItemRepository.GetWarehouse_LotItems(CurrentCompanyId, Warehouse, null, null, null, null, null, null, null, true, null)
                    .Where(a => ArticlesIds.Contains(a.Warehouse_Lot.WarehouseItem.Cat_ArticleId_FK));

                foreach (var item in LotItems.OrderBy(a => a.Warehouse_Lot.WarehouseItem.Cat_ArticleId_FK))
                {
                    WarehouseLotVM cyclic = new WarehouseLotVM(item);
                    DT.Rows.Add(
                        cyclic.Warehouse,
                        cyclic.Article,
                        cyclic.UnitOfMeasure,
                        cyclic.Folio,
                        cyclic.Shelf,
                        cyclic.Lot,
                        cyclic.ParentFolio,
                        cyclic.ExpireDate,
                        cyclic.Quantity,
                        cyclic.CurrentQuantity,
                        cyclic.Reserved,
                        cyclic.TotalCurrentQuantity
                        );
                }                

                string fileName = string.Format("{0}_{1}_{2}", Resource.Detail,Resource.Cyclic, DateStart.ToString("yyyy_MM_dd"), DateEnd.ToString("yyyy_MM_dd"));
                var FileBytes = Utilities.DataTableToExcel(DT, fileName, true);

                if (FileBytes == null)
                    return Content("No file name provided");
                else
                    return File(FileBytes, System.Net.Mime.MediaTypeNames.Application.Octet, string.Format("{0}.xlsx", fileName));

            }
            catch (Exception e)
            {
                return Content("No file name provided");
            }
        }
         
        public ActionResult InventoryLot()
        {
            ICollection<InventoryLotVM> Result = new List<InventoryLotVM>();
            try
            {

                DateTime DateStart = DateTime.Now.AddMonths(-1);
                DateTime DateEnd = DateTime.Now.AddDays(1);
                var data= _Warehouse_LotItemRepository.FindBy(a=> a.Created_Date >= DateStart
                                                && a.Created_Date < DbFunctions.AddDays(DateEnd, 1));
                foreach (var item in data)
                    Result.Add(new InventoryLotVM(item));
            }
            catch
            {
                ModelState.AddModelError("", Resource.AnUnexpectedError);
            }

            ViewBag.Warehouse = _IComboBox.GetWarehouse(CurrentCompanyId, true);
            ViewBag.ValueWithExistence = true;
            ViewBag.Provider = _IComboBox.GetProvider(CurrentCompanyId, true);

            return View(Result);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult InventoryLot(int? Warehouse, int? Provider, int? Lot)
        {
            ICollection<InventoryLotVM> Result = new List<InventoryLotVM>();
            try
            {
                var LotItem = _Warehouse_LotItemRepository.GetLot(CurrentCompanyId, Warehouse, Provider,null, null, null, Lot, null, null, null, true);
                foreach (var item in LotItem)
                    Result.Add(new InventoryLotVM(item));
            }
            catch
            {
                ModelState.AddModelError("", Resource.AnUnexpectedError);
            }

            ViewBag.Warehouse = _IComboBox.GetWarehouse(CurrentCompanyId, true);
            ViewBag.ValueWithExistence = true;
            ViewBag.Provider = _IComboBox.GetProvider(CurrentCompanyId, true);

            return View(Result);
        }

        public ActionResult SlowMovementInventory()
        {
            //ViewBag.ActionMenuUrl = "Warehouses/Report/SlowMovementInventory";
            IEnumerable<int> TypeProduct = new List<int> { 1 };//MP
            ViewBag.Warehouse = _IComboBox.GetWarehouseByTypeProduct(CurrentCompanyId, TypeProduct, true);
            ViewBag.Article = _IComboBox.GetArticle(CurrentCompanyId, true);
            
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult SlowMovementInventory(DateTime DateStart, DateTime DateEnd, int? WarehouseId, int? ArticleId)
        {
            //ViewBag.ActionMenuUrl = "Warehouses/Report/SlowMovementInventory";
            List<SlowMovementInventoryVM> Result = new List<SlowMovementInventoryVM>();
            try
            {

                List<int> WarehouseL = new List<int>();
                if (WarehouseId != null)
                    WarehouseL.Add(WarehouseId.Value); 

                //var Data = _WarehouseItemRepository.GetSlowMovement(CurrentCompanyId, DateStart, DateEnd , WarehouseId, ArticleId);
                var Data = _WarehouseItemRepository.GetWarehouses(CurrentCompanyId, WarehouseId, null, ArticleId, null, true, null, null, null, null, null, null, null,null);
                var Historicals = _Warehouse_HistoricalRepository.GetWarehouse_Historicals(DateStart, DateEnd, CurrentCompanyId,
                    WarehouseL, ArticleId, 6, null, false,null);

                foreach (var item in Data)
                {
                    Result.Add(new SlowMovementInventoryVM(item, Historicals));
                }
            }
            catch
            {
                ModelState.AddModelError("", Resource.AnUnexpectedError);
            }

            IEnumerable<int> TypeProduct = new List<int> { 1 };//MP
            ViewBag.Warehouse = _IComboBox.GetWarehouseByTypeProduct(CurrentCompanyId, TypeProduct, true);
            ViewBag.Article = _IComboBox.GetArticle(CurrentCompanyId, true);

            return View(Result);
        }
         
         
        public ActionResult InventoryTransito()
        {
            ViewBag.ActionMenuUrl = "/Warehouses/Report/HistoricWarehouse";
            ICollection<POHistoricWarehouseVM> Result = new List<POHistoricWarehouseVM>();
             
            ViewBag.Article = _IComboBox.GetArticle(CurrentCompanyId, true); 

            return View(Result);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult InventoryTransito(DateTime Date,int? Article)
        {
            ViewBag.ActionMenuUrl = "/Warehouses/Report/HistoricWarehouse";
            ICollection<POHistoricWarehouseVM> Result = new List<POHistoricWarehouseVM>();

            try
            {
                foreach (var itemHistoric in 
                    _WarehousePOItem_HistoricalRepository
                .FindBy(a =>
                    a.Year == Date.Year
                    && a.Month == Date.Month
                    && a.Day == Date.Day 
                    && (Article == null || a.Cat_ArticleId_FK == Article)
                ).Include(i=> i.PurchaseOrder.PPInvoiceOC.Select(s=> s.PPInvoice)))
                {
                    POHistoricWarehouseVM _Item = new POHistoricWarehouseVM(itemHistoric);
                    Result.Add(_Item);
                }
            }
            catch (Exception e) { } 
            ViewBag.Article = _IComboBox.GetArticle(CurrentCompanyId, true);

            return View(Result);
        }
        #endregion

        #region Private

        private IEnumerable<SelectListItem> CbmHistoricalTypeMovement
        {
            get
            {
                yield return new SelectListItem
                {
                    Text = string.Format("{0} | {1}"
                    ,_CompanyRepository.CompanyPrefix(CurrentCompanyId, CompanyExtensions.PrefixCompany.PrefixPickingList), Resource.PickingList)
                    ,Value = "1" 
                };
                yield return new SelectListItem
                {
                    Text = string.Format("{0} | {1}"
                    ,_CompanyRepository.CompanyPrefix(CurrentCompanyId, CompanyExtensions.PrefixCompany.PrefixInvoice), Resource.Invoice)
                    ,Value = "2"
                };
                yield return new SelectListItem
                {
                    Text = string.Format("{0} | {1}"
                    ,_CompanyRepository.CompanyPrefix(CurrentCompanyId, CompanyExtensions.PrefixCompany.PrefixReception), Resource.Reception)
                    ,Value = "3"
                };
                yield return new SelectListItem
                {
                    Text = string.Format("{0} | {1}"
                    ,_CompanyRepository.CompanyPrefix(CurrentCompanyId, CompanyExtensions.PrefixCompany.PrefixAdjust), Resource.Adjust)
                    ,Value = "4"
                };
                yield return new SelectListItem
                {
                    Text = string.Format("{0} | {1}"
                    ,_CompanyRepository.CompanyPrefix(CurrentCompanyId, CompanyExtensions.PrefixCompany.PrefixTransferWarehouse), Resource.Transfer)
                    ,Value = "5"
                };
                yield return new SelectListItem
                {
                    Text = string.Format("{0} | {1}"
                    ,_CompanyRepository.CompanyPrefix(CurrentCompanyId, CompanyExtensions.PrefixCompany.PrefixDocumentWarehouse), Resource.DocumentWarehouse)
                    ,Value = "6"
                };
                yield return new SelectListItem
                {
                    Text = string.Format("{0} | {1}"
                    ,_CompanyRepository.CompanyPrefix(CurrentCompanyId, CompanyExtensions.PrefixCompany.PrefixReturnDocumentWarehouse), Resource.ReturnDocumentWarehouse)
                    ,Value = "7"
                };
                yield return new SelectListItem
                {
                    Text = string.Format("{0} | {1}"
                    ,_CompanyRepository.CompanyPrefix(CurrentCompanyId, CompanyExtensions.PrefixCompany.PrefixFinishedProduct), Resource.FinishedProduct)
                    ,Value = "8"
                };
                yield return new SelectListItem
                {
                    Text = string.Format("{0} | {1}"
                    ,_CompanyRepository.CompanyPrefix(CurrentCompanyId, CompanyExtensions.PrefixCompany.PrefixConvertMP), Resource.ConvertMP)
                    ,Value = "9"
                };
                yield return new SelectListItem
                {
                    Text = string.Format("{0} | {1}"
                    ,_CompanyRepository.CompanyPrefix(CurrentCompanyId, CompanyExtensions.PrefixCompany.PrefixConvertMP), Resource.CreditNote)
                    ,Value = "11"
                };
                yield return new SelectListItem
                {
                    Text = string.Format("{0} | {1}"
                  , "CI", "Carga Inicial")
                  , Value = "12"
                };
                yield return new SelectListItem
                {
                    Text = string.Format("{0} | {1}"
                    ,"CF", string.Format("{0} {1}", Resource.Cancellation,Resource.Invoice))
                    , Value = "13"
                };

                yield return new SelectListItem
                {
                    Text = string.Format("{0} | {1}"
                    , "CNC", string.Format("{0} {1}", Resource.Cancellation, Resource.CreditNote))
                    ,
                    Value = "14"
                };
                yield return new SelectListItem
                {
                    Text = string.Format("{0} | {1}"
                    , "CCP", string.Format("{0} {1}", Resource.Cancellation, Resource.PaymentComplement))
                    ,
                    Value = "15"
                };
            }
        }

        #endregion
    }
}