using ITNS.ERP.Controllers;
using ITNS.ERP.Data.Extensions;
using ITNS.ERP.Data.Extensions.Sales.POS;
using ITNS.ERP.Data.Infrastructure;
using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Localization;
using ITNS.ERP.Model;
using ITNS.ERP.Model.System.enums.Retail;
using ITNS.ERP.Web.Helpers;
using ITNS.ERP.Web.ViewModels.Sales.POS;
using ITNS.ERP.Web.ViewModels.Sales.POSReports;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace ITNS.ERP.Web.Areas.Sales.Controllers
{
    public class POSReportsController : BaseController
    {
        #region Properties
        private readonly IEntityBaseRepository<Model.SA_POS> _SA_POSRepository;
        private readonly IEntityBaseRepository<SA_POSItems> _SA_POSItemsRepository;
        private readonly IEntityBaseRepository<User> _UserRepository;
        private readonly Sqids.SqidsEncoder _sqids;
        private readonly IEntityBaseRepository<Warehouse_LotItem> _Warehouse_LotItemRepository;
        private readonly IEntityBaseRepository<WarehouseItem> _WarehouseItemRepository;
        private readonly IEntityBaseRepository<RetailPaymentMethod> _RetailPaymentMethodRepository;
        private readonly IEntityBaseRepository<CFDI_InvoiceItem> _CFDI_InvoiceItemRepository;
        private readonly IEntityBaseRepository<Model.Parameter> _ParameterRepository;
        private readonly IEntityBaseRepository<Company> _CompanyRepository;
        private readonly IEntityBaseRepository<Warehouse> _WarehouseRepository;
        private readonly IComboBox _IComboBox;
        #endregion
        public POSReportsController(IEntityBaseRepository<Model.SA_POS> SA_POSRepository
            , IEntityBaseRepository<SA_POSItems> SA_POSItemsRepository
            , IEntityBaseRepository<Warehouse_LotItem> Warehouse_LotItemRepository
            , IEntityBaseRepository<WarehouseItem> WarehouseItemRepository
            , IEntityBaseRepository<User> UserRepository
            , IEntityBaseRepository<RetailPaymentMethod> RetailPaymentMethodRepository
            , IEntityBaseRepository<Model.Parameter> ParameterRepository
            , IEntityBaseRepository<CFDI_InvoiceItem> CFDI_InvoiceItemRepository
            , IEntityBaseRepository<Company> CompanyRepository
            , IEntityBaseRepository<Warehouse> WarehouseRepository
             , Sqids.SqidsEncoder sqids
             ,IComboBox IComboBox
            , IUnitOfWork unitOfWork) : base(unitOfWork)
        {
            _SA_POSRepository = SA_POSRepository;
            _SA_POSItemsRepository = SA_POSItemsRepository;
            _Warehouse_LotItemRepository = Warehouse_LotItemRepository;
            _WarehouseItemRepository = WarehouseItemRepository;
            _UserRepository = UserRepository;
            _sqids = sqids;
            _IComboBox = IComboBox;
            _RetailPaymentMethodRepository = RetailPaymentMethodRepository;
            _CFDI_InvoiceItemRepository = CFDI_InvoiceItemRepository;
            _ParameterRepository = ParameterRepository;
            _CompanyRepository = CompanyRepository;
            _WarehouseRepository = WarehouseRepository;
        }

        // GET: Sales/POSReports
        public ActionResult Index()
        {
            return View();
        }

        public ActionResult POSbyPaymethod()
        {
            DateTime DateStart = DateTime.Now;
            DateTime DateEnd = DateTime.Now;
            bool IsRol_Pos_Retiro = User.IsInRole("Admin") || User.IsInRole("POS_Retiro");
            bool IsRol_Pos_Admin_Retiro = User.IsInRole("Admin") || User.IsInRole("POS_Admin_Retiro");
            //DateEnd = DateEnd.Date.AddDays(1);
            List<POSReportVM> Lst_POS = new List<POSReportVM>();
            bool UserAdmin = false;
            int? PlazaId = null, ZonaId = null, BranchOfficeId = null, UserId = null;

            UserAdmin = (User.IsInRole("POS_Coordinador") || User.IsInRole("Admin") || User.IsInRole("POS_Supervisor") || User.IsInRole("POS_Admin"));

            if (User.IsInRole("POS_Vendedor"))
            {
                //UserId = CurrentUserId;
                BranchOfficeId = CurrentUserWarehouseId;
            }
            if (User.IsInRole("POS_Supervisor"))
                PlazaId = CurrentUserPlazaId;
            if (User.IsInRole("POS_Coordinador"))
                ZonaId = CurrentUserZoneId;
            bool DaysAgo = User.IsInRole("Rol_DiasAtras");
            if (DaysAgo)
            {
                var Days = int.Parse(_ParameterRepository.GetParameter("Admin", "DefaultRol_DiasAtras"));
                DateStart = DateTime.Today.AddDays(-Days);
            }


            _SA_POSRepository.GetPOs(DateStart, DateEnd, CurrentCompanyId, UserId, null, null, BranchOfficeId, PlazaId, ZonaId, "", null, null, null,null)
                             .ToList()
                             .ForEach(POS =>
                                            Lst_POS.Add(new POSReportVM(POS) { Id_C = _sqids.Encode(POS.Id) })
                                      );
            ViewBag.BranchOffices = _IComboBox.GetWarehouse(CurrentCompanyId, true, null, PlazaId, ZonaId, BranchOfficeId);

            

            ViewBag.DateStart = DateStart;
            ViewBag.DateEnd = DateEnd;
            ViewBag.RetailTypeSale = _IComboBox.GetRetailTypeSale(CurrentCompanyId, true, IsRol_Pos_Retiro, IsRol_Pos_Admin_Retiro);

       

            ViewBag.Customers = _IComboBox.GetCustomer(CurrentCompanyId, true, true);
            ViewBag.UserAdmin = UserAdmin;
            ViewBag.Paymethods = _IComboBox.GetRetailPaymentMethod(CurrentCompanyId, true, true);
            return View(Lst_POS);
        }

        [ValidateAntiForgeryToken]
        [HttpPost]
        public ActionResult POSbyPaymethod(DateTime DateStart, DateTime DateEnd, int? RetailTypeSale, int? BranchOfficeId, int? CustomerId, string Folio)
        {
            List<POSReportVM> Lst_POS = new List<POSReportVM>();

            bool UserAdmin = false;
            int? UserId = null;
            int?  ZoneId = null;
            bool IsRol_Pos_Retiro = User.IsInRole("Admin") || User.IsInRole("POS_Retiro");
            bool IsRol_Pos_Admin_Retiro = User.IsInRole("Admin") || User.IsInRole("POS_Admin_Retiro");
            //DateEnd = DateEnd.Date.AddDays(1);

            //if (!User.IsInRole("Admin") && !User.IsInRole("Supervisor"))
            //    UserId = CurrentUserId;

            int? PlazaId = null, ZonaId = null;

            UserAdmin = (User.IsInRole("POS_Coordinador") || User.IsInRole("Admin") || User.IsInRole("POS_Supervisor") || User.IsInRole("POS_Admin"));

            if (User.IsInRole("POS_Vendedor"))
                BranchOfficeId = CurrentUserWarehouseId;
            
            if (User.IsInRole("POS_Supervisor"))
                PlazaId = CurrentUserPlazaId;
            if (User.IsInRole("POS_Coordinador"))
                ZonaId = CurrentUserZoneId;

            bool DaysAgo = User.IsInRole("Rol_DiasAtras");
            if (DaysAgo)
            {
                var Days = int.Parse(_ParameterRepository.GetParameter("Admin", "DefaultRol_DiasAtras"));
                DateStart = DateTime.Today.AddDays(-Days);
            }

            _SA_POSRepository.GetPOs(DateStart, DateEnd, CurrentCompanyId, UserId,CustomerId,RetailTypeSale, BranchOfficeId, PlazaId, ZonaId,Folio, null, null, null,null)
                              .ToList()
                              .ForEach(POS =>
                                             Lst_POS.Add(new POSReportVM(POS) { Id_C = _sqids.Encode(POS.Id) })
                                       );
            ViewBag.BranchOffices = _IComboBox.GetWarehouse(CurrentCompanyId, true, null, PlazaId, ZonaId, BranchOfficeId);





            ViewBag.DateStart = DateStart;
            ViewBag.DateEnd = DateEnd;
            ViewBag.RetailTypeSale = _IComboBox.GetRetailTypeSale(CurrentCompanyId, true, IsRol_Pos_Retiro, IsRol_Pos_Admin_Retiro);
            ViewBag.Customers = _IComboBox.GetCustomer(CurrentCompanyId, true, true);

            ViewBag.Paymethods = _IComboBox.GetRetailPaymentMethod(CurrentCompanyId, true, true);


            ViewBag.UserAdmin = UserAdmin;
            return View(Lst_POS);
        }

        public ActionResult PosBranchSale()
        {
            bool IsRol_Pos_Retiro = User.IsInRole("Admin") || User.IsInRole("POS_Retiro");
            bool IsRol_Pos_Admin_Retiro = User.IsInRole("Admin") || User.IsInRole("POS_Admin_Retiro");
            List<PosBranchSaleVM> Result = new List<PosBranchSaleVM>();
            try
            {
                ViewBag.TypeProduct = _IComboBox.GetTypeProduct(true);
                ViewBag.Zone = _IComboBox.GetZone(CurrentCompanyId, true);
                ViewBag.Division = _IComboBox.GetDivision(CurrentCompanyId, true);
                ViewBag.Plaza = _IComboBox.GetPlaza(CurrentCompanyId, true);
                ViewBag.BranchClassification = _IComboBox.GetBranchClassification(CurrentCompanyId, true);
                ViewBag.BranchType = _IComboBox.GetBranchType(CurrentCompanyId, true);
                ViewBag.State = _IComboBox.GetState(1, true);
                ViewBag.RetailTypeSale = _IComboBox.GetRetailTypeSale(CurrentCompanyId, true, IsRol_Pos_Retiro, IsRol_Pos_Admin_Retiro);
                ViewBag.Customers = _IComboBox.GetCustomer(CurrentCompanyId, true, true);
                ViewBag.Article = _IComboBox.GetArticle(CurrentCompanyId, true);
                ViewBag.Group = _IComboBox.GetGroup(CurrentCompanyId, true);

                if (User.IsInRole("POS_Vendedor") || User.IsInRole("POS_Supervisor") || User.IsInRole("POS_Coordinador"))
                {
                    ViewBag.Plaza = _IComboBox.GetPlaza(CurrentCompanyId, true).Where(w => w.Value == CurrentUserPlazaId + "");
                    ViewBag.Zone = _IComboBox.GetZone(CurrentCompanyId, true).Where(w => w.Value == CurrentUserZoneId + "");
                }

                DateTime DateStart = DateTime.Now.Date;
                DateTime DateEnd = DateTime.Now.Date.AddDays(1);
                int? Plaza = null, Warehouse = null, Zone = null;
                if (User.IsInRole("POS_Supervisor"))
                {
                    Plaza = CurrentUserPlazaId;
                }
                else if (User.IsInRole("POS_Vendedor"))
                {
                    Warehouse = CurrentUserWarehouseId;
                }
                else if (User.IsInRole("POS_Coordinador"))
                {
                    Zone = CurrentUserZoneId;
                }


                ViewBag.CityId = "";
                ViewBag.PlazaId = "";
            }
            catch
            { }
            return View(Result);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult PosBranchSale(DateTime DateStart,
            DateTime DateEnd, 
            int? Zone, int? Division,
            int? State, int? City,
            int? Plaza, int? BranchClassification,
            int? RetailTypeSale, int? Customers,
            int? BranchType,
            int? Article, int? Group, int? SubGroup, int? Group3Id)
        {

            bool IsRol_Pos_Retiro = User.IsInRole("Admin") || User.IsInRole("POS_Retiro");
            bool IsRol_Pos_Admin_Retiro = User.IsInRole("Admin") || User.IsInRole("POS_Admin_Retiro");

            List<PosBranchSaleVM> Result = new List<PosBranchSaleVM>(); 
            ViewBag.TypeProduct = _IComboBox.GetTypeProduct(true);
            ViewBag.Zone = _IComboBox.GetZone(CurrentCompanyId, true);
            ViewBag.Division = _IComboBox.GetDivision(CurrentCompanyId, true);
            ViewBag.Plaza = _IComboBox.GetPlaza(CurrentCompanyId, true);
            ViewBag.BranchClassification = _IComboBox.GetBranchClassification(CurrentCompanyId, true);
            ViewBag.BranchType = _IComboBox.GetBranchType(CurrentCompanyId, true);
            ViewBag.State = _IComboBox.GetState(1, true); 
            ViewBag.CityId = City;
            ViewBag.PlazaId = Plaza;
            ViewBag.RetailTypeSale = _IComboBox.GetRetailTypeSale(CurrentCompanyId, true, IsRol_Pos_Retiro, IsRol_Pos_Admin_Retiro);
            ViewBag.Customers = _IComboBox.GetCustomer(CurrentCompanyId, true,true);
            ViewBag.Article = _IComboBox.GetArticle(CurrentCompanyId, true);
            ViewBag.Group2 = SubGroup;
            ViewBag.Group3 = Group3Id;
            ViewBag.Group = _IComboBox.GetGroup(CurrentCompanyId, true);
            int? Warehouse = null;
            DateEnd = DateEnd.Date.AddDays(1);

            if (User.IsInRole("POS_Vendedor")|| User.IsInRole("POS_Supervisor") || User.IsInRole("POS_Coordinador"))
            {
                ViewBag.Plaza = _IComboBox.GetPlaza(CurrentCompanyId, true).Where(w => w.Value == CurrentUserPlazaId + "");
                ViewBag.Zone = _IComboBox.GetZone(CurrentCompanyId, true).Where(w => w.Value == CurrentUserZoneId + ""); 
            } 

            try
            {

                if (User.IsInRole("POS_Supervisor"))
                { 
                    Plaza = CurrentUserPlazaId;
                }
                else if (User.IsInRole("POS_Vendedor"))
                {
                    Warehouse = CurrentUserWarehouseId;
                }
                else if (User.IsInRole("POS_Coordinador"))
                {
                     Zone = CurrentUserZoneId;
                }

                Result = _WarehouseItemRepository.GetAll().Where(w => w.Warehouse.Cat_CompanyId_FK == CurrentCompanyId
                    && (Zone == null || w.Warehouse.Cat_ZoneId_FK == Zone)
                    && (Division == null || w.Warehouse.Cat_DivisionId_FK == Division)
                    && (Plaza == null || w.Warehouse.Cat_PlazaId_FK == Plaza)
                    && (State == null || w.Warehouse.City.Cat_StateId_FK == State)
                    && (City == null || w.Warehouse.Cat_CityId_FK == City)
                    && (BranchClassification == null || w.Warehouse.Cat_BranchClassificationId_FK == BranchClassification)
                    && (BranchType == null || w.Warehouse.Cat_BranchTypeId_FK == BranchType)
                    && (Article == null || w.Cat_ArticleId_FK == Article)
                    && (Group == null || w.Article.SubGroup.Cat_GroupId_FK == Group)
                    && (SubGroup == null || w.Article.Cat_SubgroupId_FK == SubGroup)
                    && (Group3Id == null || w.Article.Cat_ThirdGroupId_FK == Group3Id)
                    && (Warehouse == null || w.WHS_WarehouseId_FK == Warehouse)
                    && w.Warehouse.BranchType.Code=="2"
                    && w.Quantity!=0)
                    .Select(s => new PosBranchSaleVM
                    {
                        Branch = (s.Warehouse.Code + " | " + s.Warehouse.Name),
                        ArtcileId = s.Article.Id,
                        BranchId = s.Warehouse.Id,
                        Artcile = s.Article.Code + " | " + s.Article.Name,
                        StockCount = s.Quantity

                    }).ToList();

              var  Ventas = _SA_POSItemsRepository.GetAll().Where(w => w.SA_POS.Warehouse.Cat_CompanyId_FK == CurrentCompanyId
                    &&(w.SA_POS.Created_Date>=DateStart && w.SA_POS.Created_Date<=DateEnd) 
                    && (Zone == null || w.SA_POS.Warehouse.Cat_ZoneId_FK == Zone)
                    && (Division == null || w.SA_POS.Warehouse.Cat_DivisionId_FK == Division)
                    && (Plaza == null || w.SA_POS.Warehouse.Cat_PlazaId_FK == Plaza)
                    && (State == null || w.SA_POS.Warehouse.City.Cat_StateId_FK == State)
                    && (City == null || w.SA_POS.Warehouse.Cat_CityId_FK == City)
                    && (RetailTypeSale == null || w.SA_POS.RetailTypeSaleId_FK== RetailTypeSale)
                    && (Customers == null || w.SA_POS.Cat_CustomerId_FK == Customers)
                    && (w.SA_POS.Status != Model.System.enums.Retail.POSStatus.Cancelado)
                    && (BranchClassification == null || w.SA_POS.Warehouse.Cat_BranchClassificationId_FK == BranchClassification)
                    && (BranchType == null || w.SA_POS.Warehouse.Cat_BranchTypeId_FK == BranchType)
                    && (Article == null || w.Cat_ItemId_FK == Article)
                    && (Group == null || w.Article.SubGroup.Cat_GroupId_FK == Group)
                    && (SubGroup == null || w.Article.Cat_SubgroupId_FK == SubGroup)
                    && (Group3Id == null || w.Article.Cat_ThirdGroupId_FK == Group3Id)
                    && (Warehouse == null || w.SA_POS.Cat_BranchOfficeId_FK == Warehouse)
                    && w.SA_POS.Warehouse.BranchType.Code == "2")
                    .GroupBy(g => new { g.Cat_ItemId_FK, g.SA_POS.Cat_BranchOfficeId_FK })
                    .Select(s => new PosBranchSaleVM
                    {
                        Branch = s.Max(b => b.SA_POS.Warehouse.Code + " | " + b.SA_POS.Warehouse.Name),
                        ArtcileId = s.Max(a => a.Article.Id),
                        BranchId = s.Max(a => a.SA_POS.Warehouse.Id),
                        Artcile = s.Max(a => a.Article.Code + " | " + a.Article.Name),
                        SaleCount = s.Sum(sc => sc.Quantity)
                    }).ToList() ;

                List<int> ArticleList = Ventas.Select(s => s.ArtcileId).ToList();
                List<int> ArticleList_Stock = Result.Select(s => s.ArtcileId).ToList();

                foreach (var stock in Result.Where(w=> ArticleList.Contains(w.ArtcileId)))
                {
                    stock.SaleCount = Ventas.Where(w => w.BranchId == stock.BranchId && w.ArtcileId == stock.ArtcileId).Sum(s => s.SaleCount);
                }
                Result.AddRange(Ventas.Where(w => !ArticleList_Stock.Contains(w.ArtcileId)));
            }
            catch { }

            return View(Result);
        } 

        public ActionResult POSbyArticle()
        {
            DateTime DateStart = DateTime.Now.Date;
            DateTime DateEnd = DateTime.Now;
            List<POSReportItemsVM> Lst_POS = new List<POSReportItemsVM>();
            ViewBag.BranchOffices = _IComboBox.GetWarehouse(CurrentCompanyId, true);
            int? PlazaId = null, ZonaId = null, BranchOfficeId = null;
            var CompanyData = _CompanyRepository.GetSingle(a => a.Id == CurrentCompanyId);
            bool UserAdmin = User.IsInRole("POS_Coordinador") || User.IsInRole("Admin") || User.IsInRole("POS_Supervisor") || User.IsInRole("POS_Admin");
            bool IsRol_Pos_Retiro = User.IsInRole("Admin") || User.IsInRole("POS_Retiro");
            bool IsRol_Pos_Admin_Retiro = User.IsInRole("Admin") || User.IsInRole("POS_Admin_Retiro");
            if (!User.IsInRole("POS_Reportes"))
            {
                if (User.IsInRole("POS_Vendedor"))
                    BranchOfficeId = CurrentUserWarehouseId;
                if (User.IsInRole("POS_Supervisor"))
                    PlazaId = CurrentUserPlazaId;
                if (User.IsInRole("POS_Coordinador"))
                    ZonaId = CurrentUserZoneId;
            }


            ViewBag.BranchOffices = _IComboBox.GetWarehouse(CurrentCompanyId, true, null, PlazaId, ZonaId, BranchOfficeId);
            ViewBag.DateStart = DateStart;
            ViewBag.DateEnd = DateEnd;
            ViewBag.RetailTypeSale = _IComboBox.GetRetailTypeSale(CurrentCompanyId, true, IsRol_Pos_Retiro, IsRol_Pos_Admin_Retiro);
            ViewBag.Group = _IComboBox.GetGroup(CurrentCompanyId, true);
            ViewBag.Plaza = _IComboBox.GetPlaza(CurrentCompanyId, true);
            ViewBag.Customers = _IComboBox.GetCustomer(CurrentCompanyId, true, true);
            ViewBag.UserAdmin = UserAdmin;
            ViewBag.Paymethods = _IComboBox.GetRetailPaymentMethod(CurrentCompanyId, true, true);
            ViewBag.Brands = _IComboBox.GetBrands(CurrentCompanyId, true);
            ViewBag.Cl1 = _IComboBox.GetArt_Classification_1(CurrentCompanyId, true);
            ViewBag.Cl2 = _IComboBox.GetArt_Classification_2(CurrentCompanyId, true);
            ViewBag.RFC = CompanyData.RFC;
            return View(Lst_POS);
        }

        [ValidateAntiForgeryToken]
        [HttpPost]
        public ActionResult POSbyArticle(DateTime DateStart, DateTime DateEnd, int? Brand, int? RetailTypeSale, int? Cl1, int? Cl2,
                                         int? BranchOfficeId, int? CustomerId, int? Plaza, string Folio, int? Group,int? SubgroupId,int? Group3Id)
        {
            List<POSReportItemsVM> Lst_POS = new List<POSReportItemsVM>();
            bool UserAdmin = false;
            bool IsRol_Pos_Retiro = User.IsInRole("Admin") || User.IsInRole("POS_Retiro");
            bool IsRol_Pos_Admin_Retiro = User.IsInRole("Admin") || User.IsInRole("POS_Admin_Retiro");
            int? PlazaId = null, ZonaId = null;
            UserAdmin = (User.IsInRole("POS_Coordinador") || User.IsInRole("Admin") || User.IsInRole("POS_Supervisor") || User.IsInRole("POS_Admin"));
            var CompanyData = _CompanyRepository.GetSingle(a => a.Id == CurrentCompanyId);
            if (!User.IsInRole("POS_Reportes"))
            {
                if (User.IsInRole("POS_Vendedor"))
                    BranchOfficeId = CurrentUserWarehouseId;
                {
                    ViewBag.Plaza = _IComboBox.GetPlaza(CurrentCompanyId, true).Where(w => w.Value == CurrentUserPlazaId + "");
                }
                if (User.IsInRole("POS_Supervisor"))
                    PlazaId = CurrentUserPlazaId;
                if (User.IsInRole("POS_Coordinador"))
                    ZonaId = CurrentUserZoneId;
            }

            int? FinalPlazaId = PlazaId ?? Plaza;

            ViewBag.BranchOffices = _IComboBox.GetWarehouse(CurrentCompanyId, true, null, PlazaId, ZonaId, BranchOfficeId);

            _SA_POSItemsRepository.GetPOSItemsForReportPOSbyArticle(DateStart,  DateEnd, Brand, Cl1, Cl2, RetailTypeSale, BranchOfficeId, CustomerId,  Folio,   Group,   SubgroupId,   Group3Id,FinalPlazaId,CurrentCompanyId,false)
                                .ToList()
                                .ForEach(POS => Lst_POS.Add(new POSReportItemsVM(POS)));

            ViewBag.DateStart = DateStart;
            ViewBag.DateEnd = DateEnd;
            ViewBag.Group = _IComboBox.GetGroup(CurrentCompanyId, true);
            ViewBag.Group2 = SubgroupId;
            ViewBag.Group3 = Group3Id;
            ViewBag.Plaza = _IComboBox.GetPlaza(CurrentCompanyId, true);
            ViewBag.RetailTypeSale = _IComboBox.GetRetailTypeSale(CurrentCompanyId, true, IsRol_Pos_Retiro, IsRol_Pos_Admin_Retiro);
            ViewBag.Customers = _IComboBox.GetCustomer(CurrentCompanyId, true, true);
            ViewBag.Paymethods = _IComboBox.GetRetailPaymentMethod(CurrentCompanyId, true, true);
            ViewBag.Brands = _IComboBox.GetBrands(CurrentCompanyId, true);
            ViewBag.Cl1 = _IComboBox.GetArt_Classification_1(CurrentCompanyId, true);
            ViewBag.Cl2 = _IComboBox.GetArt_Classification_2(CurrentCompanyId, true);
            ViewBag.BranchOfficeId = BranchOfficeId;
            ViewBag.UserAdmin = UserAdmin;
            ViewBag.RFC = CompanyData.RFC;
            return View(Lst_POS);
        }

        public ActionResult POSbyArticleGroup()
        {
            DateTime DateStart = DateTime.Now.Date;
            DateTime DateEnd = DateTime.Now;
            List<POSReportItemsVM> Lst_POS = new List<POSReportItemsVM>();
            bool UserAdmin = false;
            int? UserId = null, BranchOfficeId=null;
            bool IsRol_Pos_Retiro = User.IsInRole("Admin") || User.IsInRole("POS_Retiro");
            bool IsRol_Pos_Admin_Retiro = User.IsInRole("Admin") || User.IsInRole("POS_Admin_Retiro");
            ViewBag.BranchOffices = _IComboBox.GetWarehouse(CurrentCompanyId, true);
            UserAdmin = true;
            int? PlazaId = null, ZonaId = null;

            UserAdmin = (User.IsInRole("POS_Coordinador") || User.IsInRole("Admin") || User.IsInRole("POS_Supervisor") || User.IsInRole("POS_Admin"));

            if (User.IsInRole("POS_Vendedor"))
                BranchOfficeId = CurrentUserWarehouseId;

            if (User.IsInRole("POS_Supervisor"))
                PlazaId = CurrentUserPlazaId;
            if (User.IsInRole("POS_Coordinador"))
                ZonaId = CurrentUserZoneId;
            ViewBag.BranchOffices = _IComboBox.GetWarehouse(CurrentCompanyId, true, null, PlazaId, ZonaId, BranchOfficeId);




            _SA_POSItemsRepository.GetPOSItems(DateStart, DateEnd, UserId, null, null, CurrentCompanyId, CurrentUserWarehouseId, null, UserAdmin, CurrentUserPlazaId,null,null,null,null,null,null)
                             .Where(w => w.SA_POS.Status != Model.System.enums.Retail.POSStatus.Cancelado).ToList()
                             .ForEach(POS => {
                                 Lst_POS.Add(new POSReportItemsVM(POS));
                             });


            ViewBag.DateStart = DateStart;
            ViewBag.DateEnd = DateEnd;
            ViewBag.RetailTypeSale = _IComboBox.GetRetailTypeSale(CurrentCompanyId, true, IsRol_Pos_Retiro, IsRol_Pos_Admin_Retiro);

          

            ViewBag.Customers = _IComboBox.GetCustomer(CurrentCompanyId, true, true);
            ViewBag.UserAdmin = UserAdmin;
            ViewBag.Paymethods = _IComboBox.GetRetailPaymentMethod(CurrentCompanyId, true, true);
            ViewBag.Group = _IComboBox.GetGroup(CurrentCompanyId, true);
            ViewBag.Brand = _IComboBox.GetBrands(CurrentCompanyId, true);
            ViewBag.Cl2 = _IComboBox.GetArt_Classification_2(CurrentCompanyId, true);
            ViewBag.Plaza = _IComboBox.GetPlaza(CurrentCompanyId, true);
            return View(Lst_POS);
        }

        [ValidateAntiForgeryToken]
        [HttpPost]
        public ActionResult POSbyArticleGroup(DateTime DateStart, DateTime DateEnd, int? RetailTypeSale, int? BranchOfficeId, int? CustomerId, string Folio, int? GroupId ,int? SubgroupId, int? Group3Id,
                                              int? BrandId, int? Cl2, int? Plaza)
        {
            List<POSReportItemsVM> Lst_POS = new List<POSReportItemsVM>();
            bool UserAdmin = false;

            bool IsRol_Pos_Retiro = User.IsInRole("Admin") || User.IsInRole("POS_Retiro");
            bool IsRol_Pos_Admin_Retiro = User.IsInRole("Admin") || User.IsInRole("POS_Admin_Retiro");

            int? UserId = null;
            try
            {
                ViewBag.BranchOffices = _IComboBox.GetWarehouse(CurrentCompanyId, true);

                if (User.IsInRole("Admin"))
                    ViewBag.BranchOffices = _IComboBox.GetWarehouse(CurrentCompanyId, true);
                else
                {
                    if (User.IsInRole("POS_Supervisor"))
                        ViewBag.BranchOffices = _IComboBox.GetWarehouse(CurrentCompanyId, true, null, CurrentUserPlazaId);
                    else if (User.IsInRole("POS_Vendedor"))
                    {
                        ViewBag.BranchOffices = _IComboBox.GetWarehouse(CurrentCompanyId, true, null, CurrentUserPlazaId).Where(a => a.Value == CurrentUserWarehouseId.ToString());
                        BranchOfficeId = CurrentUserWarehouseId;
                    }
                    else if (User.IsInRole("POS_Coordinador"))
                    {
                        ViewBag.BranchOffices = _IComboBox.GetWarehouse(CurrentCompanyId, true, null, null, CurrentUserZoneId);
                    }

                } 
                    UserAdmin = (User.IsInRole("Admin") || User.IsInRole("POS_Supervisor") || User.IsInRole("POS_Admin"));

                _SA_POSItemsRepository.GetPOSItems(DateStart, DateEnd, UserId, CustomerId, RetailTypeSale, CurrentCompanyId, BranchOfficeId, Folio, UserAdmin, CurrentUserPlazaId,GroupId, SubgroupId, Group3Id,BrandId,Cl2, Plaza)
                                 .Where(w=> w.SA_POS.Status != Model.System.enums.Retail.POSStatus.Cancelado)
                                 .ToList()
                                 .ForEach(POS => {
                                     Lst_POS.Add(new POSReportItemsVM(POS));
                                 });
            } 
            catch { }

            ViewBag.DateStart = DateStart;
            ViewBag.DateEnd = DateEnd;
            ViewBag.RetailTypeSale = _IComboBox.GetRetailTypeSale(CurrentCompanyId, true, IsRol_Pos_Retiro, IsRol_Pos_Admin_Retiro);
            ViewBag.Customers = _IComboBox.GetCustomer(CurrentCompanyId, true, true);
            ViewBag.Group = _IComboBox.GetGroup(CurrentCompanyId , true);

            ViewBag.Paymethods = _IComboBox.GetRetailPaymentMethod(CurrentCompanyId, true, true);
            ViewBag.Brand = _IComboBox.GetBrands(CurrentCompanyId, true);
            ViewBag.Cl2 = _IComboBox.GetArt_Classification_2(CurrentCompanyId, true);
            ViewBag.Plaza = _IComboBox.GetPlaza(CurrentCompanyId, true);

            ViewBag.UserAdmin = UserAdmin;
            return View(Lst_POS);
        }

        #region Ajax

        public ActionResult GetStateForCountry(int CountryId)
        {
            try
            {
                return Json(_IComboBox.GetState(CountryId, true));
            }
            catch { return Json(0); }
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

                if (User.IsInRole("Vendedor"))
                {
                    return Json(new List<SelectListItem>());

                }
                else if (User.IsInRole("Supervisor"))
                {
                    return Json(_IComboBox.GetPlaza(CurrentCompanyId, true).Where(w=> w.Value == CurrentUserPlazaId+""));
                }

                return Json(_IComboBox.GetPlaza(CurrentCompanyId, true));
            }
            catch { return Json(0); }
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
        #endregion

        #region excel

        public ActionResult GetExcelPOSbyArticleGroup(DateTime DateStart, DateTime DateEnd, int? RetailTypeSale, int? BranchOfficeId, int? CustomerId, string Folio, int? GroupId, int? SubgroupId, int? Group3Id,
                                              int? BrandId, int? Cl2, int? Plaza)
        {
            List<POSReportItemsVM> Lst_POS = new List<POSReportItemsVM>();
            bool UserAdmin = false;
            int? UserId = null;



            try
            {
                DataTable dt = new DataTable();

                dt.Columns.Add(Resource.Ticket, typeof(string));
                dt.Columns.Add(Resource.Status, typeof(string));
                dt.Columns.Add(Resource.Article, typeof(string));
                dt.Columns.Add(Resource.TypeSale, typeof(string));
                dt.Columns.Add(Resource.Reference, typeof(string));
                dt.Columns.Add(Resource.Customer, typeof(string));
                dt.Columns.Add(Resource.Date, typeof(DateTime));
                dt.Columns.Add(Resource.Seller, typeof(string));
                dt.Columns.Add(Resource.Plaza, typeof(string));
                dt.Columns.Add(Resource.BranchOffice, typeof(string));
                dt.Columns.Add(Resource.Quantity, typeof(double));
                dt.Columns.Add(Resource.Prices, typeof(decimal));
                dt.Columns.Add(Resource.Total, typeof(decimal));
                dt.Columns.Add(Resource.Invoice, typeof(string));

                UserAdmin = (User.IsInRole("Admin") || User.IsInRole("POS_Supervisor"));

                var DataPOS = _SA_POSItemsRepository.GetPOSItems(DateStart, DateEnd, UserId, CustomerId, RetailTypeSale, CurrentCompanyId, BranchOfficeId, Folio, UserAdmin, CurrentUserPlazaId, GroupId, SubgroupId, Group3Id, BrandId, Cl2, Plaza)
                                .Where(w => w.SA_POS.Status != Model.System.enums.Retail.POSStatus.Cancelado)
                                .Select(POS => new POSReportItemsVM(POS))
                                .ToList();


                    foreach (var item in DataPOS.OrderBy(x => x.Folio))
                    {
                        dt.Rows.Add(
                            item.Folio,
                            item.StatusName,
                            item.ItemDescription,
                            item.RetailTypeSale,
                            item.SA_POS_OriginFolio,
                            item.Cat_Customer,
                            item.CreatedDate,
                            item.CreatedUserName,
                            item.Plaza,
                            item.BranchOffice,
                            item.Quantity,
                            item.Price,
                            item.Total,
                            item.RequireInvoice ? Resource.Yes : Resource.No
                        );
                    }


                string FileName = string.Format("{0}", Resource.SalesWithArticle +" "+Resource.Group);
                var FileBytes = Utilities.DataTableToExcel(dt, FileName, true);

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

        public ActionResult GetExcelPOSbyArticle(DateTime DateStart, DateTime DateEnd, int? Brand, int? Cl1, int? Cl2, int? RetailTypeSale, int? BranchOfficeId, int? CustomerId, int? Plaza, string Folio, int? Group, int? SubgroupId, int? Group3Id)
        {


            var CompanyData = _CompanyRepository.GetSingle(a => a.Id == CurrentCompanyId);
            var RFC = CompanyData.RFC;
            var Paymethods = _RetailPaymentMethodRepository.FindBy(x => x.Cat_CompanyId_FK == CurrentCompanyId && x.Active).ToList();
            try { 
                int? PlazaId = null, ZonaId = null;
                if (!User.IsInRole("POS_Reportes"))
                {
                    if (User.IsInRole("POS_Vendedor"))
                        BranchOfficeId = CurrentUserWarehouseId;
                 
                    if (User.IsInRole("POS_Supervisor"))
                        PlazaId = CurrentUserPlazaId;
                    if (User.IsInRole("POS_Coordinador"))
                        ZonaId = CurrentUserZoneId;
                }

                int? FinalPlazaId = PlazaId ?? Plaza;


                var GetPos=   _SA_POSItemsRepository.GetPOSItemsForReportPOSbyArticle(DateStart, DateEnd, Brand, Cl1, Cl2, RetailTypeSale, BranchOfficeId, CustomerId, Folio, Group, SubgroupId, Group3Id, FinalPlazaId, CurrentCompanyId,false)
                                    .ToList();
                string FileName = string.Format("Analisis de Ventas");
                var FileBytes = Web.Helpers.DownloadReports.Sales.POSReports.GetExcelItems(GetPos, Paymethods, RFC);
                if (FileBytes == null)
                    return Content("No file name provided");
                else
                    return File(FileBytes, System.Net.Mime.MediaTypeNames.Application.Octet, string.Format("{0}.xlsx", FileName));
            }
            catch
            {
                return Content(Resource.AnUnexpectedError);
            }
        }

        ///ventas por cantidad 
        ///
        public ActionResult GetExcelPosBranchSale(DateTime DateStart,
            DateTime DateEnd,
            int? Zone, int? Division,
            int? State, int? City,
            int? Plaza, int? BranchClassification,
            int? RetailTypeSale, int? Customers,
            int? BranchType,
            int? Article, int? Group, int? SubGroup, int? Group3Id)
        {
            try
            {
                List<PosBranchSaleVM> Result = new List<PosBranchSaleVM>();
              
                int? Warehouse = null;
                DateEnd = DateEnd.Date.AddDays(1);

                if (User.IsInRole("POS_Vendedor") || User.IsInRole("POS_Supervisor") || User.IsInRole("POS_Coordinador"))
                {
                    ViewBag.Plaza = _IComboBox.GetPlaza(CurrentCompanyId, true).Where(w => w.Value == CurrentUserPlazaId + "");
                    ViewBag.Zone = _IComboBox.GetZone(CurrentCompanyId, true).Where(w => w.Value == CurrentUserZoneId + "");
                }

               

                    if (User.IsInRole("POS_Supervisor"))
                    {
                        Plaza = CurrentUserPlazaId;
                    }
                    else if (User.IsInRole("POS_Vendedor"))
                    {
                        Warehouse = CurrentUserWarehouseId;
                    }
                    else if (User.IsInRole("POS_Coordinador"))
                    {
                        Zone = CurrentUserZoneId;
                    }

                Result = _WarehouseItemRepository.GetAll().Where(w => w.Warehouse.Cat_CompanyId_FK == CurrentCompanyId
                    && (Zone == null || w.Warehouse.Cat_ZoneId_FK == Zone)
                    && (Division == null || w.Warehouse.Cat_DivisionId_FK == Division)
                    && (Plaza == null || w.Warehouse.Cat_PlazaId_FK == Plaza)
                    && (State == null || w.Warehouse.City.Cat_StateId_FK == State)
                    && (City == null || w.Warehouse.Cat_CityId_FK == City)
                    && (BranchClassification == null || w.Warehouse.Cat_BranchClassificationId_FK == BranchClassification)
                    && (BranchType == null || w.Warehouse.Cat_BranchTypeId_FK == BranchType)
                    && (Article == null || w.Cat_ArticleId_FK == Article)
                    && (Group == null || w.Article.SubGroup.Cat_GroupId_FK == Group)
                    && (SubGroup == null || w.Article.Cat_SubgroupId_FK == SubGroup)
                    && (Group3Id == null || w.Article.Cat_ThirdGroupId_FK == Group3Id)
                    && (Warehouse == null || w.WHS_WarehouseId_FK == Warehouse)
                    && w.Warehouse.BranchType.Code == "2"
                    && w.Quantity != 0)
                    .Select(s => new PosBranchSaleVM
                    {
                        Branch = (s.Warehouse.Code + " | " + s.Warehouse.Name),
                        ArtcileId = s.Article.Id,
                        BranchId = s.Warehouse.Id,
                        Artcile = s.Article.Code + " | " + s.Article.Name,
                        StockCount = s.Quantity,
                        CodeArtcile = s.Article.Code,
                        NameArtcile = s.Article.Name,
                        Descrption = s.Article.Description,
                        DescriptionArticlePOS = s.Article.Name + "-" +
                        (s.Article.Classification_2 == null ? "" : s.Article.Classification_2.Name) + "-" +
                        s.Article.Description + "-" +
                        (s.Article.Cat_Brand == null ? "" : s.Article.Cat_Brand.Name)


                        // public string GetFullName_POSAnalisis { get { return string.Format("{0}-{1}-{2}-{3}", this.Name, this.Classification_2?.Name, this.Description, this.Cat_Brand?.Name); } }

                        }).ToList();

                    var Ventas = _SA_POSItemsRepository.GetAll().Where(w => w.SA_POS.Warehouse.Cat_CompanyId_FK == CurrentCompanyId
                         && (w.SA_POS.Created_Date >= DateStart && w.SA_POS.Created_Date <= DateEnd)
                         && (Zone == null || w.SA_POS.Warehouse.Cat_ZoneId_FK == Zone)
                         && (Division == null || w.SA_POS.Warehouse.Cat_DivisionId_FK == Division)
                         && (Plaza == null || w.SA_POS.Warehouse.Cat_PlazaId_FK == Plaza)
                         && (State == null || w.SA_POS.Warehouse.City.Cat_StateId_FK == State)
                         && (City == null || w.SA_POS.Warehouse.Cat_CityId_FK == City)
                         && (RetailTypeSale == null || w.SA_POS.RetailTypeSaleId_FK == RetailTypeSale)
                         && (Customers == null || w.SA_POS.Cat_CustomerId_FK == Customers)
                         && (w.SA_POS.Status != Model.System.enums.Retail.POSStatus.Cancelado)
                         && (BranchClassification == null || w.SA_POS.Warehouse.Cat_BranchClassificationId_FK == BranchClassification)
                         && (BranchType == null || w.SA_POS.Warehouse.Cat_BranchTypeId_FK == BranchType)
                         && (Article == null || w.Cat_ItemId_FK == Article)
                         && (Group == null || w.Article.SubGroup.Cat_GroupId_FK == Group)
                         && (SubGroup == null || w.Article.Cat_SubgroupId_FK == SubGroup)
                         && (Group3Id == null || w.Article.Cat_ThirdGroupId_FK == Group3Id)
                         && (Warehouse == null || w.SA_POS.Cat_BranchOfficeId_FK == Warehouse)
                         && w.SA_POS.Warehouse.BranchType.Code == "2")
                          .GroupBy(g => new { g.Cat_ItemId_FK, g.SA_POS.Cat_BranchOfficeId_FK })
                          .Select(s => new PosBranchSaleVM
                          {
                              Branch = s.Max(b => b.SA_POS.Warehouse.Code + " | " + b.SA_POS.Warehouse.Name),
                              ArtcileId = s.Max(a => a.Article.Id),
                              BranchId = s.Max(a => a.SA_POS.Warehouse.Id),
                              Artcile = s.Max(a => a.Article.Code + " | " + a.Article.Name),
                              SaleCount = s.Sum(sc => sc.Quantity),
                              CodeArtcile = s.Max(a => a.Article.Code),
                              NameArtcile = s.Max(a => a.Article.Name),
                              Descrption = s.Max(a => a.Article.Description),

                              DescriptionArticlePOS = s.Max(a => a.Article.Name + "-"
                                                                //+ (a.Article.Classification_1 == null ? "" : a.Article.Classification_1.Name) + "-"
                                                                + (a.Article.Classification_2 == null ? "" : a.Article.Classification_2.Name) + "-"
                                                                + a.Article.Description + "-"
                                                                + (a.Article.Cat_Brand==null?"": a.Article.Cat_Brand.Name))

                          }).ToList();

                    List<int> ArticleList = Ventas.Select(s => s.ArtcileId).ToList();
                    List<int> ArticleList_Stock = Result.Select(s => s.ArtcileId).ToList();

                    foreach (var stock in Result.Where(w => ArticleList.Contains(w.ArtcileId)))
                    {
                        stock.SaleCount = Ventas.Where(w => w.BranchId == stock.BranchId && w.ArtcileId == stock.ArtcileId).Sum(s => s.SaleCount);
                    }
                    Result.AddRange(Ventas.Where(w => !ArticleList_Stock.Contains(w.ArtcileId)));


                    string FileName = string.Format("Venta por Cantidad");


                    var FileBytes = Web.Helpers.DownloadReports.Sales.POSReports.GetExcelItemsByBranchSale(Result);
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

        public ActionResult GetExcelPOSbyPaymethod(DateTime DateStart, DateTime DateEnd, int? RetailTypeSale, int? BranchOfficeId, int? CustomerId, string Folio)
        {


            //ViewBag.Paymethods = _IComboBox.GetRetailPaymentMethod(CurrentCompanyId, true, true);
            var Paymethods = _RetailPaymentMethodRepository.FindBy(x => x.Cat_CompanyId_FK == CurrentCompanyId && x.Active).ToList();

            try
            {
                List<POSReportVM> Lst_POS = new List<POSReportVM>();

                bool UserAdmin = false;
                int? UserId = null;
                int? ZoneId = null;
              

                int? PlazaId = null, ZonaId = null;

                UserAdmin = (User.IsInRole("POS_Coordinador") || User.IsInRole("Admin") || User.IsInRole("POS_Supervisor") || User.IsInRole("POS_Admin"));

                if (User.IsInRole("POS_Vendedor"))
                    BranchOfficeId = CurrentUserWarehouseId;
                
                if (User.IsInRole("POS_Supervisor"))
                    PlazaId = CurrentUserPlazaId;
                if (User.IsInRole("POS_Coordinador"))
                    ZonaId = CurrentUserZoneId;



                var POS=_SA_POSRepository.GetPOs(DateStart, DateEnd, CurrentCompanyId, UserId, CustomerId, RetailTypeSale, BranchOfficeId, PlazaId, ZonaId, Folio, null, null, null,null)
                                  .ToList();
                string FileName = string.Format("Ventas con método de pago");

                var FileBytes = Web.Helpers.DownloadReports.Sales.POSReports.GetExcelItemsPOSbyPaymethod(POS, Paymethods);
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

        #endregion



        #region SORIANA
        public ActionResult POSBySoriana()
        {
            DateTime DateStart = DateTime.Now.Date;
            DateTime DateEnd = DateTime.Now;
            List<POSBySorianaVM> Lst_POS = new List<POSBySorianaVM>();
            ViewBag.BranchOffices = _IComboBox.GetWarehouse(CurrentCompanyId, true);
            int? PlazaId = null, ZonaId = null, BranchOfficeId = null;
            var CompanyData = _CompanyRepository.GetSingle(a => a.Id == CurrentCompanyId);
            bool UserAdmin = User.IsInRole("POS_Coordinador") || User.IsInRole("Admin") || User.IsInRole("POS_Supervisor") || User.IsInRole("POS_Admin");
            bool IsRol_Pos_Retiro = User.IsInRole("Admin") || User.IsInRole("POS_Retiro");
            bool IsRol_Pos_Admin_Retiro = User.IsInRole("Admin") || User.IsInRole("POS_Admin_Retiro");
            if (!User.IsInRole("POS_Reportes"))
            {
                if (User.IsInRole("POS_Vendedor"))
                    BranchOfficeId = CurrentUserWarehouseId;
                if (User.IsInRole("POS_Supervisor"))
                    PlazaId = CurrentUserPlazaId;
                if (User.IsInRole("POS_Coordinador"))
                    ZonaId = CurrentUserZoneId;
            }


            ViewBag.BranchOffices = _IComboBox.GetWarehouse(CurrentCompanyId, true, null, PlazaId, ZonaId, BranchOfficeId,true);
            ViewBag.DateStart = DateStart;
            ViewBag.DateEnd = DateEnd;
            ViewBag.RetailTypeSale = _IComboBox.GetRetailTypeSale2(CurrentCompanyId, true, IsRol_Pos_Retiro, IsRol_Pos_Admin_Retiro,true);
            ViewBag.Group = _IComboBox.GetGroup(CurrentCompanyId, true);
            ViewBag.Plaza = _IComboBox.GetPlaza(CurrentCompanyId, true);
            ViewBag.Customers = _IComboBox.GetCustomer(CurrentCompanyId, true, true);
            ViewBag.UserAdmin = UserAdmin;
            ViewBag.Paymethods = _IComboBox.GetRetailPaymentMethod(CurrentCompanyId, true, true);
            ViewBag.Brands = _IComboBox.GetBrands(CurrentCompanyId, true);
            ViewBag.Cl1 = _IComboBox.GetArt_Classification_1(CurrentCompanyId, true);
            ViewBag.Cl2 = _IComboBox.GetArt_Classification_2(CurrentCompanyId, true);
            ViewBag.RFC = CompanyData.RFC;
            return View(Lst_POS);
        }

        [ValidateAntiForgeryToken]
        [HttpPost]
        public ActionResult POSBySoriana(DateTime DateStart, DateTime DateEnd, int? Brand, int? RetailTypeSale, int? Cl1, int? Cl2,
                                         int? BranchOfficeId, int? CustomerId, int? Plaza, string Folio, int? Group, int? SubgroupId, int? Group3Id)
        {
            List<POSBySorianaVM> Lst_POS = new List<POSBySorianaVM>();
            bool UserAdmin = false;
            bool IsRol_Pos_Retiro = User.IsInRole("Admin") || User.IsInRole("POS_Retiro");
            bool IsRol_Pos_Admin_Retiro = User.IsInRole("Admin") || User.IsInRole("POS_Admin_Retiro");
            int? PlazaId = null, ZonaId = null;
            UserAdmin = (User.IsInRole("POS_Coordinador") || User.IsInRole("Admin") || User.IsInRole("POS_Supervisor") || User.IsInRole("POS_Admin"));
            var CompanyData = _CompanyRepository.GetSingle(a => a.Id == CurrentCompanyId);
            if (!User.IsInRole("POS_Reportes"))
            {
                if (User.IsInRole("POS_Vendedor"))
                    BranchOfficeId = CurrentUserWarehouseId;
                {
                    ViewBag.Plaza = _IComboBox.GetPlaza(CurrentCompanyId, true).Where(w => w.Value == CurrentUserPlazaId + "");
                }
                if (User.IsInRole("POS_Supervisor"))
                    PlazaId = CurrentUserPlazaId;
                if (User.IsInRole("POS_Coordinador"))
                    ZonaId = CurrentUserZoneId;
            }

            int? FinalPlazaId = PlazaId ?? Plaza;



            _SA_POSRepository.GetPOSItemsForReportPOSbyArticleSoriana(DateStart, DateEnd, Brand, Cl1, Cl2, RetailTypeSale, BranchOfficeId, CustomerId, Folio, Group, SubgroupId, Group3Id, FinalPlazaId, CurrentCompanyId,true)
                                //.Where(x => x.SA_POS.RetailTypeSale.FinancialCompanyData != null)
                                .ToList()
                                .ForEach(POS => Lst_POS.Add(new POSBySorianaVM(POS)));
            if (UserAdmin)
                BranchOfficeId = null;
            ViewBag.DateStart = DateStart;
            ViewBag.DateEnd = DateEnd;
            ViewBag.Group = _IComboBox.GetGroup(CurrentCompanyId, true);
            ViewBag.Group2 = SubgroupId;
            ViewBag.Group3 = Group3Id;
            ViewBag.Plaza = _IComboBox.GetPlaza(CurrentCompanyId, true);
            ViewBag.RetailTypeSale = _IComboBox.GetRetailTypeSale2(CurrentCompanyId, true, IsRol_Pos_Retiro, IsRol_Pos_Admin_Retiro, true);
            ViewBag.Customers = _IComboBox.GetCustomer(CurrentCompanyId, true, true);
            ViewBag.Paymethods = _IComboBox.GetRetailPaymentMethod(CurrentCompanyId, true, true);
            ViewBag.Brands = _IComboBox.GetBrands(CurrentCompanyId, true);
            ViewBag.Cl1 = _IComboBox.GetArt_Classification_1(CurrentCompanyId, true);
            ViewBag.Cl2 = _IComboBox.GetArt_Classification_2(CurrentCompanyId, true);
            ViewBag.BranchOffices = _IComboBox.GetWarehouse(CurrentCompanyId, true, null, PlazaId, ZonaId, BranchOfficeId, true);
            ViewBag.UserAdmin = UserAdmin;
            ViewBag.RFC = CompanyData.RFC;
            
            return View(Lst_POS);
        }

        public ActionResult GetExcelPOSBySoriana(DateTime DateStart, DateTime DateEnd, int? Brand, int? Cl1, int? Cl2, int? RetailTypeSale, int? BranchOfficeId, int? CustomerId, int? Plaza, string Folio, int? Group, int? SubgroupId, int? Group3Id)
        {


            var CompanyData = _CompanyRepository.GetSingle(a => a.Id == CurrentCompanyId);
            var RFC = CompanyData.RFC;
            var Paymethods = _RetailPaymentMethodRepository.FindBy(x => x.Cat_CompanyId_FK == CurrentCompanyId && x.Active).ToList();
            try
            {
                int? PlazaId = null, ZonaId = null;
                if (!User.IsInRole("POS_Reportes"))
                {
                    if (User.IsInRole("POS_Vendedor"))
                        BranchOfficeId = CurrentUserWarehouseId;

                    if (User.IsInRole("POS_Supervisor"))
                        PlazaId = CurrentUserPlazaId;
                    if (User.IsInRole("POS_Coordinador"))
                        ZonaId = CurrentUserZoneId;
                }

                int? FinalPlazaId = PlazaId ?? Plaza;


                var GetPos = _SA_POSRepository.GetPOSItemsForReportPOSbyArticleSoriana(DateStart, DateEnd, Brand, Cl1, Cl2, RetailTypeSale, BranchOfficeId, CustomerId, Folio, Group, SubgroupId, Group3Id, FinalPlazaId, CurrentCompanyId, true)
                                   // .Where(x => x.SA_POS.RetailTypeSale.FinancialCompanyData != null)
                                    .ToList();
                string FileName = string.Format("Reporte Soriana");
                var FileBytes = Web.Helpers.DownloadReports.Sales.POSReports.GetExcelPOSBySoriana(GetPos, Paymethods, RFC);
                if (FileBytes == null)
                    return Content("No file name provided");
                else
                    return File(FileBytes, System.Net.Mime.MediaTypeNames.Application.Octet, string.Format("{0}.xlsx", FileName));
            }
            catch
            {
                return Content(Resource.AnUnexpectedError);
            }
        }


        #endregion


        //// Reporte  
        /// 

        public ActionResult POSIncomeExpenseReport()
        {
            DateTime DateStart = DateTime.Now.Date;
            DateTime DateEnd = DateTime.Now;
            List<POSReportItemsVM> Lst_POS = new List<POSReportItemsVM>();
            ViewBag.BranchOffices = _IComboBox.GetWarehouse(CurrentCompanyId, true);
            int? PlazaId = null, ZonaId = null, BranchOfficeId = null;

            bool IsRol_Pos_Retiro = User.IsInRole("Admin") || User.IsInRole("POS_Retiro");
            bool IsRol_Pos_Admin_Retiro = User.IsInRole("Admin") || User.IsInRole("POS_Admin_Retiro");

            bool UserAdmin = User.IsInRole("POS_Coordinador") || User.IsInRole("Admin") || User.IsInRole("POS_Supervisor") || User.IsInRole("POS_Admin");

            if (!User.IsInRole("POS_Reportes"))
            {
                if (User.IsInRole("POS_Vendedor"))
                    BranchOfficeId = CurrentUserWarehouseId;
                if (User.IsInRole("POS_Supervisor"))
                    PlazaId = CurrentUserPlazaId;
                if (User.IsInRole("POS_Coordinador"))
                    ZonaId = CurrentUserZoneId;
            }


            ViewBag.Zone = _IComboBox.GetZone(CurrentCompanyId, true);
            ViewBag.Division = _IComboBox.GetDivision(CurrentCompanyId, true);
            ViewBag.Plaza = _IComboBox.GetPlaza(CurrentCompanyId, true);
            ViewBag.BranchOffices = _IComboBox.GetWarehouse(CurrentCompanyId, true, null, PlazaId, ZonaId, BranchOfficeId);
            ViewBag.DateStart = DateStart;
            ViewBag.DateEnd = DateEnd;
            ViewBag.RetailTypeSale = _IComboBox.GetRetailTypeSale(CurrentCompanyId, true, IsRol_Pos_Retiro, IsRol_Pos_Admin_Retiro);
            ViewBag.Group = _IComboBox.GetGroup(CurrentCompanyId, true);
            ViewBag.Customers = _IComboBox.GetCustomer(CurrentCompanyId, true, true);
            ViewBag.UserAdmin = UserAdmin;
            ViewBag.Paymethods = _IComboBox.GetRetailPaymentMethod(CurrentCompanyId, true, true);
            return View(Lst_POS);
        }

        [ValidateAntiForgeryToken]
        [HttpPost]
        public ActionResult POSIncomeExpenseReport(DateTime DateStart, DateTime DateEnd, int? RetailTypeSale, int? BranchOfficeId,
            int? CustomerId, string Folio, int? Group, int? SubgroupId, int? Group3Id
            , int? Division, int? Zone, int? Plaza)
        {
            List<POSReportItemsVM> Lst_POS = new List<POSReportItemsVM>();
            bool IsRol_Pos_Retiro = User.IsInRole("Admin") || User.IsInRole("POS_Retiro");
            bool IsRol_Pos_Admin_Retiro = User.IsInRole("Admin") || User.IsInRole("POS_Admin_Retiro");
            ViewBag.BranchOffices = _IComboBox.GetWarehouse(CurrentCompanyId, true, null, null, null, null);

            _SA_POSItemsRepository.GetPOSItemsForReportPOSbyArticleGroupIE(DateStart, DateEnd, RetailTypeSale, BranchOfficeId, CustomerId,
                Folio, Group, SubgroupId, Group3Id, Plaza, CurrentCompanyId, Zone, Division)
                                .ToList()
                                .ForEach(POS => Lst_POS.Add(new POSReportItemsVM(POS, true)));


            _CFDI_InvoiceItemRepository.GetCFDI_InvoiceItemsForMayoreo(DateStart, DateEnd, RetailTypeSale, BranchOfficeId, CustomerId,
                Folio, Group, SubgroupId, Group3Id, Plaza, CurrentCompanyId, Zone, Division)
                                .ToList()
                                .ForEach(POS => Lst_POS.Add(new POSReportItemsVM(POS, true)));

            ViewBag.Zone = _IComboBox.GetZone(CurrentCompanyId, true);
            ViewBag.Division = _IComboBox.GetDivision(CurrentCompanyId, true);
            ViewBag.Plaza = _IComboBox.GetPlaza(CurrentCompanyId, true);
            ViewBag.DateStart = DateStart;
            ViewBag.DateEnd = DateEnd;
            ViewBag.Group = _IComboBox.GetGroup(CurrentCompanyId, true);
            ViewBag.Group2 = SubgroupId;
            ViewBag.Group3 = Group3Id;
            ViewBag.RetailTypeSale = _IComboBox.GetRetailTypeSale(CurrentCompanyId, true, IsRol_Pos_Retiro, IsRol_Pos_Admin_Retiro);
            ViewBag.Customers = _IComboBox.GetCustomer(CurrentCompanyId, true, true);
            ViewBag.Paymethods = _IComboBox.GetRetailPaymentMethod(CurrentCompanyId, true, true); 
            return View(Lst_POS);
        } 
        public ActionResult GetExcelPOSIncomeExpenseReport(DateTime DateStart, DateTime DateEnd, int? RetailTypeSale, int? BranchOfficeId,
            int? CustomerId, string Folio, int? Group, int? SubgroupId, int? Group3Id
            , int? Division, int? Zone, int? Plaza)
        { 
            try
            {   
                   var POS=  _SA_POSItemsRepository.GetPOSItemsForReportPOSbyArticleGroupIE(DateStart, DateEnd, RetailTypeSale, BranchOfficeId, CustomerId,
                    Folio, Group, SubgroupId, Group3Id, Plaza, CurrentCompanyId, Zone, Division)
                                    .ToList() ;


                var Inv = _CFDI_InvoiceItemRepository.GetCFDI_InvoiceItemsForMayoreo(DateStart, DateEnd, RetailTypeSale, BranchOfficeId, CustomerId,
                    Folio, Group, SubgroupId, Group3Id, Plaza, CurrentCompanyId, Zone, Division)
                                    .ToList();

                string FileName = string.Format("Reporte Ingreso y Costos (Estado de resultados)");

                var FileBytes = Web.Helpers.DownloadReports.Sales.POSReports.GetExcelPOSIncomeExpenseReport(POS, Inv);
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

        #region Pos by Tag
        public ActionResult POSByTag()
        {
            DateTime DateStart = DateTime.Now.Date;
            DateTime DateEnd = DateTime.Now;
            List<POSByTagVM> Lst_POS = new List<POSByTagVM>();
            List<string> TSCode = new List<string>
            {
                "VTAPAYJOY",
                "VTALP",
                "VTACTOTAL"
            };

            ViewBag.BranchOffices = _IComboBox.GetWarehouse(CurrentCompanyId, true);
            ViewBag.TypeBranchOffice = _IComboBox.GetBranchType(CurrentCompanyId, true);
            ViewBag.BranchOffices = _IComboBox.GetWarehouse(CurrentCompanyId, true, null, null, null, null);
            ViewBag.DateStart = DateStart;
            ViewBag.DateEnd = DateEnd; 
            ViewBag.Paymethods = _IComboBox.GetRetailPaymentMethod(CurrentCompanyId, true, true);
            ViewBag.TypeSale = _IComboBox.GetRetailTypeSaleCodes(CurrentCompanyId, true, TSCode);
            return View(Lst_POS);
        }

        [ValidateAntiForgeryToken]
        [HttpPost]
        public ActionResult POSByTag(DateTime DateStart, DateTime DateEnd,  int? TypeBranchId, int? BranchOfficeId, int? TypeSaleId, string Folio)
        {
            List<POSByTagVM> Lst_POS = new List<POSByTagVM>();
            List<string> TSCode = new List<string>
            {
                "VTAPAYJOY",
                "VTALP",
                "VTACTOTAL"
            };

            Lst_POS=_SA_POSRepository.FindBy(w =>
                                            (w.Created_Date >= DateStart && w.Created_Date <= DbFunctions.AddDays(DateEnd, 1) || w.SA_POSCreditPayJoy.TAG == Folio) &&
                                            (TSCode.Contains(w.RetailTypeSale.Code)) && 
                                            (w.Warehouse.Cat_BranchTypeId_FK == TypeBranchId || TypeBranchId == null) && 
                                            (w.Cat_BranchOfficeId_FK == BranchOfficeId || BranchOfficeId == null) && 
                                            (w.RetailTypeSaleId_FK == TypeSaleId || TypeSaleId == null) && 
                                            (w.SA_POSCreditPayJoy.TAG == Folio || Folio == "" || Folio == null))
                                    .AsNoTracking()
                                    .ToList()
                                    .Select(a => new POSByTagVM(a)).ToList();
                                



            ViewBag.BranchOffices = _IComboBox.GetWarehouse(CurrentCompanyId, true, null, null, null, null);
            ViewBag.TypeBranchOffice = _IComboBox.GetBranchType(CurrentCompanyId, true);
            ViewBag.DateStart = DateStart;
            ViewBag.DateEnd = DateEnd; 
            ViewBag.Paymethods = _IComboBox.GetRetailPaymentMethod(CurrentCompanyId, true, true);
            ViewBag.TypeSale = _IComboBox.GetRetailTypeSaleCodes(CurrentCompanyId, true, TSCode);
            return View(Lst_POS);
        }

        public ActionResult POSByTagDetail(int Id)
        {
            POSByTagVM POS = new POSByTagVM();
            try
            {
                List<POSByTagVM> SA_POSMonthlyPayment = new List<POSByTagVM>();

                var Sale = _SA_POSRepository.FindBy(w => w.Id == Id && w.Cat_CompanyId_FK==CurrentCompanyId)
                                            .AsNoTracking()
                                            .FirstOrDefault();

                SA_POSMonthlyPayment = _SA_POSRepository.FindBy(w => w.SA_POSMonthlyPayment.Tag == Sale.SA_POSCreditPayJoy.TAG && 
                                                                     w.Status != Model.System.enums.Retail.POSStatus.Cancelado)
                                                        .AsNoTracking()
                                                        .ToList()
                                                        .Select(a => new POSByTagVM(a))
                                                        .ToList();

                POS = new POSByTagVM(Sale)
                {
                    SA_POSMonthlyPayment = SA_POSMonthlyPayment
                };

                

            }
            catch
            { }
            return View(POS);
        }
        public ActionResult GetExcelPOSByTag(DateTime DateStart, DateTime DateEnd,  int? TypeBranchId, int? BranchOfficeId, int? TypeSaleId, string Folio)
        {
            try
            {
                List<POSByTagVM> Lst_POS = new List<POSByTagVM>();
                List<POSByTagVM> SA_POSMonthlyPayment = new List<POSByTagVM>();
                List<string> TSCode = new List<string>
                {
                    "VTAPAYJOY",
                    //TSCode.Add("VTALP");
                    "VTACTOTAL"
                };

                Lst_POS = _SA_POSRepository.FindBy(w => w.Created_Date >= DateStart && w.Created_Date <= DbFunctions.AddDays(DateEnd, 1)
                                 && (TSCode.Contains(w.RetailTypeSale.Code))
                                 && w.Status != Model.System.enums.Retail.POSStatus.Cancelado
                                 && (w.Warehouse.Cat_BranchTypeId_FK == TypeBranchId || TypeBranchId == null)
                                 && (w.Cat_BranchOfficeId_FK == BranchOfficeId || BranchOfficeId == null)
                                 && (w.RetailTypeSaleId_FK == TypeSaleId || TypeSaleId == null)
                                 && (w.SA_POSCreditPayJoy.TAG == Folio || Folio == "" || Folio == null))
                    .AsNoTracking()
                    .ToList()
                    .Select(a => new POSByTagVM(a))
                    .ToList();


                var Tags = Lst_POS.Where(w => !string.IsNullOrEmpty(w.Tag))
                                            .Select(s => s.Tag)
                                            .Distinct();



                SA_POSMonthlyPayment = _SA_POSRepository.FindBy(w => Tags.Contains(w.SA_POSMonthlyPayment.Tag) &&
                                                                 w.Status != Model.System.enums.Retail.POSStatus.Cancelado)
                                                        .OrderBy(b => b.Created_Date)
                                                        .AsNoTracking()
                                                        .ToList()
                                                        .Select(a => new POSByTagVM(a))
                                                        .ToList();

                List<string> TagsPayment = SA_POSMonthlyPayment.Where(w =>!string.IsNullOrEmpty( w.Tag))
                                                                .Select(s => s.Tag)
                                                                .Distinct()
                                                                .ToList();


                foreach (var tag in Lst_POS.Where(w=> TagsPayment.Contains(w.Tag)))
                {
                    tag.SA_POSMonthlyPayment = new List<POSByTagVM>(); 
                    tag.SA_POSMonthlyPayment.AddRange(SA_POSMonthlyPayment.Where(w=> w.Tag== tag.Tag));
                }


                string FileName = string.Format("POS Reporte PayJoy con Venta PJ TAG Pagos PJ semanales");

                var FileBytes = Web.Helpers.DownloadReports.Sales.POSReports.GetExcelPOSByTag(Lst_POS);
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

        #endregion





        public ActionResult POSByEcommerce(string GenerateTicketId)
        {




            //ViewBag.ActionMenuUrl = "/Sales/POSReports/POSByEcommerce";
            //ViewBag.ActionMenuOperation = "Detail";

            DateTime DateStart = DateTime.Now.Date;
            DateTime DateEnd = DateTime.Now.Date;
            List<POSVM> Lst_POS = new List<POSVM>();
            bool UserAdmin = false;
            bool IsRol_Pos_Retiro = User.IsInRole("Admin") || User.IsInRole("POS_Retiro") || User.IsInRole("POS_Admin");
            bool IsRol_Pos_Admin_Retiro = User.IsInRole("Admin") || User.IsInRole("POS_Admin_Retiro") || User.IsInRole("POS_Admin");


            int? PlazaId = null, ZonaId = null, BranchOfficeId = null, UserId = null;

            UserAdmin = (User.IsInRole("POS_Coordinador") || User.IsInRole("Admin") || User.IsInRole("POS_Supervisor") || User.IsInRole("POS_Admin"));

            if (User.IsInRole("POS_Vendedor") || User.IsInRole("CKT_Vendedor"))
                BranchOfficeId = CurrentUserWarehouseId;
            if (User.IsInRole("POS_Supervisor"))
                PlazaId = CurrentUserPlazaId;
            if (User.IsInRole("POS_Coordinador"))
                ZonaId = CurrentUserZoneId;

            bool DaysAgo = User.IsInRole("Rol_DiasAtras");
            if (DaysAgo)
            {
                var Days = int.Parse(_ParameterRepository.GetParameter("Admin", "DefaultRol_DiasAtras"));
                DateStart = DateTime.Today.AddDays(-Days);
            }


            var CompanyData = _CompanyRepository.GetSingle(a => a.Id == CurrentCompanyId);

            if (User.IsInRole("POS_Supervisor") || User.IsInRole("POS_Vendedor") || User.IsInRole("POS_Coordinador"))
            {

                var MaximumDaysSwapPayJoy = CompanyData.CompanyConfigPOS.MaximumDaysSwapPayJoy;

                var OnlineOrderOverdueWarningDays = CompanyData.CompanyConfigPOS.OnlineOrderOverdueWarningDays;

                var PosData = _SA_POSRepository.GetPOs(DateStart, DateEnd, CurrentCompanyId, UserId, null, 32, BranchOfficeId, PlazaId, ZonaId, "", null, null, null, null);

                foreach (var POS in PosData)
                    Lst_POS.Add(new POSVM(POS, MaximumDaysSwapPayJoy, OnlineOrderOverdueWarningDays) { Id_C = _sqids.Encode(POS.Id) });
            }

            ViewBag.DateStart = DateStart;
            ViewBag.DateEnd = DateEnd;
            ViewBag.RetailTypeSale = _IComboBox.GetRetailTypeSale(CurrentCompanyId, true, true, true);

            ViewBag.BranchOffices = _IComboBox.GetWarehouse(CurrentCompanyId, true, null, PlazaId, ZonaId, BranchOfficeId);

            ViewBag.Customers = _IComboBox.GetCustomer(CurrentCompanyId, true, CompanyData.CompanySystemAlteration.Branch);
            ViewBag.UserAdmin = UserAdmin;
            ViewBag.Paymethods = _IComboBox.GetRetailPaymentMethod(CurrentCompanyId, true, true);
            ViewBag.PosReturn = (User.IsInRole("POS_Dev") || User.IsInRole("Admin"));
            ViewBag.PosCancel = (User.IsInRole("POS_Cancelar") || User.IsInRole("Admin"));
            ViewBag.PosCancelPayjoy = (User.IsInRole("POS_CancelarPayJoy") || User.IsInRole("Admin"));
            ViewBag.PoscCancelApartado = (User.IsInRole("POS_CancelarApartado") || User.IsInRole("Admin"));
            ViewBag.PosSwap = (User.IsInRole("POS_Swap") || User.IsInRole("Admin"));
            ViewBag.TicketId = GenerateTicketId;

            ViewBag.MaximunDaysToCancel = CompanyData?.CompanyConfigPOS.MaximumDaysCancel;
            ViewBag.MaximumDaysCancelPayjoy = CompanyData?.CompanyConfigPOS.MaximumDaysCancelPayjoy;
            ViewBag.MaximunDaysToReturn = CompanyData?.CompanyConfigPOS.MaximumDaysReturn;
            ViewBag.CmbStatus = CbmSatus;
            ViewBag.POS_ActualizarImei = (User.IsInRole("POS_ActualizarImei") || User.IsInRole("Admin"));
            ViewBag.POS_CancelarLessPago = (User.IsInRole("POS_CancelarLessPago") || User.IsInRole("Admin"));
            ViewBag.RFC = CompanyData.RFC;

            return View(Lst_POS);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult POSByEcommerce(DateTime DateStart, DateTime DateEnd, int? BranchOfficeId, int? CustomerId, string Folio, List<POSStatus> StatusId)
        {

            //ViewBag.ActionMenuUrl = "/Sales/POSReports/POSByEcommerce";
            //ViewBag.ActionMenuOperation = "Detail";

            var CompanyData = _CompanyRepository.GetSingle(a => a.Id == CurrentCompanyId);
            ViewBag.RFC = CompanyData.RFC;
            //IEnumerable<POSVM> Lst_POS = new List<POSVM>();

            bool UserAdmin = false;
            bool IsRol_Pos_Retiro = User.IsInRole("Admin") || User.IsInRole("POS_Retiro") || User.IsInRole("POS_Admin");
            bool IsRol_Pos_Admin_Retiro = User.IsInRole("Admin") || User.IsInRole("POS_Admin_Retiro") || User.IsInRole("POS_Admin");
            int? PlazaId = null, ZonaId = null, UserId = null;

            UserAdmin = (User.IsInRole("POS_Coordinador") || User.IsInRole("Admin") || User.IsInRole("POS_Supervisor") || User.IsInRole("POS_Admin"));


            if (User.IsInRole("POS_Supervisor"))
                PlazaId = CurrentUserPlazaId;
            if (User.IsInRole("POS_Coordinador"))
                ZonaId = CurrentUserZoneId;

            if (User.IsInRole("POS_Vendedor") || User.IsInRole("CKT_Vendedor"))
                BranchOfficeId = CurrentUserWarehouseId;


            bool DaysAgo = User.IsInRole("Rol_DiasAtras");

            if (DaysAgo)
            {
                var Days = int.Parse(_ParameterRepository.GetParameter("Admin", "DefaultRol_DiasAtras"));
                DateStart = DateTime.Today.AddDays(-Days);
            }


            var MaximumDaysSwapPayJoy = CompanyData.CompanyConfigPOS.MaximumDaysSwapPayJoy;
            var OnlineOrderOverdueWarningDays = CompanyData.CompanyConfigPOS.OnlineOrderOverdueWarningDays;

            var Lst_POS = _SA_POSRepository.GetPOs(DateStart, DateEnd, CurrentCompanyId, UserId, CustomerId, 32, BranchOfficeId, PlazaId, ZonaId, Folio, null, null, null, StatusId)
                     .Select(POS => new POSVM(POS, MaximumDaysSwapPayJoy, OnlineOrderOverdueWarningDays) { Id_C = _sqids.Encode(POS.Id) });

            //foreach (var POS in PosDatas)
            //    Lst_POS.Add(new POSVM(POS, MaximumDaysSwapPayJoy) { Id_C = _sqids.Encode(POS.Id) });

            ViewBag.BranchOffices = _IComboBox.GetWarehouse(CurrentCompanyId, true, null, PlazaId, ZonaId, BranchOfficeId);

            ViewBag.DateStart = DateStart;
            ViewBag.DateEnd = DateEnd;
            ViewBag.RetailTypeSale = _IComboBox.GetRetailTypeSale(CurrentCompanyId, true, true, true);
            ViewBag.Customers = _IComboBox.GetCustomer(CurrentCompanyId, true, CompanyData.CompanySystemAlteration.Branch);

            ViewBag.Paymethods = _IComboBox.GetRetailPaymentMethod(CurrentCompanyId, true, true);
            ViewBag.PosReturn = (User.IsInRole("POS_Dev") || User.IsInRole("Admin"));
            ViewBag.PosCancel = (User.IsInRole("POS_Cancelar") || User.IsInRole("Admin"));
            ViewBag.PosCancelPayjoy = (User.IsInRole("POS_CancelarPayJoy") || User.IsInRole("Admin"));
            ViewBag.PoscCancelApartado = (User.IsInRole("POS_CancelarApartado") || User.IsInRole("Admin"));

            ViewBag.UserAdmin = UserAdmin;
            ViewBag.TicketId = null;
            ViewBag.PosSwap = (User.IsInRole("POS_Swap") || User.IsInRole("Admin"));
            ViewBag.POS_ActualizarImei = (User.IsInRole("POS_ActualizarImei") || User.IsInRole("Admin"));


            ViewBag.MaximunDaysToCancel = CompanyData?.CompanyConfigPOS.MaximumDaysCancel;
            ViewBag.MaximumDaysCancelPayjoy = CompanyData?.CompanyConfigPOS.MaximumDaysCancelPayjoy;
            ViewBag.MaximunDaysToReturn = CompanyData?.CompanyConfigPOS.MaximumDaysReturn;
            ViewBag.CmbStatus = CbmSatus;
            ViewBag.POS_CancelarLessPago = (User.IsInRole("POS_CancelarLessPago") || User.IsInRole("Admin"));

            return View(Lst_POS);
        }


        private IEnumerable<SelectListItem> CbmSatus
        {
            get
            {
                yield return new SelectListItem { Text = Resource.Ticket, Value = "1" };
                yield return new SelectListItem { Text = Resource.CapturingInvoiceData, Value = "2" };
                yield return new SelectListItem { Text = Resource.CapturingEvidence, Value = "3" };
                yield return new SelectListItem { Text = string.Format("{0} {1}", Resource.Sale, Resource.Finished), Value = "4" };
                yield return new SelectListItem { Text = Resource.Invoiced, Value = "5" };
                yield return new SelectListItem { Text = Resource.PartialCanceled, Value = "6" };
                yield return new SelectListItem { Text = Resource.Cancelled, Value = "7" };
                yield return new SelectListItem { Text = Resource.Working, Value = "8" };
                yield return new SelectListItem { Text = Resource.Layaway, Value = "9" };
                yield return new SelectListItem { Text = Resource.WaitingForPayment, Value = "12" };
                yield return new SelectListItem { Text = "Venta no procesada", Value = "14" };
                yield return new SelectListItem { Text = "Recolección pendiente", Value = "15" };

            }
        }


    }
}