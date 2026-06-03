using ITNS.ERP.Controllers;
using ITNS.ERP.Data.Extensions;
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
using ITNS.ERP.Web.ViewModels.Warehouses;
using ITNSPDF;
using Newtonsoft.Json; 
using System;
using System.Collections;
using System.Collections.Generic; 
using System.Data;
using System.Data.Entity;
using System.Data.Entity.Validation;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Transactions;
using System.Web.Mvc;

namespace ITNS.ERP.Web.Areas.Warehouses.Controllers
{
    public class InventoryController : BaseController
    {
        #region Properties
        private readonly IEntityBaseRepository<Warehouse> _WarehouseRepository;
        private readonly IEntityBaseRepository<WarehouseItem> _WarehouseItemRepository;
        private readonly IEntityBaseRepository<Warehouse_Lot> _Warehouse_LotRepository;
        private readonly IEntityBaseRepository<Warehouse_LotItem> _Warehouse_LotItemRepository;
        private readonly IEntityBaseRepository<Warehouse_Historical> _Warehouse_HistoricalRepository;
        private readonly IEntityBaseRepository<Warehouse_Reserved_Historical> _Warehouse_Reserved_HistoricalRepository;
        private readonly IEntityBaseRepository<Warehouse_Ubication> _Warehouse_UbicationRepository;
        private readonly IEntityBaseRepository<Company> _CompanyRepository;
        private readonly IEntityBaseRepository<Adjust> _AdjustRepository;
        private readonly IEntityBaseRepository<Transfer> _TransferRepository;
        private readonly IEntityBaseRepository<ConvertMP> _ConvertMPRepository;
        private readonly IEntityBaseRepository<Warehouse_Reserved> _Warehouse_ReservedRepository;
        private readonly IEntityBaseRepository<Article> _ArticleRepository;
        private readonly IEntityBaseRepository<DocumentWarehouseItemLot> _DocumentWarehouseItemLotRepository;
        private readonly IEntityBaseRepository<PickingListItemLot> _PickingListItemLotRepository;
        private readonly IEntityBaseRepository<Logistic> _LogisticRepository;
        private readonly PolicyService _IPolicyService;
        private readonly IEntityBaseRepository<User> _UserRepository;
        private readonly IEntityBaseRepository<CFDI_InvoiceItem> _CFDI_InvoiceRepository;
        private readonly IEntityBaseRepository<Assets> _AssetsRepository;
        private readonly IEntityBaseRepository<UserGroup> _UserGroupRepository;
        private readonly IEntityBaseRepository<MassTransferItem> _MassTransferItemRepository;
        private readonly IEntityBaseRepository<MassTransfer> _MassTransferRepository;
        private readonly IEntityBaseRepository<SA_POSItemsLot> _SA_POSItemsLotRepository;
        private readonly IEntityBaseRepository<Parameter> _ParameterRepository;
        protected readonly IComboBox _IComboBox;
        #endregion

        #region Constructor 
        public InventoryController(
            IEntityBaseRepository<Warehouse> WarehouseRepository
            , IEntityBaseRepository<WarehouseItem> WarehouseItemRepository
            , IEntityBaseRepository<Warehouse_Lot> Warehouse_LotRepository
            , IEntityBaseRepository<Warehouse_LotItem> Warehouse_LotItemRepository
            , IEntityBaseRepository<Warehouse_Historical> Warehouse_HistoricalRepository
            , IEntityBaseRepository<Warehouse_Reserved_Historical> Warehouse_Reserved_HistoricalRepository
            , IEntityBaseRepository<Warehouse_Ubication> Warehouse_UbicationRepository
            , IEntityBaseRepository<Company> CompanyRepository
            , IEntityBaseRepository<Adjust> AdjustRepository
            , IEntityBaseRepository<Transfer> TransferRepository
            , IEntityBaseRepository<ConvertMP> ConvertMPRepository
            , IEntityBaseRepository<Warehouse_Reserved> Warehouse_ReservedRepository
            , IEntityBaseRepository<Article> ArticleRepository
            , IEntityBaseRepository<DocumentWarehouseItemLot> DocumentWarehouseItemLotRepository
            , IEntityBaseRepository<PickingListItemLot> PickingListItemLotRepository
            , IEntityBaseRepository<Logistic> LogisticRepository
            , IEntityBaseRepository<CFDI_InvoiceItem> CFDI_InvoiceRepository
            , PolicyService IPolicyService
            , IEntityBaseRepository<User> UserRepository
            , IEntityBaseRepository<Assets> AssetsRepository
            , IEntityBaseRepository<UserGroup> UserGroupRepository
            , IEntityBaseRepository<MassTransferItem> MassTransferItemRepository
            , IEntityBaseRepository<MassTransfer> MassTransferRepository
            , IEntityBaseRepository<SA_POSItemsLot> SA_POSItemsLotRepository
            , IEntityBaseRepository<Parameter> ParameterRepository
            , IComboBox IComboBox
            , IUnitOfWork unitOfWork
            ) : base(unitOfWork)
        {
            _MassTransferRepository = MassTransferRepository;
            _MassTransferItemRepository = MassTransferItemRepository;
            _WarehouseRepository = WarehouseRepository;
            _WarehouseItemRepository = WarehouseItemRepository;
            _Warehouse_LotRepository = Warehouse_LotRepository;
            _Warehouse_LotItemRepository = Warehouse_LotItemRepository;
            _Warehouse_HistoricalRepository = Warehouse_HistoricalRepository;
            _Warehouse_Reserved_HistoricalRepository = Warehouse_Reserved_HistoricalRepository;
            _CompanyRepository = CompanyRepository;
            _AdjustRepository = AdjustRepository;
            _TransferRepository = TransferRepository;
            _IComboBox = IComboBox;
            _ConvertMPRepository = ConvertMPRepository;
            _Warehouse_ReservedRepository = Warehouse_ReservedRepository;
            _ArticleRepository = ArticleRepository;
            _DocumentWarehouseItemLotRepository = DocumentWarehouseItemLotRepository;
            _PickingListItemLotRepository = PickingListItemLotRepository;
            _IPolicyService = IPolicyService;
            _LogisticRepository = LogisticRepository;
            _UserRepository = UserRepository;
            _CFDI_InvoiceRepository = CFDI_InvoiceRepository;
            _Warehouse_UbicationRepository = Warehouse_UbicationRepository;
            _AssetsRepository = AssetsRepository;
            _UserGroupRepository = UserGroupRepository;
            _SA_POSItemsLotRepository = SA_POSItemsLotRepository;
            _ParameterRepository = ParameterRepository;
        }
        #endregion

        #region Actions

        public ActionResult XXX(int Folio, int? WarehouseId)
        {
            var Result = _Warehouse_LotItemRepository.GetLotItemChildrens(Folio, WarehouseId);
            ViewBag.Folio = Folio;

            return View(Result);
        }

        #region Total Inventory

        public ActionResult GetExcelInventory(
     int? Warehouse, int? WarehouseType, int? Article, int? ProductType,
     bool WithExistence, int? GroupId, int? SubGroupId,
     int? Cl1, int? Cl2, int? Cl3, int? Cl4, int? Cl5,
     int? Group3Id, int? BrandId)
        {
            try
            {
             
                List<string> Wid = _IComboBox
                    .GetWarehouse(CurrentCompanyId, null)
                    .Select(s => s.Value)
                    .ToList();

                if (User.IsInRole("POS_Vendedor"))
                {
                    Wid = _IComboBox
                        .GetWarehouse(CurrentCompanyId, null, null, CurrentUserPlazaId)
                        .Select(s => s.Value)
                        .ToList();
                }

                var WHSIds = Wid
                    .Select(x => Convert.ToInt32(x))
                    .Where(x => Warehouse == null || x == Warehouse)
                    .ToList();

               
                DataTable DT = new DataTable();
                DT.Columns.Add(Resource.Code, typeof(string));
                DT.Columns.Add(Resource.Warehouse, typeof(string));
                DT.Columns.Add(Resource.TypeWarehouse, typeof(string));
                DT.Columns.Add($"{Resource.Code} {Resource.Article}", typeof(string));
                DT.Columns.Add(Resource.Article, typeof(string));
                DT.Columns.Add(Resource.Description, typeof(string));
                DT.Columns.Add("Articulo con Descpricion", typeof(string));
                DT.Columns.Add(Resource.Group, typeof(string));
                DT.Columns.Add(Resource.Brand, typeof(string));
                DT.Columns.Add(Resource.Model, typeof(string));
                DT.Columns.Add("Memoria RAM", typeof(string));
                DT.Columns.Add("Memoria ROM", typeof(string));
                DT.Columns.Add(Resource.Division, typeof(string));
                DT.Columns.Add(Resource.Zone, typeof(string));
                DT.Columns.Add(Resource.Plaza, typeof(string));
                DT.Columns.Add(Resource.State, typeof(string));
                DT.Columns.Add(Resource.City, typeof(string));
                DT.Columns.Add(Resource.UnitOfMeasure, typeof(string));
                DT.Columns.Add(Resource.Quantity, typeof(decimal));
                DT.Columns.Add(Resource.Reserved, typeof(decimal));
                DT.Columns.Add($"{Resource.Quantity} {Resource.Total}", typeof(decimal));
                DT.Columns.Add(Resource.AverageCost, typeof(decimal));
                DT.Columns.Add(Resource.Total, typeof(decimal));

               
                var Inventory = GetWarehousesPagination(
                        _WarehouseItemRepository,
                        _Warehouse_ReservedRepository,
                        CurrentCompanyId,
                        WHSIds,
                        WarehouseType,
                        Article,
                        ProductType,
                        WithExistence,
                        GroupId,
                        SubGroupId,
                        Cl1, Cl2, Cl3, Cl4, Cl5,
                        Group3Id,
                        BrandId)
                    .AsNoTracking();

                if (User.IsInRole("POS_Vendedor"))
                {
                    Inventory = Inventory.Where(w => Wid.Contains(w.WHS_WarehouseId_FK.ToString()));
                }

              // SE TUVO QUE HACER P´ROYECCION EL VM NO PODIA CON MAS DE 160000 REFGISTROS
                var inventoryData = Inventory.Select(wi => new
                {
                    CodeWarehouse = wi.Warehouse.Code,
                    WarehouseName = wi.Warehouse.Name,
                    TypeWarehouse = wi.Warehouse.TypeWarehouse.Code + " | " +
                                    wi.Warehouse.TypeWarehouse.Name,

                    CodeArticle = wi.Article.Code,
                    NameArticle = wi.Article.Name,
                    Description = wi.Article.Description,

                    FullNameArticlePOS =
                        wi.Article.Name + "-" +
                        wi.Article.Classification_2.Name + "-" +
                        wi.Article.Description + "-" +
                        wi.Article.Cat_Brand.Name,

                    Group =
                        wi.Article.SubGroup.Group.Code + " | " +
                        wi.Article.SubGroup.Group.Name,

                    Brand = wi.Article.Cat_Brand.Name,
                    Model = wi.Article.Classification_2.Name,

                    Cl4 = wi.Article.Classification_4.Name,
                    Cl5 = wi.Article.Classification_5.Name,

                    Division = wi.Warehouse.Division.Name,
                    Zona = wi.Warehouse.Zone.Name,
                    Plaza = wi.Warehouse.Plaza.Name,
                    Estado = wi.Warehouse.City.State.Name,
                    Ciudad = wi.Warehouse.City.Name,

                    UM = wi.Article.UnitOfMeasure.Code + " | " +
                         wi.Article.UnitOfMeasure.Name,

                    Quantity = wi.Quantity,

                    Reserved = wi.Warehouse_Lot
                        .SelectMany(l => l.Warehouse_LotItem)
                        .Where(i => i.Warehouse_Reserved != null)
                        .Sum(i => (decimal?)i.Warehouse_Reserved.Quantity) ?? 0,

                    Cost = wi.Article.AverageCost
                }).ToList();

              
                foreach (var item in inventoryData)
                {
                    var totalQty = item.Quantity + item.Reserved;
                    var totalCost = totalQty * item.Cost;

                    DT.Rows.Add(
                        item.CodeWarehouse,
                        item.WarehouseName,
                        item.TypeWarehouse,
                        item.CodeArticle,
                        item.NameArticle,
                        item.Description,
                        item.FullNameArticlePOS,
                        item.Group,
                        item.Brand,
                        item.Model,
                        item.Cl4,
                        item.Cl5,
                        item.Division,
                        item.Zona,
                        item.Plaza,
                        item.Estado,
                        item.Ciudad,
                        item.UM,
                        item.Quantity,
                        item.Reserved,
                        totalQty,
                        item.Cost,
                        totalCost
                    );
                }

               
                string FileName = Resource.Inventory;
                byte[] FileBytes = Utilities.DataTableToExcel(DT, FileName, true);

                if (FileBytes == null)
                    return Content("No file generated");

                return File(
                    FileBytes,
                    System.Net.Mime.MediaTypeNames.Application.Octet,
                    $"{FileName}.xlsx"
                );
            }
            catch (Exception)
            {
                return Content(Resource.AnUnexpectedError);
            }
        }

