using ITNS.ERP.Controllers;
using ITNS.ERP.Data.Extensions;
using ITNS.ERP.Data.Extensions.Sales.POS;
using ITNS.ERP.Data.Infrastructure;
using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Localization;
using ITNS.ERP.Model;
using ITNS.ERP.Web.Helpers;
using ITNS.ERP.Web.Helpers.MappingEntitiesToVM;
using ITNS.ERP.Web.Helpers.MappingEntitiesToVM.Sales;
using ITNS.ERP.Web.ViewModels;
using ITNS.ERP.Web.ViewModels.Sales.POS;
using ITNSPDF;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace ITNS.ERP.Web.Areas.Sales.Controllers
{
    public class POSItems_DeniedController : BaseController
    {

        #region Properties
        private readonly IEntityBaseRepository<Model.POSItems_Denied> _POSItems_DeniedRepository;
        private readonly IEntityBaseRepository<Customer> _CustomerRepository;
        private readonly IEntityBaseRepository<RetailTypeSale> _RetailTypeSaleRepository;
        private readonly IEntityBaseRepository<Article> _ArticleRepository;
        private readonly IEntityBaseRepository<WarehouseItem> _WarehouseItemRepository;
        private readonly IComboBox _IComboBox;
        #endregion

        #region Constructor

        public POSItems_DeniedController(
          IEntityBaseRepository<Model.POSItems_Denied> POSItems_DeniedRepository
        , IEntityBaseRepository<Customer> CustomerRepository
        , IEntityBaseRepository<RetailTypeSale> RetailTypeSaleRepository
        , IEntityBaseRepository<Article> ArticleRepository
        , IEntityBaseRepository<WarehouseItem> WarehouseItemRepository

        , IComboBox IComboBox
        , IUnitOfWork unitOfWork) : base(unitOfWork)
        {
            _POSItems_DeniedRepository = POSItems_DeniedRepository;
            _CustomerRepository = CustomerRepository;
            _IComboBox = IComboBox;
            _RetailTypeSaleRepository = RetailTypeSaleRepository;
            _ArticleRepository = ArticleRepository;
            _WarehouseItemRepository = WarehouseItemRepository;
        }

        #endregion


        #region actions
        // GET: Sales/POSItems_Denied
        public ActionResult Index()
        {

            bool IsRol_Pos_Retiro = User.IsInRole("Admin") || User.IsInRole("POS_Retiro");
            bool IsRol_Pos_Admin_Retiro = User.IsInRole("Admin") || User.IsInRole("POS_Admin_Retiro");
            ViewBag.BranchOffices = _IComboBox.GetWarehouse(CurrentCompanyId, true);
            ICollection<POSItems_DeniedVM> Result = new List<POSItems_DeniedVM>();
            DateTime DateStart = DateTime.Now.AddDays(-5);
            DateTime DateEnd = DateTime.Now;
            try
            {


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


                _POSItems_DeniedRepository.GetItems_Denied(DateStart, DateEnd, null, CurrentCompanyId, BranchOfficeId, PlazaId, ZonaId)
                        .ToList()
                        .ForEach(item => Result.Add(new POSItems_DeniedVM(item)));


                ViewBag.BranchOffices = _IComboBox.GetWarehouse(CurrentCompanyId, true, null, PlazaId, ZonaId, BranchOfficeId);

            }
            catch (Exception)
            {

                throw;
            }
            ViewBag.Customer = _IComboBox.GetCustomer(CurrentCompanyId, true);
            //ViewBag.BranchOffices = _IComboBox.GetWarehouse(CurrentCompanyId, true);

            ViewBag.DateStart = DateStart;
            ViewBag.DateEnd = DateEnd;
            ViewBag.RetailTypeSale = _IComboBox.GetRetailTypeSale(CurrentCompanyId, true, IsRol_Pos_Retiro, IsRol_Pos_Admin_Retiro);


            //ViewBag.ActionMenuUrl = "/Sales/POSItems_Denied/Index";
            //ViewBag.ActionMenuOperation = "Detail";
            GetViewBags();
            return View(Result);

        }


        [HttpPost]
        [ValidateAntiForgeryToken]

        public ActionResult Index(DateTime DateStart, DateTime DateEnd, int? CustomerId, int? WarehouseId)
        {

            bool IsRol_Pos_Retiro = User.IsInRole("Admin") || User.IsInRole("POS_Retiro");
            bool IsRol_Pos_Admin_Retiro = User.IsInRole("Admin") || User.IsInRole("POS_Admin_Retiro");
            ViewBag.BranchOffices = _IComboBox.GetWarehouse(CurrentCompanyId, true);
            ICollection<POSItems_DeniedVM> Result = new List<POSItems_DeniedVM>();
          
            try
            {
                bool UserAdmin = false;
                int? PlazaId = null, ZonaId = null, UserId = null;

                UserAdmin = (User.IsInRole("POS_Coordinador") || User.IsInRole("Admin") || User.IsInRole("POS_Supervisor") || User.IsInRole("POS_Admin"));

                if (User.IsInRole("POS_Vendedor"))
                {
                    //UserId = CurrentUserId;
                    WarehouseId = CurrentUserWarehouseId;
                }
                if (User.IsInRole("POS_Supervisor"))
                    PlazaId = CurrentUserPlazaId;
                if (User.IsInRole("POS_Coordinador"))
                    ZonaId = CurrentUserZoneId;


                _POSItems_DeniedRepository.GetItems_Denied(DateStart, DateEnd, CustomerId, CurrentCompanyId, WarehouseId, PlazaId, ZonaId)
                        .ToList()
                        .ForEach(item => Result.Add(new POSItems_DeniedVM(item)));


            }
            catch (Exception)
            {
                throw;
            }
            ViewBag.Customer = _IComboBox.GetCustomer(CurrentCompanyId, true);
            //ViewBag.BranchOffices = _IComboBox.GetWarehouse(CurrentCompanyId, true);
            
            ViewBag.DateStart = DateStart;
            ViewBag.DateEnd = DateEnd;
            ViewBag.RetailTypeSale = _IComboBox.GetRetailTypeSale(CurrentCompanyId, true, IsRol_Pos_Retiro, IsRol_Pos_Admin_Retiro);
            GetViewBags();
            ViewBag.ActionMenuUrl = "/Sales/POSItems_Denied/Index";
            ViewBag.ActionMenuOperation = "Detail";
            return View(Result);

        }

        public ActionResult ItemsDeniedWithExistence()
        {

            bool IsRol_Pos_Retiro = User.IsInRole("Admin") || User.IsInRole("POS_Retiro");
            bool IsRol_Pos_Admin_Retiro = User.IsInRole("Admin") || User.IsInRole("POS_Admin_Retiro");
            ViewBag.BranchOffices = _IComboBox.GetWarehouse(CurrentCompanyId, true);
            ICollection<POSItems_Denied2VM> Result = new List<POSItems_Denied2VM>();
            DateTime DateStart = DateTime.Now.AddDays(-7);
            DateTime DateEnd = DateTime.Now;
            try
            {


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


               /* _POSItems_DeniedRepository.GetItems_Denied(DateStart, DateEnd, null, CurrentCompanyId, BranchOfficeId, PlazaId, ZonaId)
                        .ToList()
                        .ForEach(item => Result.Add(new POSItems_Denied2VM(item)));
               */


                ViewBag.BranchOffices = _IComboBox.GetWarehouse(CurrentCompanyId, true, null, PlazaId, ZonaId, BranchOfficeId);

            }
            catch (Exception)
            {

                throw;
            }
            ViewBag.Customer = _IComboBox.GetCustomer(CurrentCompanyId, true);
            //ViewBag.BranchOffices = _IComboBox.GetWarehouse(CurrentCompanyId, true);

            ViewBag.DateStart = DateStart;
            ViewBag.DateEnd = DateEnd;
            ViewBag.RetailTypeSale = _IComboBox.GetRetailTypeSale(CurrentCompanyId, true, IsRol_Pos_Retiro, IsRol_Pos_Admin_Retiro);


            //ViewBag.ActionMenuUrl = "/Sales/POSItems_Denied/Index";
            //ViewBag.ActionMenuOperation = "Detail";
            GetViewBags();
            return View(Result.Where(r => r.Cat_ItemId != null).ToList());

        }


        [HttpPost]
        [ValidateAntiForgeryToken]

        public ActionResult ItemsDeniedWithExistence(DateTime DateStart, DateTime DateEnd, int? CustomerId, int? WarehouseId)
        {

            bool IsRol_Pos_Retiro = User.IsInRole("Admin") || User.IsInRole("POS_Retiro");
            bool IsRol_Pos_Admin_Retiro = User.IsInRole("Admin") || User.IsInRole("POS_Admin_Retiro");
            ViewBag.BranchOffices = _IComboBox.GetWarehouse(CurrentCompanyId, true);
            ICollection<POSItems_Denied2VM> Result = new List<POSItems_Denied2VM>();

            try
            {
                bool UserAdmin = false;
                int? PlazaId = null, ZonaId = null, UserId = null;

                UserAdmin = (User.IsInRole("POS_Coordinador") || User.IsInRole("Admin") || User.IsInRole("POS_Supervisor") || User.IsInRole("POS_Admin"));

                if (User.IsInRole("POS_Vendedor"))
                {
                    //UserId = CurrentUserId;
                    WarehouseId = CurrentUserWarehouseId;
                }
                if (User.IsInRole("POS_Supervisor"))
                    PlazaId = CurrentUserPlazaId;
                if (User.IsInRole("POS_Coordinador"))
                    ZonaId = CurrentUserZoneId;


                Result = _POSItems_DeniedRepository.GetItems_Denied(DateStart, DateEnd, CustomerId, CurrentCompanyId, WarehouseId, PlazaId, ZonaId)
                                                    .ToList()
                                                    .Select(item => new POSItems_Denied2VM(item))
                                                    .OrderBy(a => a.ContainsArticleFk ? a.ItemName : a.Name)
                                                    .ToList();

                var Grouped_DeniededItem = Result.Where(a => a.Cat_ItemId != null)
                                                 .GroupBy(a => a.Cat_ItemId.Value)
                                                 .Select(a => a.Key)
                                                 .ToList();

                int CedisMty = 307, CedisReynosa = 222;

                var ItemsInMty = _WarehouseItemRepository.FindBy(a => Grouped_DeniededItem.Contains(a.Cat_ArticleId_FK) &&
                                                                     a.WHS_WarehouseId_FK == CedisMty && 
                                                                     a.Active)
                                                         .Include(a => a.Warehouse_Lot.Select(b => b.Warehouse_LotItem.Select(c => c.Warehouse_Reserved)))
                                                         .AsNoTracking()
                                                         .ToList();

                var ItemsInReynosa = _WarehouseItemRepository.FindBy(a => Grouped_DeniededItem.Contains(a.Cat_ArticleId_FK) && 
                                                                         a.WHS_WarehouseId_FK == CedisReynosa && 
                                                                         a.Active)
                                                             .Include(a => a.Warehouse_Lot.Select(b => b.Warehouse_LotItem.Select(c => c.Warehouse_Reserved)))
                                                             .AsNoTracking()
                                                             .ToList();

                var WarehouseItems = _WarehouseItemRepository.FindBy(a => Grouped_DeniededItem.Contains(a.Cat_ArticleId_FK) && a.Active)
                                                             .Include(a => a.Warehouse_Lot.Select(b => b.Warehouse_LotItem.Select(c => c.Warehouse_Reserved)))
                                                             .AsNoTracking()
                                                             .ToList();

                foreach (var item in Grouped_DeniededItem)
                {
                    var ItemsDenied = Result.Where(a => a.Cat_ItemId == item);

                    foreach (var ItemDenied in ItemsDenied)
                    {
                        ItemDenied.Mty_Quantity = (int)(ItemsInMty
                            .Where(a => a.Cat_ArticleId_FK == item)
                            .Sum(wi => wi.Quantity + (wi.Warehouse_Lot != null? wi.Warehouse_Lot.Sum(b => b.Warehouse_LotItem.Sum(c => c.Warehouse_Reserved?.Quantity ?? 0)) : 0)));

                        ItemDenied.Reynosa_Quantity = (int)(ItemsInReynosa
                            .Where(a => a.Cat_ArticleId_FK == item)
                            .Sum(wi => wi.Quantity + (wi.Warehouse_Lot != null ? wi.Warehouse_Lot.Sum(b => b.Warehouse_LotItem.Sum(c => c.Warehouse_Reserved?.Quantity ?? 0)) : 0)));

                        var ItemsWHS = WarehouseItems
                            .Where(a => a.Cat_ArticleId_FK == item)
                            .ToList();

                        ItemDenied.CurrentityQuantityWarehouse = (int)ItemsWHS.Sum(wi => wi.Quantity + (wi.Warehouse_Lot != null ? wi.Warehouse_Lot.Sum(b => b.Warehouse_LotItem.Sum(c => c.Warehouse_Reserved?.Quantity ?? 0)) : 0));
                    }

                }

            }
            catch (Exception)
            {

            }
            ViewBag.Customer = _IComboBox.GetCustomer(CurrentCompanyId, true);
            //ViewBag.BranchOffices = _IComboBox.GetWarehouse(CurrentCompanyId, true);

            ViewBag.DateStart = DateStart;
            ViewBag.DateEnd = DateEnd;
            ViewBag.RetailTypeSale = _IComboBox.GetRetailTypeSale(CurrentCompanyId, true, IsRol_Pos_Retiro, IsRol_Pos_Admin_Retiro);
            GetViewBags();
            //ViewBag.ActionMenuUrl = "/Sales/POSItems_Denied2/Index";
            //ViewBag.ActionMenuOperation = "Detail";
            return View(Result);
        }

        public ActionResult Create()
        {

            bool Admin = false;
            bool IsRol_Pos_Retiro = User.IsInRole("Admin") || User.IsInRole("POS_Retiro");
            bool IsRol_Pos_Admin_Retiro = User.IsInRole("Admin") || User.IsInRole("POS_Admin_Retiro");
            if (User.IsInRole("Admin") || User.IsInRole("POS_Supervisor") || User.IsInRole("POS_Admin"))
            {
                Admin = true;
            }

            POSItems_DeniedVM vmDenied = new POSItems_DeniedVM
            {
                Cat_WarehouseId= CurrentUserWarehouseId,
                CanYouChangeBranch= User.IsInRole("Admin") || User.IsInRole("POS_Supervisor") || User.IsInRole("POS_Admin"),
                Cat_CustomerId=null
            };

            ViewBag.Items = _IComboBox.GetItemsForCompanyWarehouseTypeSale(CurrentCompanyId, CurrentUserWarehouseId, 1);
            ViewBag.Brand = _IComboBox.GetBrands(CurrentCompanyId, true);
            ViewBag.BranchOffices = _IComboBox.GetWarehouse(CurrentCompanyId, true);
            ViewBag.Title = string.Format("{0} {1}", Resource.Add, Resource.DeniedProducts);
            ViewBag.RetailTypeSale = _IComboBox.GetRetailTypeSale(CurrentCompanyId, true, IsRol_Pos_Retiro, IsRol_Pos_Admin_Retiro);
            GetViewBags();
            ViewBag.Action = "Create";
            ViewBag.ActionMenuUrl = "/Sales/POSItems_Denied/Index";
            ViewBag.Admin = Admin;
            ViewBag.ActionMenuOperation = "Write";
            return View(vmDenied);
                
        }

        [ValidateAntiForgeryToken]
        [HttpPost]
        public ActionResult Create(POSItems_DeniedVM vmDenied)
        {
            bool Admin = false;
            bool IsRol_Pos_Retiro = User.IsInRole("Admin") || User.IsInRole("POS_Retiro");
            bool IsRol_Pos_Admin_Retiro = User.IsInRole("Admin") || User.IsInRole("POS_Admin_Retiro");
            if (User.IsInRole("Admin") || User.IsInRole("POS_Supervisor") || User.IsInRole("POS_Admin"))
            {
                Admin = true;
            }
            vmDenied.vm.Code = _CustomerRepository.NextCode(CurrentCompanyId, true).ToString();
            try
            {
                if (ModelState.IsValid)
                {
                    if(!User.IsInRole("Admin") || !User.IsInRole("POS_Supervisor") || User.IsInRole("POS_Admin"))
                    {
                        vmDenied.Cat_WarehouseId = CurrentUserWarehouseId;
                    }
                    if (vmDenied.Cat_CustomerId==null)
                    {
                        if (!string.IsNullOrEmpty(vmDenied?.vm?.Name) && !string.IsNullOrEmpty(vmDenied?.vm?.Email))
                        {
                            Customer NewProspect = new Customer();
                            NewProspect.UpdateProspect(vmDenied.vm, CurrentUserId, true, CurrentCompanyId,false);
                            _CustomerRepository.Add(NewProspect);
                            vmDenied.Cat_CustomerId = NewProspect.Id;
                        }
                       
                    }

                    POSItems_Denied PID = new POSItems_Denied();
                    
                    PID.NewItemDenied(vmDenied, vmDenied.Cat_CustomerId, CurrentUserId, true, CurrentCompanyId);
                    _POSItems_DeniedRepository.Add(PID);
                    _unitOfWork.Commit();
                    return RedirectToAction("Index");
                }
            }
            catch (Exception e)
            {

                Console.WriteLine(e);
            }
            ViewBag.Items = _IComboBox.GetItemsForCompanyWarehouseTypeSale(CurrentCompanyId, CurrentUserWarehouseId, 1);
            ViewBag.Brand = _IComboBox.GetBrands(CurrentCompanyId, true);
            ViewBag.BranchOffices = _IComboBox.GetWarehouse(CurrentCompanyId, true);
            ViewBag.Title = string.Format("{0} {1}", Resource.Add, Resource.DeniedProducts);
            ViewBag.RetailTypeSale = _IComboBox.GetRetailTypeSale(CurrentCompanyId, true, IsRol_Pos_Retiro, IsRol_Pos_Admin_Retiro);
            GetViewBags();
            ViewBag.ActionMenuUrl = "/Sales/POSItems_Denied/Index";
            ViewBag.ActionMenuOperation = "Write";
            ViewBag.Admin = Admin;
            ViewBag.Action = "Create";



            return View(vmDenied);

        }
        public ActionResult Edit(int Id)
        {
            bool Admin = false;
            bool IsRol_Pos_Retiro = User.IsInRole("Admin") || User.IsInRole("POS_Retiro");
            bool IsRol_Pos_Admin_Retiro = User.IsInRole("Admin") || User.IsInRole("POS_Admin_Retiro");
            if (User.IsInRole("Admin") || User.IsInRole("POS_Supervisor") || User.IsInRole("POS_Admin"))
            {
                Admin = true;
            }



            var updateDenied = _POSItems_DeniedRepository.GetSingle(x => x.Id == Id && x.Cat_CompanyId_FK == CurrentCompanyId);

          

                if (updateDenied == null)
                return RedirectToAction("Index");

            POSItems_DeniedVM vm = new POSItems_DeniedVM(updateDenied);

            ViewBag.Items = _IComboBox.GetItemsForCompanyWarehouseTypeSale(CurrentCompanyId, CurrentUserWarehouseId, 1);
            ViewBag.BranchOffices = _IComboBox.GetWarehouse(CurrentCompanyId, true);
            ViewBag.Brand = _IComboBox.GetBrands(CurrentCompanyId, true);
            ViewBag.Action = "Edit";
            ViewBag.Title = Resource.Edit + " " +  Resource.DeniedProducts;
            if (!User.IsInRole("Admin") || !User.IsInRole("Supervisor"))
                vm.CanYouChangeBranch = true;
            ViewBag.RetailTypeSale = _IComboBox.GetRetailTypeSale(CurrentCompanyId, true, IsRol_Pos_Retiro, IsRol_Pos_Admin_Retiro);
            GetViewBags();
            ViewBag.ActionMenuUrl = "/Sales/POSItems_Denied/Index";
            ViewBag.ActionMenuOperation = "Edit";
            ViewBag.Admin = Admin;
            return View("Create", vm);
        }

        [ValidateAntiForgeryToken]
        [HttpPost]
        public ActionResult Edit(POSItems_DeniedVM vmDenied)
        {
            bool IsRol_Pos_Retiro = User.IsInRole("Admin") || User.IsInRole("POS_Retiro");
            bool IsRol_Pos_Admin_Retiro = User.IsInRole("Admin") || User.IsInRole("POS_Admin_Retiro");

            if (vmDenied.Cat_WarehouseId == 0)
                vmDenied.Cat_WarehouseId = CurrentUserWarehouseId;
            bool Admin = false;
            if (User.IsInRole("Admin") || User.IsInRole("POS_Supervisor") || User.IsInRole("POS_Admin"))
            {
                Admin = true;
            }

            try
            {
                var updateItemDenied = _POSItems_DeniedRepository.GetSingle(x => x.Id == vmDenied.Id && x.Cat_CompanyId_FK == CurrentCompanyId);
                if (updateItemDenied == null)
                    return RedirectToAction("Index");
                if (ModelState.IsValid)
                {
                    if (vmDenied.Cat_CustomerId == null)
                    {
                        if (!string.IsNullOrEmpty(vmDenied?.vm?.Name) && !string.IsNullOrEmpty(vmDenied?.vm?.Email))
                        {
                            Customer NewProspect = new Customer();
                            NewProspect.UpdateProspect(vmDenied.vm, CurrentUserId, true, CurrentCompanyId,false);
                            _CustomerRepository.Add(NewProspect);
                            vmDenied.Cat_CustomerId = NewProspect.Id;
                        }

                        

                    }
                    var customerId = vmDenied.Cat_CustomerId == 0 ? null : vmDenied.Cat_CustomerId;
                    updateItemDenied.NewItemDenied(vmDenied, customerId, CurrentUserId, false, CurrentCompanyId);
                    _POSItems_DeniedRepository.Edit(updateItemDenied);
                    
                    _unitOfWork.Commit();
                    return RedirectToAction("Index");
                }
            }
            catch (Exception e)
            {

                Console.WriteLine(e);
            }
            ViewBag.Items = _IComboBox.GetItemsForCompanyWarehouseTypeSale(CurrentCompanyId, CurrentUserWarehouseId, 1);
            ViewBag.BranchOffices = _IComboBox.GetWarehouse(CurrentCompanyId, true);
            ViewBag.Action = "Edit";
            ViewBag.Brand = _IComboBox.GetBrands(CurrentCompanyId, true);
            ViewBag.Title = Resource.Edit + " " + Resource.DeniedProducts;
            ViewBag.RetailTypeSale = _IComboBox.GetRetailTypeSale(CurrentCompanyId, true, IsRol_Pos_Retiro, IsRol_Pos_Admin_Retiro);
            GetViewBags();
            ViewBag.ActionMenuUrl = "/Sales/POSItems_Denied/Index";
            ViewBag.ActionMenuOperation = "Edit";
            ViewBag.Admin = Admin;
            return View("Create", vmDenied);
        }

        public ActionResult Detail(int Id)
        {
            bool IsRol_Pos_Retiro = User.IsInRole("Admin") || User.IsInRole("POS_Retiro");
            bool IsRol_Pos_Admin_Retiro = User.IsInRole("Admin") || User.IsInRole("POS_Admin_Retiro");

            bool Admin = false;
            if (User.IsInRole("Admin") || User.IsInRole("POS_Supervisor") || User.IsInRole("POS_Admin"))
            {
                Admin = true;
            }
            var updateDenied = _POSItems_DeniedRepository.GetSingle(x => x.Id == Id && x.Cat_CompanyId_FK == CurrentCompanyId);

            if (updateDenied == null)
                return RedirectToAction("Index");

            POSItems_DeniedVM vm = new POSItems_DeniedVM(updateDenied);

            ViewBag.Items = _IComboBox.GetItemsForCompanyWarehouseTypeSale(CurrentCompanyId, CurrentUserWarehouseId, 1);
            ViewBag.BranchOffices = _IComboBox.GetWarehouse(CurrentCompanyId, true);
            ViewBag.Brand = _IComboBox.GetBrands(CurrentCompanyId, true);
            ViewBag.Action = "Detail";
            ViewBag.Title = Resource.Detail + " " + Resource.DeniedProducts;
            ViewBag.RetailTypeSale = _IComboBox.GetRetailTypeSale(CurrentCompanyId, true, IsRol_Pos_Retiro, IsRol_Pos_Admin_Retiro);
            GetViewBags();
            ViewBag.ActionMenuUrl = "/Sales/POSItems_Denied/Index";
            ViewBag.ActionMenuOperation = "Detail";
            ViewBag.Admin = Admin;
            return View("Create", vm);
        }


        public ActionResult SearchMaster(string userValue)
        {
            var Data = _ArticleRepository.GetSingle(x => x.Code == userValue);

            if (Data == null)
                return Json(0);
            var Group = "";
            if (Data.Serialized && Data.ArticleTypeProduct.Any(b => b.Sys_TypeProductId_FK == 4))
            {
                Group = "Servicios";
            }
            if (Data.Serialized)
            {
                Group = "Series";
            }
            if (Data.Serialized == false && Data.ArticleTypeProduct.Any(b => b.Sys_TypeProductId_FK != 4))
            {
                Group = "Productos";
            }

            return Json(new { Code = Data.Code, Name = Data.GetFullName_POS , Group= Group , ItemId =Data.Id});
        }


        public ActionResult GetExcelProducts(DateTime DateStart, DateTime DateEnd, int? CustomerId, int? WarehouseId)
        {
            ICollection<POSItems_DeniedVM> Result = new List<POSItems_DeniedVM>();

            try
            {
                DataTable DT = new DataTable();

                DT.Columns.Add(Resource.Code, typeof(string));
                DT.Columns.Add(Resource.Name, typeof(string));
                DT.Columns.Add(Resource.Description, typeof(string));
                DT.Columns.Add(Resource.Brand, typeof(string));
                DT.Columns.Add(Resource.Quantity, typeof(decimal));
                DT.Columns.Add(Resource.Price, typeof(decimal));
                DT.Columns.Add(Resource.Observations, typeof(string));
                DT.Columns.Add(string.Format("{0} {1}", Resource.Customer, Resource.Prospect), typeof(string));
                DT.Columns.Add(Resource.CreatedBy, typeof(string));
                DT.Columns.Add(Resource.Date, typeof(DateTime));
                DT.Columns.Add(Resource.BranchOffice, typeof(string));

                bool UserAdmin = false;
                int? PlazaId = null, ZonaId = null, UserId = null;

                UserAdmin = (User.IsInRole("POS_Coordinador") || User.IsInRole("Admin") || User.IsInRole("POS_Supervisor") || User.IsInRole("POS_Admin"));

                if (User.IsInRole("POS_Vendedor"))
                {
                    WarehouseId = CurrentUserWarehouseId;
                }
                if (User.IsInRole("POS_Supervisor"))
                    PlazaId = CurrentUserPlazaId;
                if (User.IsInRole("POS_Coordinador"))
                    ZonaId = CurrentUserZoneId;


                _POSItems_DeniedRepository.GetItems_Denied(DateStart, DateEnd, CustomerId, CurrentCompanyId, WarehouseId, PlazaId, ZonaId)
                        .ToList()
                        .ForEach(item => Result.Add(new POSItems_DeniedVM(item)));

                foreach (var item in Result)
                {
                    DT.Rows.Add(
                        item.Code,
                        item.ItemName,
                        item.ItemDescription,
                        item.ItemBrand,
                        string.Format("{0:0}", item.Quantity),
                        string.Format("{0:0.00}", item.Price),
                        item.Observation,
                        item.Customer,
                        item.UserCreated,
                        item.Date,
                        item.WarehouseName
                        );
                }


                string FileName = string.Format("{0}", Resource.DeniedProducts);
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


        public ActionResult GetExcelDeniedWithExistence(DateTime DateStart, DateTime DateEnd, int? CustomerId, int? WarehouseId)
        {
            ICollection<POSItems_Denied2VM> Result = new List<POSItems_Denied2VM>();

            try
            {
                DataTable DT = new DataTable();

                DT.Columns.Add(Resource.Code, typeof(string));
                DT.Columns.Add(Resource.Name, typeof(string));
                DT.Columns.Add(Resource.Description, typeof(string));
                DT.Columns.Add(Resource.Brand, typeof(string));
                DT.Columns.Add(Resource.Quantity, typeof(decimal));
                DT.Columns.Add("CEDIS REYNOSA", typeof(decimal));
                DT.Columns.Add("CEDIS MTY", typeof(decimal));
                DT.Columns.Add(string.Format("{0} {1}", Resource.Total, "TIENDAS"), typeof(decimal));
                DT.Columns.Add(Resource.Observations, typeof(string));
                DT.Columns.Add(string.Format("{0} {1}", Resource.Customer, Resource.Prospect), typeof(string));
                DT.Columns.Add(Resource.CreatedBy, typeof(string));
                DT.Columns.Add(Resource.Date, typeof(DateTime));
                DT.Columns.Add(Resource.BranchOffice, typeof(string));

                bool UserAdmin = false;
                int? PlazaId = null, ZonaId = null, UserId = null;

                UserAdmin = (User.IsInRole("POS_Coordinador") || User.IsInRole("Admin") || User.IsInRole("POS_Supervisor") || User.IsInRole("POS_Admin"));

                if (User.IsInRole("POS_Vendedor"))
                {
                    WarehouseId = CurrentUserWarehouseId;
                }
                if (User.IsInRole("POS_Supervisor"))
                    PlazaId = CurrentUserPlazaId;
                if (User.IsInRole("POS_Coordinador"))
                    ZonaId = CurrentUserZoneId;



                Result = _POSItems_DeniedRepository.GetItems_Denied(DateStart, DateEnd, CustomerId, CurrentCompanyId, WarehouseId, PlazaId, ZonaId)
                                                    .ToList()
                                                    .Select(item => new POSItems_Denied2VM(item))
                                                    .OrderBy(a => a.ContainsArticleFk ? a.ItemName : a.Name)
                                                    .ToList();

                var Grouped_DeniededItem = Result.Where(a => a.Cat_ItemId != null)
                                                 .GroupBy(a => a.Cat_ItemId.Value)
                                                 .Select(a => a.Key)
                                                 .ToList();

                int CedisMty = 307, CedisReynosa = 222;

                var ItemsInMty = _WarehouseItemRepository.FindBy(a => Grouped_DeniededItem.Contains(a.Cat_ArticleId_FK) &&
                                                                     a.WHS_WarehouseId_FK == CedisMty &&
                                                                     a.Active)
                                                         .Include(a => a.Warehouse_Lot.Select(b => b.Warehouse_LotItem.Select(c => c.Warehouse_Reserved)))
                                                         .AsNoTracking()
                                                         .ToList();

                var ItemsInReynosa = _WarehouseItemRepository.FindBy(a => Grouped_DeniededItem.Contains(a.Cat_ArticleId_FK) &&
                                                                         a.WHS_WarehouseId_FK == CedisReynosa &&
                                                                         a.Active)
                                                             .Include(a => a.Warehouse_Lot.Select(b => b.Warehouse_LotItem.Select(c => c.Warehouse_Reserved)))
                                                             .AsNoTracking()
                                                             .ToList();

                var WarehouseItems = _WarehouseItemRepository.FindBy(a => Grouped_DeniededItem.Contains(a.Cat_ArticleId_FK) && a.Active)
                                                             .Include(a => a.Warehouse_Lot.Select(b => b.Warehouse_LotItem.Select(c => c.Warehouse_Reserved)))
                                                             .AsNoTracking()
                                                             .ToList();
                foreach (var item in Grouped_DeniededItem)
                {
                    var ItemsDenied = Result.Where(a => a.Cat_ItemId == item);

                    foreach (var ItemDenied in ItemsDenied)
                    {
                        ItemDenied.Mty_Quantity = (int)(ItemsInMty
                            .Where(a => a.Cat_ArticleId_FK == item)
                            .Sum(wi => wi.Quantity + (wi.Warehouse_Lot != null ? wi.Warehouse_Lot.Sum(b => b.Warehouse_LotItem.Sum(c => c.Warehouse_Reserved?.Quantity ?? 0)) : 0)));

                        ItemDenied.Reynosa_Quantity = (int)(ItemsInReynosa
                            .Where(a => a.Cat_ArticleId_FK == item)
                            .Sum(wi => wi.Quantity + (wi.Warehouse_Lot != null ? wi.Warehouse_Lot.Sum(b => b.Warehouse_LotItem.Sum(c => c.Warehouse_Reserved?.Quantity ?? 0)) : 0)));

                        var ItemsWHS = WarehouseItems
                            .Where(a => a.Cat_ArticleId_FK == item)
                            .ToList();

                        ItemDenied.CurrentityQuantityWarehouse = (int)ItemsWHS.Sum(wi => wi.Quantity + (wi.Warehouse_Lot != null ? wi.Warehouse_Lot.Sum(b => b.Warehouse_LotItem.Sum(c => c.Warehouse_Reserved?.Quantity ?? 0)) : 0));
                    }

                }

                foreach (var item in Result)
                {
                    DT.Rows.Add(
                        item.ContainsArticleFk ? item.ItemCode : item.Code,
                        item.ContainsArticleFk ? item.ItemName : item.Name,
                        item.ContainsArticleFk ? item.ItemDescription : item.Description,
                        item.ContainsArticleFk ? item.ItemBrand : item.Brand,
                        string.Format("{0:0}", item.Quantity ?? 0),
                        item.Reynosa_Quantity,
                        item.Mty_Quantity,
                        item.CurrentityQuantityWarehouse,
                        item.Observation,
                        item.Customer,
                        item.UserCreated,
                        item.Date,
                        item.WarehouseName
                        );
                }


                string FileName = string.Format("{0} {1} {2}", Resource.DeniedProducts, " ", Resource.WithExistence);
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
                return Json(_IComboBox.GetThirdGroup(CurrentCompanyId,SubGroupId, true));
            }
            catch { return Json(0); }
        }

        private void GetViewBags()
        {



            ViewBag.Group = _IComboBox.GetGroup(CurrentCompanyId, true);
            //ViewBag.SubGroup = _IComboBox.GetSubGroup(null, true);
            //ViewBag.ThirdGroup = _IComboBox.GetThirdGroup(null, true);
            ViewBag.Clasification = _IComboBox.GetArt_Classification_1(CurrentCompanyId,true);
            ViewBag.Clasification4 = _IComboBox.GetArt_Classification_4(CurrentCompanyId, true);


        }



    }
}