        public ActionResult Index()
        {
            ViewBag.ActionMenuUrl = "/Warehouses/Inventory/Index";
            var CompanySySstemAleration = _CompanyRepository.GetSingle(x => x.Id == CurrentCompanyId).CompanySystemAlteration;

            ViewBag.ShowBox = CompanySySstemAleration.RequiredBoxesAtRecepcion;

            ICollection<InventoryVM> Result = new List<InventoryVM>();
            try
            {
                ViewBag.Warehouse = _IComboBox.GetWarehouse(CurrentCompanyId, true);
                if (User.IsInRole("POS_Vendedor"))
                {
                    ViewBag.Warehouse = _IComboBox.GetWarehouse(CurrentCompanyId, null, null, CurrentUserPlazaId);
                }

            }
            catch { }

            ViewBag.Action = "Index";
            ViewBag.TypeWarehouse = _IComboBox.GetTypeWarehouse(true);
            ViewBag.Article = _IComboBox.GetArticle(CurrentCompanyId, true);
            ViewBag.TypeProduct = _IComboBox.GetTypeProduct(true);
            ViewBag.ValueWithExistence = true;
            ViewBag.ValueWithExpiration = 1;
            ViewBag.Group = _IComboBox.GetGroup(CurrentCompanyId, true);
            ViewBag.SubGroup = _IComboBox.GetSubGroupL(CurrentCompanyId, true);
            //ViewBag.ShowCosts = CurrentUserShowCosts;

            ViewBag.Type = _IComboBox.GetType(CurrentCompanyId, true);
            ViewBag.Class = _IComboBox.GetClass(CurrentCompanyId, true);
            ViewBag.Cl1 = _IComboBox.GetArt_Classification_1(CurrentCompanyId, true);
            ViewBag.Cl2 = _IComboBox.GetArt_Classification_2(CurrentCompanyId, true);
            ViewBag.Cl3 = _IComboBox.GetArt_Classification_3(CurrentCompanyId, true);
            ViewBag.Cl4 = _IComboBox.GetArt_Classification_4(CurrentCompanyId, true);
            ViewBag.Cl5 = _IComboBox.GetArt_Classification_5(CurrentCompanyId, true);
            ViewBag.Brands = _IComboBox.GetBrands(CurrentCompanyId, true);
            ViewBag.GroupbyUser = _IComboBox.GetGroupbyUser(CurrentCompanyId, true, CurrentUserId);
            return View(Result);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Index(int? Warehouse, int? TypeWarehouse, int? Article, int? TypeProduct, bool WithExistence, int? GroupId, int? SubGroupId, int? Cl1, int? Cl2, int? Cl3, int? Cl4, int? Cl5, int? Group3Id)
        {
            var CompanySySstemAleration = _CompanyRepository.GetSingle(x => x.Id == CurrentCompanyId).CompanySystemAlteration;

            ViewBag.ShowBox = CompanySySstemAleration.RequiredBoxesAtRecepcion;

            ViewBag.ActionMenuUrl = "/Warehouses/Inventory/Index";

            ICollection<InventoryVM> Result = new List<InventoryVM>();


            List<string> Wid = _IComboBox.GetWarehouse(CurrentCompanyId, null).Select(s => s.Value).ToList();
            try
            {
                ViewBag.Warehouse = _IComboBox.GetWarehouse(CurrentCompanyId, true);
                if (User.IsInRole("POS_Vendedor"))
                {
                    ViewBag.Warehouse = _IComboBox.GetWarehouse(CurrentCompanyId, null, null, CurrentUserPlazaId);
                    Wid = _IComboBox.GetWarehouse(CurrentCompanyId, null, null, CurrentUserPlazaId).Select(s => s.Value).ToList();
                }
                Result = _WarehouseItemRepository
                    .GetWarehouses(CurrentCompanyId, Warehouse, TypeWarehouse, Article, TypeProduct, GroupId, SubGroupId, WithExistence, Cl1, Cl2, Cl3, Cl4, Cl5, Group3Id)
                    .Where(w => Wid.Contains(w.WHS_WarehouseId_FK + "")).ToList()
                    .Select(s => new InventoryVM(s)).ToList();


            }
            catch (Exception e) { }

            ViewBag.Action = "Index";
            ViewBag.TypeWarehouse = _IComboBox.GetTypeWarehouse(true);
            ViewBag.Article = _IComboBox.GetArticle(CurrentCompanyId, true);
            ViewBag.TypeProduct = _IComboBox.GetTypeProduct(true);
            ViewBag.ValueWithExistence = true;
            ViewBag.ValueWithExpiration = 1;
            ViewBag.Group = _IComboBox.GetGroup(CurrentCompanyId, true);
            ViewBag.SubGroup = _IComboBox.GetSubGroupL(CurrentCompanyId, true);
            ViewBag.Brands = _IComboBox.GetBrands(CurrentCompanyId, true);

            ViewBag.Type = _IComboBox.GetType(CurrentCompanyId, true);
            ViewBag.Class = _IComboBox.GetClass(CurrentCompanyId, true);
            ViewBag.Cl1 = _IComboBox.GetArt_Classification_1(CurrentCompanyId, true);
            ViewBag.Cl2 = _IComboBox.GetArt_Classification_2(CurrentCompanyId, true);
            ViewBag.Cl3 = _IComboBox.GetArt_Classification_3(CurrentCompanyId, true);
            ViewBag.Cl4 = _IComboBox.GetArt_Classification_4(CurrentCompanyId, true);
            ViewBag.Cl5 = _IComboBox.GetArt_Classification_5(CurrentCompanyId, true);

            ViewBag.Group2 = SubGroupId;
            ViewBag.Group3 = Group3Id;

            return View(Result);
        }




        [HttpPost]
        public ActionResult GetDataInventoyResumen(int? Warehouse, int? TypeWarehouse, int? Article, int? TypeProduct, bool WithExistence, int? GroupId,
                   int? SubGroupId, int? Cl1, int? Cl2, int? Cl3, int? Cl4, int? Cl5, int? Group3Id
                   , int? offset, int? limit, int? BrandId)
        {

            var CompanySySstemAleration = _CompanyRepository.GetSingle(x => x.Id == CurrentCompanyId).CompanySystemAlteration;

            ViewBag.ShowBox = CompanySySstemAleration.RequiredBoxesAtRecepcion;


            ICollection<InventoryVM> Result = new List<InventoryVM>();

            ViewBag.ShowLabes = false;
            if (User.IsInRole("Admin") || User.IsInRole("POS_Almacen"))
            {
                ViewBag.ShowLabes = true;
            }


            offset = offset == null || limit == null || offset == 0 ? 0 : offset - limit;
            limit = limit == null ? 100 : limit;
            TotalInventoryVM total = new TotalInventoryVM();

            List<string> Wid = _IComboBox.GetWarehouse(CurrentCompanyId, null).Select(s => s.Value).ToList();
            try
            {
                ViewBag.Warehouse = _IComboBox.GetWarehouse(CurrentCompanyId, true);
                if (User.IsInRole("POS_Vendedor"))
                {
                    ViewBag.Warehouse = _IComboBox.GetWarehouse(CurrentCompanyId, null, null, CurrentUserPlazaId);
                    Wid = _IComboBox.GetWarehouse(CurrentCompanyId, null, null, CurrentUserPlazaId).Select(s => s.Value).ToList();
                }


                var WHSIds = Wid.Select(x => Convert.ToInt32(x)).Where(x => Warehouse == null || x == Warehouse).ToList();
                 Result = _WarehouseItemRepository
                    .GetWarehousesPagination(_Warehouse_ReservedRepository, CurrentCompanyId, WHSIds, TypeWarehouse, Article, TypeProduct, GroupId, SubGroupId, WithExistence, Cl1, Cl2, Cl3, Cl4, Cl5, Group3Id, offset.Value, limit.Value, BrandId).ToList()
                    .Where(w => Wid.Contains(w.WHS_WarehouseId_FK + "")).ToList()
                    .Select(s => new InventoryVM(s)).ToList();




                total = GetWarehousesPaginationTotales(_WarehouseItemRepository, _Warehouse_ReservedRepository, CurrentCompanyId, WHSIds, TypeWarehouse, Article, TypeProduct, GroupId, SubGroupId, WithExistence, Cl1, Cl2, Cl3, Cl4, Cl5, Group3Id, BrandId);

                if (offset > total.totalCount)
                    offset = 0;

            }
            catch (Exception e) { }


            return Json(new { total = total.totalCount, totalNotFiltered = total, rows = Result, Result = total });
        }

        public ActionResult IndexAdjust()
        {
            ViewBag.ActionMenuUrl = "/Warehouses/Inventory/IndexAdjust";

            ICollection<InventoryVM> Result = new List<InventoryVM>();
            try
            {
                //foreach (var item in _WarehouseItemRepository.GetWarehouses(CurrentCompanyId, null, null, null, null, true))
                //    Result.Add(new InventoryVM(item));
            }
            catch { }

            ViewBag.Action = "IndexAdjust";
            ViewBag.Warehouse = _IComboBox.GetWarehouse(CurrentCompanyId, true);
            ViewBag.TypeWarehouse = _IComboBox.GetTypeWarehouse(true);
            ViewBag.Article = _IComboBox.GetArticle(CurrentCompanyId, true);
            ViewBag.TypeProduct = _IComboBox.GetTypeProduct(true);
            ViewBag.ValueWithExistence = true;
            ViewBag.ValueWithExpiration = 1;
            ViewBag.Group = _IComboBox.GetGroup(CurrentCompanyId, true);
            ViewBag.SubGroup = _IComboBox.GetSubGroupL(CurrentCompanyId, true);

            ViewBag.Type = _IComboBox.GetType(CurrentCompanyId, true);
            ViewBag.Class = _IComboBox.GetClass(CurrentCompanyId, true);
            ViewBag.Cl1 = _IComboBox.GetArt_Classification_1(CurrentCompanyId, true);
            ViewBag.Cl2 = _IComboBox.GetArt_Classification_2(CurrentCompanyId, true);
            ViewBag.Cl3 = _IComboBox.GetArt_Classification_3(CurrentCompanyId, true);
            ViewBag.Cl4 = _IComboBox.GetArt_Classification_4(CurrentCompanyId, true);
            ViewBag.Cl5 = _IComboBox.GetArt_Classification_5(CurrentCompanyId, true);
            ViewBag.Brands = _IComboBox.GetBrands(CurrentCompanyId, true);

            var CompanySySstemAleration = _CompanyRepository.GetSingle(x => x.Id == CurrentCompanyId).CompanySystemAlteration;

            ViewBag.ShowBox = CompanySySstemAleration.RequiredBoxesAtRecepcion;

            return View("Index", Result);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult IndexAdjust(int? Warehouse, int? TypeWarehouse, int? Article, int? TypeProduct, bool WithExistence, int? GroupId, int? SubGroupId, int? Cl1, int? Cl2, int? Cl3, int? Cl4, int? Cl5, int? Group3Id)
        {
            ViewBag.ActionMenuUrl = "/Warehouses/Inventory/IndexAdjust";

            ICollection<InventoryVM> Result = new List<InventoryVM>();
            try
            {
                foreach (var item in _WarehouseItemRepository.GetWarehouses(CurrentCompanyId, Warehouse, TypeWarehouse, Article, TypeProduct, WithExistence, GroupId, SubGroupId, Cl1, Cl2, Cl3, Cl4, Cl5, Group3Id))
                    Result.Add(new InventoryVM(item));

                string Log = ViewBag.CompanyRFC + " ; " + ViewBag.FullUserName + " ; " + CurrentUserId + " ; " + DateTime.Now
                + "; Busqueda ; Catalogo Inventory;";
                Utilities.SaveLogger(Log, CurrentPathFiles + "/" + CurrentCompanyId + "/Bitacora/");

            }
            catch { }

            ViewBag.Action = "IndexAdjust";
            ViewBag.Warehouse = _IComboBox.GetWarehouse(CurrentCompanyId, true);
            ViewBag.TypeWarehouse = _IComboBox.GetTypeWarehouse(true);
            ViewBag.Article = _IComboBox.GetArticle(CurrentCompanyId, true);
            ViewBag.TypeProduct = _IComboBox.GetTypeProduct(true);

            ViewBag.Type = _IComboBox.GetType(CurrentCompanyId, true);
            ViewBag.Class = _IComboBox.GetClass(CurrentCompanyId, true);
            ViewBag.Cl1 = _IComboBox.GetArt_Classification_1(CurrentCompanyId, true);
            ViewBag.Cl2 = _IComboBox.GetArt_Classification_2(CurrentCompanyId, true);
            ViewBag.Cl3 = _IComboBox.GetArt_Classification_3(CurrentCompanyId, true);
            ViewBag.Cl4 = _IComboBox.GetArt_Classification_4(CurrentCompanyId, true);
            ViewBag.Cl5 = _IComboBox.GetArt_Classification_5(CurrentCompanyId, true);

            ViewBag.ValueWithExistence = true;
            ViewBag.ValueWithExpiration = 1;
            ViewBag.Group = _IComboBox.GetGroup(CurrentCompanyId, true);
            ViewBag.SubGroup = _IComboBox.GetSubGroupL(CurrentCompanyId, true);
            ViewBag.Brands = _IComboBox.GetBrands(CurrentCompanyId, true);

            var CompanySySstemAleration = _CompanyRepository.GetSingle(x => x.Id == CurrentCompanyId).CompanySystemAlteration;

            ViewBag.ShowBox = CompanySySstemAleration.RequiredBoxesAtRecepcion;

            return View("Index", Result);
        }

        #endregion

        #region Historical

        public ActionResult GetExcelInventoryHistory(DateTime DateStart, DateTime DateEnd, int? Warehouse, int? Article, int? TypeMovement, int? ID, bool? Temporary, string NoSerie)
        {
            var Company = _CompanyRepository.GetSingle(x => x.Id == CurrentCompanyId);

            try
            {
                DataTable DT = new DataTable();
                List<int> WarehouseL = new List<int>();

                if (Warehouse != null)
                    WarehouseL.Add(Warehouse.Value);
                else
                {
                    var Wid = _IComboBox.GetWarehouse(CurrentCompanyId, null).Select(s => s.Value).ToList();
                    foreach (var w in Wid)
                        WarehouseL.Add(Convert.ToInt32(w));
                }

               
                List<int> TypeMovementL = TypeMovement.HasValue ? new List<int> { TypeMovement.Value } : new List<int>();
                TypeMovementL = SanitizeList(TypeMovementL);

           
                DT.Columns.Add(Resource.Warehouse, typeof(string));
                DT.Columns.Add(Resource.Article, typeof(string));
                if (Company.CompanySystemAlteration.Branch)
                {
                    DT.Columns.Add(string.Format("{0} {1}", Resource.Article, Resource.Description), typeof(string));
                }
                DT.Columns.Add(Resource.Serie, typeof(string));
                DT.Columns.Add(Resource.UnitOfMeasure, typeof(string));
                DT.Columns.Add(Resource.TypeMovement, typeof(string));
                DT.Columns.Add(Resource.User, typeof(string));
                DT.Columns.Add("ID", typeof(double));
                DT.Columns.Add(Resource.Lot, typeof(double));
                if (!Company.CompanySystemAlteration.Branch)
                {
                    DT.Columns.Add(Resource.Ubication2, typeof(string));
                    DT.Columns.Add(Resource.PO, typeof(string));
                }

                DT.Columns.Add(Resource.Date, typeof(DateTime));
                DT.Columns.Add(Resource.Initial, typeof(decimal));
                DT.Columns.Add(Resource.Movement, typeof(decimal));
                DT.Columns.Add(Resource.Balance, typeof(decimal));
                DT.Columns.Add(Resource.AverageCost, typeof(decimal));
                DT.Columns.Add(Resource.New + " " + Resource.AverageCost, typeof(decimal));
                if (!Company.CompanySystemAlteration.Branch)
                {
                    DT.Columns.Add(Resource.Specific + " " + Resource.Cost, typeof(decimal));
                    DT.Columns.Add(Resource.Total, typeof(decimal));
                    DT.Columns.Add("Saldos", typeof(decimal));
                    DT.Columns.Add(Resource.Group, typeof(string));
                    DT.Columns.Add(Resource.Subgroup, typeof(string));
                }
                DT.Columns.Add(Resource.Comments, typeof(string));


                var users = _UserGroupRepository.GetSingle(z => z.Admin_UserId_FK == CurrentUserId)?.Admin_UserId_FK;

             
                var HistoricalWH = _Warehouse_HistoricalRepository.GetWarehouse_Historicals(DateStart, DateEnd,
                    CurrentCompanyId, WarehouseL, Article, TypeMovementL, ID, Temporary, users, NoSerie).ToList();

                var resultList = HistoricalWH.Select(item => new HistoryVM(item)).ToList();

             
                if (TypeMovementL.Count == 0 || TypeMovementL.Any(a => a == 2))
                {
                    var DataInv = _CFDI_InvoiceRepository.GetAll().Where(w =>
                        (w.Invoice.Created_Date >= DateStart && w.Invoice.Created_Date <= DbFunctions.AddDays(DateEnd, 1)) &&
                        w.Invoice.Cat_CompanyId_FK == CurrentCompanyId &&
                        w.Invoice.Cat_TypeInvoiceId_FK == 1 &&
                        (w.Cat_ArticleId_FK == Article || Article == null) &&
                        (w.PickingListItem.PickingListItemLot.Any(a => WarehouseL.Contains(a.Warehouse_LotItem.Warehouse_Lot.WarehouseItem.WHS_WarehouseId_FK)) || Warehouse == null || WarehouseL.Count == 0) &&
                        (w.PickingListItem.PickingListItemLot.Any(a => a.Warehouse_LotItem.NoSerie == NoSerie) || string.IsNullOrEmpty(NoSerie)) &&
                        w.PickingListItem != null
                    ).ToList();

                    foreach (var item in DataInv.Where(w => w.Article.Inventory))
                        resultList.Add(new HistoryVM(item));
                }

           
                foreach (var DataVM in resultList)
                {
                    if (Company.CompanySystemAlteration.Branch)
                    {
                        DT.Rows.Add(
                            DataVM.Warehouse,
                            DataVM.Article,
                            DataVM.ItemDescriptionAnalisis,
                            DataVM.NoSerie,
                            DataVM.UnitOfMeasure,
                            DataVM.TypeMovement,
                            DataVM.UserThatCreate,
                            DataVM.Folio,
                            DataVM.Lot,
                            DataVM.Date,
                            DataVM.Inicial,
                            DataVM.Movement,
                            DataVM.Balance,
                            DataVM.CurrentAverageCost,
                            DataVM.NewAverageCost,
                            DataVM.Comments
                        );
                    }
                    else
                    {
                        DT.Rows.Add(
                            DataVM.Warehouse,
                            DataVM.Article,
                            DataVM.NoSerie,
                            DataVM.UnitOfMeasure,
                            DataVM.TypeMovement,
                            DataVM.UserThatCreate,
                            DataVM.Folio,
                            DataVM.Lot,
                            DataVM.Ubication,
                            DataVM.PO,
                            DataVM.Date,
                            DataVM.Inicial,
                            DataVM.Movement,
                            DataVM.Balance,
                            DataVM.CurrentAverageCost,
                            DataVM.NewAverageCost,
                            DataVM.SpecificCost,
                            DataVM.Total,
                            DataVM.Saldos,
                            DataVM.Group,
                            DataVM.Subgroup,
                            DataVM.Comments
                        );
                    }
                }

               
                string FileName = string.Format("{0}_{1}_{2}", Resource.Historical + "_" + Resource.Inventory, DateStart.ToString("yyyy_MM_dd"), DateEnd.ToString("yyyy_MM_dd"));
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

        public ActionResult History()
        {
            ViewBag.ActionMenuUrl = "/Warehouses/Inventory/History";

            ViewBag.Action = "History";
            ViewBag.Title = Resource.MovementHistory + " " + Resource.By + " " + Resource.Lot;
            ViewBag.Warehouse = _IComboBox.GetWarehouse(CurrentCompanyId, null);
            ViewBag.Article = _IComboBox.GetArticle(CurrentCompanyId, null);
            ViewBag.HistoricalTypeMovement = CbmHistoricalTypeMovement;
            ViewBag.ValueTemporary = false;
            int pageSize = 0;
            int TotalRecords = 0;
            int totalPages = 0;
            int page = 1;
            ICollection<HistoryVM> Result = new List<HistoryVM>();
          
                if (User.IsInRole("POS_Vendedor"))
                    ViewBag.Warehouse = _IComboBox.GetWarehouse(CurrentCompanyId, null, null, CurrentUserPlazaId).Where(s => s.Value == CurrentUserWarehouseId + "");
                
          
            var model = new HistoryPaginateVM(Result, page, totalPages, pageSize, TotalRecords)
            {
                TotalCargo = 0,
                TotalAbono = 0,
                GranTotal = 0
            };

            return View(model);
        }

        [HttpPost]
       
        public ActionResult HistoryData(DateTime DateStart, DateTime DateEnd, int? Warehouse, int? Article, List<int> TypeMovement, int? ID, bool? Temporary, string NoSerie, int page = 1)
        {
            ViewBag.ActionMenuUrl = "/Warehouses/Inventory/History";

            ICollection<HistoryVM> Result = new List<HistoryVM>();
            TypeMovement = SanitizeList(TypeMovement) ;

            if (TypeMovement == null)
                TypeMovement = new List<int>();



            ViewBag.Action = "History";
            ViewBag.Title = Resource.MovementHistory + " " + Resource.By + " " + Resource.Lot;
            ViewBag.Warehouse = _IComboBox.GetWarehouse(CurrentCompanyId, null);
            ViewBag.Article = _IComboBox.GetArticle(CurrentCompanyId, null);
            ViewBag.HistoricalTypeMovement = CbmHistoricalTypeMovement;
            ViewBag.ValueTemporary = false;
            int pageSize = 0;
            int TotalRecords = 0;
            int totalPages = 0;
            decimal totalCargo = 0;
            decimal totalAbono = 0;
            decimal granTotal = 0;

            List<string> Wid = new List<string>();
            Wid = _IComboBox.GetWarehouse(CurrentCompanyId, null).Select(s => s.Value).ToList();
            try
            {

                if (User.IsInRole("POS_Vendedor"))
                {
                    ViewBag.Warehouse = _IComboBox.GetWarehouse(CurrentCompanyId, null, null, CurrentUserPlazaId).Where(s => s.Value == CurrentUserWarehouseId + "");
                    Wid = _IComboBox.GetWarehouse(CurrentCompanyId, null, null, CurrentUserPlazaId).Where(s => s.Value == CurrentUserWarehouseId + "").Select(s => s.Value).ToList();
                }

                List<int> WarehouseL = new List<int>();
                if (Warehouse != null)
                    WarehouseL.Add(Warehouse.Value);
                else
                    foreach (var w in Wid)
                        WarehouseL.Add(Convert.ToInt32(w));


                var users = _UserGroupRepository.GetSingle(z => z.Admin_UserId_FK == CurrentUserId)?.Admin_UserId_FK;
                var Data = _Warehouse_HistoricalRepository.GetWarehouse_Historicals(DateStart, DateEnd, CurrentCompanyId, WarehouseL, Article, TypeMovement, ID, Temporary, users, NoSerie).ToList();

                foreach (var item in Data)
                    Result.Add(new HistoryVM(item));

                if (TypeMovement.Count == 0 || TypeMovement.Any(a => a == 2))
                {
                    var DataInv = _CFDI_InvoiceRepository.FindBy(w =>
                    (w.Invoice.Created_Date >= DateStart && w.Invoice.Created_Date <= DbFunctions.AddDays(DateEnd, 1))
                    && w.Invoice.Cat_CompanyId_FK == CurrentCompanyId
                    && w.Invoice.Cat_TypeInvoiceId_FK == 1
                    && (w.Cat_ArticleId_FK == Article || Article == null)
                    && (w.PickingListItem.PickingListItemLot.Any(a => WarehouseL.Contains(a.Warehouse_LotItem.Warehouse_Lot.WarehouseItem.WHS_WarehouseId_FK)) || Warehouse == null || WarehouseL.Count == 0)
                    && (w.PickingListItem.PickingListItemLot.Any(a => a.Warehouse_LotItem.NoSerie == NoSerie) || NoSerie == "")
                    && w.PickingListItem != null
                     ).ToList();

                    foreach (var item in DataInv.Where(w=> w.Article.Inventory))
                        Result.Add(new HistoryVM(item));
                }
                pageSize = 100;
                TotalRecords = Result.Count();
                totalPages = (int)Math.Ceiling((double)TotalRecords / pageSize);
                var resultTotal = Result; // sin paginar
                totalCargo = resultTotal.Where(w => w.Total > 0).Sum(s => s.Total);
                totalAbono = resultTotal.Where(w => w.Total < 0).Sum(s => s.Total);
                granTotal = resultTotal.Sum(s => s.Total);

                Result = Result.Skip((page - 1) * pageSize).Take(pageSize).OrderBy(x=>x.CreatedDate).ToList();





            }
            catch (Exception e)
            { }


            var model = new HistoryPaginateVM(Result, page, totalPages, pageSize, TotalRecords)
            {
                TotalCargo = totalCargo,
                TotalAbono = totalAbono,
                GranTotal = granTotal
            };

            return Json(model);

            }

        private List<int> SanitizeList(List<int> list)
            {
            if (list != null && list.Count == 1 && list[0] == 0)
                return null;

            return list;
            }
        public ActionResult HistoryGeneral()
        {

            ViewBag.Action = "HistoryGeneralData";
            ViewBag.Title = string.Format("Kardex {0} {1} {2} {3} ({4})", Resource.Of2, Resource.Inventory,
                                                               Resource.By, Resource.Warehouse,
                                                               Resource.AverageCost);

            ViewBag.Warehouse = _IComboBox.GetWarehouse(CurrentCompanyId, null);
            ViewBag.Article = _IComboBox.GetArticle(CurrentCompanyId, null);
            ViewBag.HistoricalTypeMovement = CbmHistoricalTypeMovement;
            ViewBag.ValueTemporary = true;
            ICollection<HistoryVM> Result = new List<HistoryVM>();
            try
            {
                if (User.IsInRole("POS_Vendedor"))
                {
                    ViewBag.Warehouse = _IComboBox.GetWarehouse(CurrentCompanyId, null, null, CurrentUserPlazaId).Where(s => s.Value == CurrentUserWarehouseId + "");
                } else
                if (User.IsInRole("POS_Supervisor"))
                {
                    ViewBag.Warehouse = _IComboBox.GetWarehouse(CurrentCompanyId, null, null, CurrentUserPlazaId);
                }
            }
            catch { }
            int pageSize = 0;
            int TotalRecords = 0;
            int totalPages = 0;
            int page = 1;
            var model = new HistoryPaginateVM(Result, page, totalPages, pageSize, TotalRecords)
            {
                TotalCargo = 0,
                TotalAbono = 0,
                GranTotal = 0
            };


            return View("History", model);
        }





        //[HttpPost]
        //[ValidateAntiForgeryToken]
        //public ActionResult HistoryGeneral(DateTime DateStart, DateTime DateEnd, int? Warehouse, int? Article, int? TypeMovement, int? ID, bool? Temporary, string NoSerie)
        //{
        //    //ViewBag.ActionMenuUrl = "/Warehouses/Inventory/HistoryGeneral";


        //    ViewBag.Action = "HistoryGeneral";
        //    ViewBag.Title = "Kardex " + Resource.Of2 + " " + Resource.Inventory + " " + Resource.By + " " + Resource.Warehouse;
        //    ViewBag.Warehouse = _IComboBox.GetWarehouse(CurrentCompanyId, null);
        //    ViewBag.Article = _IComboBox.GetArticle(CurrentCompanyId, null);
        //    ViewBag.HistoricalTypeMovement = CbmHistoricalTypeMovement;
        //    ViewBag.ValueTemporary = true;
        //    ICollection<HistoryVM> Result = new List<HistoryVM>();
        //    List<string> Wid = _IComboBox.GetWarehouse(CurrentCompanyId, null).Select(s => s.Value).ToList();
        //    try
        //    {

        //        if (User.IsInRole("POS_Supervisor"))
        //        {
        //            ViewBag.Warehouse = _IComboBox.GetWarehouse(CurrentCompanyId, null, null, CurrentUserPlazaId);
        //            Wid = _IComboBox.GetWarehouse(CurrentCompanyId, null, null, CurrentUserPlazaId).Select(s => s.Value).ToList();
        //        }
        //        else
        //        if (User.IsInRole("POS_Vendedor"))
        //        {
        //            ViewBag.Warehouse = _IComboBox.GetWarehouse(CurrentCompanyId, null, null, CurrentUserPlazaId).Where(s => s.Value == CurrentUserWarehouseId + "");
        //            Wid = _IComboBox.GetWarehouse(CurrentCompanyId, null, null, CurrentUserPlazaId).Where(s => s.Value == CurrentUserWarehouseId + "").Select(s => s.Value).ToList();
        //        }

        //        List<int> WarehouseL = new List<int>();
        //        if (Warehouse != null)
        //            WarehouseL.Add(Warehouse.Value);
        //        else
        //            foreach (var w in Wid)
        //                WarehouseL.Add(Convert.ToInt32(w));

        //        var users = _UserGroupRepository.GetSingle(z => z.Admin_UserId_FK == CurrentUserId)?.Admin_UserId_FK;
        //        var Data = _Warehouse_HistoricalRepository.GetWarehouse_Historicals(DateStart, DateEnd, CurrentCompanyId, WarehouseL, Article, TypeMovement, ID, Temporary, users, NoSerie).ToList();

        //        foreach (var item in Data.Where(w => Wid.Contains(w.Warehouse_LotItem.Warehouse_Lot.WarehouseItem.WHS_WarehouseId_FK + "")))
        //            Result.Add(new HistoryVM(item));



        //    }
        //    catch (Exception e) { }

        //    return View("History", Result);
        //}


        [HttpPost]
        //[ValidateAntiForgeryToken]
        public ActionResult HistoryGeneralData(DateTime DateStart, DateTime DateEnd, int? Warehouse, int? Article, int? TypeMovement, int? ID, bool? Temporary, string NoSerie, int page = 1)
        {
            ViewBag.ActionMenuUrl = "/Warehouses/Inventory/HistoryGeneral";
            ViewBag.Action = "HistoryGeneralData";
            ViewBag.Title = string.Format("Kardex {0} {1} {2} {3} ({4})", Resource.Of2, Resource.Inventory, 
                                                                          Resource.By, Resource.Warehouse,
                                                                          Resource.AverageCost);

            var warehouses = _IComboBox.GetWarehouse(CurrentCompanyId, null);
            ViewBag.Warehouse = warehouses;
            ViewBag.Article = _IComboBox.GetArticle(CurrentCompanyId, null);
            ViewBag.HistoricalTypeMovement = CbmHistoricalTypeMovement;
            ViewBag.ValueTemporary = true;

            List<string> Wid = warehouses.Select(s => s.Value).ToList();
            List<HistoryVM> Result = new List<HistoryVM>();

            int pageSize = 100;
            int totalRecords = 0;
            int totalPages = 0;
            decimal totalCargo = 0;
            decimal totalAbono = 0;
            decimal granTotal = 0;

            try
            {
                if (User.IsInRole("POS_Supervisor"))
                {
                    ViewBag.Warehouse = _IComboBox.GetWarehouse(CurrentCompanyId, null, null, CurrentUserPlazaId);
                    Wid = _IComboBox.GetWarehouse(CurrentCompanyId, null, null, CurrentUserPlazaId).Select(s => s.Value).ToList();
                }
                else
                if (User.IsInRole("POS_Vendedor"))
                {
                    ViewBag.Warehouse = _IComboBox.GetWarehouse(CurrentCompanyId, null, null, CurrentUserPlazaId).Where(s => s.Value == CurrentUserWarehouseId + "");
                    Wid = _IComboBox.GetWarehouse(CurrentCompanyId, null, null, CurrentUserPlazaId).Where(s => s.Value == CurrentUserWarehouseId + "").Select(s => s.Value).ToList();
                }

                List<int> WarehouseL = Warehouse != null
                    ? new List<int> { Warehouse.Value }
                    : Wid.Select(int.Parse).ToList();

                var users = _UserGroupRepository.GetSingle(z => z.Admin_UserId_FK == CurrentUserId)?.Admin_UserId_FK;
                var data = _Warehouse_HistoricalRepository.GetWarehouse_Historicals(
                                DateStart, DateEnd, CurrentCompanyId, WarehouseL,
                                Article, TypeMovement, ID, Temporary, users, NoSerie
                           ).ToList();

                foreach (var item in data.Where(w => Wid.Contains(w.Warehouse_LotItem.Warehouse_Lot.WarehouseItem.WHS_WarehouseId_FK.ToString())))
                    Result.Add(new HistoryVM(item));

                totalRecords = Result.Count();
                totalPages = (int)Math.Ceiling((double)totalRecords / pageSize);

                var resultTotal = Result; // No paginado, para totales
                totalCargo = resultTotal.Where(w => w.Total > 0).Sum(s => s.Total);
                totalAbono = resultTotal.Where(w => w.Total < 0).Sum(s => s.Total);
                granTotal = resultTotal.Sum(s => s.Total);

                Result = Result.Skip((page - 1) * pageSize).Take(pageSize).ToList();
            }
            catch (Exception e)
            {
                // Puedes loguear si es necesario
            }

            var model = new HistoryPaginateVM(Result, page, totalPages, pageSize, totalRecords)
            {
                TotalCargo = totalCargo,
                TotalAbono = totalAbono,
                GranTotal = granTotal
            };

            return Json(model);
        }


        public ActionResult HistoryGeneralDataExcel(DateTime DateStart, DateTime DateEnd, int? Warehouse, int? Article, int? TypeMovement, int? ID, bool? Temporary, string NoSerie)
        {
            try
            {
                DataTable DT = new DataTable();
                List<int> WarehouseL = new List<int>();
                if (Warehouse != null)
                    WarehouseL.Add(Warehouse.Value);

                DT.Columns.Add(Resource.Warehouse, typeof(string));
                DT.Columns.Add(Resource.Article, typeof(string));
                DT.Columns.Add(Resource.UnitOfMeasure, typeof(string));
                DT.Columns.Add(Resource.TypeMovement, typeof(string));
                DT.Columns.Add(Resource.User, typeof(string));
                DT.Columns.Add("ID", typeof(double));
                DT.Columns.Add(Resource.Lot, typeof(double));
                DT.Columns.Add(Resource.Serie, typeof(string));
                DT.Columns.Add(Resource.Ubication, typeof(string));
                DT.Columns.Add("OC", typeof(string));
                DT.Columns.Add(Resource.Date, typeof(DateTime));
                DT.Columns.Add(Resource.Initial, typeof(decimal));
                DT.Columns.Add(Resource.Movement, typeof(decimal));
                DT.Columns.Add(Resource.Balance, typeof(decimal));
                DT.Columns.Add(Resource.AverageCost, typeof(decimal));
                DT.Columns.Add(Resource.New + " " + Resource.AverageCost, typeof(decimal));
                DT.Columns.Add(Resource.Specific + " " + Resource.Cost, typeof(decimal));
                DT.Columns.Add(Resource.Total, typeof(decimal));
                DT.Columns.Add("Saldos", typeof(decimal));
                DT.Columns.Add(Resource.Group, typeof(string));
                var users = _UserGroupRepository.GetSingle(z => z.Admin_UserId_FK == CurrentUserId)?.Admin_UserId_FK;

                var data = _Warehouse_HistoricalRepository.GetWarehouse_Historicals(
                               DateStart, DateEnd, CurrentCompanyId, WarehouseL,
                               Article, TypeMovement, ID, Temporary, users, NoSerie
                          ).ToList();

                foreach (var item in data)
                {
                    HistoryVM DataVM = new HistoryVM(item);

                    DT.Rows.Add(
                        DataVM.Warehouse,
                        DataVM.Article,
                        DataVM.UnitOfMeasure,
                        DataVM.TypeMovement,
                        DataVM.UserThatCreate,
                        DataVM.Folio,
                        DataVM.Lot,
                        DataVM.NoSerie,
                        DataVM.Ubication,
                        DataVM.PO,
                        DataVM.Date,
                        DataVM.GeneralInitial,
                        DataVM.Movement,
                        DataVM.GeneralBalance,
                        DataVM.CurrentAverageCost,
                        DataVM.NewAverageCost,
                        DataVM.SpecificCost,
                        DataVM.Total,
                        DataVM.NewAverageCost,
                        DataVM.Group
                        );
                }

                string FileName = string.Format("{0}_{1}_{2}",  "Kardex_" + Resource.Inventory, DateStart.ToString("yyyy_MM_dd"), DateEnd.ToString("yyyy_MM_dd"));
                var FileBytes = Utilities.DataTableToExcel(DT, FileName, true);

                if (FileBytes == null)
                    return Content("No file name provided");
                else
                    return File(FileBytes, System.Net.Mime.MediaTypeNames.Application.Octet, string.Format("{0}.xlsx", FileName));

            }
            catch (Exception)
            {

                throw;
            }
        }


        public ActionResult InventoryPerDay()
        {
            ViewBag.Warehouse = _IComboBox.GetWarehouse(CurrentCompanyId, null);
            ViewBag.Article = _IComboBox.GetArticle(CurrentCompanyId, null);

            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult InventoryPerDay(DateTime Date, int? Warehouse, int? Article)
        {
            ICollection<InventoryPerDayVM> Result = new List<InventoryPerDayVM>();
            try
            {
                var LotItemIds = _Warehouse_HistoricalRepository
                    .FindBy(a =>
                        a.Created_Date < DbFunctions.AddDays(Date, 1)
                        && (Warehouse == null || a.Warehouse_LotItem.Warehouse_Lot.WarehouseItem.WHS_WarehouseId_FK == Warehouse)
                        && (Article == null || a.Warehouse_LotItem.Warehouse_Lot.WarehouseItem.Cat_ArticleId_FK == Article)
                    )
                    .GroupBy(a => a.WHS_WarehouseLotItemId_FK);

                foreach (var item in LotItemIds)
                {
                    var LotItem = _Warehouse_HistoricalRepository
                        .FindBy(a =>
                            a.WHS_WarehouseLotItemId_FK == item.Key
                            && a.Created_Date < DbFunctions.AddDays(Date, 1)
                        )
                        .OrderByDescending(a => a.Created_Date)
                        .FirstOrDefault();

                    var ReservedLotItem = _Warehouse_Reserved_HistoricalRepository
                        .FindBy(a =>
                            a.Warehouse_Reserved.WHS_WarehouseLotItemId_FK == item.Key
                            && a.Created_Date < DbFunctions.AddDays(Date, 1)
                        )
                        .OrderByDescending(a => a.Created_Date)
                        .FirstOrDefault();

                    Result.Add(new InventoryPerDayVM(LotItem, ReservedLotItem));
                }
            }
            catch { }

            ViewBag.Warehouse = _IComboBox.GetWarehouse(CurrentCompanyId, null);
            ViewBag.Article = _IComboBox.GetArticle(CurrentCompanyId, null);

            return View(Result);
        }

        public ActionResult History2()
        {
            //ViewBag.ActionMenuUrl = "/Warehouses/Inventory/History";
            ICollection<HistoryVM> Result = new List<HistoryVM>();
            ViewBag.Action = "History2";
            ViewBag.Title = Resource.MovementHistory + " 2";
            ViewBag.Warehouse = _IComboBox.GetWarehouse(CurrentCompanyId, null);
            ViewBag.Article = _IComboBox.GetArticle(CurrentCompanyId, null);
            ViewBag.HistoricalTypeMovement = CbmHistoricalTypeMovement;
            ViewBag.ValueTemporary = false;
            return View(Result);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult History2(DateTime DateStart, DateTime DateEnd, int? Warehouse, int? Article, int? TypeMovement, int? ID, bool? Temporary)
        {
            //ViewBag.ActionMenuUrl = "/Warehouses/Inventory/History";
            ICollection<HistoryVM> Result = new List<HistoryVM>();
            try
            {

                List<int> WarehouseL = new List<int>();
                if (Warehouse != null)
                    WarehouseL.Add(Warehouse.Value);

                var users = _UserGroupRepository.GetSingle(z => z.Admin_UserId_FK == CurrentUserId)?.Admin_UserId_FK;
                var Data = _Warehouse_HistoricalRepository.GetWarehouse_Historicals(DateStart, DateEnd, CurrentCompanyId, WarehouseL, Article, TypeMovement, ID, Temporary, users);

                foreach (var item in Data)
                    Result.Add(new HistoryVM(item));
            }
            catch
            {
                ModelState.AddModelError("", Resource.AnUnexpectedError);
            }

            ViewBag.Action = "History2";
            ViewBag.Title = Resource.MovementHistory + " 2";
            ViewBag.Warehouse = _IComboBox.GetWarehouse(CurrentCompanyId, null);
            ViewBag.Article = _IComboBox.GetArticle(CurrentCompanyId, null);
            ViewBag.HistoricalTypeMovement = CbmHistoricalTypeMovement;
            ViewBag.ValueTemporary = false;

            return View(Result);
        }

        public ActionResult HistoryGeneral2()
        {
            //ViewBag.ActionMenuUrl = "/Warehouses/Inventory/HistoryGeneral2";
            ICollection<HistoryVM> Result = new List<HistoryVM>();
            ViewBag.Action = "HistoryGeneral2";
            ViewBag.Title = "Kardex " + Resource.Of2 + " " + Resource.Inventory + " 2";
            ViewBag.Warehouse = _IComboBox.GetWarehouse(CurrentCompanyId, null);
            ViewBag.Article = _IComboBox.GetArticle(CurrentCompanyId, null);
            ViewBag.HistoricalTypeMovement = CbmHistoricalTypeMovement;
            ViewBag.ValueTemporary = true;
            return View("History2", Result);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult HistoryGeneral2(DateTime DateStart, DateTime DateEnd, int? Warehouse, int? Article, int? TypeMovement, int? ID, bool? Temporary)
        {
            //ViewBag.ActionMenuUrl = "/Warehouses/Inventory/HistoryGeneral";

            ICollection<HistoryVM> Result = new List<HistoryVM>();
            try
            {
                List<int> WarehouseL = new List<int>();
                if (Warehouse != null)
                    WarehouseL.Add(Warehouse.Value);
                var users = _UserGroupRepository.GetSingle(z => z.Admin_UserId_FK == CurrentUserId)?.Admin_UserId_FK;
                var Data = _Warehouse_HistoricalRepository.GetWarehouse_Historicals(DateStart, DateEnd, CurrentCompanyId, WarehouseL, Article, TypeMovement, ID, Temporary, users);

                foreach (var item in Data)
                    Result.Add(new HistoryVM(item));
            }
            catch (DbEntityValidationException z)
            {
                foreach (var eve in z.EntityValidationErrors)
                {
                    Console.WriteLine("Entity of type \"{0}\" in state \"{1}\" has the following validation errors:",
                        eve.Entry.Entity.GetType().Name, eve.Entry.State);
                    foreach (var ve in eve.ValidationErrors)
                    {
                        Console.WriteLine("- Property: \"{0}\", Error: \"{1}\"",
                            ve.PropertyName, ve.ErrorMessage);

                        ModelState.AddModelError("", "Error_BD: " + ve.PropertyName + " " + ve.ErrorMessage);
                    }
                }
            }

            ViewBag.Action = "HistoryGeneral2";
            ViewBag.Title = "Kardex " + Resource.Of2 + " " + Resource.Inventory + " 2";
            ViewBag.Warehouse = _IComboBox.GetWarehouse(CurrentCompanyId, null);
            ViewBag.Article = _IComboBox.GetArticle(CurrentCompanyId, null);
            ViewBag.HistoricalTypeMovement = CbmHistoricalTypeMovement;
            ViewBag.ValueTemporary = true;

            return View("History2", Result);
        }
        #endregion

        #region Inventory Detail

        public ActionResult LotItemsAdmin(int? WarehouseId, int? ItemId, bool? WithExistence)
        {
            ViewBag.ActionMenuUrl = "/Warehouses/Inventory/LotItemsAdmin";
            ViewBag.ActionMenuOperation = "Edit";
            ViewBag.ValueWithExpiration = 1;
            ViewBag.IsManifiestoCompany = _CompanyRepository.GetSingle(a => a.Id == CurrentCompanyId).CompanySystemAlteration.IsManifiesto;
            ViewBag.DI_Label = false;
            List<ExtraFieldVM> EF = new List<ExtraFieldVM>();
            List<WarehouseLotVM> Result = new List<WarehouseLotVM>();

            ViewBag.Action = "LotItemsAdmin";
            ViewBag.Warehouse = _IComboBox.GetWarehouse(CurrentCompanyId, true);
            ViewBag.TypeWarehouse = _IComboBox.GetTypeWarehouse(true);
            ViewBag.Article = _IComboBox.GetArticle(CurrentCompanyId, true);
            ViewBag.TypeProduct = _IComboBox.GetTypeProduct(true);

            var CompanySystemAlteration = _CompanyRepository.GetSingle(a => a.Id == CurrentCompanyId, a => a.CompanySystemAlteration).CompanySystemAlteration;
            bool InEnglish = CompanySystemAlteration.DefaultLanguaje == ITNS.ERP.Model.System.enums.Languages.en_us;
            ViewBag.InEnglish = InEnglish;
            ViewBag.ShowBox = CompanySystemAlteration.RequiredBoxesAtRecepcion;

            if (User.IsInRole("POS_Vendedor"))
            {
                ViewBag.Warehouse = _IComboBox.GetWarehouse(CurrentCompanyId, null, null, CurrentUserPlazaId);
            }

            try
            {
                ViewBag.DI_Label = _CompanyRepository.GetAll().Where(w => w.Id == CurrentCompanyId).FirstOrDefault().CompanySystemAlteration.DI_Label;
                WithExistence = WithExistence == null ? true : WithExistence;
                if (WarehouseId != null && ItemId != null && WithExistence != null)
                {
                    List<int> Lst_WarehousesId = new List<int>
                    {
                        WarehouseId.Value
                    };

                    var users = _UserGroupRepository.GetSingle(z => z.Admin_UserId_FK == CurrentUserId)?.Admin_UserId_FK;

                    var Data_WarehouseLotItem = _Warehouse_LotItemRepository.GetWarehouse_LotItems(CurrentCompanyId, Lst_WarehousesId, null, ItemId, null,
                                                                                                    null, null, null, null, WithExistence, null, null, null,
                                                                                                    null, null, null, null, null, null, null, users, null, null, null, null).ToList();
                    foreach (var item in Data_WarehouseLotItem)
                    {
                        var _Item = new WarehouseLotVM(item);

                        if (Result.Any(a => a.Folio == _Item.Folio && a.WarehouseId == _Item.WarehouseId && a.WHUbication == false))
                        {
                            var Item = Result.Where(a => a.Folio == _Item.Folio && a.WarehouseId == _Item.WarehouseId).FirstOrDefault();
                            Item.CurrentQuantity += _Item.CurrentQuantity;
                            Item.TotalCurrentQuantity += _Item.TotalCurrentQuantity;
                            Item.Subtotal += _Item.Subtotal;
                            Item.CurrentQtyIn_FirstUM_Conversion += _Item.CurrentQtyIn_FirstUM_Conversion;
                        }
                        else
                            Result.Add(new WarehouseLotVM(item));
                    }
                }
                #region ExtraField
                foreach (var C in _CompanyRepository.GetSingle(s => s.Id == CurrentCompanyId
                    , i => i.ExtraField.Select(s => s.TypeField))
                    .ExtraField.Where(s => s.Catalog_Code == "CA001" && s.Active && s.Filter))
                {
                    var ExF = new ExtraFieldVM(C)
                    {
                        DefaultValue = ""
                    };
                    EF.Add(ExF);
                }
                #endregion 
            }
            catch { }
            ICollection<int> _TypeProduct = new List<int>()
            {
                1
            };
            ViewBag.ArticleMP = _IComboBox.GetArticleByTypeProduct(CurrentCompanyId, _TypeProduct, true);
            ViewBag.ValueWithExistence = true;
            ViewBag.Provider = _IComboBox.GetProvider(CurrentCompanyId, true);
            ViewBag.Brands = _IComboBox.GetBrands(CurrentCompanyId, true);
            ViewBag.Group = _IComboBox.GetGroup(CurrentCompanyId, true);
            ViewBag.SubGroup = _IComboBox.GetSubGroupL(CurrentCompanyId, true);
            ViewBag.Type = _IComboBox.GetType(CurrentCompanyId, true);
            ViewBag.Class = _IComboBox.GetClass(CurrentCompanyId, true);
            ViewBag.JsonWarehouses = "";
            ViewBag.GroupbyUser = _IComboBox.GetGroupbyUser(CurrentCompanyId, true, CurrentUserId);

            if (User.IsInRole("Admin") || User.IsInRole("FechaCaducidad"))
                ViewBag.ShowBtnExpirationDate = true;
            else
                ViewBag.ShowBtnExpirationDate = false;

            ViewBag.Type = _IComboBox.GetType(CurrentCompanyId, true);
            ViewBag.Class = _IComboBox.GetClass(CurrentCompanyId, true);
            ViewBag.Cl1 = _IComboBox.GetArt_Classification_1(CurrentCompanyId, true);
            ViewBag.Cl2 = _IComboBox.GetArt_Classification_2(CurrentCompanyId, true);
            ViewBag.Cl3 = _IComboBox.GetArt_Classification_3(CurrentCompanyId, true);
            ViewBag.Cl4 = _IComboBox.GetArt_Classification_4(CurrentCompanyId, true);
            ViewBag.Cl5 = _IComboBox.GetArt_Classification_5(CurrentCompanyId, true);
            ViewBag.GroupbyUser = _IComboBox.GetGroupbyUser(CurrentCompanyId, true, CurrentUserId);

            ViewBag.Sales = CbmGetSales(Result);
            ViewBag.EXtraField = EF;
            return View("LotItems", Result);
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult LotItemsAdmin(ICollection<int> Warehouse, int? TypeWarehouse, int? Article, int? TypeProduct, int? ID, int? Lot, bool? Temporary,
           bool? IntegratedCost, bool WithExistence, int? Provider, int? Brand, int? Group, int? Days, int? ReferenceSaleId, string JsonExtraField, int? SubGroup, int? Clase, int? Ubication
            , int? Cl1, int? Cl2, int? Cl3, int? Cl4, int? Cl5, int? Expiration, DateTime? DateStartExpiration, DateTime? DateEndExpiration, string NoSerie, int? Group3Id)
        {
            ViewBag.ActionMenuUrl = "/Warehouses/Inventory/LotItemsAdmin";
            ViewBag.ActionMenuOperation = "Edit";

            var CompanySystemAlterationData = _CompanyRepository.GetSingle(a => a.Id == CurrentCompanyId).CompanySystemAlteration;
            bool InEnglish = CompanySystemAlterationData.DefaultLanguaje == ITNS.ERP.Model.System.enums.Languages.en_us;
            ViewBag.InEnglish = InEnglish;
            ViewBag.ShowBox = CompanySystemAlterationData.RequiredBoxesAtRecepcion;
            ViewBag.DI_Label = false;
            ViewBag.IsManifiestoCompany = CompanySystemAlterationData.IsManifiesto;
            List<ExtraFieldVM> EF = new List<ExtraFieldVM>();
            List<WarehouseLotVM> Result = new List<WarehouseLotVM>();

            ViewBag.Warehouse = _IComboBox.GetWarehouse(CurrentCompanyId, true);
            List<string> Wid = _IComboBox.GetWarehouse(CurrentCompanyId, null).Select(s => s.Value).ToList();
            if (User.IsInRole("POS_Vendedor"))
            {
                ViewBag.Warehouse = _IComboBox.GetWarehouse(CurrentCompanyId, null, null, CurrentUserPlazaId);
                Wid = _IComboBox.GetWarehouse(CurrentCompanyId, null, null, CurrentUserPlazaId).Select(s => s.Value).ToList();
            }

            if (Warehouse.Any(a => a == 0) || Warehouse.Count() == 0)
            {
                foreach (var w in Wid)
                {
                    Warehouse.Add(Convert.ToInt32(w));
                }
            }
            try
            {
                ViewBag.DI_Label = CompanySystemAlterationData.DI_Label;

                #region ExtraField
                foreach (var C in _CompanyRepository.GetSingle(s => s.Id == CurrentCompanyId
                    , i => i.ExtraField.Select(s => s.TypeField))
                    .ExtraField.Where(s => s.Catalog_Code == "CA001" && s.Active && s.Filter))
                {
                    var ExF = new ExtraFieldVM(C)
                    {
                        DefaultValue = ""
                    };
                    EF.Add(ExF);
                }
                #endregion 
                var users = _UserGroupRepository.GetSingle(z => z.Admin_UserId_FK == CurrentUserId)?.Admin_UserId_FK;
                var InventoryData = _Warehouse_LotItemRepository.GetWarehouse_LotItems(CurrentCompanyId, Warehouse, TypeWarehouse, Article, TypeProduct, Lot,ID, Temporary, IntegratedCost, WithExistence, Provider, Brand, Group, SubGroup, Clase, Cl1, Cl2, Cl3, Cl4, Cl5, users, Expiration, Group3Id, DateStartExpiration, DateEndExpiration, NoSerie).ToList();


                foreach (var item in InventoryData)
                {
                 
                    var _Item = new WarehouseLotVM(item);

                    if (Result.Any(a => a.Folio == _Item.Folio && a.WarehouseId == _Item.WarehouseId && a.WHUbication == false))
                    {
                        var Item = Result.Where(a => a.Folio == _Item.Folio && a.WarehouseId == _Item.WarehouseId).FirstOrDefault();
                        Item.CurrentQuantity += _Item.CurrentQuantity;
                        Item.TotalCurrentQuantity += _Item.TotalCurrentQuantity;
                        Item.Lst_LotItemId.Add(_Item.LotItemId);
                        Item.Json_Lst_LotItemId = JsonConvert.SerializeObject(Item.Lst_LotItemId);
                        Item.Reserved += _Item.Reserved;


                    }
                    else
                        Result.Add(new WarehouseLotVM(item));
                }

                ViewBag.JsonWarehouses = (Warehouse == null ? "" : Wid.Count == Warehouse.Count ? "" : JsonConvert.SerializeObject(Warehouse.ToList()));

                //filtro de dashboard de inventario, dias de recepccion 
                switch (Days)
                {
                    case 1:
                        Result = Result.Where(w => w.DaysPassed > 0 && w.DaysPassed <= 30).ToList();
                        break;
                    case 2:
                        Result = Result.Where(w => w.DaysPassed > 30 && w.DaysPassed <= 60).ToList();
                        break;
                    case 3:
                        Result = Result.Where(w => w.DaysPassed > 60 && w.DaysPassed <= 90).ToList();
                        break;
                    case 4:
                        Result = Result.Where(w => w.DaysPassed > 90).ToList();
                        break;
                }

                if (ReferenceSaleId != null)
                    Result = Result.Where(a => a.OrderId == ReferenceSaleId).ToList();

                if (JsonExtraField != null && JsonExtraField != "")
                {
                    Dictionary<string, string> values = JsonConvert.DeserializeObject<Dictionary<string, string>>(JsonExtraField);
                    var Search = values.Where(w => w.Value != "").ToList();
                    if (values.Any(a => a.Value != ""))
                        Result = Result.Where(w => w.ExtraField.Any(a => Search.Any(V => V.Key == a.Code && V.Value == a.DefaultValue))).ToList();
                }
                if (Ubication == 1)
                    Result = Result.Where(w => w.Shelf == "").ToList();
                if (Ubication == 2)
                    Result = Result.Where(w => w.Shelf != "").ToList();
            }
            catch(Exception e) { }


            ViewBag.Action = "LotItemsAdmin";
            ViewBag.TypeWarehouse = _IComboBox.GetTypeWarehouse(true);
            ViewBag.Article = _IComboBox.GetArticle(CurrentCompanyId, true);
            ViewBag.TypeProduct = _IComboBox.GetTypeProduct(true);
            ViewBag.Brands = _IComboBox.GetBrands(CurrentCompanyId, true);
            ViewBag.Group = _IComboBox.GetGroup(CurrentCompanyId, true);
            ViewBag.SubGroup = _IComboBox.GetSubGroupL(CurrentCompanyId, true);
            ViewBag.Type = _IComboBox.GetType(CurrentCompanyId, true);
            ViewBag.Class = _IComboBox.GetClass(CurrentCompanyId, true);
            ICollection<int> _TypeProduct = new List<int>()
            {
                1
            };
            ViewBag.ArticleMP = _IComboBox.GetArticleByTypeProduct(CurrentCompanyId, _TypeProduct, true);
            ViewBag.ValueWithExistence = WithExistence;
            ViewBag.ValueWithExpiration = Expiration;
            ViewBag.Provider = _IComboBox.GetProvider(CurrentCompanyId, true);


            ViewBag.Type = _IComboBox.GetType(CurrentCompanyId, true);
            ViewBag.Class = _IComboBox.GetClass(CurrentCompanyId, true);
            ViewBag.Cl1 = _IComboBox.GetArt_Classification_1(CurrentCompanyId, true);
            ViewBag.Cl2 = _IComboBox.GetArt_Classification_2(CurrentCompanyId, true);
            ViewBag.Cl3 = _IComboBox.GetArt_Classification_3(CurrentCompanyId, true);
            ViewBag.Cl4 = _IComboBox.GetArt_Classification_4(CurrentCompanyId, true);
            ViewBag.Cl5 = _IComboBox.GetArt_Classification_5(CurrentCompanyId, true);
            ViewBag.GroupbyUser = _IComboBox.GetGroupbyUser(CurrentCompanyId, true, CurrentUserId);
            ViewBag.Group2 = SubGroup;
            ViewBag.Group3 = Group3Id;

            ViewBag.Sales = CbmGetSales(Result);
            ViewBag.EXtraField = EF;

            if (User.IsInRole("Admin") || User.IsInRole("FechaCaducidad"))
                ViewBag.ShowBtnExpirationDate = true;
            else
                ViewBag.ShowBtnExpirationDate = false;

            return View("LotItems", Result);
        }


        //AQUI EMPECE A DOCUMENTAR

        public ActionResult LotItemsAdminDoble(int? WarehouseId, int? ItemId, bool? WithExistence)
        {

            //ViewBag.ActionMenuUrl = "/Warehouses/Inventory/LotItemsAdminDoble";
            //ViewBag.ActionMenuOperation = "Edit";
            ViewBag.DI_Label = false;
            ViewBag.IsManifiestoCompany = _CompanyRepository.GetSingle(a => a.Id == CurrentCompanyId).CompanySystemAlteration.IsManifiesto;
            List<ExtraFieldVM> EF = new List<ExtraFieldVM>();
            List<WarehouseLotVM> Result = new List<WarehouseLotVM>();
            var CompanySystemAlteration = _CompanyRepository.GetSingle(a => a.Id == CurrentCompanyId, a => a.CompanySystemAlteration).CompanySystemAlteration;
            bool InEnglish = CompanySystemAlteration.DefaultLanguaje == ITNS.ERP.Model.System.enums.Languages.en_us;
            ViewBag.InEnglish = InEnglish;
            ViewBag.ShowBox = CompanySystemAlteration.RequiredBoxesAtRecepcion;
            ViewBag.Action = "LotItemsAdminDoble";
            ViewBag.Warehouse = _IComboBox.GetWarehouse(CurrentCompanyId, true);
            ViewBag.TypeWarehouse = _IComboBox.GetTypeWarehouse(true);
            ViewBag.Article = _IComboBox.GetArticle(CurrentCompanyId, true);
            ViewBag.TypeProduct = _IComboBox.GetTypeProduct(true);
            List<string> Wid = _IComboBox.GetWarehouse(CurrentCompanyId, null).Select(s => s.Value).ToList();
            if (User.IsInRole("POS_Vendedor"))
            {
                ViewBag.Warehouse = _IComboBox.GetWarehouse(CurrentCompanyId, null, null, CurrentUserPlazaId);
                Wid = _IComboBox.GetWarehouse(CurrentCompanyId, null, null, CurrentUserPlazaId).Select(s => s.Value).ToList();
            }

            try
            {
                WithExistence = WithExistence == null ? true : WithExistence;
                List<int> Lst_WarehousesId = new List<int>();
                ViewBag.DI_Label = _CompanyRepository.GetSingle(w => w.Id == CurrentCompanyId).CompanySystemAlteration.DI_Label;

                if (WarehouseId != null && ItemId != null && WithExistence != null)
                {
                    Lst_WarehousesId.Add(WarehouseId.Value);
                }
                else
                {
                    foreach (var w in Wid)
                    {
                        Lst_WarehousesId.Add(Convert.ToInt32(w));
                    }
                }

                var users = _UserGroupRepository.GetSingle(z => z.Admin_UserId_FK == CurrentUserId)?.Admin_UserId_FK;

                var Data_WarehouseLotItem = _Warehouse_LotItemRepository.GetWarehouse_LotItems(CurrentCompanyId, Lst_WarehousesId, null, ItemId, null,
                 null, null, null, null, WithExistence, null, null, null, null, null, null, null, null, null, null, users, null, null, null, null);
                foreach (var item in Data_WarehouseLotItem)
                {
                    var _Item = new WarehouseLotVM(item);

                    if (Result.Any(a => a.Folio == _Item.Folio && a.WarehouseId == _Item.WarehouseId && a.WHUbication == false))
                    {
                        var Item = Result.Where(a => a.Folio == _Item.Folio && a.WarehouseId == _Item.WarehouseId).FirstOrDefault();
                        Item.CurrentQuantity += _Item.CurrentQuantity;
                        Item.TotalCurrentQuantity += _Item.TotalCurrentQuantity;
                        Item.Subtotal += _Item.Subtotal;
                    }
                    else
                        Result.Add(new WarehouseLotVM(item));
                }



                #region ExtraField
                foreach (var C in _CompanyRepository.GetSingle(s => s.Id == CurrentCompanyId
                    , i => i.ExtraField.Select(s => s.TypeField))
                    .ExtraField.Where(s => s.Catalog_Code == "CA001" && s.Active && s.Filter))
                {
                    var ExF = new ExtraFieldVM(C)
                    {
                        DefaultValue = ""
                    };
                    EF.Add(ExF);
                }
                #endregion 
            }
            catch { }


            ICollection<int> _TypeProduct = new List<int>()
            {
                1
            };
            ViewBag.ArticleMP = _IComboBox.GetArticleByTypeProduct(CurrentCompanyId, _TypeProduct, true);
            ViewBag.ValueWithExistence = true;
            ViewBag.ValueWithExpiration = 1;
            ViewBag.Provider = _IComboBox.GetProvider(CurrentCompanyId, true);
            ViewBag.Brands = _IComboBox.GetBrands(CurrentCompanyId, true);
            ViewBag.Group = _IComboBox.GetGroup(CurrentCompanyId, true);
            ViewBag.SubGroup = _IComboBox.GetSubGroupL(CurrentCompanyId, true);
            ViewBag.Type = _IComboBox.GetType(CurrentCompanyId, true);
            ViewBag.Class = _IComboBox.GetClass(CurrentCompanyId, true);
            ViewBag.JsonWarehouses = "";

            ViewBag.Type = _IComboBox.GetType(CurrentCompanyId, true);
            ViewBag.Class = _IComboBox.GetClass(CurrentCompanyId, true);
            ViewBag.Cl1 = _IComboBox.GetArt_Classification_1(CurrentCompanyId, true);
            ViewBag.Cl2 = _IComboBox.GetArt_Classification_2(CurrentCompanyId, true);
            ViewBag.Cl3 = _IComboBox.GetArt_Classification_3(CurrentCompanyId, true);
            ViewBag.Cl4 = _IComboBox.GetArt_Classification_4(CurrentCompanyId, true);
            ViewBag.Cl5 = _IComboBox.GetArt_Classification_5(CurrentCompanyId, true);
            ViewBag.GroupbyUser = _IComboBox.GetGroupbyUser(CurrentCompanyId, true, CurrentUserId);
            ViewBag.Sales = CbmGetSales(Result);
            ViewBag.EXtraField = EF;
            if (User.IsInRole("Admin") || User.IsInRole("FechaCaducidad"))
                ViewBag.ShowBtnExpirationDate = true;
            else
                ViewBag.ShowBtnExpirationDate = false;

            return View("LotItemsDoble", Result);
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult LotItemsAdminDoble(ICollection<int> Warehouse, int? TypeWarehouse, int? Article, int? TypeProduct, int? ID, int? Lot, bool? Temporary,
           bool? IntegratedCost, bool WithExistence, int? Provider, int? Brand, int? Group, int? Days, int? ReferenceSaleId, string JsonExtraField, int? SubGroup, int? Clase, int? Ubication
            , int? Cl1, int? Cl2, int? Cl3, int? Cl4, int? Cl5, int? Expiration, DateTime? DateStartExpiration, DateTime? DateEndExpiration, string NoSerie, int? Group3Id)
        {
            ViewBag.DI_Label = false;
            ViewBag.IsManifiestoCompany = _CompanyRepository.GetSingle(a => a.Id == CurrentCompanyId).CompanySystemAlteration.IsManifiesto;
            var CompanySystemAlteration = _CompanyRepository.GetSingle(a => a.Id == CurrentCompanyId, a => a.CompanySystemAlteration).CompanySystemAlteration;
            bool InEnglish = CompanySystemAlteration.DefaultLanguaje == ITNS.ERP.Model.System.enums.Languages.en_us;
            ViewBag.InEnglish = InEnglish;
            ViewBag.ShowBox = CompanySystemAlteration.RequiredBoxesAtRecepcion;
            List<ExtraFieldVM> EF = new List<ExtraFieldVM>();
            List<WarehouseLotVM> Result = new List<WarehouseLotVM>();

            ViewBag.Warehouse = _IComboBox.GetWarehouse(CurrentCompanyId, true);
            List<string> Wid = _IComboBox.GetWarehouse(CurrentCompanyId, null).Select(s => s.Value).ToList();
            if (User.IsInRole("POS_Vendedor"))
            {
                ViewBag.Warehouse = _IComboBox.GetWarehouse(CurrentCompanyId, null, null, CurrentUserPlazaId);
                Wid = _IComboBox.GetWarehouse(CurrentCompanyId, null, null, CurrentUserPlazaId).Select(s => s.Value).ToList();
            }

            if (Warehouse.Any(a => a == 0) || Warehouse.Count() == 0)
            {
                foreach (var w in Wid)
                {
                    Warehouse.Add(Convert.ToInt32(w));
                }
            }

            try
            {
                ViewBag.DI_Label = _CompanyRepository.GetSingle(w => w.Id == CurrentCompanyId).CompanySystemAlteration.DI_Label;

                #region ExtraField
                foreach (var C in _CompanyRepository.GetSingle(s => s.Id == CurrentCompanyId
                    , i => i.ExtraField.Select(s => s.TypeField))
                    .ExtraField.Where(s => s.Catalog_Code == "CA001" && s.Active && s.Filter))
                {
                    var ExF = new ExtraFieldVM(C)
                    {
                        DefaultValue = ""
                    };
                    EF.Add(ExF);
                }
                #endregion 
                var users = _UserGroupRepository.GetSingle(z => z.Admin_UserId_FK == CurrentUserId)?.Admin_UserId_FK;

                var data2 = _Warehouse_LotItemRepository.GetWarehouse_LotItems(CurrentCompanyId, Warehouse, TypeWarehouse, Article, TypeProduct, Lot,
                   ID, Temporary, IntegratedCost, WithExistence, Provider, Brand, Group, SubGroup, Clase, Cl1, Cl2, Cl3, Cl4, Cl5, users, Expiration, Group3Id, DateStartExpiration, DateEndExpiration, NoSerie);

                foreach (var item in data2)
                {
                    var _Item = new WarehouseLotVM(item);

                    if (Result.Any(a => a.Folio == _Item.Folio && a.WarehouseId == _Item.WarehouseId && a.WHUbication == false))
                    {
                        var Item = Result.Where(a => a.Folio == _Item.Folio && a.WarehouseId == _Item.WarehouseId).FirstOrDefault();
                        Item.CurrentQuantity += _Item.CurrentQuantity;
                        Item.TotalCurrentQuantity += _Item.TotalCurrentQuantity;
                        Item.Lst_LotItemId.Add(_Item.LotItemId);
                        Item.Json_Lst_LotItemId = JsonConvert.SerializeObject(Item.Lst_LotItemId);
                        Item.Reserved += _Item.Reserved;


                    }
                    else
                        Result.Add(new WarehouseLotVM(item));
                }
                ViewBag.JsonWarehouses = (Warehouse == null ? "" : Wid.Count == Warehouse.Count ? "" : JsonConvert.SerializeObject(Warehouse.ToList()));

                //filtro de dashboard de inventario, dias de recepccion 
                switch (Days)
                {
                    case 1:
                        Result = Result.Where(w => w.DaysPassed > 0 && w.DaysPassed <= 30).ToList();
                        break;
                    case 2:
                        Result = Result.Where(w => w.DaysPassed > 30 && w.DaysPassed <= 60).ToList();
                        break;
                    case 3:
                        Result = Result.Where(w => w.DaysPassed > 60 && w.DaysPassed <= 90).ToList();
                        break;
                    case 4:
                        Result = Result.Where(w => w.DaysPassed > 90).ToList();
                        break;
                }

                if (ReferenceSaleId != null)
                    Result = Result.Where(a => a.OrderId == ReferenceSaleId).ToList();

                if (JsonExtraField != null && JsonExtraField != "")
                {
                    Dictionary<string, string> values = JsonConvert.DeserializeObject<Dictionary<string, string>>(JsonExtraField);
                    var Search = values.Where(w => w.Value != "").ToList();
                    if (values.Any(a => a.Value != ""))
                        Result = Result.Where(w => w.ExtraField.Any(a => Search.Any(V => V.Key == a.Code && V.Value == a.DefaultValue))).ToList();
                }

                if (Ubication == 1)
                    Result = Result.Where(w => w.Shelf == "").ToList();
                if (Ubication == 2)
                    Result = Result.Where(w => w.Shelf != "").ToList();
                if (Expiration == 2)
                    Result = Result.OrderBy(w => w.ExpireDate).ToList();

            }
            catch { }

            ViewBag.Action = "LotItemsAdminDoble";
            ViewBag.TypeWarehouse = _IComboBox.GetTypeWarehouse(true);
            ViewBag.Article = _IComboBox.GetArticle(CurrentCompanyId, true);
            ViewBag.TypeProduct = _IComboBox.GetTypeProduct(true);
            ViewBag.Brands = _IComboBox.GetBrands(CurrentCompanyId, true);
            ViewBag.Group = _IComboBox.GetGroup(CurrentCompanyId, true);
            ViewBag.SubGroup = _IComboBox.GetSubGroupL(CurrentCompanyId, true);
            ViewBag.Type = _IComboBox.GetType(CurrentCompanyId, true);
            ViewBag.Class = _IComboBox.GetClass(CurrentCompanyId, true);
            ICollection<int> _TypeProduct = new List<int>()
            {
                1
            };
            ViewBag.ArticleMP = _IComboBox.GetArticleByTypeProduct(CurrentCompanyId, _TypeProduct, true);
            ViewBag.ValueWithExistence = WithExistence;
            ViewBag.ValueWithExpiration = Expiration;
            ViewBag.Provider = _IComboBox.GetProvider(CurrentCompanyId, true);
            ViewBag.Sales = CbmGetSales(Result);

            ViewBag.Type = _IComboBox.GetType(CurrentCompanyId, true);
            ViewBag.Class = _IComboBox.GetClass(CurrentCompanyId, true);
            ViewBag.Cl1 = _IComboBox.GetArt_Classification_1(CurrentCompanyId, true);
            ViewBag.Cl2 = _IComboBox.GetArt_Classification_2(CurrentCompanyId, true);
            ViewBag.Cl3 = _IComboBox.GetArt_Classification_3(CurrentCompanyId, true);
            ViewBag.Cl4 = _IComboBox.GetArt_Classification_4(CurrentCompanyId, true);
            ViewBag.Cl5 = _IComboBox.GetArt_Classification_5(CurrentCompanyId, true);
            ViewBag.GroupbyUser = _IComboBox.GetGroupbyUser(CurrentCompanyId, true, CurrentUserId);
            ViewBag.Group2 = SubGroup;
            ViewBag.Group3 = Group3Id;

            ViewBag.EXtraField = EF;

            if (User.IsInRole("Admin") || User.IsInRole("FechaCaducidad"))
                ViewBag.ShowBtnExpirationDate = true;
            else
                ViewBag.ShowBtnExpirationDate = false;

            return View("LotItemsDoble", Result);
        }



        //HASTA AQUI

        public ActionResult LotItems()
        {
            ViewBag.ActionMenuUrl = "/Warehouses/Inventory/LotItems";
            ViewBag.ActionMenuOperation = "Detail";
            ViewBag.IsManifiestoCompany = _CompanyRepository.GetSingle(a => a.Id == CurrentCompanyId).CompanySystemAlteration.IsManifiesto;
            List<ExtraFieldVM> EF = new List<ExtraFieldVM>();
            List<WarehouseLotVM> Result = new List<WarehouseLotVM>();
            ViewBag.DI_Label = false;
            var CompanySystemAlteration = _CompanyRepository.GetSingle(a => a.Id == CurrentCompanyId, a => a.CompanySystemAlteration).CompanySystemAlteration;
            bool InEnglish = CompanySystemAlteration.DefaultLanguaje == ITNS.ERP.Model.System.enums.Languages.en_us;
            ViewBag.InEnglish = InEnglish;
            ViewBag.ShowBox = CompanySystemAlteration.RequiredBoxesAtRecepcion;
            try
            {
                ViewBag.DI_Label = _CompanyRepository.GetAll().Where(w => w.Id == CurrentCompanyId).FirstOrDefault().CompanySystemAlteration.DI_Label;

                #region ExtraField
                foreach (var C in _CompanyRepository.GetSingle(s => s.Id == CurrentCompanyId
                    , i => i.ExtraField.Select(s => s.TypeField))
                    .ExtraField.Where(s => s.Catalog_Code == "CA001" && s.Active && s.Filter))
                {
                    var ExF = new ExtraFieldVM(C);
                    ExF.DefaultValue = "";
                    EF.Add(ExF);
                }
                #endregion 
            }
            catch { }

            ViewBag.Action = "LotItems";
            ViewBag.Warehouse = _IComboBox.GetWarehouse(CurrentCompanyId, true);
            List<string> Wid = _IComboBox.GetWarehouse(CurrentCompanyId, null).Select(s => s.Value).ToList();
            if (User.IsInRole("POS_Vendedor"))
            {
                ViewBag.Warehouse = _IComboBox.GetWarehouse(CurrentCompanyId, null, null, CurrentUserPlazaId);
                Wid = _IComboBox.GetWarehouse(CurrentCompanyId, null, null, CurrentUserPlazaId).Select(s => s.Value).ToList();
            }

            ViewBag.TypeWarehouse = _IComboBox.GetTypeWarehouse(true);
            ViewBag.Article = _IComboBox.GetArticle(CurrentCompanyId, true);
            ViewBag.TypeProduct = _IComboBox.GetTypeProduct(true);
            ViewBag.Provider = _IComboBox.GetProvider(CurrentCompanyId, true);
            ICollection<int> _TypeProduct = new List<int>()
            {
                1
            };
            ViewBag.ArticleMP = _IComboBox.GetArticleByTypeProduct(CurrentCompanyId, _TypeProduct, true);
            ViewBag.ValueWithExistence = true;
            ViewBag.ValueWithExpiration = 1;

            ViewBag.Brands = _IComboBox.GetBrands(CurrentCompanyId, true);
            ViewBag.Group = _IComboBox.GetGroup(CurrentCompanyId, true);
            ViewBag.SubGroup = _IComboBox.GetSubGroupL(CurrentCompanyId, true);
            ViewBag.Type = _IComboBox.GetType(CurrentCompanyId, true);
            ViewBag.Class = _IComboBox.GetClass(CurrentCompanyId, true);
            ViewBag.Sales = CbmGetSales(Result);

            ViewBag.Type = _IComboBox.GetType(CurrentCompanyId, true);
            ViewBag.Class = _IComboBox.GetClass(CurrentCompanyId, true);
            ViewBag.Cl1 = _IComboBox.GetArt_Classification_1(CurrentCompanyId, true);
            ViewBag.Cl2 = _IComboBox.GetArt_Classification_2(CurrentCompanyId, true);
            ViewBag.Cl3 = _IComboBox.GetArt_Classification_3(CurrentCompanyId, true);
            ViewBag.Cl4 = _IComboBox.GetArt_Classification_4(CurrentCompanyId, true);
            ViewBag.Cl5 = _IComboBox.GetArt_Classification_5(CurrentCompanyId, true);
            ViewBag.GroupbyUser = _IComboBox.GetGroupbyUser(CurrentCompanyId, true, CurrentUserId);

            ViewBag.JsonWarehouses = "";
            ViewBag.EXtraField = EF;

            if (User.IsInRole("Admin") || User.IsInRole("FechaCaducidad"))
                ViewBag.ShowBtnExpirationDate = true;
            else
                ViewBag.ShowBtnExpirationDate = false;

            return View(Result);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult LotItems(ICollection<int> Warehouse, int? TypeWarehouse, int? Article, int? TypeProduct, int? Lot, int? ID, bool? Temporary,
            bool? IntegratedCost, bool WithExistence, int? Provider, int? Brand, int? Group, int? Days, int? ReferenceSaleId, string JsonExtraField, int? SubGroup, int? Clase, int? Ubication, int? Cl1, int? Cl2, int? Cl3, int? Cl4, int? Cl5
            , int? Expiration, DateTime? DateStartExpiration, DateTime? DateEndExpiration, string NoSerie, int? Group3Id)
        {
            ViewBag.ActionMenuUrl = "/Warehouses/Inventory/LotItems";
            ViewBag.ActionMenuOperation = "Detail";
            ViewBag.IsManifiestoCompany = _CompanyRepository.GetSingle(a => a.Id == CurrentCompanyId).CompanySystemAlteration.IsManifiesto;
            ViewBag.DI_Label = false;
            var CompanySystemAlteration = _CompanyRepository.GetSingle(a => a.Id == CurrentCompanyId, a => a.CompanySystemAlteration).CompanySystemAlteration;
            bool InEnglish = CompanySystemAlteration.DefaultLanguaje == ITNS.ERP.Model.System.enums.Languages.en_us;
            ViewBag.InEnglish = InEnglish;
            ViewBag.ShowBox = CompanySystemAlteration.RequiredBoxesAtRecepcion;
            List<ExtraFieldVM> EF = new List<ExtraFieldVM>();
            List<WarehouseLotVM> Result = new List<WarehouseLotVM>();
            ViewBag.Warehouse = _IComboBox.GetWarehouse(CurrentCompanyId, true);
            List<string> Wid = _IComboBox.GetWarehouse(CurrentCompanyId, null).Select(s => s.Value).ToList();
            if (User.IsInRole("POS_Vendedor"))
            {
                ViewBag.Warehouse = _IComboBox.GetWarehouse(CurrentCompanyId, null, null, CurrentUserPlazaId);
                Wid = _IComboBox.GetWarehouse(CurrentCompanyId, null, null, CurrentUserPlazaId).Select(s => s.Value).ToList();
            }

            if (Warehouse.Any(a => a == 0) || Warehouse.Count() == 0)
            {
                foreach (var w in Wid)
                {
                    Warehouse.Add(Convert.ToInt32(w));
                }
            }
            try
            {
                ViewBag.DI_Label = _CompanyRepository.GetAll().Where(w => w.Id == CurrentCompanyId).FirstOrDefault().CompanySystemAlteration.DI_Label;

                #region ExtraField
                foreach (var C in _CompanyRepository.GetSingle(s => s.Id == CurrentCompanyId
                    , i => i.ExtraField.Select(s => s.TypeField))
                    .ExtraField.Where(s => s.Catalog_Code == "CA001" && s.Active && s.Filter))
                {
                    var ExF = new ExtraFieldVM(C);
                    ExF.DefaultValue = "";
                    EF.Add(ExF);
                }
                #endregion 
                var users = _UserGroupRepository.GetSingle(z => z.Admin_UserId_FK == CurrentUserId)?.Admin_UserId_FK;
                var R = _Warehouse_LotItemRepository.GetWarehouse_LotItems(CurrentCompanyId, Warehouse, TypeWarehouse, Article, TypeProduct,
                    Lot, ID, Temporary, IntegratedCost, WithExistence, Provider, Brand, Group, SubGroup, Clase, Cl1, Cl2, Cl3, Cl4, Cl5, users, Expiration, Group3Id, DateStartExpiration, DateEndExpiration, NoSerie);//GetWarehouse_LotItems(CurrentCompanyId, Warehouse, TypeWarehouse, Article, TypeProduct, Lot, ID, Temporary, IntegratedCost, WithExistence, null).ToList();
                foreach (var item in R)
                {
                    var _Item = new WarehouseLotVM(item);

                    if (Result.Any(a => a.Folio == _Item.Folio && a.WarehouseId == _Item.WarehouseId && a.WHUbication == false))
                    {
                        var Item = Result.Where(a => a.Folio == _Item.Folio && a.WarehouseId == _Item.WarehouseId).FirstOrDefault();
                        Item.CurrentQuantity += _Item.CurrentQuantity;
                        Item.TotalCurrentQuantity += _Item.TotalCurrentQuantity;
                        Item.Subtotal += _Item.Subtotal;
                    }
                    else
                        Result.Add(new WarehouseLotVM(item));
                }


                if (ReferenceSaleId != null)
                    Result = Result.Where(a => a.OrderId == ReferenceSaleId).ToList();

                if (JsonExtraField != null && JsonExtraField != "")
                {
                    Dictionary<string, string> values = JsonConvert.DeserializeObject<Dictionary<string, string>>(JsonExtraField);
                    var Search = values.Where(w => w.Value != "").ToList();
                    if (values.Any(a => a.Value != ""))
                        Result = Result.Where(w => w.ExtraField.Any(a => Search.Any(V => V.Key == a.Code && V.Value == a.DefaultValue))).ToList();
                }

                if (Ubication == 1)
                    Result = Result.Where(w => w.Shelf == "").ToList();
                if (Ubication == 2)
                    Result = Result.Where(w => w.Shelf != "").ToList();

                ViewBag.JsonWarehouses = (Warehouse == null ? "" : Wid.Count == Warehouse.Count ? "" : JsonConvert.SerializeObject(Warehouse.ToList()));
            }
            catch { }


            ViewBag.Action = "LotItems";
            ViewBag.TypeWarehouse = _IComboBox.GetTypeWarehouse(true);
            ViewBag.Article = _IComboBox.GetArticle(CurrentCompanyId, true);
            ViewBag.TypeProduct = _IComboBox.GetTypeProduct(true);
            ViewBag.Provider = _IComboBox.GetProvider(CurrentCompanyId, true);
            ICollection<int> _TypeProduct = new List<int>()
            {
                1
            };
            ViewBag.ArticleMP = _IComboBox.GetArticleByTypeProduct(CurrentCompanyId, _TypeProduct, true);
            ViewBag.ValueWithExistence = WithExistence;
            ViewBag.ValueWithExpiration = Expiration;
            ViewBag.Brands = _IComboBox.GetBrands(CurrentCompanyId, true);
            ViewBag.Group = _IComboBox.GetGroup(CurrentCompanyId, true);
            ViewBag.SubGroup = _IComboBox.GetSubGroupL(CurrentCompanyId, true);
            ViewBag.Type = _IComboBox.GetType(CurrentCompanyId, true);
            ViewBag.Class = _IComboBox.GetClass(CurrentCompanyId, true);
            ViewBag.Sales = CbmGetSales(Result);

            ViewBag.Type = _IComboBox.GetType(CurrentCompanyId, true);
            ViewBag.Class = _IComboBox.GetClass(CurrentCompanyId, true);
            ViewBag.Cl1 = _IComboBox.GetArt_Classification_1(CurrentCompanyId, true);
            ViewBag.Cl2 = _IComboBox.GetArt_Classification_2(CurrentCompanyId, true);
            ViewBag.Cl3 = _IComboBox.GetArt_Classification_3(CurrentCompanyId, true);
            ViewBag.Cl4 = _IComboBox.GetArt_Classification_4(CurrentCompanyId, true);
            ViewBag.Cl5 = _IComboBox.GetArt_Classification_5(CurrentCompanyId, true);
            ViewBag.GroupbyUser = _IComboBox.GetGroupbyUser(CurrentCompanyId, true, CurrentUserId);
            ViewBag.Group2 = SubGroup;
            ViewBag.Group3 = Group3Id;

            ViewBag.EXtraField = EF;

            if (User.IsInRole("Admin") || User.IsInRole("FechaCaducidad"))
                ViewBag.ShowBtnExpirationDate = true;
            else
                ViewBag.ShowBtnExpirationDate = false;

            return View(Result);
        }




        //AQUI EMPECE A DOCUMENTAR

        public ActionResult LotItemsKB(int? WarehouseId, int? ItemId, bool? WithExistence)
        {

            ViewBag.DI_Label = false;

            List<ExtraFieldVM> EF = new List<ExtraFieldVM>();
            List<WarehouseLotVM> Result = new List<WarehouseLotVM>();
            try
            {
                WithExistence = WithExistence == null ? true : WithExistence;
                List<int> Lst_WarehousesId = new List<int>();
                ViewBag.DI_Label = _CompanyRepository.GetSingle(w => w.Id == CurrentCompanyId).CompanySystemAlteration.DI_Label;
                if (WarehouseId != null && ItemId != null && WithExistence != null)
                {
                    Lst_WarehousesId.Add(WarehouseId.Value);

                }
                var users = _UserGroupRepository.GetSingle(z => z.Admin_UserId_FK == CurrentUserId)?.Admin_UserId_FK;

                var Data_WarehouseLotItem = _Warehouse_LotItemRepository.GetWarehouse_LotItems(CurrentCompanyId, Lst_WarehousesId, null, ItemId, null,
                 null, null, null, null, WithExistence, null, null, null, null, null, null, null, null, null, null, users, null, null, null, null);
                foreach (var item in Data_WarehouseLotItem)
                {
                    var _Item = new WarehouseLotVM(item);

                    if (Result.Any(a => a.Folio == _Item.Folio && a.WarehouseId == _Item.WarehouseId && a.WHUbication == false))
                    {
                        var Item = Result.Where(a => a.Folio == _Item.Folio && a.WarehouseId == _Item.WarehouseId).FirstOrDefault();
                        Item.CurrentQuantity += _Item.CurrentQuantity;
                        Item.TotalCurrentQuantity += _Item.TotalCurrentQuantity;
                        Item.Subtotal += _Item.Subtotal;
                    }
                    else
                        Result.Add(new WarehouseLotVM(item));
                }



                #region ExtraField
                foreach (var C in _CompanyRepository.GetSingle(s => s.Id == CurrentCompanyId
                    , i => i.ExtraField.Select(s => s.TypeField))
                    .ExtraField.Where(s => s.Catalog_Code == "CA001" && s.Active && s.Filter))
                {
                    var ExF = new ExtraFieldVM(C)
                    {
                        DefaultValue = ""
                    };
                    EF.Add(ExF);
                }
                #endregion 
            }
            catch { }

            ViewBag.Action = "LotItemsKB";
            ViewBag.Warehouse = _IComboBox.GetWarehouse(CurrentCompanyId, true);
            ViewBag.TypeWarehouse = _IComboBox.GetTypeWarehouse(true);
            ViewBag.Article = _IComboBox.GetArticle(CurrentCompanyId, true);
            ViewBag.TypeProduct = _IComboBox.GetTypeProduct(true);

            ICollection<int> _TypeProduct = new List<int>()
            {
                1
            };
            ViewBag.ArticleMP = _IComboBox.GetArticleByTypeProduct(CurrentCompanyId, _TypeProduct, true);
            ViewBag.ValueWithExistence = true;
            ViewBag.ValueWithExpiration = 1;
            ViewBag.Provider = _IComboBox.GetProvider(CurrentCompanyId, true);
            ViewBag.Brands = _IComboBox.GetBrands(CurrentCompanyId, true);
            ViewBag.Group = _IComboBox.GetGroup(CurrentCompanyId, true);
            ViewBag.SubGroup = _IComboBox.GetSubGroupL(CurrentCompanyId, true);
            ViewBag.Type = _IComboBox.GetType(CurrentCompanyId, true);
            ViewBag.Class = _IComboBox.GetClass(CurrentCompanyId, true);
            ViewBag.JsonWarehouses = "";

            ViewBag.Type = _IComboBox.GetType(CurrentCompanyId, true);
            ViewBag.Class = _IComboBox.GetClass(CurrentCompanyId, true);
            ViewBag.Cl1 = _IComboBox.GetArt_Classification_1(CurrentCompanyId, true);
            ViewBag.Cl2 = _IComboBox.GetArt_Classification_2(CurrentCompanyId, true);
            ViewBag.Cl3 = _IComboBox.GetArt_Classification_3(CurrentCompanyId, true);
            ViewBag.Cl4 = _IComboBox.GetArt_Classification_4(CurrentCompanyId, true);
            ViewBag.Cl5 = _IComboBox.GetArt_Classification_5(CurrentCompanyId, true);
            ViewBag.GroupbyUser = _IComboBox.GetGroupbyUser(CurrentCompanyId, true, CurrentUserId);
            ViewBag.Sales = CbmGetSales(Result);
            ViewBag.EXtraField = EF;
            if (User.IsInRole("Admin") || User.IsInRole("FechaCaducidad"))
                ViewBag.ShowBtnExpirationDate = true;
            else
                ViewBag.ShowBtnExpirationDate = false;

            return View("LotItemsKB", Result);
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult LotItemsKB(ICollection<int> Warehouse, int? TypeWarehouse, int? Article, int? TypeProduct, int? ID, int? Lot, bool? Temporary,
           bool? IntegratedCost, bool WithExistence, int? Provider, int? Brand, int? Group, int? Days, int? ReferenceSaleId, string JsonExtraField, int? SubGroup, int? Clase, int? Ubication
            , int? Cl1, int? Cl2, int? Cl3, int? Cl4, int? Cl5, int? Expiration, DateTime? DateStartExpiration, DateTime? DateEndExpiration, string NoSerie, int? Group3Id)
        {
            ViewBag.DI_Label = false;
            List<ExtraFieldVM> EF = new List<ExtraFieldVM>();
            List<WarehouseLotVM> Result = new List<WarehouseLotVM>();
            if (Warehouse.Any(a => a == 0) || Warehouse.Count() == 0)
                Warehouse = new List<int>();
            try
            {
                ViewBag.DI_Label = _CompanyRepository.GetSingle(w => w.Id == CurrentCompanyId).CompanySystemAlteration.DI_Label;

                #region ExtraField
                foreach (var C in _CompanyRepository.GetSingle(s => s.Id == CurrentCompanyId
                    , i => i.ExtraField.Select(s => s.TypeField))
                    .ExtraField.Where(s => s.Catalog_Code == "CA001" && s.Active && s.Filter))
                {
                    var ExF = new ExtraFieldVM(C)
                    {
                        DefaultValue = ""
                    };
                    EF.Add(ExF);
                }
                #endregion 
                var users = _UserGroupRepository.GetSingle(z => z.Admin_UserId_FK == CurrentUserId)?.Admin_UserId_FK;


                var data2 = _Warehouse_LotItemRepository.GetWarehouse_LotItems(CurrentCompanyId, null, TypeWarehouse, Article, TypeProduct, Lot,
                   ID, Temporary, IntegratedCost, WithExistence, Provider, Brand, Group, SubGroup, Clase, Cl1, Cl2, Cl3, Cl4, Cl5, users, Expiration, Group3Id, DateStartExpiration, DateEndExpiration, NoSerie);

                foreach (var item in data2)
                {
                    var _Item = new WarehouseLotVM(item);

                    if (Result.Any(a => a.Folio == _Item.Folio && a.WarehouseId == _Item.WarehouseId && a.WHUbication == false))
                    {
                        var Item = Result.Where(a => a.Folio == _Item.Folio && a.WarehouseId == _Item.WarehouseId).FirstOrDefault();
                        Item.CurrentQuantity += _Item.CurrentQuantity;
                        Item.TotalCurrentQuantity += _Item.TotalCurrentQuantity;
                        Item.Lst_LotItemId.Add(_Item.LotItemId);
                        Item.Json_Lst_LotItemId = JsonConvert.SerializeObject(Item.Lst_LotItemId);
                        Item.Reserved += _Item.Reserved;


                    }
                    else
                        Result.Add(new WarehouseLotVM(item));
                }
                ViewBag.JsonWarehouses = (Warehouse == null ? "" : JsonConvert.SerializeObject(Warehouse.ToList()));

                //filtro de dashboard de inventario, dias de recepccion 
                switch (Days)
                {
                    case 1:
                        Result = Result.Where(w => w.DaysPassed > 0 && w.DaysPassed <= 30).ToList();
                        break;
                    case 2:
                        Result = Result.Where(w => w.DaysPassed > 30 && w.DaysPassed <= 60).ToList();
                        break;
                    case 3:
                        Result = Result.Where(w => w.DaysPassed > 60 && w.DaysPassed <= 90).ToList();
                        break;
                    case 4:
                        Result = Result.Where(w => w.DaysPassed > 90).ToList();
                        break;
                }

                if (ReferenceSaleId != null)
                    Result = Result.Where(a => a.OrderId == ReferenceSaleId).ToList();

                if (JsonExtraField != null && JsonExtraField != "")
                {
                    Dictionary<string, string> values = JsonConvert.DeserializeObject<Dictionary<string, string>>(JsonExtraField);
                    var Search = values.Where(w => w.Value != "").ToList();
                    if (values.Any(a => a.Value != ""))
                        Result = Result.Where(w => w.ExtraField.Any(a => Search.Any(V => V.Key == a.Code && V.Value == a.DefaultValue))).ToList();
                }

                if (Ubication == 1)
                    Result = Result.Where(w => w.Shelf == "").ToList();
                if (Ubication == 2)
                    Result = Result.Where(w => w.Shelf != "").ToList();
                if (Expiration == 2)
                    Result = Result.OrderBy(w => w.ExpireDate).ToList();

            }
            catch { }


            ViewBag.Action = "LotItemsKB";
            ViewBag.Warehouse = _IComboBox.GetWarehouse(CurrentCompanyId, true);
            ViewBag.TypeWarehouse = _IComboBox.GetTypeWarehouse(true);
            ViewBag.Article = _IComboBox.GetArticle(CurrentCompanyId, true);
            ViewBag.TypeProduct = _IComboBox.GetTypeProduct(true);
            ViewBag.Brands = _IComboBox.GetBrands(CurrentCompanyId, true);
            ViewBag.Group = _IComboBox.GetGroup(CurrentCompanyId, true);
            ViewBag.SubGroup = _IComboBox.GetSubGroupL(CurrentCompanyId, true);
            ViewBag.Type = _IComboBox.GetType(CurrentCompanyId, true);
            ViewBag.Class = _IComboBox.GetClass(CurrentCompanyId, true);
            ICollection<int> _TypeProduct = new List<int>()
            {
                1
            };
            ViewBag.ArticleMP = _IComboBox.GetArticleByTypeProduct(CurrentCompanyId, _TypeProduct, true);
            ViewBag.ValueWithExistence = WithExistence;
            ViewBag.ValueWithExpiration = Expiration;
            ViewBag.Provider = _IComboBox.GetProvider(CurrentCompanyId, true);
            ViewBag.Sales = CbmGetSales(Result);

            ViewBag.Type = _IComboBox.GetType(CurrentCompanyId, true);
            ViewBag.Class = _IComboBox.GetClass(CurrentCompanyId, true);
            ViewBag.Cl1 = _IComboBox.GetArt_Classification_1(CurrentCompanyId, true);
            ViewBag.Cl2 = _IComboBox.GetArt_Classification_2(CurrentCompanyId, true);
            ViewBag.Cl3 = _IComboBox.GetArt_Classification_3(CurrentCompanyId, true);
            ViewBag.Cl4 = _IComboBox.GetArt_Classification_4(CurrentCompanyId, true);
            ViewBag.Cl5 = _IComboBox.GetArt_Classification_5(CurrentCompanyId, true);
            ViewBag.GroupbyUser = _IComboBox.GetGroupbyUser(CurrentCompanyId, true, CurrentUserId);
            ViewBag.Group2 = SubGroup;
            ViewBag.Group3 = Group3Id;

            ViewBag.EXtraField = EF;

            if (User.IsInRole("Admin") || User.IsInRole("FechaCaducidad"))
                ViewBag.ShowBtnExpirationDate = true;
            else
                ViewBag.ShowBtnExpirationDate = false;

            return View("LotItemsKB", Result);
        }

        #region Cty
        public ActionResult LotItemsAdminRe()
        {
            ViewBag.ShowLabes = false;
            ViewBag.Plaza = _IComboBox.GetPlaza(CurrentCompanyId, true);
            if (User.IsInRole("Admin") || User.IsInRole("POS_Almacen"))
            {
                ViewBag.ShowLabes = true;
            }

            ViewBag.CambioSerial = (User.IsInRole("Admin") || User.IsInRole("CambioSerial"));
            bool IsAdminShow = (User.IsInRole("POS_Admin") || User.IsInRole("Admin") || User.IsInRole("POS_TodoAlmacen"));
            ViewBag.ActionMenuOperation = "Edit";
            ViewBag.ValueWithExpiration = 1;
            ViewBag.IsManifiestoCompany = _CompanyRepository.GetSingle(a => a.Id == CurrentCompanyId).CompanySystemAlteration.IsManifiesto;
            ViewBag.DI_Label = false;
            List<ExtraFieldVM> EF = new List<ExtraFieldVM>();
            List<ViewModels.Warehouses.Inventory.InventoryReVM> Result = new List<ViewModels.Warehouses.Inventory.InventoryReVM>();

            ViewBag.Action = "LotItemsAdminRe";
            ViewBag.Warehouse = _IComboBox.GetWarehouse(CurrentCompanyId, true);
            ViewBag.TypeWarehouse = _IComboBox.GetTypeWarehouse(true);
            ViewBag.Article = _IComboBox.GetArticle(CurrentCompanyId, true);
            ViewBag.TypeProduct = _IComboBox.GetTypeProduct(true);
            ViewBag.Cl1 = _IComboBox.GetArt_Classification_1(CurrentCompanyId, true);
            ViewBag.Cl2 = _IComboBox.GetArt_Classification_2(CurrentCompanyId, true);

            //ViewBag.ShowCosts= User.IsInRole("NO_Mostrar_Costos");
            if (User.IsInRole("POS_Vendedor"))
            {
                int? _PlazaId = _UserRepository.GetSingle(x => x.Id == CurrentUserId).Cat_PlazaId_FK;

                ViewBag.Warehouse = _IComboBox.GetWarehouse(CurrentCompanyId, null, null, CurrentUserPlazaId);
                ViewBag.Plaza = _IComboBox.GetPlaza(CurrentCompanyId, true, _PlazaId).Where(w => w.Value == CurrentUserPlazaId + "");

            }
            try
            {
                ViewBag.DI_Label = _CompanyRepository.GetSingle(w => w.Id == CurrentCompanyId)?.CompanySystemAlteration.DI_Label;

            }
            catch { }
            ICollection<int> _TypeProduct = new List<int>()
            {
                1
            };
            ViewBag.ArticleMP = _IComboBox.GetArticleByTypeProduct(CurrentCompanyId, _TypeProduct, true);
            ViewBag.ValueWithExistence = true;
            ViewBag.Provider = _IComboBox.GetProvider(CurrentCompanyId, true);
            ViewBag.Brands = _IComboBox.GetBrands(CurrentCompanyId, true);
            ViewBag.Group = _IComboBox.GetGroup(CurrentCompanyId, true);
            ViewBag.SubGroup = _IComboBox.GetSubGroupL(CurrentCompanyId, true);
            ViewBag.Type = _IComboBox.GetType(CurrentCompanyId, true);
            ViewBag.Class = _IComboBox.GetClass(CurrentCompanyId, true);
            ViewBag.JsonWarehouses = "";
            ViewBag.GroupbyUser = _IComboBox.GetGroupbyUser(CurrentCompanyId, true, CurrentUserId);

            if (User.IsInRole("Admin") || User.IsInRole("FechaCaducidad"))
                ViewBag.ShowBtnExpirationDate = true;
            else
                ViewBag.ShowBtnExpirationDate = false;

            ViewBag.Type = _IComboBox.GetType(CurrentCompanyId, true);
            ViewBag.Class = _IComboBox.GetClass(CurrentCompanyId, true);
            ViewBag.GroupbyUser = _IComboBox.GetGroupbyUser(CurrentCompanyId, true, CurrentUserId);
            ViewBag.AllWarehouse = IsAdminShow;
            return View("LotItemsAdminRe", Result);
        }

        [HttpPost]
        public ActionResult GetWarehousesByPlaza(int PlazaId)
        {
            return Json(_IComboBox.GetWarehouse(CurrentCompanyId, null, null, PlazaId));
        }

        public ActionResult GetDataInventoryRe(ICollection<int> Warehouse, int? PlazaId, int? Article, int? Brand, int? Cl1, int? Cl2, int? Group, int? SubGroup, int? Group3Id, int? TypeProduct
           , bool WithExistence, string NoSerie, int? ID, int? Lot
           , int? offset, int? limit
           )
        {
            ViewBag.Plaza = _IComboBox.GetPlaza(CurrentCompanyId, true);
            bool IsAdminShow = (User.IsInRole("POS_Admin") || User.IsInRole("Admin") || User.IsInRole("POS_TodoAlmacen"));
            ViewBag.ShowLabes = false;
            if (User.IsInRole("Admin") || User.IsInRole("POS_Almacen"))
            {
                ViewBag.ShowLabes = true;
            }

            if (PlazaId == null)
                PlazaId = _WarehouseRepository.GetSingle(x => x.Id == CurrentUserWarehouseId).Cat_PlazaId_FK;
            //if ((User.IsInRole("POS_Auditor") || User.IsInRole("POS_Admin") || User.IsInRole("Admin")) && PlazaId == null)
            //{

            //    PlazaId = _WarehouseRepository.GetSingle(x => x.Id == CurrentUserWarehouseId).Cat_PlazaId_FK;
            //}




            offset = offset == null || limit == null || offset == 0 ? 0 : offset - limit;
            limit = limit == null ? 100 : limit;
            TotalInventoryVM total = new TotalInventoryVM();
            List<ViewModels.Warehouses.Inventory.InventoryReVM> Result = new List<ViewModels.Warehouses.Inventory.InventoryReVM>();
            List<string> Wid = _IComboBox.GetWarehouse(CurrentCompanyId, null).Select(s => s.Value).ToList();
            if (User.IsInRole("POS_Vendedor"))
            {
                Wid = _IComboBox.GetWarehouse(CurrentCompanyId, null, null, CurrentUserPlazaId).Select(s => s.Value).ToList();
                ViewBag.Plaza = _IComboBox.GetPlaza(CurrentCompanyId, true).Where(w => w.Value == CurrentUserPlazaId + "");
            }
            if (Warehouse.Any(a => a == 0) || Warehouse.Count() == 0)
            {
                foreach (var w in Wid)
                {
                    Warehouse.Add(Convert.ToInt32(w));
                }
            }
            try
            {
                var users = _UserGroupRepository.GetSingle(z => z.Admin_UserId_FK == CurrentUserId)?.Admin_UserId_FK;

                var items = _Warehouse_LotItemRepository
                .GetWarehouse_LotItemsRe(IsAdminShow, CurrentCompanyId, Warehouse, Article, TypeProduct, Lot,
                ID, WithExistence, Brand, Cl1, Cl2, Group, SubGroup, users, Group3Id, PlazaId, offset.Value, limit.Value, NoSerie).ToList()
                .Select(s => ViewModels.Warehouses.Inventory.ConvertModel.InventoryReVMModel(s)).ToList();

                total = GetWarehouse_LotItemsReCount(_Warehouse_LotItemRepository, IsAdminShow, CurrentCompanyId, Warehouse, Article, TypeProduct, Lot,
                ID, WithExistence, Brand, Cl1, Cl2, Group, SubGroup, users, Group3Id, PlazaId, NoSerie);

                if (offset > total.totalCount)
                    offset = 0;

                Result.AddRange(items.GroupBy(g => new { g.Folio, g.WarehouseId }).Where(x => x.Count() == 1).SelectMany(x => x).ToList());
                var Repit = items.GroupBy(g => new { g.Folio, g.WarehouseId }).Where(x => x.Count() > 1).SelectMany(x => x).ToList();

                foreach (var item in Repit)
                {
                    var _Item = item;

                    if (Result.Any(a => a.Folio == _Item.Folio && a.WarehouseId == _Item.WarehouseId))
                    {
                        var Item = Result.Where(a => a.Folio == _Item.Folio && a.WarehouseId == _Item.WarehouseId).FirstOrDefault();
                        Item.CurrentQuantity += _Item.CurrentQuantity;
                        Item.TotalCurrentQuantity += _Item.TotalCurrentQuantity;
                        Item.Lst_LotItemId.Add(_Item.LotItemId);
                        Item.Json_Lst_LotItemId = JsonConvert.SerializeObject(Item.Lst_LotItemId);
                        Item.Reserved += _Item.Reserved;
                    }
                    else
                        Result.Add(_Item);
                }

            }
            catch (Exception e)
            { }

            return Json(new { total = total.totalCount, totalNotFiltered = total, rows = Result, Result = total });
        }

        public ActionResult GetExcelInventoryRe(string Warehouse, int? PlazaId, int? Article, int? Brand, int? Cl1, int? Cl2, int? Group, int? SubGroup, int? Group3Id, int? TypeProduct
           , bool WithExistence, string NoSerie, int? ID, int? Lot)
        {

            bool IsAdminShow = (User.IsInRole("POS_Admin") || User.IsInRole("Admin") || User.IsInRole("POS_TodoAlmacen"));
            if (PlazaId == null)
                PlazaId = _WarehouseRepository.GetSingle(x => x.Id == CurrentUserWarehouseId).Cat_PlazaId_FK;
            try
            {
                List<int> WarehouseL = Warehouse != "" ? Warehouse.Split(',').Select(s => Convert.ToInt32(s)).ToList() : new List<int>();
                List<string> Wid = _IComboBox.GetWarehouse(CurrentCompanyId, null).Select(s => s.Value).ToList();
                var users = _UserGroupRepository.GetSingle(z => z.Admin_UserId_FK == CurrentUserId)?.Admin_UserId_FK;
                if (User.IsInRole("POS_Vendedor"))
                {
                    Wid = _IComboBox.GetWarehouse(CurrentCompanyId, null, null, CurrentUserPlazaId).Select(s => s.Value).ToList();
                }
                if (WarehouseL.Any(a => a == 0) || WarehouseL.Count() == 0)
                {
                    foreach (var w in Wid)
                    {
                        WarehouseL.Add(Convert.ToInt32(w));
                    }
                }
                DataTable DT = new DataTable();
                DT.Columns.Add(Resource.Code, typeof(string));
                DT.Columns.Add(Resource.Warehouse, typeof(string));
                DT.Columns.Add(Resource.Code + Resource.Article, typeof(string));
                DT.Columns.Add(Resource.Article, typeof(string));
                DT.Columns.Add(Resource.Description, typeof(string));
                if (!User.IsInRole("NO_Mostrar_Costos"))
                {
                    DT.Columns.Add("Articulo con Descripcion", typeof(string));
                }
                DT.Columns.Add(Resource.Brand, typeof(string));
                DT.Columns.Add(Resource.Model, typeof(string));
                DT.Columns.Add("Memoria RAM", typeof(string));
                DT.Columns.Add("Memoria ROM", typeof(string));
                DT.Columns.Add(Resource.Division, typeof(string));
                DT.Columns.Add(Resource.Zone, typeof(string));
                DT.Columns.Add(Resource.Plaza, typeof(string));
                DT.Columns.Add(Resource.State, typeof(string));
                DT.Columns.Add(Resource.City, typeof(string));
                DT.Columns.Add(Resource.Group + " 1", typeof(string));
                DT.Columns.Add(Resource.Group + " 2", typeof(string));
                DT.Columns.Add(Resource.Group + " 3", typeof(string));
                DT.Columns.Add(Resource.UnitOfMeasure, typeof(string));
                DT.Columns.Add(Resource.Id, typeof(string));
                DT.Columns.Add(Resource.Lot, typeof(string));
                DT.Columns.Add(Resource.NoSerie, typeof(string));
                DT.Columns.Add(Resource.DateReception, typeof(string));
                DT.Columns.Add(string.Format("{0} {1}", Resource.Last2, Resource.Purchase), typeof(string));
                DT.Columns.Add(Resource.Day, typeof(string));
                DT.Columns.Add(Resource.Initial, typeof(decimal));
                DT.Columns.Add(Resource.Balance, typeof(decimal));
                DT.Columns.Add(Resource.Reserved, typeof(decimal));
                DT.Columns.Add(string.Format("{0} {1}", Resource.Quantity, Resource.Total), typeof(decimal));   
                if (!User.IsInRole("NO_Mostrar_Costos"))
                {
                    DT.Columns.Add(Resource.UnitCost, typeof(decimal));
                    DT.Columns.Add(Resource.AverageCost, typeof(decimal));
                    DT.Columns.Add(Resource.Subtotal, typeof(decimal));
                    DT.Columns.Add(Resource.Subtotal + " " + Resource.UnitCost, typeof(decimal));
                }


                var total = GetWarehouse_LotItemsReCount(_Warehouse_LotItemRepository, IsAdminShow, CurrentCompanyId, WarehouseL, Article, TypeProduct, Lot,
                ID, WithExistence, Brand, Cl1, Cl2, Group, SubGroup, users, Group3Id, PlazaId, NoSerie);

                var Inventory = _Warehouse_LotItemRepository
                .GetWarehouse_LotItemsRe(IsAdminShow, CurrentCompanyId, WarehouseL, Article, TypeProduct, Lot,
                ID, WithExistence, Brand, Cl1, Cl2, Group, SubGroup, users, Group3Id, PlazaId, 0, total.totalCount, NoSerie).ToList()
                .Select(s => ViewModels.Warehouses.Inventory.ConvertModel.InventoryReVMModel(s)).ToList();




                foreach (var item in Inventory)
                {
                    if (!User.IsInRole("NO_Mostrar_Costos"))
                    {
                        DT.Rows.Add(
                            item.CodeWarehouse,
                            item.WarehouseName,
                            item.CodeArticle,
                            item.NameArticle,
                            item.Description,
                            item.ItemDescriptionAnalisis,
                            //item.FullNameArticlePOS,
                            item.Brand,
                            item.Model,
                            item.Cl4,
                            item.Cl5,
                            item.Division,
                            item.Zona,
                            item.Plaza,
                            item.Estado,
                            item.Ciudad,
                            item.Group1,
                            item.Group2,
                            item.Group3,
                            item.UnitOfMeasure,
                            item.Folio,
                            item.Lot,
                            item.NoSerie,
                            item.ReceptionDate,
                            item.LastPurchase,
                            item.DaysPassed,
                            item.Quantity,
                            item.CurrentQuantity,
                            item.Reserved,
                            item.TotalCurrentQuantity,
                            item.UnitCost,
                            item.AverageCost,
                            item.Subtotal,
                            item.Subtotal
                            );
                    }
                    else
                    {
                        DT.Rows.Add(
                            item.CodeWarehouse,
                            item.WarehouseName,
                            item.CodeArticle,
                            item.NameArticle,
                            item.Description,
                            item.NameArticle + " " + item.Description,
                            item.Brand,
                            item.Cl4,
                            item.Cl5,
                            item.Division,
                            item.Zona,
                            item.Plaza,
                            item.Estado,
                            item.Ciudad,
                            item.Group1,
                            item.Group2,
                            item.Group3,
                            item.UnitOfMeasure,
                            item.Folio,
                            item.Lot,
                            item.NoSerie,
                            item.ReceptionDate,
                            item.LastPurchase,
                            item.DaysPassed,
                            item.Quantity,
                            item.CurrentQuantity,
                            item.Reserved,
                            item.TotalCurrentQuantity
                            );
                    }
                }

                string FileName = string.Format("{0} {1}", Resource.Inventory, Resource.Detail);
                byte[] FileBytes = Utilities.DataTableToExcel(DT, FileName, true);

                if (FileBytes == null)
                    return Content("No file name provided");
                else
                    return File(FileBytes, System.Net.Mime.MediaTypeNames.Application.Octet, string.Format("{0}.xlsx", FileName));

            }
            catch (Exception e)
            {
                return Content(Resource.AnUnexpectedError);
            }
        }





        public ActionResult LotItemsAdminRe2()
        {
            ViewBag.ShowLabes = false;
            if (User.IsInRole("Admin") || User.IsInRole("POS_Almacen"))
            {
                ViewBag.ShowLabes = true;
            }

            ViewBag.CambioSerial = (User.IsInRole("Admin") || User.IsInRole("CambioSerial"));

            ViewBag.ActionMenuOperation = "Edit";
            ViewBag.ValueWithExpiration = 1;
            ViewBag.IsManifiestoCompany = _CompanyRepository.GetSingle(a => a.Id == CurrentCompanyId).CompanySystemAlteration.IsManifiesto;
            ViewBag.DI_Label = false;
            List<ExtraFieldVM> EF = new List<ExtraFieldVM>();
            List<ViewModels.Warehouses.Inventory.InventoryRe2VM> Result = new List<ViewModels.Warehouses.Inventory.InventoryRe2VM>();

            ViewBag.Action = "LotItemsAdminRe2";
            ViewBag.Warehouse = _IComboBox.GetWarehouse(CurrentCompanyId, true);
            ViewBag.TypeWarehouse = _IComboBox.GetTypeWarehouse(true);
            ViewBag.Article = _IComboBox.GetArticle(CurrentCompanyId, true);
            ViewBag.TypeProduct = _IComboBox.GetTypeProduct(true);
            //ViewBag.ShowCosts= User.IsInRole("NO_Mostrar_Costos");
            if (User.IsInRole("POS_Vendedor"))
            {
                ViewBag.Warehouse = _IComboBox.GetWarehouse(CurrentCompanyId, null, null, CurrentUserPlazaId);
            }
            try
            {
                ViewBag.DI_Label = _CompanyRepository.GetSingle(w => w.Id == CurrentCompanyId)?.CompanySystemAlteration.DI_Label;

            }
            catch { }
            ICollection<int> _TypeProduct = new List<int>()
            {
                1
            };
            ViewBag.ArticleMP = _IComboBox.GetArticleByTypeProduct(CurrentCompanyId, _TypeProduct, true);
            ViewBag.ValueWithExistence = true;
            ViewBag.Provider = _IComboBox.GetProvider(CurrentCompanyId, true);
            ViewBag.Brands = _IComboBox.GetBrands(CurrentCompanyId, true);
            ViewBag.Cl1 = _IComboBox.GetArt_Classification_1(CurrentCompanyId, true);
            ViewBag.Cl2 = _IComboBox.GetArt_Classification_2(CurrentCompanyId, true);
            ViewBag.Group = _IComboBox.GetGroup(CurrentCompanyId, true);
            ViewBag.SubGroup = _IComboBox.GetSubGroupL(CurrentCompanyId, true);
            ViewBag.Type = _IComboBox.GetType(CurrentCompanyId, true);
            ViewBag.Class = _IComboBox.GetClass(CurrentCompanyId, true);
            ViewBag.JsonWarehouses = "";
            ViewBag.GroupbyUser = _IComboBox.GetGroupbyUser(CurrentCompanyId, true, CurrentUserId);

            if (User.IsInRole("Admin") || User.IsInRole("FechaCaducidad"))
                ViewBag.ShowBtnExpirationDate = true;
            else
                ViewBag.ShowBtnExpirationDate = false;

            ViewBag.Type = _IComboBox.GetType(CurrentCompanyId, true);
            ViewBag.Class = _IComboBox.GetClass(CurrentCompanyId, true);
            ViewBag.GroupbyUser = _IComboBox.GetGroupbyUser(CurrentCompanyId, true, CurrentUserId);

            return View("LotItemsAdminRe2", Result);
        }



        public ActionResult GetDataInventoryRe2(DateTime DateStart, DateTime DateEnd, ICollection<int> Warehouse, int? Article, int? Brand, int? Cl1, int? Cl2, int? Group, int? SubGroup, int? Group3Id, int? TypeProduct
                  , bool WithExistence, string NoSerie, int? ID, int? Lot
                  , int? offset, int? limit
                  )
        {


            ViewBag.ShowLabes = false;
            if (User.IsInRole("Admin") || User.IsInRole("POS_Almacen"))
            {
                ViewBag.ShowLabes = true;
            }


            offset = offset == null || limit == null || offset == 0 ? 0 : offset - limit;
            limit = limit == null ? 100 : limit;
            TotalInventoryVM total = new TotalInventoryVM();
            List<ViewModels.Warehouses.Inventory.InventoryRe2VM> Result = new List<ViewModels.Warehouses.Inventory.InventoryRe2VM>();
            List<string> Wid = _IComboBox.GetWarehouse(CurrentCompanyId, null).Select(s => s.Value).ToList();
            if (User.IsInRole("POS_Vendedor"))
            {
                Wid = _IComboBox.GetWarehouse(CurrentCompanyId, null, null, CurrentUserPlazaId).Select(s => s.Value).ToList();
            }
            if (Warehouse.Any(a => a == 0) || Warehouse.Count() == 0)
            {
                foreach (var w in Wid)
                {
                    Warehouse.Add(Convert.ToInt32(w));
                }
            }
            try
            {
                var users = _UserGroupRepository.GetSingle(z => z.Admin_UserId_FK == CurrentUserId)?.Admin_UserId_FK;
                
                var items = _Warehouse_LotItemRepository
                    .GetWarehouse_LotItemsRe2(DateStart, DateEnd,CurrentCompanyId, Warehouse, Article, TypeProduct, Lot,
                    ID, WithExistence, Brand, Cl1, Cl2, Group, SubGroup, users, Group3Id, offset.Value, limit.Value, NoSerie).ToList()
                    .Select(s => ViewModels.Warehouses.Inventory.ConvertModel2.InventoryRe2VMModel(s)).ToList();

                total = GetWarehouse_LotItemsReCount2(_Warehouse_LotItemRepository, DateStart, DateEnd, CurrentCompanyId, Warehouse, Article, TypeProduct, Lot,
                    ID, WithExistence, Brand, Cl1, Cl2, Group, SubGroup, users, Group3Id, NoSerie);

                if (offset > total.totalCount)
                    offset = 0;

                Result.AddRange(items.GroupBy(g => new { g.Folio, g.WarehouseId }).Where(x => x.Count() == 1).SelectMany(x => x).ToList());
                var Repit = items.GroupBy(g => new { g.Folio, g.WarehouseId }).Where(x => x.Count() > 1).SelectMany(x => x).ToList();

                foreach (var item in Repit)
                {
                    var _Item = item;

                    if (Result.Any(a => a.Folio == _Item.Folio && a.WarehouseId == _Item.WarehouseId))
                    {
                        var Item = Result.Where(a => a.Folio == _Item.Folio && a.WarehouseId == _Item.WarehouseId).FirstOrDefault();
                        Item.CurrentQuantity += _Item.CurrentQuantity;
                        Item.TotalCurrentQuantity += _Item.TotalCurrentQuantity;
                        Item.Lst_LotItemId.Add(_Item.LotItemId);
                        Item.Json_Lst_LotItemId = JsonConvert.SerializeObject(Item.Lst_LotItemId);
                        Item.Reserved += _Item.Reserved;
                    }
                    else
                        Result.Add(_Item);
                }

            }
            catch (Exception e)
            { }

            return Json(new { total = total.totalCount, totalNotFiltered = total, rows = Result, Result = total });
        }



        public ActionResult GetExcelInventoryRe2(DateTime DateStart, DateTime DateEnd, ICollection<int> Warehouse, int? Article, int? Brand, int? Cl1, int? Cl2, int? Group, int? SubGroup, int? Group3Id, int? TypeProduct
          , bool WithExistence, string NoSerie, int? ID, int? Lot)
        {
            try
            {
               // List<int> WarehouseL = Warehouse != "" ? Warehouse.Split(',').Select(s => Convert.ToInt32(s)).ToList() : new List<int>();
                List<string> Wid = _IComboBox.GetWarehouse(CurrentCompanyId, null).Select(s => s.Value).ToList();
                var users = _UserGroupRepository.GetSingle(z => z.Admin_UserId_FK == CurrentUserId)?.Admin_UserId_FK;
                if (User.IsInRole("POS_Vendedor"))
                {
                    Wid = _IComboBox.GetWarehouse(CurrentCompanyId, null, null, CurrentUserPlazaId).Select(s => s.Value).ToList();
                }
                if (Warehouse.Any(a => a == 0) || Warehouse.Count() == 0)
                {
                    foreach (var w in Wid)
                    {
                        Warehouse.Add(Convert.ToInt32(w));
                    }
                }
                DataTable DT = new DataTable();
                DT.Columns.Add(Resource.Code, typeof(string));
                DT.Columns.Add(Resource.Warehouse, typeof(string));
                DT.Columns.Add(Resource.Code + Resource.Article, typeof(string));
                DT.Columns.Add(Resource.Article, typeof(string));
                DT.Columns.Add(Resource.Description, typeof(string));
                DT.Columns.Add("Articulo con Descpricion", typeof(string));
                DT.Columns.Add(Resource.Brand, typeof(string));
                DT.Columns.Add(Resource.Division, typeof(string));
                DT.Columns.Add(Resource.Zone, typeof(string));
                DT.Columns.Add(Resource.Plaza, typeof(string));
                DT.Columns.Add(Resource.State, typeof(string));
                DT.Columns.Add(Resource.City, typeof(string));
                DT.Columns.Add(Resource.Group + " 1", typeof(string));
                DT.Columns.Add(Resource.Group + " 2", typeof(string));
                DT.Columns.Add(Resource.Group + " 3", typeof(string));
                DT.Columns.Add(Resource.UnitOfMeasure, typeof(string));
                DT.Columns.Add(Resource.Id, typeof(string));
                DT.Columns.Add(Resource.Lot, typeof(string));
                DT.Columns.Add(Resource.NoSerie, typeof(string));
                DT.Columns.Add(Resource.DateReception, typeof(string));
                DT.Columns.Add(Resource.Day, typeof(string));
                DT.Columns.Add(string.Format("{0} {1}", Resource.Reception, Resource.Warehouse), typeof(string));
                DT.Columns.Add(string.Format("{0} {1}", Resource.Days, Resource.Warehouse), typeof(string));
                DT.Columns.Add(Resource.Initial, typeof(decimal));
                DT.Columns.Add(Resource.Balance, typeof(decimal));
                DT.Columns.Add(Resource.Reserved, typeof(decimal));
                DT.Columns.Add(string.Format("{0} {1}", Resource.Quantity, Resource.Total), typeof(decimal));
                if (!User.IsInRole("NO_Mostrar_Costos"))
                {
                    DT.Columns.Add(Resource.UnitCost, typeof(decimal));
                    DT.Columns.Add(Resource.AverageCost, typeof(decimal));
                    DT.Columns.Add(Resource.Subtotal, typeof(decimal));
                    DT.Columns.Add(Resource.Subtotal + " " + Resource.UnitCost, typeof(decimal));
                }


                var total = GetWarehouse_LotItemsReCount2(_Warehouse_LotItemRepository, DateStart, DateEnd, CurrentCompanyId, Warehouse, Article, TypeProduct, Lot,
                ID, WithExistence, Brand,Cl1,Cl2, Group, SubGroup, users, Group3Id, NoSerie);

                var Inventory = _Warehouse_LotItemRepository
                .GetWarehouse_LotItemsRe2(DateStart, DateEnd, CurrentCompanyId, Warehouse, Article, TypeProduct, Lot,
                ID, WithExistence, Brand,Cl1,Cl2, Group, SubGroup, users, Group3Id, 0, total.totalCount, NoSerie).ToList()
                .Select(s => ViewModels.Warehouses.Inventory.ConvertModel2.InventoryRe2VMModel(s)).ToList();

                foreach (var item in Inventory)
                {
                    if (!User.IsInRole("NO_Mostrar_Costos"))
                    {
                        DT.Rows.Add(
                            item.CodeWarehouse,
                            item.WarehouseName,
                            item.CodeArticle,
                            item.NameArticle,
                            item.Description,
                            item.ItemDescriptionAnalisis,
                            //item.FullNameArticlePOS,
                            item.Brand,
                            item.Division,
                            item.Zona,
                            item.Plaza,
                            item.Estado,
                            item.Ciudad,
                            item.Group1,
                            item.Group2,
                            item.Group3,
                            item.UnitOfMeasure,
                            item.Folio,
                            item.Lot,
                            item.NoSerie,
                            item.ReceptionDate,
                            item.DaysPassed,
                            item.DateCreated,
                            item.DaysInWarehouse,
                            item.Quantity,
                            item.CurrentQuantity,
                            item.Reserved,
                            item.TotalCurrentQuantity,
                            item.UnitCost,
                            item.AverageCost,
                            item.Subtotal,
                            item.Subtotal
                            );
                    }
                    else
                    {
                        DT.Rows.Add(
                            item.CodeWarehouse,
                            item.WarehouseName,
                            item.CodeArticle,
                            item.NameArticle,
                            item.Description,
                            item.NameArticle + " " + item.Description,
                            item.Brand,
                            item.Division,
                            item.Zona,
                            item.Plaza,
                            item.Estado,
                            item.Ciudad,
                            item.Group1,
                            item.Group2,
                            item.Group3,
                            item.UnitOfMeasure,
                            item.Folio,
                            item.Lot,
                            item.NoSerie,
                            item.ReceptionDate,
                            item.DaysPassed,
                            item.DateCreated,
                            item.DaysInWarehouse,
                            item.Quantity,
                            item.CurrentQuantity,
                            item.Reserved,
                            item.TotalCurrentQuantity
                            );
                    }
                }

                string FileName = string.Format("{0}", Resource.AgedInventory);
                byte[] FileBytes = Utilities.DataTableToExcel(DT, FileName, true);

                if (FileBytes == null)
                    return Content("No file name provided");
                else
                    return File(FileBytes, System.Net.Mime.MediaTypeNames.Application.Octet, string.Format("{0}.xlsx", FileName));

            }
            catch (Exception e)
            {
                return Content(Resource.AnUnexpectedError);
            }
        }



        #endregion
        #endregion

        #region Adjust Without Policy

        public ActionResult AdjustWithoutPolicy()
        {
            ViewBag.ActionMenuUrl = "/Warehouses/Inventory/AdjustWithoutPolicy";

            return View();
        }

        #endregion
         
        public ActionResult GetFileExcel(int? Warehouse, int? TypeWarehouse, int? Article, int? TypeProduct, int? ID, int? Lot, bool? Temporary, bool? IntegratedCost, bool WithExistence)
        {
            ICollection<WarehouseLotVM> Result = new List<WarehouseLotVM>();
             
            try
            {

                DataTable dt = new DataTable();

                dt.Columns.Add(Resource.Warehouse, typeof(string));
                dt.Columns.Add(Resource.Provider, typeof(string));
                dt.Columns.Add(Resource.Article, typeof(string));
                dt.Columns.Add(Resource.Brand, typeof(string));
                dt.Columns.Add(Resource.Group, typeof(string));
                dt.Columns.Add(Resource.Subgroup, typeof(string));
                dt.Columns.Add(Resource.Class, typeof(string));
                dt.Columns.Add("UM", typeof(string));
                dt.Columns.Add(Resource.Id, typeof(string));
                dt.Columns.Add(Resource.Lot, typeof(string));
                dt.Columns.Add(Resource.Consolidated, typeof(string));
                dt.Columns.Add(Resource.Shelf, typeof(string));
                dt.Columns.Add(Resource.PO, typeof(string));
                dt.Columns.Add(Resource.NoSerie, typeof(string));
                dt.Columns.Add(Resource.Reception, typeof(string));
                dt.Columns.Add(Resource.Date + " " + Resource.Reception, typeof(string));
                dt.Columns.Add(Resource.Days, typeof(string));
                dt.Columns.Add(Resource.Order, typeof(string));
                dt.Columns.Add(Resource.Planning, typeof(string));
                dt.Columns.Add(String.Format("{0} {1}", Resource.Planning, Resource.Date), typeof(string));
                dt.Columns.Add(String.Format("{0} # {1}", Resource.Planning, Resource.Days), typeof(string));

                dt.Columns.Add(string.Format("{0} {1}", Resource.Temporary, Resource.Import), typeof(string));
                dt.Columns.Add(string.Format("{0} {1}", Resource.Integration, Resource.Complete), typeof(string));
                dt.Columns.Add(string.Format("{0} {1}", Resource.PackagingID, Resource.Date), typeof(string));
                dt.Columns.Add(string.Format("{0} {1}", Resource.Expiration, Resource.Date), typeof(string));
                dt.Columns.Add(Resource.Initial, typeof(decimal));
                dt.Columns.Add(Resource.Balance, typeof(decimal));
                dt.Columns.Add(Resource.Reserved, typeof(decimal));
                dt.Columns.Add(string.Format("{0} {1}", Resource.Total, Resource.Quantity), typeof(decimal));
                dt.Columns.Add(string.Format("{0}", Resource.PalletContent), typeof(string));
                dt.Columns.Add(string.Format("{0}", Resource.UnitCost), typeof(decimal));
                dt.Columns.Add(string.Format("{0}", Resource.AverageCost), typeof(decimal));
                dt.Columns.Add(Resource.Subtotal, typeof(decimal));
                dt.Columns.Add(string.Format("{0} {1}", Resource.Subtotal, Resource.UnitCost), typeof(decimal));

                for (int i = 0; i < dt.Columns.Count; i++)
                    dt.Columns[i].AllowDBNull = true;


                foreach (var item in _Warehouse_LotItemRepository.GetWarehouse_LotItems(CurrentCompanyId, Warehouse, TypeWarehouse, Article, TypeProduct, Lot, ID, Temporary, IntegratedCost, WithExistence, null))
                {
                    //WarehouseLotVM _Data = new WarehouseLotVM(item);
                    var _Item = new WarehouseLotVM(item);

                    if (Result.Any(a => a.Folio == _Item.Folio && a.WarehouseId == _Item.WarehouseId && a.WHUbication == false))
                    {
                        var Item = Result.Where(a => a.Folio == _Item.Folio && a.WarehouseId == _Item.WarehouseId).FirstOrDefault();
                        Item.CurrentQuantity += _Item.CurrentQuantity;
                        Item.TotalCurrentQuantity += _Item.TotalCurrentQuantity;
                        Item.Subtotal += _Item.Subtotal;
                    }
                    else
                        Result.Add(new WarehouseLotVM(item));


                    //Result.Add(_Data);

                }

                foreach (var _Data in Result)
                {
                    dt.Rows.Add(
                      _Data.Warehouse,
                      _Data.ProviderName,
                      _Data.Article,
                      _Data.Brand,
                      _Data.Group,
                      _Data.SubGroup,
                      _Data.Class,
                      _Data.UnitOfMeasure,
                      string.Format("{0:n0}", _Data.Folio),
                      string.Format("{0:n0}", _Data.Lot),
                      string.Format("{0:n0}", _Data.ConsolidatedFolio),
                      _Data.Shelf,
                      _Data.PO,
                      _Data.NoSerie,
                      _Data.Reception,
                      _Data.ReceptionDate,
                      _Data.DaysPassed,
                      _Data.Order,
                      _Data.Planning,
                      string.Format("{0:yyyy-MM-dd}", _Data.PlanningDate),
                      _Data.PlanningDay,
                      (_Data.TemporaryImport ? Resource.Yes : Resource.No),
                      (_Data.IntegratedCost ? Resource.Yes : Resource.No),
                      string.Format("{0:yyyy-MM-dd}", _Data.PackingDate),
                      string.Format("{0:yyyy-MM-dd}", _Data.ExpireDate),
                      string.Format("{0:n6}", _Data.Quantity),
                      string.Format("{0:n6}", _Data.CurrentQuantity),
                      string.Format("{0:n6}", _Data.Reserved),
                      string.Format("{0:n6}", _Data.TotalCurrentQuantity),
                      _Data.PalletDescription,
                      string.Format("{0:n6}", _Data.UnitCost),
                      string.Format("{0:n6}", _Data.AverageCost),
                      string.Format("{0:n6}", _Data.AverageCost * _Data.TotalCurrentQuantity),
                      string.Format("{0:n6}", _Data.UnitCost * _Data.TotalCurrentQuantity)
                      );
                }

                string fileName = string.Format("{0}_{1}", Resource.Detail, Resource.Inventory);
                var fileBytes = Utilities.DataTableToExcel(dt, fileName, true);

                if (fileBytes == null)
                    return Content("No file name provided");
                else
                    return File(fileBytes, System.Net.Mime.MediaTypeNames.Application.Octet, string.Format("{0}.xlsx", fileName));

            }
            catch (Exception e) { return Content(Resource.AnUnexpectedError); }
        }

        #region HandHeld
        public ActionResult GetInfoByID()
        {

            //ViewBag.ActionMenuUrl = "/Warehouses/Inventory/GetInfoByID";
            //ViewBag.ActionMenuOperation = "Detail";
            ViewBag.Warehouse = _IComboBox.GetWarehouse(CurrentCompanyId, true);
            InventoryVM vm = new InventoryVM();

            return View(vm);

        }
        #endregion
        #endregion

        #region Ajax

        [HttpPost]
        public ActionResult GetArticleDetail(int Warehouse, int Article, string Action)
        {
            ICollection<WarehouseLotVM> Result = new List<WarehouseLotVM>();
            ViewBag.Action = Action;
            try
            {
                foreach (var item in _Warehouse_LotItemRepository.GetArticleByWarehouseArticle(Warehouse, Article, true))
                {
                    var _Item = new WarehouseLotVM(item);

                    if (Result.Any(a => a.Folio == _Item.Folio && a.WarehouseId == _Item.WarehouseId && a.WHUbication == false))
                    {
                        var Item = Result.Where(a => a.Folio == _Item.Folio && a.WarehouseId == _Item.WarehouseId).FirstOrDefault();
                        Item.CurrentQuantity += _Item.CurrentQuantity;
                        Item.TotalCurrentQuantity += _Item.TotalCurrentQuantity;
                        Item.Lst_LotItemId.Add(_Item.LotItemId);
                        Item.Json_Lst_LotItemId = JsonConvert.SerializeObject(Item.Lst_LotItemId);
                        Item.Reserved += _Item.Reserved;
                    }
                    else
                        Result.Add(new WarehouseLotVM(item));
                }


                if (Result != null && Result.Count > 0)
                    return PartialView("dtDetailArticle", Result);
                else
                    return Json(-1);
            }
            catch { return Json(0); }
        }
         
        [HttpPost]
        public ActionResult NewTransfer(int LotItem, int Warehouse, decimal Quantity, string NewShelf, string Json_LotItems, int? UbicationZ,string Comments)
        {
            try
            {
                ViewBag.ActionMenuUrl = "/Warehouses/Inventory/LotItemsAdmin";
                ViewBag.ActionMenuOperation = "Edit";

                var List_lots_parse = JsonConvert.DeserializeObject(Json_LotItems);
                IList objectList = List_lots_parse as IList;
                List<int> listLots = new List<int>();

                for (int i = 0; i < objectList.Count; i++)
                    listLots.Add(int.Parse(objectList[i].ToString()));

                #region Validations

                var WHSToTransfer = _WarehouseRepository.GetSingle(a => a.Id == Warehouse && a.Cat_CompanyId_FK == CurrentCompanyId, a => a.WarehouseItem);
                if (WHSToTransfer == null)
                    return Json(0);

                //if (WHSToTransfer.Cat_CompanyId_FK != CurrentCompanyId)
                //    return Json(0);



                var LotItemOriginal = _Warehouse_LotItemRepository.
                    GetSingle(a => a.Id == LotItem && a.Warehouse_Lot.WarehouseItem.Warehouse.Cat_CompanyId_FK == CurrentCompanyId, a => a.Warehouse_Lot.WarehouseItem.Article);
                if (LotItemOriginal == null)
                    return Json(0);

                if (WHSToTransfer.DoingInventory || LotItemOriginal.Warehouse_Lot.WarehouseItem.Warehouse.DoingInventory)
                    return Json(4);

                if (LotItemOriginal.Warehouse_Lot.WarehouseItem.WHS_WarehouseId_FK == WHSToTransfer.Id)
                    return Json(5);


                if (LotItemOriginal.Consolidated == true)
                    return Json(50);


                var LotItemsOriginals = _Warehouse_LotItemRepository.FindBy(
                                 a => listLots.Contains(a.Id) &&
                                 a.Warehouse_Lot.WarehouseItem.Warehouse.Cat_CompanyId_FK == CurrentCompanyId &&
                                 a.Finished == false &&
                                 a.Warehouse_Lot.WarehouseItem.WHS_WarehouseId_FK == LotItemOriginal.Warehouse_Lot.WarehouseItem.WHS_WarehouseId_FK
                                 ).Include(a => a.Warehouse_Lot.WarehouseItem.Article);

                if (LotItemsOriginals == null)
                    return Json(0);

                decimal totalInventario = LotItemsOriginals.Sum(a => a.CurrentQuantity);

                if (Quantity > totalInventario)
                    return Json(2);


                #endregion

                using (TransactionScope scope = new TransactionScope())
                {

                    decimal Movement = Quantity;
                    decimal RemainingMovement = 0;
                    bool finishedInventoryAdjustment = false;

                    foreach (var LotAdjust in LotItemsOriginals)
                    {
                        if (finishedInventoryAdjustment)
                            break;


                        bool Indirect = LotAdjust.Warehouse_Lot.WarehouseItem.Article.ArticleTypeProduct.Any(a => a.Sys_TypeProductId_FK == 5);
                        var LotItemParent = Utilities.GetLotItemParent(LotAdjust);
                        int ArticleId = LotAdjust.Warehouse_Lot.WarehouseItem.Cat_ArticleId_FK;

                        #region Definiendo los restantes a los lotes
                        decimal CurrentMovement = 0;
                        int Folio = _AdjustRepository.NextFolio(_CompanyRepository, CurrentCompanyId);
                        decimal AverageCost = LotAdjust.Warehouse_Lot.WarehouseItem.Article.AverageCost;


                        if (RemainingMovement > 0)
                        {
                            Movement = RemainingMovement;
                            RemainingMovement = 0;
                        }

                        decimal RestanteTentativo = (Movement - LotAdjust.CurrentQuantity);

                        if (RestanteTentativo <= 0)
                        {

                            CurrentMovement = Movement;
                            RemainingMovement = 0;
                            finishedInventoryAdjustment = true;
                        }
                        else
                        {
                            CurrentMovement = Movement - RestanteTentativo;
                            RemainingMovement = RestanteTentativo;

                        }
                        // NewCurrentQuantity = LotAdjust.CurrentQuantity - CurrentMovement;

                        #endregion

                        #region Warehouse To Transfer

                        #region WarehouseItem To Transfer
                        var WarehouseItemToTransfer = WHSToTransfer.WarehouseItem.FirstOrDefault(a => a.Cat_ArticleId_FK == ArticleId);
                        if (WarehouseItemToTransfer == null)
                        {
                            WarehouseItemToTransfer = new WarehouseItem();
                            WarehouseItemToTransfer.AddWarehouseItem(WHSToTransfer.Id, ArticleId, CurrentMovement, CurrentUserId);
                            _WarehouseItemRepository.Add(WarehouseItemToTransfer);
                        }
                        else
                        {
                            decimal NewQuantity = WarehouseItemToTransfer.Quantity + CurrentMovement;
                            WarehouseItemToTransfer.ChangeQuantityWarehouseItem(NewQuantity, CurrentUserId);
                        }

                        _unitOfWork.Commit();
                        #endregion

                        #region Warehouse_Lot To Transfer
                        int FolioLotItem = _Warehouse_LotItemRepository.NextFolioChildren();

                        Warehouse_Lot NewWarehouseLot = new Warehouse_Lot();
                        if (!LotAdjust.Warehouse_Lot.WarehouseItem.Article.Lot && !LotAdjust.Warehouse_Lot.WarehouseItem.Article.Serialized)
                        {
                            #region Only Inventory

                            if (WarehouseItemToTransfer.Warehouse_Lot != null && WarehouseItemToTransfer.Warehouse_Lot.Count > 0)
                            {
                                NewWarehouseLot = WarehouseItemToTransfer.Warehouse_Lot.FirstOrDefault();
                                if (NewWarehouseLot != null && NewWarehouseLot.Warehouse_LotItem != null)
                                {
                                    var NewLotItem = NewWarehouseLot.Warehouse_LotItem.FirstOrDefault();
                                    NewLotItem.Warehouse_Lot.UnitCost = NewWarehouseLot.UnitCost;
                                    NewLotItem.Quantity += CurrentMovement;
                                    NewLotItem.CurrentQuantity += CurrentMovement;
                                }
                                if (UbicationZ != null)
                                {
                                    NewWarehouseLot.Warehouse_LotItem.FirstOrDefault().Warehouse_UbicationId_FK = UbicationZ;
                                }
                            }
                            else
                            {
                                NewWarehouseLot = new Warehouse_Lot();
                                NewWarehouseLot.AddWarehouseLot(LotAdjust, WarehouseItemToTransfer.Id, LotAdjust.Warehouse_Lot.Lot, FolioLotItem, LotAdjust.Id, CurrentMovement, NewShelf, CurrentUserId);
                                if (UbicationZ != null)
                                {
                                    NewWarehouseLot.Warehouse_LotItem.FirstOrDefault().Warehouse_UbicationId_FK = UbicationZ;
                                }
                                _Warehouse_LotRepository.Add(NewWarehouseLot);
                            }

                            #endregion
                        }
                        else
                        {
                            #region Lot and Lot-Serial

                            var ExistsLotItem = _Warehouse_LotItemRepository
                                .FindBy(a =>
                                    a.Warehouse_Lot.WarehouseItem.Cat_ArticleId_FK == ArticleId
                                    && a.Warehouse_Lot.WarehouseItem.WHS_WarehouseId_FK == WHSToTransfer.Id
                                    && a.Warehouse_UbicationId_FK == UbicationZ
                                    && (
                                        a.Warehouse_LotItem_Parent.Folio == LotAdjust.Folio
                                        || a.Folio == LotAdjust.Folio
                                    )
                                )
                                .FirstOrDefault();

                            if (ExistsLotItem != null)
                            {
                                ExistsLotItem.CurrentQuantity += CurrentMovement;
                                ExistsLotItem.Quantity = LotAdjust.Quantity;
                                ExistsLotItem.Modified_User = CurrentUserId;
                                ExistsLotItem.Modified_Date = DateTime.Now;
                                ExistsLotItem.Finished = false;
                                NewWarehouseLot = ExistsLotItem.Warehouse_Lot;
                                if (UbicationZ != null)
                                {
                                    ExistsLotItem.Warehouse_UbicationId_FK = UbicationZ;
                                }
                            }
                            else
                            {
                                NewWarehouseLot = new Warehouse_Lot();
                                NewWarehouseLot.AddWarehouseLot(LotItemParent, WarehouseItemToTransfer.Id, LotAdjust.Warehouse_Lot.Lot, FolioLotItem, LotAdjust.Id, CurrentMovement, NewShelf, CurrentUserId);
                                NewWarehouseLot.Warehouse_LotItem.FirstOrDefault().ExpireDate = LotAdjust.ExpireDate;
                                if (UbicationZ != null)
                                {
                                    NewWarehouseLot.Warehouse_LotItem.FirstOrDefault().Warehouse_UbicationId_FK = UbicationZ;
                                }
                                _Warehouse_LotRepository.Add(NewWarehouseLot);
                            }

                            #endregion
                        }

                        _unitOfWork.Commit();


                        #endregion

                        #endregion

                        #region WarehouseItem Original

                        decimal WarehouseItemNewQuantity = LotAdjust.Warehouse_Lot.WarehouseItem.Quantity - CurrentMovement;///------
                        decimal WarehouseItemCurrentQuantity = LotAdjust.Warehouse_Lot.WarehouseItem.Quantity;

                        LotAdjust.Warehouse_Lot.WarehouseItem.ChangeQuantityWarehouseItem(WarehouseItemNewQuantity, CurrentUserId);
                        _WarehouseItemRepository.Edit(LotAdjust.Warehouse_Lot.WarehouseItem);

                        decimal CurrentQuantity = LotAdjust.CurrentQuantity;
                        if (LotAdjust.Warehouse_Ubication != null)
                        {
                            LotAdjust.Warehouse_Ubication.In_use = false;
                            LotAdjust.Warehouse_Ubication.Modified_Date = DateTime.Now;
                            LotAdjust.Warehouse_Ubication.Modified_User = CurrentUserId;
                        }

                        LotAdjust.UpdateWarehouseLotItemValue(CurrentQuantity - CurrentMovement, CurrentUserId);

                        _unitOfWork.Commit();

                        #endregion

                        #region Transfer

                        int FolioTransfer = _TransferRepository.NextFolio(_CompanyRepository, CurrentCompanyId);
                        Transfer NewTransfer = new Transfer();
                        NewTransfer.AddTransfer
                            (
                                FolioTransfer
                                , LotAdjust.Id
                                , NewWarehouseLot.Warehouse_LotItem.FirstOrDefault().Id
                                , CurrentMovement
                                , CurrentCompanyId, CurrentUserId
                            );

                        _TransferRepository.Add(NewTransfer);

                        _unitOfWork.Commit();

                        #endregion

                        #region Historical 

                        //decimal AverageCost = LotItemOriginal.Warehouse_Lot.WarehouseItem.Article.AverageCost;

                        Warehouse_Historical StartHistorical = new Warehouse_Historical();
                        StartHistorical.AddWarehouseHistorical(LotAdjust, 5, NewTransfer.Id, CurrentQuantity, CurrentMovement, false, CurrentUserId, NewTransfer.Folio, WarehouseItemCurrentQuantity, AverageCost, AverageCost);
                        StartHistorical.ExtraInfo = Comments;
                        _Warehouse_HistoricalRepository.Add(StartHistorical);

                        Warehouse_Historical EndHistorical = new Warehouse_Historical();
                        EndHistorical.AddWarehouseHistorical(NewWarehouseLot.Warehouse_LotItem.FirstOrDefault(), 5, NewTransfer.Id, 0, CurrentMovement, true, CurrentUserId, NewTransfer.Folio, WarehouseItemToTransfer.Quantity - CurrentMovement, AverageCost, AverageCost);
                        EndHistorical.ExtraInfo = Comments;
                        if (UbicationZ != null)
                        {
                            var ub = _Warehouse_UbicationRepository.GetSingle(s => s.Id == UbicationZ);
                            EndHistorical.Ubication = ub.Ubication_X + ub.Ubication_Y + ub.Ubication_Z;
                        }
                        _Warehouse_HistoricalRepository.Add(EndHistorical);

                        #endregion

                        #region Policy

                        if (!Indirect)
                        {
                            int ERPOperation = 310;
                            _IPolicyService.CreatePolicy(ERPOperation, NewTransfer.Id, CurrentCompanyId);
                        }

                        #endregion

                        #region Logistic
                        if (WHSToTransfer.Logistic != null)
                        {

                            if (!WHSToTransfer.Logistic.Value)
                            {
                                if (LotItemParent.ReceptionItem.Count() != 0)
                                {
                                    if (LotItemParent.ReceptionItem.FirstOrDefault().Reception.PurchaseOrder != null)
                                    {
                                        int purchaseid = LotItemParent.ReceptionItem.FirstOrDefault().Reception.PO_PurchaseOrderId_FK;
                                        if (_LogisticRepository.GetAll().Any(a => a.PurchaseOrder.Id == purchaseid))
                                        {
                                            Model.Logistic result_logistic = _LogisticRepository.GetSingle(a => a.PurchaseOrder.Id == purchaseid);
                                            result_logistic.Sys_StatusId_FK = 1;
                                            result_logistic.Modified_Date = DateTime.Now;
                                            result_logistic.Modified_User = CurrentUserId;
                                            _LogisticRepository.Edit(result_logistic);
                                        }
                                    }
                                }
                            }
                            else
                            {
                                if (LotItemParent.ReceptionItem.Count() != 0)
                                {
                                    if (LotItemParent.ReceptionItem.FirstOrDefault().Reception.PurchaseOrder != null)
                                    {
                                        int purchaseid = LotItemParent.ReceptionItem.FirstOrDefault().Reception.PO_PurchaseOrderId_FK;
                                        if (_LogisticRepository.GetAll().Any(a => a.PurchaseOrder.Id == purchaseid))
                                        {
                                            Model.Logistic result_logistic = _LogisticRepository.GetSingle(a => a.PurchaseOrder.Id == purchaseid);
                                            result_logistic.Sys_StatusId_FK = 4;
                                            result_logistic.Modified_Date = DateTime.Now;
                                            result_logistic.Modified_User = CurrentUserId;
                                            _LogisticRepository.Edit(result_logistic);
                                        }
                                    }
                                }
                            }
                        }
                        else
                        {
                            if (LotItemParent.ReceptionItem.Count() != 0)
                            {
                                if (LotItemParent.ReceptionItem.FirstOrDefault().Reception.PurchaseOrder != null)
                                {
                                    int purchaseid2 = LotItemParent.ReceptionItem.FirstOrDefault().Reception.PO_PurchaseOrderId_FK;
                                    if (_LogisticRepository.GetAll().Any(a => a.PurchaseOrder.Id == purchaseid2))
                                    {
                                        Model.Logistic result_logistic = _LogisticRepository.GetSingle(a => a.PurchaseOrder.Id == purchaseid2);
                                        result_logistic.Sys_StatusId_FK = 1;
                                        result_logistic.Modified_Date = DateTime.Now;
                                        result_logistic.Modified_User = CurrentUserId;
                                        _LogisticRepository.Edit(result_logistic);
                                    }
                                }
                            }
                        }
                        #endregion

                        #region ubication
                        if (UbicationZ != null)
                        {
                            var WU = _Warehouse_UbicationRepository.GetSingle(s => s.Id == UbicationZ);
                            WU.In_use = true;
                            WU.Modified_Date = DateTime.Now;
                            WU.Modified_User = CurrentUserId;
                            _Warehouse_UbicationRepository.Edit(WU);
                        }
                        #endregion
                        _unitOfWork.Commit();
                    }

                    scope.Complete();
                }

                return Json(1);
            }
            catch (Exception e) { return Json(0); }
        }

        [HttpPost]
        public ActionResult NewAdjust(int LotItem, bool National, decimal ToDiscount, decimal NewQuantity, string Json_LotItems)
        {
            try
            {
                var _LotItem = _Warehouse_LotItemRepository.GetSingle(a => a.Id == LotItem, a => a.Warehouse_Lot.WarehouseItem.Article);


                var List_lots_parse = JsonConvert.DeserializeObject(Json_LotItems);
                IList objectList = List_lots_parse as IList;
                List<int> listLots = new List<int>();


                if (_LotItem == null)
                    return Json(0);

                for (int i = 0; i < objectList.Count; i++)
                    listLots.Add(int.Parse(objectList[i].ToString()));

                var lotItems = _Warehouse_LotItemRepository.FindBy(
                                 a => listLots.Contains(a.Id) &&
                                 a.Warehouse_Lot.WarehouseItem.Warehouse.Cat_CompanyId_FK == CurrentCompanyId &&
                                 a.Finished == false &&
                                 a.Warehouse_Lot.WarehouseItem.WHS_WarehouseId_FK == _LotItem.Warehouse_Lot.WarehouseItem.WHS_WarehouseId_FK
                                 ).Include(a => a.Warehouse_Lot.WarehouseItem.Article);

                if (lotItems == null)
                    return Json(0);




                //if (_LotItem.Warehouse_Lot.WarehouseItem.Warehouse.Cat_CompanyId_FK != CurrentCompanyId)
                //    return Json(0);
                if (NewQuantity < 0)
                    return Json(5);

                if (lotItems.FirstOrDefault().Warehouse_Lot.WarehouseItem.Quantity == NewQuantity)
                    return Json(2);

                //if (_LotItem.CurrentQuantity <= 0)
                //if (_LotItem.Warehouse_Lot.WarehouseItem.Quantity <= 0)
                //    return Json(3);

                if (_LotItem.Warehouse_Lot.WarehouseItem.Warehouse.DoingInventory)
                    return Json(4);




                bool Sum = ToDiscount < 0 ? false : true;
                decimal Movement = Sum ? ToDiscount : ToDiscount * -1;
                decimal RemainingMovement = 0;

                using (TransactionScope scope = new TransactionScope())
                {
                    foreach (var LotAdjust in lotItems)
                    {

                        decimal CurrentMovement = 0, NewCurrentQuantity = 0; ;
                        int Folio = _AdjustRepository.NextFolio(_CompanyRepository, CurrentCompanyId);
                        decimal AverageCost = LotAdjust.Warehouse_Lot.WarehouseItem.Article.AverageCost;

                        if (!Sum)
                        {
                            if (RemainingMovement > 0)
                            {
                                Movement = RemainingMovement;
                                RemainingMovement = 0;
                            }

                            decimal RestanteTentativo = (Movement - LotAdjust.CurrentQuantity);
                            if (RestanteTentativo <= 0)
                            {

                                CurrentMovement = Movement;
                                RemainingMovement = 0;
                            }
                            else
                            {
                                CurrentMovement = Movement - RestanteTentativo;
                                RemainingMovement = RestanteTentativo;

                            }

                            NewCurrentQuantity = LotAdjust.CurrentQuantity - CurrentMovement;

                        }
                        else
                        {
                            CurrentMovement = Movement;
                            NewCurrentQuantity = LotAdjust.CurrentQuantity + CurrentMovement;
                            RemainingMovement = 0;
                        }
                        //NewCurrentQuantity, verificarlo con taña



                        Adjust NewAdjust = new Adjust();
                        NewAdjust.AddAdjust(Folio, LotAdjust, National, AverageCost, NewCurrentQuantity, CurrentCompanyId, CurrentUserId);
                        _AdjustRepository.Add(NewAdjust);

                        _unitOfWork.Commit();

                        #region Warehouse_Historical




                        Warehouse_Historical NewHistorical = new Warehouse_Historical();
                        NewHistorical.AddWarehouseHistorical(LotAdjust, 4, NewAdjust.Id, LotAdjust.CurrentQuantity, CurrentMovement, Sum, CurrentUserId, NewAdjust.Folio, LotAdjust.Warehouse_Lot.WarehouseItem.Quantity, AverageCost, AverageCost);
                        _Warehouse_HistoricalRepository.Add(NewHistorical);

                        #endregion

                        #region Update LotItem and WarehouseItem

                        var WarehouseItem = LotAdjust.Warehouse_Lot.WarehouseItem;
                        if (Sum)
                            WarehouseItem.ChangeQuantityWarehouseItem(WarehouseItem.Quantity + CurrentMovement, CurrentUserId);
                        else
                            WarehouseItem.ChangeQuantityWarehouseItem(WarehouseItem.Quantity - CurrentMovement, CurrentUserId);


                        LotAdjust.UpdateWarehouseLotItemValue(NewCurrentQuantity, CurrentUserId);

                        _unitOfWork.Commit();

                        #endregion

                        #region Policy

                        bool Indirect = LotAdjust.Warehouse_Lot.WarehouseItem.Article.ArticleTypeProduct.Any(a => a.Sys_TypeProductId_FK == 5);
                        if (!Indirect)
                        {
                            int ERPOperation = 320;
                            _IPolicyService.CreatePolicy(ERPOperation, NewAdjust.Id, CurrentCompanyId);
                        }
                        #endregion

                        _unitOfWork.Commit();



                        if (Sum || RemainingMovement == 0)
                            break;
                    }
                    scope.Complete();
                }

                #region como se ajusta actualmente(tiene bug)
                //decimal AverageCost = _LotItem.Warehouse_Lot.WarehouseItem.Article.AverageCost;

                //using (TransactionScope scope = new TransactionScope())
                //{
                //    Adjust NewAdjust = new Adjust();
                //    NewAdjust.AddAdjust(Folio, _LotItem, National, AverageCost, NewQuantity, CurrentCompanyId, CurrentUserId);
                //    _AdjustRepository.Add(NewAdjust);

                //    _unitOfWork.Commit();

                //    #region Warehouse_Historical

                //    bool Sum = ToDiscount < 0 ? false : true; ;
                //    decimal Movement = Sum ? ToDiscount : ToDiscount * -1;

                //    //if (NewQuantity > _LotItem.CurrentQuantity)
                //    //{
                //    //    Movement = NewQuantity - _LotItem.CurrentQuantity;
                //    //    Sum = true;
                //    //}   
                //    //else
                //    //{
                //    //    Movement = _LotItem.CurrentQuantity - NewQuantity;
                //    //    Sum = false;
                //    //}

                //    Warehouse_Historical NewHistorical = new Warehouse_Historical();
                //    NewHistorical.AddWarehouseHistorical(_LotItem, 4, NewAdjust.Id, _LotItem.CurrentQuantity, Movement, Sum, CurrentUserId, NewAdjust.Folio, _LotItem.Warehouse_Lot.WarehouseItem.Quantity, AverageCost, AverageCost);
                //    _Warehouse_HistoricalRepository.Add(NewHistorical);

                //    #endregion

                //    #region Update LotItem and WarehouseItem

                //    var WarehouseItem = _LotItem.Warehouse_Lot.WarehouseItem;
                //    if (Sum)
                //        WarehouseItem.ChangeQuantityWarehouseItem(WarehouseItem.Quantity + Movement, CurrentUserId);
                //    else
                //        WarehouseItem.ChangeQuantityWarehouseItem(WarehouseItem.Quantity - Movement, CurrentUserId);

                //   foreach(var item in listLots)
                //    {

                //    }
                //    _LotItem.UpdateWarehouseLotItemValue(NewQuantity, CurrentUserId);

                //    _unitOfWork.Commit();

                //    #endregion

                //    #region Policy

                //    bool Indirect = _LotItem.Warehouse_Lot.WarehouseItem.Article.ArticleTypeProduct.Any(a => a.Sys_TypeProductId_FK == 5);
                //    if (!Indirect)
                //    {
                //        int ERPOperation = 320;
                //        _IPolicyService.CreatePolicy(ERPOperation, NewAdjust.Id, CurrentCompanyId);
                //    }
                //    #endregion

                //    _unitOfWork.Commit();

                //    scope.Complete();
                //}
                #endregion

                return Json(1);
            }
            catch { return Json(0); }
        }

        public ActionResult NewAdjustWithoutPolicy(int LotItem, decimal New)
        {
            try
            {
                var _LotItem = _Warehouse_LotItemRepository.GetSingle(a => a.Id == LotItem, a => a.Warehouse_Lot.WarehouseItem.Article);
                if (_LotItem == null)
                    return Json(0);

                if (_LotItem.Warehouse_Lot.WarehouseItem.Warehouse.Cat_CompanyId_FK != CurrentCompanyId)
                    return Json(0);

                if (_LotItem.CurrentQuantity == New)
                    return Json(2);

                if (_LotItem.CurrentQuantity <= 0)
                    return Json(3);

                if (_LotItem.Warehouse_Lot.WarehouseItem.Warehouse.DoingInventory)
                    return Json(4);

                decimal AverageCost = _LotItem.Warehouse_Lot.WarehouseItem.Article.AverageCost;

                using (TransactionScope scope = new TransactionScope())
                {
                    #region Warehouse_Historical

                    bool Sum = false;
                    decimal Movement = 0;
                    if (New > _LotItem.CurrentQuantity)
                    {
                        Movement = New - _LotItem.CurrentQuantity;
                        Sum = true;
                    }
                    else
                    {
                        Movement = _LotItem.CurrentQuantity - New;
                        Sum = false;
                    }

                    Warehouse_Historical NewHistorical = new Warehouse_Historical();
                    NewHistorical.AddWarehouseHistorical(_LotItem, 12, 0, _LotItem.CurrentQuantity, Movement, Sum, CurrentUserId, 0, _LotItem.Warehouse_Lot.WarehouseItem.Quantity, AverageCost, AverageCost);
                    _Warehouse_HistoricalRepository.Add(NewHistorical);

                    #endregion

                    #region Update LotItem and WarehouseItem

                    var WarehouseItem = _LotItem.Warehouse_Lot.WarehouseItem;
                    if (Sum)
                        WarehouseItem.ChangeQuantityWarehouseItem(WarehouseItem.Quantity + Movement, CurrentUserId);
                    else
                        WarehouseItem.ChangeQuantityWarehouseItem(WarehouseItem.Quantity - Movement, CurrentUserId);

                    _LotItem.UpdateWarehouseLotItemValue(New, CurrentUserId);

                    _unitOfWork.Commit();

                    #endregion

                    scope.Complete();

                    return Json(1);
                }
            }
            catch { return Json(0); }
        }

        [HttpPost]
        public ActionResult NewConvert(int LotItem, decimal Quantity, decimal EqualsQuantity, int Article)
        {
            try
            {
                int PolicyId = 0;
                bool Indirect = false;

                using (TransactionScope scope = new TransactionScope())
                {
                    var _Article = _ArticleRepository.GetSingle(a => a.Id == Article);
                    if (_Article == null)
                        return Json(0);

                    var _LotItem = _Warehouse_LotItemRepository.GetSingle(a => a.Id == LotItem, a => a.Warehouse_Lot.WarehouseItem.Article);
                    if (_LotItem == null)
                        return Json(0);

                    if (_LotItem.Warehouse_Lot.WarehouseItem.Warehouse.Cat_CompanyId_FK != CurrentCompanyId)
                        return Json(2);

                    if (_LotItem.CurrentQuantity < Quantity)
                        return Json(3);

                    if (EqualsQuantity == 0)
                        return Json(4);

                    if (_Article.Serialized)
                        EqualsQuantity = Math.Round(EqualsQuantity);

                    if (_LotItem.Consolidated == true)
                        return Json(50);

                    if (_LotItem.Warehouse_Lot.WarehouseItem.Warehouse.DoingInventory)
                        return Json(4);



                    Indirect = _LotItem.Warehouse_Lot.WarehouseItem.Article.ArticleTypeProduct.Any(a => a.Sys_TypeProductId_FK == 5);

                    int FolioConvert = _ConvertMPRepository.NextFolio(_CompanyRepository, CurrentCompanyId);
                    int ConvertId = 0;

                    #region New Article

                    #region New WarehouseItem
                    var NewWarehouseItem = _WarehouseItemRepository
                        .GetSingle(s =>
                            s.Cat_ArticleId_FK == _Article.Id
                            && s.WHS_WarehouseId_FK == _LotItem.Warehouse_Lot.WarehouseItem.WHS_WarehouseId_FK
                        );

                    if (NewWarehouseItem == null)
                    {
                        NewWarehouseItem = new WarehouseItem();
                        NewWarehouseItem.AddWarehouseItem(_LotItem.Warehouse_Lot.WarehouseItem.WHS_WarehouseId_FK, _Article.Id, EqualsQuantity, CurrentUserId);
                        _WarehouseItemRepository.Add(NewWarehouseItem);
                    }
                    else
                    {
                        decimal NewQuantity = NewWarehouseItem.Quantity + EqualsQuantity;
                        NewWarehouseItem.ChangeQuantityWarehouseItem(NewQuantity, CurrentUserId);
                    }

                    _unitOfWork.Commit();
                    #endregion

                    #region Lot and LotItem
                    decimal NewUnitCost = (_LotItem.Warehouse_Lot.UnitCost * Quantity) / EqualsQuantity;
                    int Folio = _Warehouse_LotItemRepository.NextFolio();


                    if (!_Article.Lot && !_Article.Serialized)
                    {
                        Warehouse_LotItem NewLotItem = new Warehouse_LotItem();

                        #region Only Inventory

                        if (NewWarehouseItem.Warehouse_Lot != null && NewWarehouseItem.Warehouse_Lot.Count > 0)
                        {
                            #region Exists Lot
                            var NewWarehouseLot = NewWarehouseItem.Warehouse_Lot.FirstOrDefault();
                            if (NewWarehouseLot != null && NewWarehouseLot.Warehouse_LotItem != null)
                            {

                                NewLotItem = NewWarehouseLot.Warehouse_LotItem.FirstOrDefault();
                                NewLotItem.Warehouse_Lot.UnitCost = NewUnitCost;
                                NewLotItem.Quantity += EqualsQuantity;
                                NewLotItem.CurrentQuantity += EqualsQuantity;
                            }
                            #endregion
                        }
                        else
                        {
                            #region No Exists Lot

                            Warehouse_Lot NewLot = new Warehouse_Lot
                            {
                                WHS_WarehouseItemId_FK = NewWarehouseItem.Id,
                                Lot = _Article.Lot == true ? _LotItem.Warehouse_Lot.Lot : 0,
                                IntegratedCost = true,
                                TemporaryImport = false,
                                UnitCost = NewUnitCost,
                                Created_User = CurrentUserId,
                                Created_Date = DateTime.Now
                            };
                            _Warehouse_LotRepository.Add(NewLot);

                            NewLotItem = new Warehouse_LotItem
                            {
                                Folio = Folio,
                                WHS_WarehouseLotItem_ParentId_FK = _LotItem.Id,
                                Quantity = EqualsQuantity,
                                CurrentQuantity = EqualsQuantity,
                                Shelf = _LotItem.Shelf,
                                Finished = false,
                                Serial = "",
                                ExpireDate = _LotItem.ExpireDate,
                                Created_User = CurrentUserId,
                                Created_Date = DateTime.Now
                            };
                            NewLot.Warehouse_LotItem.Add(NewLotItem);

                            _unitOfWork.Commit();
                            #endregion
                        }

                        #region Convert
                        ConvertMP NewConvert = new ConvertMP();
                        NewConvert.AddConvert(FolioConvert, _LotItem.Id, NewLotItem.Id, Quantity, CurrentCompanyId, CurrentUserId);

                        _ConvertMPRepository.Add(NewConvert);

                        _unitOfWork.Commit();

                        ConvertId = NewConvert.Id;
                        PolicyId = NewConvert.Id;

                        #endregion

                        #region AverageCost
                        decimal AllCurrentQuantity = _Warehouse_LotItemRepository
                                .FindBy(a =>
                                    a.Warehouse_Lot.WarehouseItem.Cat_ArticleId_FK == _Article.Id
                                    && a.Warehouse_Lot.WarehouseItem.Warehouse.Cat_CompanyId_FK == CurrentCompanyId
                                    && a.Warehouse_Lot.IntegratedCost == true
                                )
                                .Select(a => a.CurrentQuantity)
                                .DefaultIfEmpty(0)
                                .Sum();

                        decimal Reserved = _Warehouse_ReservedRepository
                            .FindBy(a =>
                                a.Warehouse_LotItem.Warehouse_Lot.WarehouseItem.Cat_ArticleId_FK == _Article.Id
                                && a.Warehouse_LotItem.Warehouse_Lot.WarehouseItem.Warehouse.Cat_CompanyId_FK == CurrentCompanyId
                                && a.Warehouse_LotItem.Warehouse_Lot.IntegratedCost == true
                            )
                            .Select(a => a.Quantity)
                            .DefaultIfEmpty(0)
                            .Sum();

                        decimal RealAllCurrentQuantity = AllCurrentQuantity + Reserved - EqualsQuantity;
                        decimal NewCurrentAverageCost = _Article.AverageCost;
                        decimal NewCurrentCalAverageCost = _Article.AverageCost * RealAllCurrentQuantity;

                        var AverageCost = NewUnitCost * EqualsQuantity;
                        decimal NewAverageCost = (AverageCost + NewCurrentCalAverageCost) / (RealAllCurrentQuantity + EqualsQuantity);

                        _Article.AverageCost = NewAverageCost;

                        #endregion

                        #region Historical

                        decimal NewCurrentWarehouseItem = NewWarehouseItem.Quantity - EqualsQuantity;

                        Warehouse_Historical NewLotHistorical = new Warehouse_Historical();
                        NewLotHistorical.AddWarehouseHistorical(NewLotItem, 9, NewConvert.Id, NewCurrentWarehouseItem, EqualsQuantity, true, CurrentUserId, NewConvert.Folio, NewCurrentWarehouseItem, NewCurrentAverageCost, NewAverageCost);
                        _Warehouse_HistoricalRepository.Add(NewLotHistorical);
                        #endregion

                        _unitOfWork.Commit();

                        #endregion
                    }
                    else
                    {
                        #region Lot or Lot-Serialized

                        #region Lot
                        Warehouse_Lot NewLot = new Warehouse_Lot
                        {
                            WHS_WarehouseItemId_FK = NewWarehouseItem.Id,
                            Lot = _Article.Lot == true ? _LotItem.Warehouse_Lot.Lot : 0,
                            IntegratedCost = true,
                            TemporaryImport = false,
                            UnitCost = NewUnitCost,
                            Created_User = CurrentUserId,
                            Created_Date = DateTime.Now
                        };
                        _Warehouse_LotRepository.Add(NewLot);

                        #endregion

                        if (_Article.Serialized)
                        {
                            #region Serialized

                            decimal n = 0;
                            decimal i = EqualsQuantity;

                            while (n < EqualsQuantity)
                            {
                                Warehouse_LotItem NewLotItem = new Warehouse_LotItem
                                {
                                    Folio = Folio,
                                    WHS_WarehouseLotItem_ParentId_FK = _LotItem.Id,
                                    Quantity = 1,
                                    CurrentQuantity = 1,
                                    Shelf = _LotItem.Shelf,
                                    Finished = false,
                                    Serial = "",
                                    ExpireDate = _LotItem.ExpireDate,
                                    Created_User = CurrentUserId,
                                    Created_Date = DateTime.Now
                                };
                                NewLot.Warehouse_LotItem.Add(NewLotItem);

                                _unitOfWork.Commit();

                                #region Convert
                                ConvertMP NewConvert = new ConvertMP();
                                NewConvert.AddConvert(FolioConvert, _LotItem.Id, NewLotItem.Id, Quantity, CurrentCompanyId, CurrentUserId);

                                _ConvertMPRepository.Add(NewConvert);

                                _unitOfWork.Commit();

                                ConvertId = NewConvert.Id;
                                PolicyId = NewConvert.Id;

                                #endregion

                                #region AverageCost
                                decimal AllCurrentQuantity = _Warehouse_LotItemRepository
                                        .FindBy(a =>
                                            a.Warehouse_Lot.WarehouseItem.Cat_ArticleId_FK == _Article.Id
                                            && a.Warehouse_Lot.WarehouseItem.Warehouse.Cat_CompanyId_FK == CurrentCompanyId
                                            && a.Warehouse_Lot.IntegratedCost == true
                                        )
                                        .Select(a => a.CurrentQuantity)
                                        .DefaultIfEmpty(0)
                                        .Sum();

                                decimal Reserved = _Warehouse_ReservedRepository
                                    .FindBy(a =>
                                        a.Warehouse_LotItem.Warehouse_Lot.WarehouseItem.Cat_ArticleId_FK == _Article.Id
                                        && a.Warehouse_LotItem.Warehouse_Lot.WarehouseItem.Warehouse.Cat_CompanyId_FK == CurrentCompanyId
                                        && a.Warehouse_LotItem.Warehouse_Lot.IntegratedCost == true
                                    )
                                    .Select(a => a.Quantity)
                                    .DefaultIfEmpty(0)
                                    .Sum();

                                decimal RealAllCurrentQuantity = AllCurrentQuantity + Reserved - 1;
                                decimal NewCurrentAverageCost = _Article.AverageCost;
                                decimal NewCurrentCalAverageCost = _Article.AverageCost * RealAllCurrentQuantity;

                                var AverageCost = NewUnitCost * 1;
                                decimal NewAverageCost = (AverageCost + NewCurrentCalAverageCost) / (RealAllCurrentQuantity + 1);

                                _Article.AverageCost = NewAverageCost;

                                #endregion

                                #region Historical
                                Warehouse_Historical NewLotHistorical = new Warehouse_Historical();
                                NewLotHistorical.AddWarehouseHistorical(NewLotItem, 9, NewConvert.Id, 0, 1, true, CurrentUserId, NewConvert.Folio, NewWarehouseItem.Quantity - i, NewCurrentAverageCost, NewAverageCost);
                                _Warehouse_HistoricalRepository.Add(NewLotHistorical);
                                #endregion

                                _unitOfWork.Commit();

                                Folio++;
                                i -= 1;
                                n++;
                            }

                            #endregion
                        }
                        else
                        {
                            #region Only Lot

                            Warehouse_LotItem NewLotItem = new Warehouse_LotItem
                            {
                                Folio = Folio,
                                WHS_WarehouseLotItem_ParentId_FK = _LotItem.Id,
                                Quantity = EqualsQuantity,
                                CurrentQuantity = EqualsQuantity,
                                Shelf = _LotItem.Shelf,
                                Finished = false,
                                Serial = "",
                                ExpireDate = _LotItem.ExpireDate,
                                Created_User = CurrentUserId,
                                Created_Date = DateTime.Now
                            };
                            NewLot.Warehouse_LotItem.Add(NewLotItem);

                            #region Convert
                            ConvertMP NewConvert = new ConvertMP();
                            NewConvert.AddConvert(FolioConvert, _LotItem.Id, NewLotItem.Id, Quantity, CurrentCompanyId, CurrentUserId);

                            _ConvertMPRepository.Add(NewConvert);

                            _unitOfWork.Commit();

                            ConvertId = NewConvert.Id;
                            PolicyId = NewConvert.Id;

                            #endregion

                            #region AverageCost
                            decimal AllCurrentQuantity = _Warehouse_LotItemRepository
                                    .FindBy(a =>
                                        a.Warehouse_Lot.WarehouseItem.Cat_ArticleId_FK == _Article.Id
                                        && a.Warehouse_Lot.WarehouseItem.Warehouse.Cat_CompanyId_FK == CurrentCompanyId
                                        && a.Warehouse_Lot.IntegratedCost == true
                                    )
                                    .Select(a => a.CurrentQuantity)
                                    .DefaultIfEmpty(0)
                                    .Sum();

                            decimal Reserved = _Warehouse_ReservedRepository
                                .FindBy(a =>
                                    a.Warehouse_LotItem.Warehouse_Lot.WarehouseItem.Cat_ArticleId_FK == _Article.Id
                                    && a.Warehouse_LotItem.Warehouse_Lot.WarehouseItem.Warehouse.Cat_CompanyId_FK == CurrentCompanyId
                                    && a.Warehouse_LotItem.Warehouse_Lot.IntegratedCost == true
                                )
                                .Select(a => a.Quantity)
                                .DefaultIfEmpty(0)
                                .Sum();

                            decimal RealAllCurrentQuantity = AllCurrentQuantity + Reserved - EqualsQuantity;
                            decimal NewCurrentAverageCost = _Article.AverageCost;
                            decimal NewCurrentCalAverageCost = _Article.AverageCost * RealAllCurrentQuantity;

                            var AverageCost = NewUnitCost * EqualsQuantity;
                            decimal NewAverageCost = (AverageCost + NewCurrentCalAverageCost) / (RealAllCurrentQuantity + EqualsQuantity);

                            _Article.AverageCost = NewAverageCost;

                            #endregion

                            #region Historical
                            Warehouse_Historical NewLotHistorical = new Warehouse_Historical();
                            NewLotHistorical.AddWarehouseHistorical(NewLotItem, 9, NewConvert.Id, 0, EqualsQuantity, true, CurrentUserId, NewConvert.Folio, NewWarehouseItem.Quantity - EqualsQuantity, NewCurrentAverageCost, NewAverageCost);
                            _Warehouse_HistoricalRepository.Add(NewLotHistorical);
                            #endregion

                            _unitOfWork.Commit();

                            #endregion
                        }

                        #endregion
                    }

                    #endregion

                    #endregion

                    #region Original Article

                    _LotItem.UpdateWarehouseLotItemValue(_LotItem.CurrentQuantity - Quantity, CurrentUserId);
                    _LotItem.Warehouse_Lot.WarehouseItem.ChangeQuantityWarehouseItem(_LotItem.Warehouse_Lot.WarehouseItem.Quantity - Quantity, CurrentUserId);
                    _Warehouse_LotItemRepository.Edit(_LotItem);

                    _unitOfWork.Commit();

                    #region Historical

                    decimal OriginalAverageCost = _LotItem.Warehouse_Lot.WarehouseItem.Article.AverageCost;

                    Warehouse_Historical OriginalHistorical = new Warehouse_Historical();
                    OriginalHistorical.AddWarehouseHistorical(_LotItem, 9, ConvertId, _LotItem.CurrentQuantity + Quantity, Quantity, false, CurrentUserId, FolioConvert, _LotItem.Warehouse_Lot.WarehouseItem.Quantity + Quantity, OriginalAverageCost, OriginalAverageCost);
                    _Warehouse_HistoricalRepository.Add(OriginalHistorical);

                    _unitOfWork.Commit();
                    #endregion

                    #endregion

                    #region Policy

                    if (!Indirect)
                    {
                        int ERPOperation = 410;
                        _IPolicyService.CreatePolicy(ERPOperation, PolicyId, CurrentCompanyId);
                    }

                    #endregion

                    scope.Complete();
                }

                return Json(1);
            }
            catch { return Json(0); }
        }

        public ActionResult SaveRelocate(int LotItem, string NewShelf, int? UbicationZ, decimal? RelocateUbication)
        {
            try
            {
                var _LotItem = _Warehouse_LotItemRepository.GetSingle(a => a.Id == LotItem);
                if (_LotItem == null || _LotItem.Finished)
                    return Json(0);

                _LotItem.ChangeShelfLotItem(NewShelf, CurrentUserId);


                if (UbicationZ != null)
                {
                    if (RelocateUbication == _LotItem.CurrentQuantity)
                    {
                        if (_LotItem.Warehouse_UbicationId_FK != null)
                        {
                            var WUA = _Warehouse_UbicationRepository.GetSingle(s => s.Id == _LotItem.Warehouse_UbicationId_FK);
                            WUA.In_use = false;
                            WUA.Modified_Date = DateTime.Now;
                            WUA.Modified_User = CurrentUserId;
                            _Warehouse_UbicationRepository.Edit(WUA);
                        }

                        _LotItem.Warehouse_UbicationId_FK = UbicationZ.Value;
                        var WU = _Warehouse_UbicationRepository.GetSingle(s => s.Id == UbicationZ);
                        WU.In_use = true;
                        WU.Modified_Date = DateTime.Now;
                        WU.Modified_User = CurrentUserId;
                        _Warehouse_UbicationRepository.Edit(WU);
                    }
                    else
                    {
                        return NewTransferRelocate(_LotItem.Id, _LotItem.Warehouse_Lot.WarehouseItem.Warehouse.Id, RelocateUbication.Value, "", "", UbicationZ);
                    }
                }

                _unitOfWork.Commit();

                return Json(1);
            }
            catch { return Json(0); }
        }

        [HttpPost]
        public ActionResult GetMaterialConvert(int LotItem)
        {
            List<SelectListItem> result = new List<SelectListItem>();

            try
            {
                var Locations = _Warehouse_LotItemRepository.FindBy(a => a.Id == LotItem)
                    .Select(s => s.Warehouse_Lot.WarehouseItem.Warehouse)
                    .SelectMany(s => s.WarehouseItem.Select(si => si.Article)).ToList();

                foreach (var item in Locations)
                {
                    result.Add(new SelectListItem
                    {
                        Text = string.Format("{0} | {1}", item.Code, item.Name)
                        ,
                        Value = item.Id.ToString()
                    });
                }
                return Json(result);
            }
            catch { return Json(result); }
        }

        [HttpPost]
        public ActionResult GetReserved(string LotItem)
        {
            try
            {
                ICollection<InventoryReservedVM> Result = new List<InventoryReservedVM>();
                var List_lots_parse = JsonConvert.DeserializeObject(LotItem);
                IList objectList = List_lots_parse as IList;
                List<int> listLots = new List<int>();
                for (int i = 0; i < objectList.Count; i++)
                    listLots.Add(int.Parse(objectList[i].ToString()));

                #region Document Warehouse

                var DWs = _DocumentWarehouseItemLotRepository
                    .FindBy(a => listLots.Contains(a.WHS_WarehouseLotItemId_FK)
                    //a.WHS_WarehouseLotItemId_FK == LotItem
                        && a.DocumentWarehouseItem.DocumentWarehouse.Pln_PlanningHeadId_FK != null
                        && a.DocumentWarehouseItem.DocumentWarehouse.PlanningHead.PlanningMachine.FirstOrDefault().Close == null
                    ).ToList();

                foreach (var item in DWs)
                    Result.Add(new InventoryReservedVM(item));

                #endregion

                #region Picking List

                var ComoanySystemAlteration = _CompanyRepository.GetSingle(a => a.Id == CurrentCompanyId).CompanySystemAlteration;
                bool InEnglish = ComoanySystemAlteration.DefaultLanguaje == ITNS.ERP.Model.System.enums.Languages.en_us;


                var PLs = _PickingListItemLotRepository
                    .FindBy(a =>
                    listLots.Contains(a.WHS_WarehouseLotItemId_FK)
                        //a.WHS_WarehouseLotItemId_FK == LotItem
                        && (a.PickingListItem.PickingList.SA_StatusId_FK == 100 || a.PickingListItem.PickingList.SA_StatusId_FK == 110)
                        && a.PickingListItem.PickingList.Invoiced != true
                    ).ToList();

                foreach (var item in PLs)
                    Result.Add(new InventoryReservedVM(item));

                #endregion


                #region MassTransfer

                var MT = _MassTransferItemRepository
                    .FindBy(a => listLots.Contains(a.WHS_Start_WarehouseLotItemId_FK)  
                            //a.WHS_WarehouseLotItemId_FK == LotItem
                        &&
                         (a.MassTransfer.Sys_MassTransferStatusId_FK != 6
                            && a.MassTransfer.Sys_MassTransferStatusId_FK != 2
                            && a.MassTransfer.Sys_MassTransferStatusId_FK != 4)  
                    ).ToList();

                foreach (var item in MT)
                    Result.Add(new InventoryReservedVM(item,true));

                #endregion


                #region TicketPOS

                var ReservedByPos = _SA_POSItemsLotRepository.FindBy(a => listLots.Contains(a.WHS_LotItemId_FK) &&
                                                                          (a.SA_POSItems.SA_POS.Status == Model.System.enums.Retail.POSStatus.Apartado ||
                                                                          a.SA_POSItems.SA_POS.Status == Model.System.enums.Retail.POSStatus.CapturandoProspecto ||
                                                                          a.SA_POSItems.SA_POS.Status == Model.System.enums.Retail.POSStatus.EsperandoPago ||
                                                                          a.SA_POSItems.SA_POS.Status == Model.System.enums.Retail.POSStatus.RecoleccionPendiente
                                                                          )
                                                                          )
                                                              .AsNoTracking()
                                                              .ToList();

                //var tPos = _SA_POSItemsLotRepository
                //    .FindBy(a=>listLots.Contains(a.WHS_LotItemId_FK ) &&
                //    a.SA_POSItems.SA_POS.Status== Model.System.enums.Retail.POSStatus.Apartado
                //    );

                foreach (var item in ReservedByPos)
                    Result.Add(new InventoryReservedVM(item,true));

                #endregion

                return PartialView("dtReserved", Result);
            }
            catch { return Json(0); }
        }

        [HttpPost]
        public ActionResult GetInfoLotItem(int LotItemFolio)
        {
            try
            {
                var LotItem = _Warehouse_LotItemRepository.GetSingle(a => a.Folio == LotItemFolio, a => a.Warehouse_Lot.WarehouseItem.Article);
                if (LotItem == null)
                    return Json(0);

                int Lot = LotItem.Warehouse_Lot.Lot;
                string Code = LotItem.Warehouse_Lot.WarehouseItem.Article.Code;
                string Name = LotItem.Warehouse_Lot.WarehouseItem.Article.Name;
                string Shelf = LotItem.Shelf;
                string Warehouse = string.Format("{0} | {1}"
                    , LotItem.Warehouse_Lot.WarehouseItem.Warehouse.Code
                    , LotItem.Warehouse_Lot.WarehouseItem.Warehouse.Name
                    );
                decimal CurrentQuantity = LotItem.CurrentQuantity;

                return Json(new { LotItem.Id, Lot, Code, Name, Shelf, Warehouse, CurrentQuantity });
            }
            catch { return Json(0); }
        }

        [HttpPost]
        public ActionResult GetStatusWarehouse(int Id)
        {
            try
            {
                var data = _WarehouseRepository.GetSingle(a => a.Id == Id);

                if (data == null)
                    return Json(0);

                return Json(data.DoingInventory);
            }
            catch (Exception)
            {

                return Json(0);
            }
        }

        [HttpPost]
        public ActionResult GetWarehouses(int Id)
        {
            try
            {
                var Warehouse = _WarehouseRepository
               .FindBy(a =>
                    a.Cat_CompanyId_FK == CurrentCompanyId
                   && a.Active == true
                   && a.DoingInventory != true
                   && a.Id != Id
               );

                if (Warehouse == null)
                    return Json(0);

                List<SelectListItem> Warehouses = new List<SelectListItem>();



                foreach (var item in Warehouse)
                {
                    SelectListItem warehouse = new SelectListItem
                    {
                        Text = string.Format("{0} | {1}", item.Code, item.Name)
                        ,
                        Value = item.Id.ToString()
                    };

                    Warehouses.Add(warehouse);
                }

                return Json(Warehouses);

            }
            catch
            {
                return Json(0);

            }
        }

        public ActionResult GetRolHavePermission(int WHS_Id)
        {
            try
            {
                if (User.IsInRole("Admin"))
                    return Json(true);

                var data = _WarehouseRepository.GetSingle(a => a.Id == WHS_Id);
                if (data == null)
                    return Json(0);

                if (data.WarehouseRolesInCharge == null || data.WarehouseRolesInCharge.Count() == 0)
                    return Json(true);

                List<int> rolesId = new List<int>();

                var UserRoles = _UserRepository.GetSingle(a => a.Id == CurrentUserId).UserRole;

                foreach (var item in UserRoles)
                    rolesId.Add(item.Admin_RoleId_FK);


                if (data.WarehouseRolesInCharge.Any(a => rolesId.Contains(a.Sys_RoleId_FK)))
                    return Json(true);
                else
                    return Json(false);

            }
            catch (Exception)
            {

                return Json(0);
            }
        }
          
        [HttpPost]
        public ActionResult GetVolumeZ(int Id)
        {
            ICollection<WarehouseLotVM> Result = new List<WarehouseLotVM>();
            try
            {

                var UZ = _Warehouse_UbicationRepository.GetSingle(w => w.Id == Id, i => i.Warehouse_LotItem);

                var Volume = UZ.Volume - UZ.Warehouse_LotItem.Sum(s => s.CurrentQuantity * s.Warehouse_Lot.WarehouseItem.Article.Volume);

                return Json(Volume);
            }
            catch (Exception e)
            {
                return Json(0);
            }
        }
         
        [HttpPost]
        public ActionResult ChangeExpirationDateLot(int LotItemFolio,DateTime ExpireDate)
        {
            try
            {
                if (!User.IsInRole("Admin") && !User.IsInRole("FechaCaducidad"))
                    return Json(0);

                var LotItem = _Warehouse_LotItemRepository.GetSingle(a => a.Id == LotItemFolio, a => a.Warehouse_Lot.WarehouseItem.Article);
                if (LotItem == null)
                    return Json(0);

                LotItem.ExpireDate = ExpireDate;
                LotItem.Modified_Date = DateTime.Now;
                LotItem.Modified_User = CurrentUserId;

                _Warehouse_LotItemRepository.Edit(LotItem);
                _unitOfWork.Commit();
                return Json(1);
            }
            catch (Exception)
            {
                return Json(0);
            }
        }



        [HttpPost]
        public ActionResult ChangeAVGWeightLot(int LotItemFolio, decimal NewAVGWeight)
        {
            try
            {
                if (!User.IsInRole("Admin") && !User.IsInRole("ChangeAVGWeight"))
                    return Json(0);

                var LotItem = _Warehouse_LotItemRepository.GetSingle(a => a.Id == LotItemFolio, a => a.Warehouse_Lot.WarehouseItem.Article);
                if (LotItem == null)
                    return Json(0);

                string Log = ViewBag.CompanyRFC + " ; " + ViewBag.FullUserName + " ; " + CurrentUserId + " ; " + DateTime.Now
                    + "; Cambio Peso Promedio ;" + LotItem.BoxAverangeWeight + " -> " + NewAVGWeight;


                LotItem.BoxAverangeWeight = NewAVGWeight;
                LotItem.Modified_Date = DateTime.Now;
                LotItem.Modified_User = CurrentUserId;
                
                _Warehouse_LotItemRepository.Edit(LotItem);
                _unitOfWork.Commit();


                Utilities.SaveLoggerNoSerie(Log, CurrentPathFiles + "/" + CurrentCompanyId + "/Bitacora/Inventario/");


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

        [HttpPost]
        public ActionResult ChangeSerialLot(int LotItemId, string NewSerial)
        {
            try
              {
                if (!User.IsInRole("Admin") && !User.IsInRole(  "CambioSerial"))
                    return Json(0);

                var LotItem = _Warehouse_LotItemRepository.GetSingle(a => a.Id == LotItemId &&  a.Warehouse_Lot.WarehouseItem.Warehouse.Cat_CompanyId_FK==CurrentCompanyId);
                if (LotItem == null)
                    return Json(0);

                string LastNS = LotItem.NoSerie;
                LotItem.NoSerie =NewSerial;
                LotItem.Modified_Date = DateTime.Now;
                LotItem.Modified_User = CurrentUserId;

                _Warehouse_LotItemRepository.Edit(LotItem);
                _unitOfWork.Commit();

                string Log = ViewBag.CompanyRFC + " ; " + ViewBag.FullUserName + " ; " + CurrentUserId + " ; " + DateTime.Now
                    + "; Cambio NoSerie ;"+ LastNS + " -> "+NewSerial;
                Utilities.SaveLoggerNoSerie(Log, CurrentPathFiles + "/" + CurrentCompanyId + "/Bitacora/Inventario/");

                return Json(1);
            }
            catch (Exception)
            {
                return Json(0);
            }
        }


        public ActionResult getInfoArticle(int ItemId)
        {
           
            try
            {
                var article = _ArticleRepository.GetSingle(a => a.Id == ItemId);

                if (article == null)
                    return Json(null, JsonRequestBehavior.AllowGet);

                var data = new
                {
                    Expire = article.Expire,
                    ExpirationDays = article.ExpirationDays ?? 0
                };

                return Json(data);
            }
            catch (Exception)
            {

                return Json(0);
            }


                    
        }

        #endregion

        #region ExitInventory


        public ActionResult ExitInventory()
        {
            //ViewBag.ActionMenuUrl = "/Warehouses/Inventory/Index"; 
            ViewBag.Warehouse = _IComboBox.GetWarehouse(CurrentCompanyId, true);
            InventoryVM vm = new InventoryVM();
            try
            {
                
            }
            catch { }


            return View(vm);
        }

        [HttpPost]
        public ActionResult ExitVale(int LotItem, bool National, decimal ToDiscount, decimal NewQuantity)
        {
            try
            {
                var _LotItem = _Warehouse_LotItemRepository.GetSingle(a => a.Id == LotItem, a => a.Warehouse_Lot.WarehouseItem.Article);



                if (_LotItem == null)
                    return Json(0);


                var lotItems = _Warehouse_LotItemRepository.FindBy(
                                 a => a.Id == LotItem &&
                                 a.Warehouse_Lot.WarehouseItem.Warehouse.Cat_CompanyId_FK == CurrentCompanyId &&
                                 a.Finished == false &&
                                 a.Warehouse_Lot.WarehouseItem.WHS_WarehouseId_FK == _LotItem.Warehouse_Lot.WarehouseItem.WHS_WarehouseId_FK
                                 ).Include(a => a.Warehouse_Lot.WarehouseItem.Article);

                if (lotItems == null)
                    return Json(0);

                if (NewQuantity < 0)
                    return Json(5);

                if (lotItems.FirstOrDefault().Warehouse_Lot.WarehouseItem.Quantity == NewQuantity)
                    return Json(2);

                if (_LotItem.Warehouse_Lot.WarehouseItem.Warehouse.DoingInventory)
                    return Json(4);

                bool Sum = false;
                decimal Movement = ToDiscount;
                decimal RemainingMovement = 0;

                using (TransactionScope scope = new TransactionScope())
                {
                    foreach (var LotAdjust in lotItems)
                    {

                        decimal CurrentMovement = 0, NewCurrentQuantity = 0; ;
                        int Folio = _AdjustRepository.NextFolio(_CompanyRepository, CurrentCompanyId);
                        decimal AverageCost = LotAdjust.Warehouse_Lot.WarehouseItem.Article.AverageCost;

                        if (!Sum)
                        {
                            if (RemainingMovement > 0)
                            {
                                Movement = RemainingMovement;
                                RemainingMovement = 0;
                            }

                            decimal RestanteTentativo = (Movement - LotAdjust.CurrentQuantity);
                            if (RestanteTentativo <= 0)
                            {

                                CurrentMovement = Movement;
                                RemainingMovement = 0;
                            }
                            else
                            {
                                CurrentMovement = Movement - RestanteTentativo;
                                RemainingMovement = RestanteTentativo;

                            }

                            NewCurrentQuantity = LotAdjust.CurrentQuantity - CurrentMovement;

                        }
                        else
                        {
                            CurrentMovement = Movement;
                            NewCurrentQuantity = LotAdjust.CurrentQuantity + CurrentMovement;
                            RemainingMovement = 0;
                        }

                        Adjust NewAdjust = new Adjust();
                        NewAdjust.AddAdjust(Folio, LotAdjust, National, AverageCost, NewCurrentQuantity, CurrentCompanyId, CurrentUserId);
                        _AdjustRepository.Add(NewAdjust);

                        _unitOfWork.Commit();

                        #region Warehouse_Historical

                        Warehouse_Historical NewHistorical = new Warehouse_Historical();
                        NewHistorical.AddWarehouseHistorical(LotAdjust, 4, NewAdjust.Id, LotAdjust.CurrentQuantity, CurrentMovement, Sum, CurrentUserId, NewAdjust.Folio, LotAdjust.Warehouse_Lot.WarehouseItem.Quantity, AverageCost, AverageCost);
                        _Warehouse_HistoricalRepository.Add(NewHistorical);

                        #endregion

                        #region Update LotItem and WarehouseItem

                        var WarehouseItem = LotAdjust.Warehouse_Lot.WarehouseItem;
                        if (Sum)
                            WarehouseItem.ChangeQuantityWarehouseItem(WarehouseItem.Quantity + CurrentMovement, CurrentUserId);
                        else
                            WarehouseItem.ChangeQuantityWarehouseItem(WarehouseItem.Quantity - CurrentMovement, CurrentUserId);


                        LotAdjust.UpdateWarehouseLotItemValue(NewCurrentQuantity, CurrentUserId);

                        _unitOfWork.Commit();

                        #endregion

                        #region Policy

                        bool Indirect = LotAdjust.Warehouse_Lot.WarehouseItem.Article.ArticleTypeProduct.Any(a => a.Sys_TypeProductId_FK == 5);
                        if (!Indirect)
                        {
                            int ERPOperation = 320;
                            _IPolicyService.CreatePolicy(ERPOperation, NewAdjust.Id, CurrentCompanyId);
                        }
                        #endregion

                        _unitOfWork.Commit();



                        if (Sum || RemainingMovement == 0)
                            break;
                    }
                    scope.Complete();
                }
                return Json(1);
            }
            catch { return Json(0); }
        }

        [HttpPost]
        public ActionResult ExitGetInfoById(int ID)
        {
            try
            {

                var LotItem = _Warehouse_LotItemRepository
                    .GetSingle(a => a.Folio == ID, a => a.Warehouse_Lot.WarehouseItem.Article);

                if (LotItem == null)
                    return Json(0);

                
                string ManagerAssets = "", DateAdquire = "", Ubication = "", ExpirationDate = "";

                if (LotItem.Warehouse_Lot.WarehouseItem.Article.IsAsset)
                {

                    var DataAssets = _AssetsRepository.GetSingle(a => a.Warehouse_LotItem_Folio == ID);
                    ManagerAssets = DataAssets.UserManager.Name;
                    DateAdquire = string.Format("{0:yyyy-MM-dd}", DataAssets.DateAdquire);

                }
                else
                {
                    DateAdquire = string.Format("{0:yyyy-MM-dd}", LotItem.Created_Date);
                }

                if (LotItem.ExpireDate != null)
                    ExpirationDate = string.Format("{0:yyyy-MM-dd}", LotItem.ExpireDate.Value);

                    Ubication = LotItem.Warehouse_Ubication == null ? "" : (LotItem.Warehouse_Ubication.Ubication_X + LotItem.Warehouse_Ubication.Ubication_Y + LotItem.Warehouse_Ubication.Ubication_Z);

                
                if (_Warehouse_LotItemRepository.GetAll().Any(a => a.WHS_WarehouseLotItem_ParentId_FK == LotItem.Id && a.CurrentQuantity != 0))
                {
                    LotItem = _Warehouse_LotItemRepository
                      .GetSingle(a => a.WHS_WarehouseLotItem_ParentId_FK == LotItem.Id && a.CurrentQuantity != 0, a => a.Warehouse_Lot.WarehouseItem.Article);

                    int Lot = LotItem.Warehouse_Lot.Id;
                    int Article = LotItem.Warehouse_Lot.WarehouseItem.Article.Id;
                    int Warehouse = LotItem.Warehouse_Lot.WarehouseItem.Warehouse.Id;

                    decimal CurrentQuantity = LotItem.CurrentQuantity;

                    string Serie = LotItem.NoSerie ?? "NA";

                    

                    return Json(new { LotItem.Id, Lot, Article, Warehouse, CurrentQuantity, Serie,ManagerAssets,DateAdquire, ExpirationDate, Ubication });

                }
                else if (LotItem.CurrentQuantity != 0)
                {

                    int Lot = LotItem.Warehouse_Lot.Id;
                    int Article = LotItem.Warehouse_Lot.WarehouseItem.Article.Id;
                    int Warehouse = LotItem.Warehouse_Lot.WarehouseItem.Warehouse.Id;

                    decimal CurrentQuantity = LotItem.CurrentQuantity;
                    string Serie = LotItem.NoSerie ?? "NA";

                    return Json(new { LotItem.Id, Lot, Article, Warehouse, CurrentQuantity,Serie, ManagerAssets, DateAdquire, ExpirationDate, Ubication });
                }
                else
                {
                    int Lot = 0;
                    int Article = 0;
                    int Warehouse = LotItem.Warehouse_Lot.WarehouseItem.Warehouse.Id;
                    decimal CurrentQuantity = LotItem.CurrentQuantity;
                    string Serie = LotItem.NoSerie ?? "NA";

                    return Json(new { LotItem.Id, Lot, Article, Warehouse, CurrentQuantity,Serie, ManagerAssets, DateAdquire, ExpirationDate, Ubication });
                }

            }
            catch { return Json(0); }
        }

        ////[HttpPost]
        ////public ActionResult GetInfoSerieById(int ID)
        ////{
        ////    var data=_Warehouse_LotItemRepository.FindBy(a=>a.Id)
        ////}
        [HttpPost]
        public ActionResult ExitGetArtcileByWarehouseId(int ID)
        {
            try
            {
                List<SelectListItem> Article = new List<SelectListItem>();

                var LArticle = _WarehouseItemRepository.GetAll().Where(a => a.WHS_WarehouseId_FK == ID && a.Quantity != 0)
                    .Include(a => a.Article).ToList();
                if (LArticle == null)
                    return Json(Article);

                foreach (var item in LArticle)
                {
                    SelectListItem iArticle = new SelectListItem
                    {
                        Text = string.Format("{0} | {1}", item.Article.Code, item.Article.Name)
                        ,
                        Value = item.Article.Id.ToString()
                    };

                    Article.Add(iArticle);
                }

                return Json(Article);

            }
            catch { return Json(0); }
        }

        [HttpPost]
        public ActionResult ExitGetLotByArtcileId(int WarehouseId, int ID)
        {
            try
            {
                List<SelectListItem> Article = new List<SelectListItem>();

                var LArticle = _Warehouse_LotItemRepository.GetArticleByWarehouseArticle(WarehouseId, ID, true)
                    .Include(a => a.Warehouse_Lot).ToList();
                if (LArticle == null)
                    return Json(Article);

                foreach (var item in LArticle)
                {
                    SelectListItem iArticle = new SelectListItem
                    {
                        Text = string.Format("{0} | {1}", item.Warehouse_Lot.Lot, item.CurrentQuantity)
                    ,
                        Value = item.Id.ToString()
                    };

                    Article.Add(iArticle);
                }

                return Json(Article);

            }
            catch { return Json(0); }
        }

        #endregion

        #region EntryInventory

        public ActionResult EntryInventory()
        {
            ViewBag.Warehouse = _IComboBox.GetWarehouse(CurrentCompanyId, true);
            ViewBag.Article = _IComboBox.GetArticle(CurrentCompanyId, true);
            ViewBag.generateLabels = _CompanyRepository.GetSingle(a => a.Id == CurrentCompanyId).CompanySystemAlteration.DI_Label;

            InventoryVM vm = new InventoryVM();
            try
            {
                if (_UserRepository.FindBy(s => s.Id == CurrentUserId && s.Warehouse.Cat_CompanyId_FK==CurrentCompanyId).Any())
                {
                    var WarehouseId = _UserRepository.GetSingle(s => s.Id == CurrentUserId).WHS_WarehouseId_FK;
                    if (WarehouseId != null)
                        vm.WarehouseId = WarehouseId.Value;
                }

            }
            catch { }


            return View(vm);
        }

        [HttpPost]
        public ActionResult EntryVale(int WarehouseId, int ArticleId, decimal Quantity, decimal UnitCost, string Shelf, string Serie, DateTime? ExpirationDate, decimal? BoxAverangeWeight)
        {
            try
            {
                int id = 0;
                List<CI_InventoryVM> lst_dataCI = new List<CI_InventoryVM>();
                Model.Article Article = _ArticleRepository.GetSingle(a => a.Id == ArticleId);
                int Folio = _Warehouse_LotItemRepository.NextFolio();
                int FolioAJ = _AdjustRepository.NextFolio(_CompanyRepository, CurrentCompanyId);
                int NextLot = _Warehouse_LotRepository.NextLot(CurrentCompanyId);

                lst_dataCI.Add(new CI_InventoryVM()
                {
                    Index = 1,
                    Article = Article,
                    Lot = NextLot,
                    Quantity = Quantity,
                    UnitCost = UnitCost,
                    Shelf = Shelf,
                    ExpirationDate = ExpirationDate,
                    NoSerie = Serie.Trim(),
                    BoxAverangeWeight = BoxAverangeWeight,

                });

                List<int> WarehouseL = new List<int>();
                //WarehouseL.Add(WarehouseId);
                List<WarehouseLotVM> Result = new List<WarehouseLotVM>();
                if (Serie != "")
                {
                    var R = _Warehouse_LotItemRepository.GetWarehouse_LotItemsSearch(CurrentCompanyId, WarehouseL, "", Serie.Trim()).ToList(); 
                    if (R.Count != 0)
                    {
                        return Json(new { R = 0, Error = "EL numero de serie: " + Serie + " ya existe" });
                    }
                }

                using (TransactionScope scope = new TransactionScope(TransactionScopeOption.RequiresNew, new TimeSpan(1, 0, 0)))
                {
                    foreach (var item_CI in lst_dataCI.AsParallel())
                    {
                        try
                        {
                            #region WarehouseItem

                            var WarehouseItem = _WarehouseItemRepository.GetSingle(a => a.WHS_WarehouseId_FK == WarehouseId && a.Cat_ArticleId_FK == item_CI.Article.Id);
                            if (WarehouseItem == null)
                            {
                                WarehouseItem = new WarehouseItem()
                                {
                                    WHS_WarehouseId_FK = WarehouseId
                                    ,
                                    Cat_ArticleId_FK = item_CI.Article.Id
                                    ,
                                    Quantity = item_CI.Quantity
                                    ,
                                    Active = true
                                    ,
                                    Created_User = CurrentUserId
                                    ,
                                    Created_Date = DateTime.Now
                                };

                                _WarehouseItemRepository.Add(WarehouseItem);

                                _unitOfWork.Commit();
                            }
                            else
                            {
                                var NewQuantity = WarehouseItem.Quantity + item_CI.Quantity;
                                WarehouseItem.ChangeQuantityWarehouseItem(NewQuantity, CurrentUserId);
                            }
                            #endregion

                            #region Lot an LotItem

                            Warehouse_Lot NewLot = new Warehouse_Lot()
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
                                WHS_WarehouseLotId_FK = NewLot.Id
                                ,
                                Folio = Folio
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
                                NoSerie=item_CI.NoSerie,
                                BoxAverangeWeight=item_CI.BoxAverangeWeight
                            };

                            NewLot.Warehouse_LotItem.Add(NewLotItem);
                            _Warehouse_LotRepository.Add(NewLot);

                            _unitOfWork.Commit();
                            id = NewLotItem.Id;
                            #endregion

                            #region AverageCost

                            decimal CurrentAverageCost = item_CI.Article.AverageCost;

                            decimal AllCurrentQuantity = _Warehouse_LotItemRepository
                                .FindBy(a =>
                                    a.Warehouse_Lot.WarehouseItem.Cat_ArticleId_FK == item_CI.Article.Id
                                    && a.Warehouse_Lot.WarehouseItem.Warehouse.Cat_CompanyId_FK == CurrentCompanyId
                                    && a.Warehouse_Lot.IntegratedCost == true
                                )
                                .Select(a => a.CurrentQuantity)
                                .DefaultIfEmpty(0)
                                .Sum();

                            decimal Reserved = _Warehouse_ReservedRepository
                                .FindBy(a =>
                                    a.Warehouse_LotItem.Warehouse_Lot.WarehouseItem.Cat_ArticleId_FK == item_CI.Article.Id
                                    && a.Warehouse_LotItem.Warehouse_Lot.WarehouseItem.Warehouse.Cat_CompanyId_FK == CurrentCompanyId
                                    && a.Warehouse_LotItem.Warehouse_Lot.IntegratedCost == true
                                )
                                .Select(a => a.Quantity)
                                .DefaultIfEmpty(0)
                                .Sum();

                            decimal RealAllCurrentQuantity = AllCurrentQuantity + Reserved - item_CI.Quantity;
                            decimal CurrentCallAverageCost = item_CI.Article.AverageCost * RealAllCurrentQuantity;

                            var AverageCost = item_CI.UnitCost * item_CI.Quantity;

                            decimal NewAverageCost = (AverageCost + CurrentCallAverageCost) / (RealAllCurrentQuantity + item_CI.Quantity);

                            item_CI.Article.AverageCost = NewAverageCost;
                            item_CI.Article.Modified_User = CurrentUserId;
                            item_CI.Article.Modified_Date = DateTime.Now;

                            _ArticleRepository.Edit(item_CI.Article);

                            #endregion

                            #region Ajuste
                            Adjust NewAdjust = new Adjust();
                            NewAdjust.AddAdjust(FolioAJ, NewLotItem, true, AverageCost, Quantity, CurrentCompanyId, CurrentUserId);
                            _AdjustRepository.Add(NewAdjust);
                           
                            #endregion

                            #region Warehouse_Historical  
                            var GeneralQuantity = WarehouseItem.Quantity - item_CI.Quantity;
                            Warehouse_Historical NewHistorical = new Warehouse_Historical();
                            NewHistorical.AddWarehouseHistorical(NewLotItem, 4, NewAdjust.Id, 0, item_CI.Quantity, true, CurrentUserId, 0, GeneralQuantity, CurrentAverageCost, item_CI.Article.AverageCost);
                            _Warehouse_HistoricalRepository.Add(NewHistorical);

                            #endregion
                            _unitOfWork.Commit();
                            #region Policy 
                            bool Indirect = NewLotItem.Warehouse_Lot.WarehouseItem.Article.ArticleTypeProduct.Any(a => a.Sys_TypeProductId_FK == 5);
                            if (!Indirect)
                            {
                                int ERPOperation = 320;
                                _IPolicyService.CreatePolicy(ERPOperation, NewAdjust.Id, CurrentCompanyId);
                            }
                            #endregion 

                            Folio++;
                        }
                        catch (Exception ex)
                        {

                            ModelState.AddModelError("", "Index: " + item_CI.Index + ", Error: " + ex.Message);
                        }

                    }

                    if (ModelState.IsValid)
                    {
                        scope.Complete();
                        ViewBag.Success = true;
                    }
                }

                return Json(new { R = id, Error = "" });
            }
            catch (Exception e)
            {
                return Json(new { R = 0, Error = e.Message });
            }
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
                    , _CompanyRepository.CompanyPrefix(CurrentCompanyId, CompanyExtensions.PrefixCompany.PrefixPickingList), Resource.PickingList)
                    ,
                    Value = "1"
                };
                yield return new SelectListItem
                {
                    Text = string.Format("{0} | {1}"
                    , _CompanyRepository.CompanyPrefix(CurrentCompanyId, CompanyExtensions.PrefixCompany.PrefixInvoice), Resource.Invoice)
                    ,
                    Value = "2"
                };
                yield return new SelectListItem
                {
                    Text = string.Format("{0} | {1}"
                    , _CompanyRepository.CompanyPrefix(CurrentCompanyId, CompanyExtensions.PrefixCompany.PrefixReception), Resource.Reception)
                    ,
                    Value = "3"
                };
                yield return new SelectListItem
                {
                    Text = string.Format("{0} | {1}"
                    , _CompanyRepository.CompanyPrefix(CurrentCompanyId, CompanyExtensions.PrefixCompany.PrefixAdjust), Resource.Adjust)
                    ,
                    Value = "4"
                };
                yield return new SelectListItem
                {
                    Text = string.Format("{0} | {1}"
                    , _CompanyRepository.CompanyPrefix(CurrentCompanyId, CompanyExtensions.PrefixCompany.PrefixTransferWarehouse), Resource.Transfer)
                    ,
                    Value = "5"
                };
                yield return new SelectListItem
                {
                    Text = string.Format("{0} | {1}"
                    , _CompanyRepository.CompanyPrefix(CurrentCompanyId, CompanyExtensions.PrefixCompany.PrefixDocumentWarehouse), Resource.DocumentWarehouse)
                    ,
                    Value = "6"
                };
                yield return new SelectListItem
                {
                    Text = string.Format("{0} | {1}"
                    , _CompanyRepository.CompanyPrefix(CurrentCompanyId, CompanyExtensions.PrefixCompany.PrefixReturnDocumentWarehouse), Resource.ReturnDocumentWarehouse)
                    ,
                    Value = "7"
                };
                yield return new SelectListItem
                {
                    Text = string.Format("{0} | {1}"
                    , _CompanyRepository.CompanyPrefix(CurrentCompanyId, CompanyExtensions.PrefixCompany.PrefixFinishedProduct), Resource.FinishedProduct)
                    ,
                    Value = "8"
                };
                yield return new SelectListItem
                {
                    Text = string.Format("{0} | {1}"
                    , _CompanyRepository.CompanyPrefix(CurrentCompanyId, CompanyExtensions.PrefixCompany.PrefixConvertMP), Resource.ConvertMP)
                    ,
                    Value = "9"
                };
                yield return new SelectListItem
                {
                    Text = string.Format("{0} | {1}"
                    , _CompanyRepository.CompanyPrefix(CurrentCompanyId, CompanyExtensions.PrefixCompany.PrefixConvertMP), Resource.CreditNote)
                    ,
                    Value = "11"
                };
                yield return new SelectListItem
                {
                    Text = string.Format("{0} | {1}"
                  , "CI", "Carga Inicial")
                  ,
                    Value = "12"
                };
                yield return new SelectListItem
                {
                    Text = string.Format("{0} | {1}"
                    , "CF", string.Format("{0} {1}", Resource.Cancellation, Resource.Invoice))
                    ,
                    Value = "13"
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
                yield return new SelectListItem
                {
                    Text = string.Format("{0} | {1}"
                   , "RNC", string.Format("{0} {1}", Resource.Return, Resource.Material))
                   ,
                    Value = "16"
                };
                yield return new SelectListItem
                {
                    Text = string.Format("{0} | {1}"
                   , "COS", string.Format("{0} {1}", Resource.Cost, Resource.Integrated))
                   ,
                    Value = "19"
                };
                yield return new SelectListItem
                {
                    Text = "POS",
                    Value = "20"
                };
                yield return new SelectListItem
                {
                    Text = "Remates",
                    Value = "21"
                };
                yield return new SelectListItem
                {
                    Text = "Merma",
                    Value = "22"
                };
                yield return new SelectListItem
                {
                    Text = "Devolución",
                    Value = "23"
                };
            }
        }

        private IEnumerable<SelectListItem> CbmGetSales(List<WarehouseLotVM> w)
        {
            if (w != null)
            {
                foreach (var item in w.GroupBy(a => new { a.Order, a.OrderId }))
                {
                    if (!string.IsNullOrEmpty(item.Key.Order) && item.Key.OrderId != null)
                    {
                        yield return new SelectListItem
                        {
                            Text = item.Key.Order,
                            Value = item.Key.OrderId.ToString()

                        };
                    }


                }
            }
        }

        #endregion
         
        public JsonResult NewTransferRelocate(int LotItem, int Warehouse, decimal Quantity, string NewShelf, string Json_LotItems, int? UbicationZ)
        {
            try
            {
                ViewBag.ActionMenuUrl = "/Warehouses/Inventory/LotItemsAdmin";
                ViewBag.ActionMenuOperation = "Edit";

                List<int> listLots = new List<int>();

                listLots.Add(LotItem);

                #region Validations

                var WHSToTransfer = _WarehouseRepository.GetSingle(a => a.Id == Warehouse && a.Cat_CompanyId_FK == CurrentCompanyId, a => a.WarehouseItem);
                if (WHSToTransfer == null)
                    return Json(0);

                //if (WHSToTransfer.Cat_CompanyId_FK != CurrentCompanyId)
                //    return Json(0); 

                var LotItemOriginal = _Warehouse_LotItemRepository.
                    GetSingle(a => a.Id == LotItem && a.Warehouse_Lot.WarehouseItem.Warehouse.Cat_CompanyId_FK == CurrentCompanyId, a => a.Warehouse_Lot.WarehouseItem.Article);
                if (LotItemOriginal == null)
                    return Json(0);

                if (WHSToTransfer.DoingInventory || LotItemOriginal.Warehouse_Lot.WarehouseItem.Warehouse.DoingInventory)
                    return Json(4);

                //if (LotItemOriginal.Warehouse_Lot.WarehouseItem.WHS_WarehouseId_FK == WHSToTransfer.Id)
                //    return Json(5);


                if (LotItemOriginal.Consolidated == true)
                    return Json(50);


                var LotItemsOriginals = _Warehouse_LotItemRepository.FindBy(
                                 a => listLots.Contains(a.Id) &&
                                 a.Warehouse_Lot.WarehouseItem.Warehouse.Cat_CompanyId_FK == CurrentCompanyId &&
                                 a.Finished == false &&
                                 a.Warehouse_Lot.WarehouseItem.WHS_WarehouseId_FK == LotItemOriginal.Warehouse_Lot.WarehouseItem.WHS_WarehouseId_FK
                                 ).Include(a => a.Warehouse_Lot.WarehouseItem.Article);

                if (LotItemsOriginals == null)
                    return Json(0);

                decimal totalInventario = LotItemsOriginals.Sum(a => a.CurrentQuantity);

                if (Quantity > totalInventario)
                    return Json(2);


                #endregion

                using (TransactionScope scope = new TransactionScope())
                {

                    decimal Movement = Quantity;
                    decimal RemainingMovement = 0;
                    bool finishedInventoryAdjustment = false;

                    foreach (var LotAdjust in LotItemsOriginals)
                    {
                        if (finishedInventoryAdjustment)
                            break;


                        bool Indirect = LotAdjust.Warehouse_Lot.WarehouseItem.Article.ArticleTypeProduct.Any(a => a.Sys_TypeProductId_FK == 5);
                        var LotItemParent = Utilities.GetLotItemParent(LotAdjust);
                        int ArticleId = LotAdjust.Warehouse_Lot.WarehouseItem.Cat_ArticleId_FK;

                        #region Definiendo los restantes a los lotes
                        decimal CurrentMovement = 0;
                        int Folio = _AdjustRepository.NextFolio(_CompanyRepository, CurrentCompanyId);
                        decimal AverageCost = LotAdjust.Warehouse_Lot.WarehouseItem.Article.AverageCost;


                        if (RemainingMovement > 0)
                        {
                            Movement = RemainingMovement;
                            RemainingMovement = 0;
                        }

                        decimal RestanteTentativo = (Movement - LotAdjust.CurrentQuantity);

                        if (RestanteTentativo <= 0)
                        {

                            CurrentMovement = Movement;
                            RemainingMovement = 0;
                            finishedInventoryAdjustment = true;
                        }
                        else
                        {
                            CurrentMovement = Movement - RestanteTentativo;
                            RemainingMovement = RestanteTentativo;

                        }
                        // NewCurrentQuantity = LotAdjust.CurrentQuantity - CurrentMovement;

                        #endregion

                        #region Warehouse To Transfer

                        #region WarehouseItem To Transfer
                        var WarehouseItemToTransfer = WHSToTransfer.WarehouseItem.FirstOrDefault(a => a.Cat_ArticleId_FK == ArticleId);
                        if (WarehouseItemToTransfer == null)
                        {
                            WarehouseItemToTransfer = new WarehouseItem();
                            WarehouseItemToTransfer.AddWarehouseItem(WHSToTransfer.Id, ArticleId, CurrentMovement, CurrentUserId);
                            _WarehouseItemRepository.Add(WarehouseItemToTransfer);
                        }
                        else
                        {
                            decimal NewQuantity = WarehouseItemToTransfer.Quantity + CurrentMovement;
                            WarehouseItemToTransfer.ChangeQuantityWarehouseItem(NewQuantity, CurrentUserId);
                        }

                        _unitOfWork.Commit();
                        #endregion

                        #region Warehouse_Lot To Transfer
                        int FolioLotItem = _Warehouse_LotItemRepository.NextFolioChildren();

                        Warehouse_Lot NewWarehouseLot = new Warehouse_Lot();
                        if (!LotAdjust.Warehouse_Lot.WarehouseItem.Article.Lot && !LotAdjust.Warehouse_Lot.WarehouseItem.Article.Serialized)
                        {
                            #region Only Inventory

                            if (WarehouseItemToTransfer.Warehouse_Lot != null && WarehouseItemToTransfer.Warehouse_Lot.Count > 0)
                            {
                                NewWarehouseLot = WarehouseItemToTransfer.Warehouse_Lot.FirstOrDefault();
                                if (NewWarehouseLot != null && NewWarehouseLot.Warehouse_LotItem != null)
                                {
                                    var NewLotItem = NewWarehouseLot.Warehouse_LotItem.FirstOrDefault();
                                    NewLotItem.Warehouse_Lot.UnitCost = NewWarehouseLot.UnitCost;
                                    NewLotItem.Quantity += CurrentMovement;
                                    NewLotItem.CurrentQuantity += CurrentMovement;
                                }
                                if (UbicationZ != null)
                                {
                                    NewWarehouseLot.Warehouse_LotItem.FirstOrDefault().Warehouse_UbicationId_FK = UbicationZ;
                                }
                            }
                            else
                            {
                                NewWarehouseLot = new Warehouse_Lot();
                                NewWarehouseLot.AddWarehouseLot(LotAdjust, WarehouseItemToTransfer.Id, LotAdjust.Warehouse_Lot.Lot, FolioLotItem, LotAdjust.Id, CurrentMovement, NewShelf, CurrentUserId);
                                if (UbicationZ != null)
                                {
                                    NewWarehouseLot.Warehouse_LotItem.FirstOrDefault().Warehouse_UbicationId_FK = UbicationZ;
                                }
                                _Warehouse_LotRepository.Add(NewWarehouseLot);
                            }

                            #endregion
                        }
                        else
                        {
                            #region Lot and Lot-Serial 
                            NewWarehouseLot = new Warehouse_Lot();
                            NewWarehouseLot.AddWarehouseLot(LotItemParent, WarehouseItemToTransfer.Id, LotAdjust.Warehouse_Lot.Lot, FolioLotItem, LotAdjust.Id, CurrentMovement, NewShelf, CurrentUserId);
                            if (UbicationZ != null)
                            {
                                NewWarehouseLot.Warehouse_LotItem.FirstOrDefault().Warehouse_UbicationId_FK = UbicationZ;
                            }
                            _Warehouse_LotRepository.Add(NewWarehouseLot);

                            #endregion
                        }

                        _unitOfWork.Commit();


                        #endregion

                        #endregion

                        #region WarehouseItem Original

                        decimal WarehouseItemNewQuantity = LotAdjust.Warehouse_Lot.WarehouseItem.Quantity - CurrentMovement;///------
                        decimal WarehouseItemCurrentQuantity = LotAdjust.Warehouse_Lot.WarehouseItem.Quantity;

                        LotAdjust.Warehouse_Lot.WarehouseItem.ChangeQuantityWarehouseItem(WarehouseItemNewQuantity, CurrentUserId);
                        _WarehouseItemRepository.Edit(LotAdjust.Warehouse_Lot.WarehouseItem);

                        decimal CurrentQuantity = LotAdjust.CurrentQuantity;
                        //if (LotAdjust.Warehouse_Ubication != null)
                        //{
                        //    LotAdjust.Warehouse_Ubication.In_use = false;
                        //    LotAdjust.Warehouse_Ubication.Modified_Date = DateTime.Now;
                        //    LotAdjust.Warehouse_Ubication.Modified_User = CurrentUserId;
                        //}

                        LotAdjust.UpdateWarehouseLotItemValue(CurrentQuantity - CurrentMovement, CurrentUserId);

                        _unitOfWork.Commit();

                        #endregion

                        #region Transfer

                        int FolioTransfer = _TransferRepository.NextFolio(_CompanyRepository, CurrentCompanyId);
                        Transfer NewTransfer = new Transfer();
                        NewTransfer.AddTransfer
                            (
                                FolioTransfer
                                , LotAdjust.Id
                                , NewWarehouseLot.Warehouse_LotItem.FirstOrDefault().Id
                                , CurrentMovement
                                , CurrentCompanyId, CurrentUserId
                            );

                        _TransferRepository.Add(NewTransfer);

                        _unitOfWork.Commit();

                        #endregion

                        #region Historical 

                        //decimal AverageCost = LotItemOriginal.Warehouse_Lot.WarehouseItem.Article.AverageCost;

                        Warehouse_Historical StartHistorical = new Warehouse_Historical();
                        StartHistorical.AddWarehouseHistorical(LotAdjust, 5, NewTransfer.Id, CurrentQuantity, CurrentMovement, false, CurrentUserId, NewTransfer.Folio, WarehouseItemCurrentQuantity, AverageCost, AverageCost);
                        _Warehouse_HistoricalRepository.Add(StartHistorical);

                        Warehouse_Historical EndHistorical = new Warehouse_Historical();
                        EndHistorical.AddWarehouseHistorical(NewWarehouseLot.Warehouse_LotItem.FirstOrDefault(), 5, NewTransfer.Id, 0, CurrentMovement, true, CurrentUserId, NewTransfer.Folio, WarehouseItemToTransfer.Quantity - CurrentMovement, AverageCost, AverageCost);
                        _Warehouse_HistoricalRepository.Add(EndHistorical);

                        #endregion

                        #region Policy

                        if (!Indirect)
                        {
                            int ERPOperation = 310;
                            _IPolicyService.CreatePolicy(ERPOperation, NewTransfer.Id, CurrentCompanyId);
                        }

                        #endregion

                        #region Logistic
                        if (WHSToTransfer.Logistic != null)
                        {

                            if (!WHSToTransfer.Logistic.Value)
                            {
                                if (LotItemParent.ReceptionItem.Count() != 0)
                                {
                                    if (LotItemParent.ReceptionItem.FirstOrDefault().Reception.PurchaseOrder != null)
                                    {
                                        int purchaseid = LotItemParent.ReceptionItem.FirstOrDefault().Reception.PO_PurchaseOrderId_FK;
                                        if (_LogisticRepository.GetAll().Any(a => a.PurchaseOrder.Id == purchaseid))
                                        {
                                            Model.Logistic result_logistic = _LogisticRepository.GetSingle(a => a.PurchaseOrder.Id == purchaseid);
                                            result_logistic.Sys_StatusId_FK = 1;
                                            result_logistic.Modified_Date = DateTime.Now;
                                            result_logistic.Modified_User = CurrentUserId;
                                            _LogisticRepository.Edit(result_logistic);
                                        }
                                    }
                                }
                            }
                            else
                            {
                                if (LotItemParent.ReceptionItem.Count() != 0)
                                {
                                    if (LotItemParent.ReceptionItem.FirstOrDefault().Reception.PurchaseOrder != null)
                                    {
                                        int purchaseid = LotItemParent.ReceptionItem.FirstOrDefault().Reception.PO_PurchaseOrderId_FK;
                                        if (_LogisticRepository.GetAll().Any(a => a.PurchaseOrder.Id == purchaseid))
                                        {
                                            Model.Logistic result_logistic = _LogisticRepository.GetSingle(a => a.PurchaseOrder.Id == purchaseid);
                                            result_logistic.Sys_StatusId_FK = 4;
                                            result_logistic.Modified_Date = DateTime.Now;
                                            result_logistic.Modified_User = CurrentUserId;
                                            _LogisticRepository.Edit(result_logistic);
                                        }
                                    }
                                }
                            }
                        }
                        else
                        {
                            if (LotItemParent.ReceptionItem.Count() != 0)
                            {
                                if (LotItemParent.ReceptionItem.FirstOrDefault().Reception.PurchaseOrder != null)
                                {
                                    int purchaseid2 = LotItemParent.ReceptionItem.FirstOrDefault().Reception.PO_PurchaseOrderId_FK;
                                    if (_LogisticRepository.GetAll().Any(a => a.PurchaseOrder.Id == purchaseid2))
                                    {
                                        Model.Logistic result_logistic = _LogisticRepository.GetSingle(a => a.PurchaseOrder.Id == purchaseid2);
                                        result_logistic.Sys_StatusId_FK = 1;
                                        result_logistic.Modified_Date = DateTime.Now;
                                        result_logistic.Modified_User = CurrentUserId;
                                        _LogisticRepository.Edit(result_logistic);
                                    }
                                }
                            }
                        }
                        #endregion

                        #region ubication
                        if (UbicationZ != null)
                        {
                            var WU = _Warehouse_UbicationRepository.GetSingle(s => s.Id == UbicationZ);
                            WU.In_use = true;
                            WU.Modified_Date = DateTime.Now;
                            WU.Modified_User = CurrentUserId;
                            _Warehouse_UbicationRepository.Edit(WU);
                        }
                        #endregion
                        _unitOfWork.Commit();
                    }

                    scope.Complete();
                }

                return Json(1);
            }
            catch (Exception e) { return Json(0); }
        }
          
        [HttpPost]
        public ActionResult GetRelocate(int LotItem )
        {
            ICollection<WarehouseLotVM> Result = new List<WarehouseLotVM>();
            try
            {
                var WI = _Warehouse_LotItemRepository
                    .GetSingle(s => s.Id == LotItem, i => i.Warehouse_Lot.WarehouseItem.Warehouse.Warehouse_Ubication); 

                return Json(new { Ubication = WI.Warehouse_Lot.WarehouseItem.Warehouse.Ubication });
            }
            catch (Exception e)
            {
                return Json(0);
            }
        }

        [HttpPost]
        public ActionResult GetUbication(int LotItem, string search)
        {
            ICollection<WarehouseLotVM> Result = new List<WarehouseLotVM>();
            try
            {
                var WI = _Warehouse_LotItemRepository
                    .GetSingle(s => s.Id == LotItem, i => i.Warehouse_Lot.WarehouseItem.Warehouse.Warehouse_Ubication);


                if (WI.Warehouse_Lot.WarehouseItem.Warehouse.Ubication)
                {
                    List<SelectListItem> UZ = new List<SelectListItem>();
                    UZ.AddRange(_Warehouse_UbicationRepository.GetAll()
                        .Where(w => w.WHS_WarehouseId_FK == WI.Warehouse_Lot.WarehouseItem.Warehouse.Id &&
                        (w.Ubication_X + w.Ubication_Y+ w.Ubication_Z).Contains(search)
                        && w.In_use == false
                        ).Select(s => new SelectListItem
                        {
                            Text = s.Ubication_X + s.Ubication_Y + s.Ubication_Z
                           ,
                            Value = s.Id.ToString()
                        }).Take(15).ToList());

                    UZ.AddRange(_Warehouse_UbicationRepository.GetAll()
                        .Where(w => w.WHS_WarehouseId_FK == WI.Warehouse_Lot.WarehouseItem.Warehouse.Id &&
                        (w.Ubication_X + w.Ubication_Y + w.Ubication_Z).Contains(search)
                        && w.In_use == true
                        && w.Volume > w.Warehouse_LotItem.Sum(s => s.CurrentQuantity * s.Warehouse_Lot.WarehouseItem.Article.Volume)
                        ).Select(s => new SelectListItem
                        {
                            Text = s.Ubication_X + s.Ubication_Y + s.Ubication_Z
                           ,
                            Value = s.Id.ToString()
                        }).Take(15).ToList());

                    var UR = WI.Warehouse_Ubication == null ? "" : string.Format("{0}{1}{2}", WI.Warehouse_Ubication.Ubication_X
                        , WI.Warehouse_Ubication.Ubication_Y, WI.Warehouse_Ubication.Ubication_Z);

                    return Json(new { UZ = UZ.OrderBy(o=> o.Text), Ubication = true, UR = UR });
                }

                return Json(new { Ubication = false });
            }
            catch (Exception e)
            {
                return Json(0);
            }
        }

        [HttpPost]
        public ActionResult GetTransfer(int WSH_Id)
        {
            ICollection<WarehouseLotVM> Result = new List<WarehouseLotVM>();
            try
            {
                var WI = _WarehouseRepository.GetSingle(s => s.Id == WSH_Id);


                return Json(new { Ubication = WI.Ubication });
            }
            catch (Exception e)
            {
                return Json(0);
            }
        }

        [HttpPost]
        public ActionResult GetUbicationTransfer(int WSH_Id, string search)
        {
            ICollection<WarehouseLotVM> Result = new List<WarehouseLotVM>();
            try
            {
                var WI = _WarehouseRepository.GetSingle(s => s.Id == WSH_Id);



                if (WI.Ubication)
                {
                    List<SelectListItem> UZ = new List<SelectListItem>();
                    UZ.AddRange(_Warehouse_UbicationRepository.GetAll()
                        .Where(w => w.WHS_WarehouseId_FK == WI.Id &&
                        (w.Ubication_X + w.Ubication_Y + w.Ubication_Z).Contains(search)
                        && w.In_use == false
                        ).Select(s => new SelectListItem
                        {
                            Text = s.Ubication_X + s.Ubication_Y + s.Ubication_Z
                           ,
                            Value = s.Id.ToString()
                        }).Take(15).ToList());

                    UZ.AddRange(_Warehouse_UbicationRepository.GetAll()
                        .Where(w => w.WHS_WarehouseId_FK == WI.Id &&
                        (w.Ubication_X + w.Ubication_Y + w.Ubication_Z).Contains(search)
                        && w.In_use == true
                        && w.Volume > w.Warehouse_LotItem.Sum(s => s.CurrentQuantity * s.Warehouse_Lot.WarehouseItem.Article.Volume)
                        ).Select(s => new SelectListItem
                        {
                            Text = s.Ubication_X + s.Ubication_Y + s.Ubication_Z
                           ,
                            Value = s.Id.ToString()
                        }).Take(15).ToList());
                     

                    return Json(new { UZ = UZ, Ubication = true  });
                }

                return Json(new { Ubication = false });
            }
            catch (Exception e)
            {
                return Json(0);
            }
        }



        private TotalInventoryVM GetWarehouse_LotItemsReCount(
       IEntityBaseRepository<Warehouse_LotItem> _Warehouse_LotItemRepository,
       bool isAdmin,
       int CompanyId,
       ICollection<int> WarehouseId,
       int? ArticleId,
       int? TypeProductId,
       int? Lot,
       int? Folio,
       bool? WithExistence,
       int? Brand,
       int? Cl1, 
       int? Cl2,
       int? Group,
       int? SubGroup,
       int? users,
       int? Group3Id,
       int? Plazaid,
       string NoSerie = "",
       string Search = "")
        {
            TotalInventoryVM Result = new TotalInventoryVM();
            ICollection<int> Folios = new List<int>();

            if (Folio != null)
            {
                var LotItemParent = _Warehouse_LotItemRepository.FindBy(a => a.Folio == Folio).FirstOrDefault();
                var Childrens = _Warehouse_LotItemRepository.GetLotItemChildrensMultiWarehouse(LotItemParent.Folio, WarehouseId);
                Folios = Childrens.Select(a => a.Folio).ToList();
            }

            var query = _Warehouse_LotItemRepository.FindBy(a =>
                a.Warehouse_Lot.WarehouseItem.Warehouse.Cat_CompanyId_FK == CompanyId &&
                (WarehouseId.Count == 0 || WarehouseId.Contains(a.Warehouse_Lot.WarehouseItem.WHS_WarehouseId_FK)) &&
                (ArticleId == null || a.Warehouse_Lot.WarehouseItem.Cat_ArticleId_FK == ArticleId) &&
                (Brand == null || a.Warehouse_Lot.WarehouseItem.Article.Cat_BrandId_FK == Brand) &&
                (Cl1 == null || a.Warehouse_Lot.WarehouseItem.Article.Cat_Classification_1Id_FK == Cl1) &&
                (Cl2 == null || a.Warehouse_Lot.WarehouseItem.Article.Cat_Classification_2Id_FK == Cl2) &&
                (Group == null || a.Warehouse_Lot.WarehouseItem.Article.SubGroup.Cat_GroupId_FK == Group) &&
                (SubGroup == null || a.Warehouse_Lot.WarehouseItem.Article.Cat_SubgroupId_FK == SubGroup) &&
                (Group3Id == null || a.Warehouse_Lot.WarehouseItem.Article.Cat_ThirdGroupId_FK == Group3Id) &&
                (TypeProductId == null || a.Warehouse_Lot.WarehouseItem.Article.ArticleTypeProduct.Any(b => b.Sys_TypeProductId_FK == TypeProductId)) &&
                (Lot == null || a.Warehouse_Lot.Lot == Lot) &&
                (Folio == null || Folios.Contains(a.Folio)) &&
                (users == null || a.Warehouse_Lot.WarehouseItem.Article.SubGroup.Group.UserGroup.Any(b => b.Admin_UserId_FK == users)) &&
                (NoSerie == "" || NoSerie.ToUpper().Contains(a.NoSerie.ToUpper())) &&
                (Search == "" ||
                    a.Warehouse_Lot.WarehouseItem.Article.Code.ToUpper().Contains(Search.ToUpper()) ||
                    a.Warehouse_Lot.WarehouseItem.Article.Name.ToUpper().Contains(Search.ToUpper()) ||
                    a.Warehouse_Lot.WarehouseItem.Article.Description.ToUpper().Contains(Search.ToUpper()) ||
                    a.Warehouse_Lot.WarehouseItem.Article.Cat_Brand.Name.ToUpper().Contains(Search.ToUpper()) ||
                    a.NoSerie.ToUpper().Contains(Search.ToUpper()) ||
                    a.Warehouse_Lot.WarehouseItem.Article.UPC.ToUpper().Contains(Search.ToUpper())) &&
                a.Warehouse_Lot.WarehouseItem.Article.ArticleTypeProduct.Any(b => b.Sys_TypeProductId_FK != 6)
            );

            if (!isAdmin)
            {
                query = query.Where(a => Plazaid == null || a.Warehouse_Lot.WarehouseItem.Warehouse.Cat_PlazaId_FK == Plazaid);
            }

            if (WithExistence == true)
            {
                query = query.Where(a =>
                    (a.CurrentQuantity > 0) ||
                    (a.Warehouse_Reserved != null && a.Warehouse_Reserved.Quantity > 0)
                );
            }
            else
            {
                query = query.Where(a =>
                    a.CurrentQuantity <= 0 &&
                    a.Finished == true &&
                    (a.Warehouse_Reserved == null || a.Warehouse_Reserved.Quantity <= 0)
                );
            }

            var Data = query
                .Include(i => i.Warehouse_Lot.WarehouseItem.Warehouse)
                .Select(s => new
                {
                    s.CurrentQuantity,
                    ReservedQty = s.Warehouse_Reserved != null ? s.Warehouse_Reserved.Quantity : 0,
                    s.Warehouse_Lot.UnitCost
                })
                .ToList();

            Result.totalCount = Data.Count();
            Result.TotalBalance = Data.Sum(s => s.CurrentQuantity);
            Result.totalRese = Data.Sum(s => s.ReservedQty);
            Result.totalInvt = Result.TotalBalance + Result.totalRese;
            Result.TotalCost = Data.Sum(s => s.CurrentQuantity * s.UnitCost);

            return Result;
        }

        private TotalInventoryVM GetWarehousesPaginationTotales(
              IEntityBaseRepository<WarehouseItem> _WarehouseItemRepository,
              IEntityBaseRepository<Warehouse_Reserved> _Warehouse_ReservedRepository,
              int CompanyId,
              List<int> WarehouseId,
              int? TypeWarehouseId,
              int? ArticleId,
              int? TypeProductId,
              int? GroupId,
              int? SubGroupId,
              bool WithExistence,
              int? Cl1,
              int? Cl2,
              int? Cl3,
              int? Cl4,
              int? Cl5,
              int? Group3Id,
              int? BrandId
        )
        {
            TotalInventoryVM Result = new TotalInventoryVM();
            WarehouseId = WarehouseId ?? new List<int>();

        
            IQueryable<int> reservedItemIds = _Warehouse_ReservedRepository
                .FindBy(r => r.Quantity > 0 &&
                             r.Warehouse_LotItem != null &&
                             r.Warehouse_LotItem.Warehouse_Lot != null)
                .Select(r => r.Warehouse_LotItem.Warehouse_Lot.WHS_WarehouseItemId_FK)
                .Distinct();

  
            var query = _WarehouseItemRepository.FindBy(a =>
                a.Warehouse.Cat_CompanyId_FK == CompanyId &&
                (WarehouseId.Count == 0 || WarehouseId.Contains(a.WHS_WarehouseId_FK)) &&
                (TypeWarehouseId == null || a.Warehouse.Sys_TypeWarehouseId_FK == TypeWarehouseId) &&
                (ArticleId == null || a.Cat_ArticleId_FK == ArticleId) &&
                (TypeProductId == null || a.Article.ArticleTypeProduct.Any(b => b.Sys_TypeProductId_FK == TypeProductId)) &&
                a.Article.ArticleTypeProduct.Any(b => b.Sys_TypeProductId_FK != 6) &&
                (SubGroupId == null || a.Article.Cat_SubgroupId_FK == SubGroupId) &&
                (GroupId == null || a.Article.SubGroup.Cat_GroupId_FK == GroupId) &&
                (Group3Id == null || a.Article.Cat_ThirdGroupId_FK == Group3Id) &&
                (Cl1 == null || a.Article.Cat_Classification_1Id_FK == Cl1) &&
                (Cl2 == null || a.Article.Cat_Classification_2Id_FK == Cl2) &&
                (Cl3 == null || a.Article.Cat_Classification_3Id_FK == Cl3) &&
                (Cl4 == null || a.Article.Cat_Classification_4Id_FK == Cl4) &&
                (Cl5 == null || a.Article.Cat_Classification_5Id_FK == Cl5) &&
                (BrandId == null || a.Article.Cat_BrandId_FK == BrandId)
            );

          
            if (WithExistence)
            {
                query = query.Where(a => a.Quantity > 0 || reservedItemIds.Contains(a.Id));
            }

          
            var projected = query.Select(a => new
            {
                a.Id,
                a.Quantity,
                ReservedQty = a.Warehouse_Lot
                    .SelectMany(l => l.Warehouse_LotItem)
                    .Where(li => li.Warehouse_Reserved != null)
                    .Sum(li => (int?)li.Warehouse_Reserved.Quantity) ?? 0,

                Cost = a.Article.AverageCost
            }).ToList();  

            Result.totalCount = projected.Count;
            Result.TotalBalance = projected.Sum(x => x.Quantity);
            Result.totalRese = projected.Sum(x => x.ReservedQty);
            Result.totalInvt = Result.TotalBalance + Result.totalRese;
            Result.TotalCost = projected.Sum(x => (x.Quantity + x.ReservedQty) * x.Cost);

            return Result;
        }



        private IQueryable<WarehouseItem> GetWarehousesPagination(
       IEntityBaseRepository<WarehouseItem> _WarehouseItemRepository,
      IEntityBaseRepository<Warehouse_Reserved> _Warehouse_ReservedRepository
      , int CompanyId
      , List<int> WarehouseId
      , int? TypeWarehouseId
      , int? ArticleId
      , int? TypeProductId
      , bool WithExistence
      , int? GroupId
      , int? SubGroupId
      , int? Cl1
     , int? Cl2
     , int? Cl3
     , int? Cl4
     , int? Cl5
     , int? Group3Id
     , int? BrandId
      )
        {

            WarehouseId = WarehouseId ?? new List<int>();

            if (WithExistence)
            {
                IQueryable<int> reservedItemIds = Enumerable.Empty<int>().AsQueryable();

                reservedItemIds = _Warehouse_ReservedRepository
                .FindBy(r => r.Quantity > 0 && r.Warehouse_LotItem != null && r.Warehouse_LotItem.Warehouse_Lot != null)
                .Select(r => r.Warehouse_LotItem.Warehouse_Lot.WHS_WarehouseItemId_FK)
                .Distinct();

                return _WarehouseItemRepository
                .FindBy(a =>
                    a.Warehouse.Cat_CompanyId_FK == CompanyId
                    //&& (WarehouseId == null || a.WHS_WarehouseId_FK == WarehouseId)
                    && (WarehouseId.Count() == 0 || WarehouseId.Contains(a.WHS_WarehouseId_FK))
                    && (TypeWarehouseId == null || a.Warehouse.Sys_TypeWarehouseId_FK == TypeWarehouseId)
                    && (ArticleId == null || a.Cat_ArticleId_FK == ArticleId)
                    && (TypeProductId == null || a.Article.ArticleTypeProduct.Any(b => b.Sys_TypeProductId_FK == TypeProductId))
                    //&& (a.Quantity > 0 || a.Warehouse_Lot.Any(b => b.Warehouse_LotItem.Any(c => c.Warehouse_Reserved != null && c.Warehouse_Reserved.Quantity > 0)))

                    && (a.Quantity > 0 || reservedItemIds.Contains(a.Id))

                    && a.Article.ArticleTypeProduct.Any(b => b.Sys_TypeProductId_FK != 6)
                    && (SubGroupId == null || a.Article.Cat_SubgroupId_FK == SubGroupId)
                    && (GroupId == null || a.Article.SubGroup.Cat_GroupId_FK == GroupId)
                    && (Group3Id == null || a.Article.Cat_ThirdGroupId_FK == Group3Id)
                    && (Cl1 == null || a.Article.Cat_Classification_1Id_FK == Cl1)
                    && (Cl2 == null || a.Article.Cat_Classification_2Id_FK == Cl2)
                    && (Cl3 == null || a.Article.Cat_Classification_3Id_FK == Cl3)
                    && (Cl4 == null || a.Article.Cat_Classification_4Id_FK == Cl4)
                    && (Cl5 == null || a.Article.Cat_Classification_5Id_FK == Cl5)
                    && (BrandId == null || a.Article.Cat_BrandId_FK == BrandId)
                )
                .OrderBy(a => a.WHS_WarehouseId_FK);
            }
            else
            {
                return _WarehouseItemRepository
                .FindBy(a =>
                    a.Warehouse.Cat_CompanyId_FK == CompanyId
                    //&& (WarehouseId == null || a.WHS_WarehouseId_FK == WarehouseId)
                    && (WarehouseId.Count() == 0 || WarehouseId.Contains(a.WHS_WarehouseId_FK))
                    && (TypeWarehouseId == null || a.Warehouse.Sys_TypeWarehouseId_FK == TypeWarehouseId)
                    && (ArticleId == null || a.Cat_ArticleId_FK == ArticleId)
                    && (TypeProductId == null || a.Article.ArticleTypeProduct.Any(b => b.Sys_TypeProductId_FK == TypeProductId))
                    && a.Article.ArticleTypeProduct.Any(b => b.Sys_TypeProductId_FK != 6)
                    && (SubGroupId == null || a.Article.Cat_SubgroupId_FK == SubGroupId)
                    && (GroupId == null || a.Article.SubGroup.Cat_GroupId_FK == GroupId)
                    && (Group3Id == null || a.Article.Cat_ThirdGroupId_FK == Group3Id)
                    && (Cl1 == null || a.Article.Cat_Classification_1Id_FK == Cl1)
                    && (Cl2 == null || a.Article.Cat_Classification_2Id_FK == Cl2)
                    && (Cl3 == null || a.Article.Cat_Classification_3Id_FK == Cl3)
                    && (Cl4 == null || a.Article.Cat_Classification_4Id_FK == Cl4)
                    && (Cl5 == null || a.Article.Cat_Classification_5Id_FK == Cl5)
                    && (BrandId == null || a.Article.Cat_BrandId_FK == BrandId)
                )
                .OrderBy(a => a.WHS_WarehouseId_FK);
            }
        }


        // se crea para inventario detalle antiguedad para no afectar lo que ya se tiene anterirmente se tomaba de orginal pero pidieron agregar fechas


        private TotalInventoryVM GetWarehouse_LotItemsReCount2(IEntityBaseRepository<Warehouse_LotItem> _Warehouse_LotItemRepository
           , DateTime DateStart
           , DateTime DateEnd
           , int CompanyId
           , ICollection<int> WarehouseId
           , int? ArticleId
           , int? TypeProductId
           , int? Lot
           , int? Folio
           , bool? WithExistence
           , int? Brand
           , int? Cl1
           , int? Cl2
           , int? Group
           , int? SubGroup
           , int? users
           , int? Group3Id
           , string NoSerie = ""
           , string Search = "")
        {
            WarehouseId = WarehouseId ?? new List<int>();
            ICollection<int> Folios = new List<int>();
            TotalInventoryVM Result = new TotalInventoryVM();
            if (Folio != null)
            {
                var LotItemParent = _Warehouse_LotItemRepository.FindBy(a => a.Folio == Folio).FirstOrDefault();
                var Childrens = _Warehouse_LotItemRepository.GetLotItemChildrensMultiWarehouse(LotItemParent.Folio, WarehouseId);
                Folios = Childrens.Select(a => a.Folio).ToList();
            }
            if (WithExistence == true)
            {
                var Data = _Warehouse_LotItemRepository
                      .FindBy(a =>
                          a.Warehouse_Lot.WarehouseItem.Warehouse.Cat_CompanyId_FK == CompanyId &&

                          a.Created_Date >= DateStart &&
                                            a.Created_Date < DbFunctions.AddDays(DateEnd, 1)
                          && (WarehouseId.Count() == 0 || WarehouseId.Contains(a.Warehouse_Lot.WarehouseItem.WHS_WarehouseId_FK))
                          && (ArticleId == null || a.Warehouse_Lot.WarehouseItem.Cat_ArticleId_FK == ArticleId)
                          && (Brand == null || a.Warehouse_Lot.WarehouseItem.Article.Cat_BrandId_FK == Brand)
                          && (Cl1 == null || a.Warehouse_Lot.WarehouseItem.Article.Cat_Classification_1Id_FK == Cl1)
                          && (Cl2 == null || a.Warehouse_Lot.WarehouseItem.Article.Cat_Classification_2Id_FK == Cl2)
                          && (Group == null || a.Warehouse_Lot.WarehouseItem.Article.SubGroup.Cat_GroupId_FK == Group)
                          && (users == null || a.Warehouse_Lot.WarehouseItem.Article.SubGroup.Group.UserGroup.Any(b => b.Admin_UserId_FK == users))
                          && (SubGroup == null || a.Warehouse_Lot.WarehouseItem.Article.Cat_SubgroupId_FK == SubGroup)
                          && (Group3Id == null || a.Warehouse_Lot.WarehouseItem.Article.Cat_ThirdGroupId_FK == Group3Id)
                          && (TypeProductId == null || a.Warehouse_Lot.WarehouseItem.Article.ArticleTypeProduct.Any(b => b.Sys_TypeProductId_FK == TypeProductId))
                          && (Lot == null || a.Warehouse_Lot.Lot == Lot)
                          && (Folio == null || Folios.Contains(a.Folio))
                          && (NoSerie == "" || NoSerie.ToUpper().Contains(a.NoSerie.ToUpper()))
                          && (Search == ""
                          || a.Warehouse_Lot.WarehouseItem.Article.Code.ToUpper().Contains(Search.ToUpper())
                          || a.Warehouse_Lot.WarehouseItem.Article.Name.ToUpper().Contains(Search.ToUpper())
                          || a.Warehouse_Lot.WarehouseItem.Article.Description.ToUpper().Contains(Search.ToUpper())
                          || a.Warehouse_Lot.WarehouseItem.Article.Cat_Brand.Name.ToUpper().Contains(Search.ToUpper())
                          || a.NoSerie.ToUpper().Contains(Search.ToUpper())
                          || a.Warehouse_Lot.WarehouseItem.Article.UPC.ToUpper().Contains(Search.ToUpper())
                          )
                          && (
                              (a.CurrentQuantity > 0 && a.Warehouse_Reserved == null)
                              || (a.CurrentQuantity > 0 && a.Warehouse_Reserved != null)
                              || (a.Warehouse_Reserved != null && a.Warehouse_Reserved.Quantity > 0)
                          )
                          && a.Warehouse_Lot.WarehouseItem.Article.ArticleTypeProduct.Any(b => b.Sys_TypeProductId_FK != 6)
                      ).Include(i => i.Warehouse_Lot.WarehouseItem.Warehouse).Select(s => new { s.CurrentQuantity, s.Warehouse_Reserved, s.Warehouse_Lot.WarehouseItem.Quantity, s.Warehouse_Lot.UnitCost }).ToList();

                Result.totalCount = Data.Count();
                Result.TotalBalance = Data.Sum(s => s.CurrentQuantity);
                Result.totalRese = Data.Where(w => w.Warehouse_Reserved != null).Sum(s => s.Warehouse_Reserved.Quantity);
                Result.totalInvt = Result.TotalBalance + Result.totalRese;
                Result.TotalCost = Data.Sum(s => s.CurrentQuantity * s.UnitCost);
            }
            else
            {
                var Data = _Warehouse_LotItemRepository
                    .FindBy(a =>
                        a.Warehouse_Lot.WarehouseItem.Warehouse.Cat_CompanyId_FK == CompanyId &&
                        a.Created_Date >= DateStart &&
                                            a.Created_Date < DbFunctions.AddDays(DateEnd, 1)
                        && (WarehouseId.Count() == 0 || WarehouseId.Contains(a.Warehouse_Lot.WarehouseItem.WHS_WarehouseId_FK)) // a.Warehouse_Lot.WarehouseItem.WHS_WarehouseId_FK == WarehouseId)
                        && (ArticleId == null || a.Warehouse_Lot.WarehouseItem.Cat_ArticleId_FK == ArticleId)
                        && (Brand == null || a.Warehouse_Lot.WarehouseItem.Article.Cat_BrandId_FK == Brand)
                        && (Cl1 == null || a.Warehouse_Lot.WarehouseItem.Article.Cat_Classification_1Id_FK == Cl1)
                        && (Cl2 == null || a.Warehouse_Lot.WarehouseItem.Article.Cat_Classification_2Id_FK == Cl2)
                        && (Group == null || a.Warehouse_Lot.WarehouseItem.Article.SubGroup.Cat_GroupId_FK == Group)
                        && (TypeProductId == null || a.Warehouse_Lot.WarehouseItem.Article.ArticleTypeProduct.Any(b => b.Sys_TypeProductId_FK == TypeProductId))
                        && (Lot == null || a.Warehouse_Lot.Lot == Lot)
                        && (Folio == null || Folios.Contains(a.Folio))
                        && a.CurrentQuantity <= 0
                        && a.Finished == true
                        && (users == null || a.Warehouse_Lot.WarehouseItem.Article.SubGroup.Group.UserGroup.Any(b => b.Admin_UserId_FK == users))
                        && (SubGroup == null || a.Warehouse_Lot.WarehouseItem.Article.Cat_SubgroupId_FK == SubGroup)
                        && (Group3Id == null || a.Warehouse_Lot.WarehouseItem.Article.Cat_ThirdGroupId_FK == Group3Id)
                        && (TypeProductId == null || a.Warehouse_Lot.WarehouseItem.Article.ArticleTypeProduct.Any(b => b.Sys_TypeProductId_FK == TypeProductId))
                        && (a.Warehouse_Reserved == null || a.Warehouse_Reserved.Quantity <= 0)
                        && a.Warehouse_Lot.WarehouseItem.Article.ArticleTypeProduct.Any(b => b.Sys_TypeProductId_FK != 6)
                        && (NoSerie == "" || NoSerie.ToUpper().Contains(a.NoSerie.ToUpper()))
                        && (Search == ""
                        || a.Warehouse_Lot.WarehouseItem.Article.Code.ToUpper().Contains(Search.ToUpper())
                        || a.Warehouse_Lot.WarehouseItem.Article.Name.ToUpper().Contains(Search.ToUpper())
                        || a.Warehouse_Lot.WarehouseItem.Article.Description.ToUpper().Contains(Search.ToUpper())
                        || a.Warehouse_Lot.WarehouseItem.Article.Cat_Brand.Name.ToUpper().Contains(Search.ToUpper())
                        || a.NoSerie.ToUpper().Contains(Search.ToUpper())
                        || a.Warehouse_Lot.WarehouseItem.Article.UPC.ToUpper().Contains(Search.ToUpper())
                        )).Include(i => i.Warehouse_Lot.WarehouseItem.Warehouse).Select(s => new { s.CurrentQuantity, s.Warehouse_Reserved, s.Warehouse_Lot.WarehouseItem.Quantity, s.Warehouse_Lot.UnitCost }).ToList();

                Result.totalCount = Data.Count();
                Result.TotalBalance = Data.Sum(s => s.CurrentQuantity);
                Result.totalRese = Data.Where(w => w.Warehouse_Reserved != null).Sum(s => s.Warehouse_Reserved.Quantity);
                Result.totalInvt = Result.TotalBalance + Result.totalRese;
                Result.TotalCost = Data.Sum(s => s.CurrentQuantity * s.UnitCost);
            }

            return Result;
        }

    }
}