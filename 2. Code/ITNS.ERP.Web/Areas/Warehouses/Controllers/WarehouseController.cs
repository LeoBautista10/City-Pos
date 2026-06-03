using ExcelDataReader;
using ITNS.ERP.Controllers;
using ITNS.ERP.Data.Extensions.Catalog;
using ITNS.ERP.Data.Infrastructure;
using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Localization;
using ITNS.ERP.Model;
using ITNS.ERP.Web.Helpers;
using ITNS.ERP.Web.Helpers.MappingEntitiesToVM;
using ITNS.ERP.Web.ViewModels.Warehouses;
using ITNS.ERP.Web.ViewModels.Warehouses.MassTransfers;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Linq;
using System.Web.Mvc;
using System.Web.Script.Serialization;

namespace ITNS.ERP.Web.Areas.Warehouses.Controllers
{
    public class WarehouseController : BaseController
    {
        #region Properties          
        private readonly IEntityBaseRepository<Warehouse> _WarehouseRepository;
        private readonly IEntityBaseRepository<WarehouseTypeProduct> _WarehouseTypeProductRepository;
        private readonly IEntityBaseRepository<Warehouse_Ubication> _Warehouse_UbicationRepository;
        private readonly IEntityBaseRepository<WarehouseItem> _WarehouseItemRepository;
        private readonly IEntityBaseRepository<Article> _ArticleRepository;
        private readonly IEntityBaseRepository<Company> _CompanyRepository;
        private readonly IEntityBaseRepository<WarehouseRolesInCharge> _WarehouseRolesInChargerepository;
        private readonly IEntityBaseRepository<CompanyDevices> _CompanyDevicesRepository;
        private readonly IEntityBaseRepository<Financial> _FinancialRepository;
        private readonly IEntityBaseRepository<WarehouseDevice> _WarehouseDeviceRepository;
        private readonly IEntityBaseRepository<WarehouseFinancial> _WarehouseFinancialRepository;
        private readonly IEntityBaseRepository<SA_POSItems> _SA_POSItemsRepository;
        protected readonly IComboBox _IComboBox;

        #endregion

        #region Constructor 
        public WarehouseController(
            IEntityBaseRepository<Warehouse> WarehouseRepository
            , IEntityBaseRepository<WarehouseTypeProduct> WarehouseTypeProductRepository
            , IEntityBaseRepository<WarehouseItem> WarehouseItemRepository
            , IEntityBaseRepository<Article> ArticleRepository
            , IEntityBaseRepository<Company> CompanyRepository
            , IEntityBaseRepository<Warehouse_Ubication> Warehouse_UbicationRepository
            , IEntityBaseRepository<WarehouseRolesInCharge> WarehouseRolesInChargerepository

            , IEntityBaseRepository<CompanyDevices> CompanyDevicesrepository
            , IEntityBaseRepository<Financial> Financialrepository
            , IEntityBaseRepository<WarehouseDevice> WarehouseDevicerepository
            , IEntityBaseRepository<WarehouseFinancial> WarehouseFinancialrepository
            , IEntityBaseRepository<SA_POSItems> SA_POSItemsRepository
            , IComboBox IComboBox
            , IUnitOfWork unitOfWork
            ) : base(unitOfWork)
        {
            _CompanyDevicesRepository = CompanyDevicesrepository;
            _FinancialRepository = Financialrepository;
            _WarehouseDeviceRepository = WarehouseDevicerepository;
            _WarehouseFinancialRepository = WarehouseFinancialrepository;
            _SA_POSItemsRepository = SA_POSItemsRepository;
            _WarehouseRepository = WarehouseRepository;
            _WarehouseTypeProductRepository = WarehouseTypeProductRepository;
            _WarehouseItemRepository = WarehouseItemRepository;
            _ArticleRepository = ArticleRepository;
            _CompanyRepository = CompanyRepository;
            _IComboBox = IComboBox;
            _WarehouseRolesInChargerepository = WarehouseRolesInChargerepository;
            _Warehouse_UbicationRepository = Warehouse_UbicationRepository;
        }
        #endregion

        #region Action

        public ActionResult Index()
        {
            ViewBag.ActionMenuUrl = "/Warehouses/Warehouse/Index"; 
            ViewBag.Branch = _CompanyRepository.GetSingle(s => s.Id == CurrentCompanyId, i => i.CompanySystemAlteration)
                .CompanySystemAlteration.Branch;
            ViewBag.TypeWarehouse = _IComboBox.GetTypeWarehouse(true);
            ViewBag.TypeProduct = _IComboBox.GetTypeProduct(true);

            ICollection<WarehouseVM> Result = new List<WarehouseVM>();
            try
            {
                if (ViewBag.Branch)
                    return RedirectToAction("IndexB");

                var WSH_Data = _WarehouseRepository.FindBy(a => a.Cat_CompanyId_FK == CurrentCompanyId)
                                                   .AsNoTracking()
                                                   .ToList();

                foreach (var item in WSH_Data)
                    Result.Add(new WarehouseVM(item)); 
            }
            catch { }

            return View(Result);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Index(int? TypeWarehouse, int? TypeProduct)
        {
            ViewBag.ActionMenuUrl = "/Warehouses/Warehouse/Index";

            ICollection<WarehouseVM> Result = new List<WarehouseVM>();
            try
            {
                var whs_Data = _WarehouseRepository.GetWarehouses(CurrentCompanyId, TypeWarehouse, TypeProduct)
                                                    .AsNoTracking()
                                                    .ToList();
                foreach (var item in whs_Data)
                    Result.Add(new WarehouseVM(item));

                string Log = ViewBag.CompanyRFC + " ; " + ViewBag.FullUserName + " ; " + CurrentUserId + " ; " + DateTime.Now
             + "; Busqueda ; Catalogo Warehouse;";
                Utilities.SaveLogger(Log, CurrentPathFiles + "/" + CurrentCompanyId + "/Bitacora/");
            }
            catch { }

            ViewBag.Branch = _CompanyRepository.GetSingle(s => s.Id == CurrentCompanyId, i => i.CompanySystemAlteration)
                .CompanySystemAlteration.Branch;
            ViewBag.TypeWarehouse = _IComboBox.GetTypeWarehouse(true);
            ViewBag.TypeProduct = _IComboBox.GetTypeProduct(true);
            

            return View(Result);
        }

        public ActionResult Create()
        {
            ViewBag.ActionMenuUrl = "/Warehouses/Warehouse/Index";
            ViewBag.ActionMenuOperation = "Write";

            ViewBag.Title = Resource.New + " " + Resource.Warehouse;
            ViewBag.Action = "Create";

            ViewBag.TypeWarehouse = _IComboBox.GetTypeWarehouse(true);
            ViewBag.TypeProduct = _IComboBox.GetTypeProduct(true);
            ViewBag.Country = _IComboBox.GetCountry(true);
            ViewBag.Account = _IComboBox.GetAccount(CurrentCompanyId, true);
            ViewBag.Provider = _IComboBox.GetProvider(CurrentCompanyId, true);
            ViewBag.Region = _IComboBox.GetRegion(CurrentCompanyId, true);
            ViewBag.GroupByUser = _IComboBox.GetGroupbyUser(CurrentCompanyId, true, CurrentUserId);
            ViewBag.Customer = _IComboBox.GetCustomer(CurrentCompanyId, true);

            WarehouseVM vm = new WarehouseVM
            {
                Comlogistic = _CompanyRepository.GetSingle(s => s.Id == CurrentCompanyId, i => i.CompanySystemAlteration).CompanySystemAlteration.Logistic
            };

            ViewBag.Roles = _IComboBox.GetRoles();

            return View("Warehouse",vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(WarehouseVM vm)
        {
            ViewBag.ActionMenuUrl = "/Warehouses/Warehouse/Index";
            ViewBag.ActionMenuOperation = "Write";
            ViewBag.Provider = _IComboBox.GetProvider(CurrentCompanyId, true);

            try
            {
                if (vm.Code != null)
                    if (_WarehouseRepository.CodeExists(vm.Code, null, CurrentCompanyId))
                        ModelState.AddModelError("Code", Resource.CodeExists);

                if (ModelState.IsValid)
                {
                    Warehouse NewWarehouse = new Warehouse();
                    NewWarehouse.UpdateWarehouse(vm, CurrentCompanyId, CurrentUserId, true);

                    _WarehouseRepository.Add(NewWarehouse);
                    _unitOfWork.Commit();

                    return RedirectToAction("Index");
                }
            }
            catch(Exception e) { ModelState.AddModelError("", Resource.AnUnexpectedError); }

            ViewBag.Title = Resource.New + " " + Resource.Warehouse;
            ViewBag.Action = "Create";

            ViewBag.TypeWarehouse = _IComboBox.GetTypeWarehouse(true);
            ViewBag.TypeProduct = _IComboBox.GetTypeProduct(true);
            ViewBag.Country = _IComboBox.GetCountry(true);
            ViewBag.Account = _IComboBox.GetAccount(CurrentCompanyId, true);
            ViewBag.Roles = _IComboBox.GetRoles(); 
            ViewBag.Region = _IComboBox.GetRegion(CurrentCompanyId, true);
            ViewBag.Customer = _IComboBox.GetCustomer(CurrentCompanyId, true);
            return View("Warehouse", vm);
        }

        public ActionResult Edit(int Id)
        {
            WarehouseVM vm = new WarehouseVM();
            try
            {
                var Warehouse = _WarehouseRepository.FindBy(a => a.Id == Id && a.Cat_CompanyId_FK == CurrentCompanyId).FirstOrDefault();
                if (Warehouse == null || Warehouse.Cat_CompanyId_FK != CurrentCompanyId)
                    return RedirectToAction("Index");

                var TypeProductIs = _WarehouseTypeProductRepository.FindBy(a => a.WHS_WarehouseId_FK == Warehouse.Id).Select(a => a.Sys_TypeProductId_FK).ToList();
                var Articles = _ArticleRepository.FindBy(a => a.ArticleTypeProduct.Any(b => TypeProductIs.Contains(b.Sys_TypeProductId_FK)) && a.Cat_CompanyId_FK == CurrentCompanyId).ToList();
                var Selected = _WarehouseItemRepository.FindBy(a => a.WHS_WarehouseId_FK == Warehouse.Id && a.Active).Select(a => a.Cat_ArticleId_FK).ToList();

                vm = new WarehouseVM(Warehouse, Articles);

                foreach (var item in vm.Item)
                    if (Selected.Contains(item.ArticleId))
                        item.Selected = true;
            }
            catch { return RedirectToAction("Index"); }

            ViewBag.ActionMenuUrl = "/Warehouses/Warehouse/Index";
            ViewBag.ActionMenuOperation = "Edit";

            ViewBag.Title = Resource.Edit + " " + Resource.Warehouse + " " + vm.Code + " - " + vm.Name;
            ViewBag.Action = "Edit";

            ViewBag.TypeWarehouse = _IComboBox.GetTypeWarehouse(true);
            ViewBag.TypeProduct = _IComboBox.GetTypeProduct(true);
            ViewBag.Country = _IComboBox.GetCountry(true);
            ViewBag.Account = _IComboBox.GetAccount(CurrentCompanyId, true);
            ViewBag.Provider = _IComboBox.GetProvider(CurrentCompanyId, true);
            ViewBag.Roles = _IComboBox.GetRoles();
            ViewBag.Region = _IComboBox.GetRegion(CurrentCompanyId, true);
            ViewBag.Customer = _IComboBox.GetCustomer(CurrentCompanyId, true);
            return View("Warehouse", vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(WarehouseVM vm)
        {
            ViewBag.ActionMenuUrl = "/Warehouses/Warehouse/Index";
            ViewBag.ActionMenuOperation = "Edit";

            try
            {
                var Warehouse = _WarehouseRepository.FindBy(a => a.Id == vm.Id && a.Cat_CompanyId_FK == CurrentCompanyId).FirstOrDefault();
                if (Warehouse == null || Warehouse.Cat_CompanyId_FK != CurrentCompanyId)
                    ModelState.AddModelError("", Resource.AnUnexpectedError);

                if (vm.Code != null)
                    if (_WarehouseRepository.CodeExists(Warehouse.Code, Warehouse.Id, CurrentCompanyId))
                        ModelState.AddModelError("Code", Resource.CodeExists);

                if (ModelState.IsValid)
                {
                    _WarehouseTypeProductRepository.DeleteWhere(a => a.WHS_WarehouseId_FK == Warehouse.Id);
                    _WarehouseRolesInChargerepository.DeleteWhere(a => a.WHS_WarehouseId_FK == Warehouse.Id);
                    _unitOfWork.Commit();

                    #region Turn off Everything
                    if (Warehouse.WarehouseItem != null)
                        foreach (var item in Warehouse.WarehouseItem)
                            item.ActiveWarehouseItem(false, CurrentCompanyId);
                    #endregion

                    Warehouse.UpdateWarehouse(vm, CurrentCompanyId, CurrentUserId, false);

                    if (vm.UploadTemplate != null)
                    {
                        IExcelDataReader reader;
                        reader = ExcelReaderFactory.CreateReader(vm.UploadTemplate.InputStream);
                        var conf = new ExcelDataSetConfiguration()
                        {
                            ConfigureDataTable = a => new ExcelDataTableConfiguration
                            {
                                UseHeaderRow = true
                            }
                        };
                        DataSet dataSet = reader.AsDataSet(conf);
                        var dataTable = dataSet.Tables[0];
                        int rowc = 0;
                        foreach (DataRow row in dataTable.Rows)
                        {
                            if (rowc != 0)
                            {
                                Warehouse_Ubication WU = new Warehouse_Ubication();
                                WU.Ubication_X = row.ItemArray[0].ToString();
                                WU.Ubication_Y = row.ItemArray[1].ToString();
                                WU.Ubication_Z = row.ItemArray[2].ToString();
                                WU.Volume = Convert.ToDecimal(row.ItemArray[3].ToString());
                                WU.In_use = false;
                                WU.Created_Date = DateTime.Now;
                                WU.Created_User = CurrentUserId;

                                if (!Warehouse.Warehouse_Ubication.Any(a =>
                                 a.Ubication_X == WU.Ubication_X &&
                                 a.Ubication_Y == WU.Ubication_Y &&
                                 a.Ubication_Z == WU.Ubication_Z))

                                    Warehouse.Warehouse_Ubication.Add(WU);
                            }
                            rowc++;
                        }
                    }

                    _WarehouseRepository.Edit(Warehouse);
                    _unitOfWork.Commit();

                    if (vm.UploadTemplate != null)
                    {
                        return RedirectToAction("Edit", Warehouse.Id);
                    }
                    return RedirectToAction("Index");
                }
            }
            catch  (Exception e)
            { ModelState.AddModelError("", Resource.AnUnexpectedError); }

            ViewBag.Title = Resource.Edit + " " +Resource.Warehouse + " " +vm.Code + " - " + vm.Name;
            ViewBag.Action = "Edit";

            ViewBag.TypeWarehouse = _IComboBox.GetTypeWarehouse(true);
            ViewBag.TypeProduct = _IComboBox.GetTypeProduct(true);
            ViewBag.Country = _IComboBox.GetCountry(true);
            ViewBag.Account = _IComboBox.GetAccount(CurrentCompanyId, true);
            ViewBag.Provider = _IComboBox.GetProvider(CurrentCompanyId, true);
            ViewBag.Roles = _IComboBox.GetRoles();
            ViewBag.Region = _IComboBox.GetRegion(CurrentCompanyId, true);
            ViewBag.Customer = _IComboBox.GetCustomer(CurrentCompanyId, true);
            return View("Warehouse", vm);
        }
          
        public ActionResult UbicationDetail(int Id)
        {
            WarehouseVM vm = new WarehouseVM();
            try
            {
                var Warehouse = _WarehouseRepository.FindBy(a => a.Id == Id && a.Cat_CompanyId_FK == CurrentCompanyId).FirstOrDefault();
                if (Warehouse == null || Warehouse.Cat_CompanyId_FK != CurrentCompanyId)
                    return RedirectToAction("Index"); 

                vm = new WarehouseVM(Warehouse, null);
                vm.WarehouseUbicationVM = new List<WarehouseUbicationVM>();
                foreach (var wu in Warehouse.Warehouse_Ubication.OrderBy(o => o.Ubication_X).ThenBy(t => t.Ubication_Y).ThenBy(t => t.Ubication_Z))
                { vm.WarehouseUbicationVM.Add(new WarehouseUbicationVM(wu)); } 
                 
            }
            catch { return RedirectToAction("Index"); }

            ViewBag.ActionMenuUrl = "/Warehouses/Warehouse/Index";

            ViewBag.Title = Resource.Detail + " " + Resource.Ubication + " " + vm.Code + " - " + vm.Name;
            ViewBag.Action = "UbicationDetail";
             

            return View("UbicationDetail", vm);
        }
         
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult UbicationDetail(WarehouseVM vm)
        { 
            try
            {
                var Warehouse = _WarehouseRepository.FindBy(a => a.Id == vm.Id && a.Cat_CompanyId_FK == CurrentCompanyId).FirstOrDefault();
                 
                if (vm.UploadTemplate != null)
                {
                    IExcelDataReader reader;
                    reader = ExcelReaderFactory.CreateReader(vm.UploadTemplate.InputStream);
                    var conf = new ExcelDataSetConfiguration()
                    {
                        ConfigureDataTable = a => new ExcelDataTableConfiguration
                        {
                            UseHeaderRow = true
                        }
                    };
                    DataSet dataSet = reader.AsDataSet(conf);
                    var dataTable = dataSet.Tables[0];
                    int rowc = 0;
                    foreach (DataRow row in dataTable.Rows)
                    {
                        if (rowc != 0)
                        {
                            Warehouse_Ubication WU = new Warehouse_Ubication();
                            WU.Ubication_X = row.ItemArray[0].ToString();
                            WU.Ubication_Y = row.ItemArray[1].ToString();
                            WU.Ubication_Z = row.ItemArray[2].ToString();
                            WU.Volume = Convert.ToDecimal(row.ItemArray[3].ToString());
                            WU.In_use = false;
                            WU.Created_Date = DateTime.Now;
                            WU.Created_User = CurrentUserId;

                            if (!Warehouse.Warehouse_Ubication.Any(a =>
                             a.Ubication_X == WU.Ubication_X &&
                             a.Ubication_Y == WU.Ubication_Y &&
                             a.Ubication_Z == WU.Ubication_Z))

                                Warehouse.Warehouse_Ubication.Add(WU);
                        }
                        rowc++;
                    } 
                    _WarehouseRepository.Edit(Warehouse);
                    _unitOfWork.Commit();
                }

                Warehouse = _WarehouseRepository.FindBy(a => a.Id == vm.Id && a.Cat_CompanyId_FK == CurrentCompanyId).FirstOrDefault();
                vm = new WarehouseVM(Warehouse, null);
                vm.WarehouseUbicationVM = new List<WarehouseUbicationVM>();
                foreach (var wu in Warehouse.Warehouse_Ubication.OrderBy(o => o.Ubication_X).ThenBy(t=> t.Ubication_Y).ThenBy(t => t.Ubication_Z))
                { vm.WarehouseUbicationVM.Add(new WarehouseUbicationVM(wu)); }
            }
            catch { return RedirectToAction("Edit",vm.Id); }

            ViewBag.ActionMenuUrl = "/Warehouses/Warehouse/Index";

            ViewBag.Title = Resource.Detail + " " + Resource.Ubication + " " + vm.Code + " - " + vm.Name;
            ViewBag.Action = "UbicationDetail";


            return View("UbicationDetail", vm);
        }

        public ActionResult Clone(int Id)
        {
            WarehouseVM vmw =new  WarehouseVM();
            ViewBag.ActionMenuUrl = "/Warehouses/Warehouse/Index";
            try
            {
                var Warehouse = _WarehouseRepository.FindBy(a=>a.Id== Id && a.Cat_CompanyId_FK == CurrentCompanyId).FirstOrDefault();
                if (Warehouse == null)
                    return RedirectToAction("Index");
                var TypeProductIs = _WarehouseTypeProductRepository.FindBy(a => a.WHS_WarehouseId_FK == Warehouse.Id).Select(a => a.Sys_TypeProductId_FK).ToList();
                var Articles = _ArticleRepository.FindBy(a => a.ArticleTypeProduct.Any(b => TypeProductIs.Contains(b.Sys_TypeProductId_FK)) && a.Cat_CompanyId_FK == CurrentCompanyId).ToList();
                var Selected = _WarehouseItemRepository.FindBy(a => a.WHS_WarehouseId_FK == Warehouse.Id && a.Active).Select(a => a.Cat_ArticleId_FK).ToList();

                //vmw = new WarehouseVM(Warehouse, Articles);

               
                vmw = new WarehouseVM(Warehouse, Articles)
                {
                    Code = ""

                };
                foreach (var item in vmw.Item)
                    if (Selected.Contains(item.ArticleId))
                        item.Selected = true;
            }
            catch (Exception)
            {

                return RedirectToAction("Index");
            }

            ViewBag.Title = Resource.Clone + " " + Resource.Warehouse;
            ViewBag.Action = "Create";

            ViewBag.TypeWarehouse = _IComboBox.GetTypeWarehouse(true);
            ViewBag.TypeProduct = _IComboBox.GetTypeProduct(true);
            ViewBag.Country = _IComboBox.GetCountry(true);
            ViewBag.Account = _IComboBox.GetAccount(CurrentCompanyId, true);
            ViewBag.Provider = _IComboBox.GetProvider(CurrentCompanyId, true);
            ViewBag.Region = _IComboBox.GetRegion(CurrentCompanyId, true);
            ViewBag.Customer = _IComboBox.GetCustomer(CurrentCompanyId, true);
            WarehouseVM vm = new WarehouseVM
            {
                Comlogistic = _CompanyRepository.GetSingle(s => s.Id == CurrentCompanyId, i => i.CompanySystemAlteration).CompanySystemAlteration.Logistic
            };

            ViewBag.Roles = _IComboBox.GetRoles();

            return View("Warehouse", vmw);
        }
        #endregion

        #region Branch 
        public ActionResult IndexB()
        {
            ViewBag.ActionMenuUrl = "/Warehouses/Warehouse/Index";

            ViewBag.Branch = _CompanyRepository.GetSingle(s => s.Id == CurrentCompanyId, i => i.CompanySystemAlteration)
                .CompanySystemAlteration.Branch;
            ViewBag.TypeWarehouse = _IComboBox.GetTypeWarehouse(true);
            ViewBag.TypeProduct = _IComboBox.GetTypeProduct(true);

            ViewBag.Zone = _IComboBox.GetZone(CurrentCompanyId, true);
            ViewBag.Division = _IComboBox.GetDivision(CurrentCompanyId, true);
            ViewBag.Plaza = _IComboBox.GetPlaza(CurrentCompanyId, true);
            ViewBag.BranchClassification = _IComboBox.GetBranchClassification(CurrentCompanyId, true);
            ViewBag.BranchType = _IComboBox.GetBranchType(CurrentCompanyId, true);
            ViewBag.State = _IComboBox.GetState(1, true);
            ViewBag.TimeZone  = GetTimeZone();

            ViewBag.CityId = "";
            ViewBag.PlazaId = "";

      
               var Result= _WarehouseRepository.FindBy(a => a.Cat_CompanyId_FK == CurrentCompanyId && a.Active)
                                             .OrderBy(x => x.Code)
                                             .ToList()
                                             .Select(item => new WarehouseVM(item, true));
                                             
            

            return View(Result);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult IndexB(int? TypeWarehouse, 
            int? Zone, int? Division,
            int? State, int? City,
            int? Plaza, int? BranchClassification,
            int? BranchType )
        {
            ViewBag.ActionMenuUrl = "/Warehouses/Warehouse/Index";

            ViewBag.Branch = _CompanyRepository.GetSingle(s => s.Id == CurrentCompanyId, i => i.CompanySystemAlteration)
                .CompanySystemAlteration.Branch;
            ViewBag.TypeWarehouse = _IComboBox.GetTypeWarehouse(true);
            ViewBag.TypeProduct = _IComboBox.GetTypeProduct(true);

            ViewBag.Zone = _IComboBox.GetZone(CurrentCompanyId, true);
            ViewBag.Division = _IComboBox.GetDivision(CurrentCompanyId, true);
            ViewBag.Plaza = _IComboBox.GetPlaza(CurrentCompanyId, true);
            ViewBag.BranchClassification = _IComboBox.GetBranchClassification(CurrentCompanyId, true);
            ViewBag.BranchType = _IComboBox.GetBranchType(CurrentCompanyId, true);
            ViewBag.State = _IComboBox.GetState(1, true);
            ViewBag.TimeZone = GetTimeZone();

            ViewBag.CityId = City;
            ViewBag.PlazaId = Plaza;
            ICollection<WarehouseVM> Result = new List<WarehouseVM>();
            try
            {
                var result = _WarehouseRepository.GetAll()
                .Where(a =>
                    a.Cat_CompanyId_FK == CurrentCompanyId
                    && (TypeWarehouse == null || a.Sys_TypeWarehouseId_FK == TypeWarehouse) 
                    && (Zone == null || a.Cat_ZoneId_FK== Zone)
                    && (Division == null || a.Cat_DivisionId_FK == Division)
                    && (Plaza == null || a.Cat_PlazaId_FK == Plaza)
                    && (State == null || a.City.Cat_StateId_FK == State)
                    && (City == null || a.Cat_CityId_FK == City)
                    && (BranchClassification == null || a.Cat_BranchClassificationId_FK == BranchClassification)
                    && (BranchType == null || a.Cat_BranchTypeId_FK == BranchType) 
                ).ToList();
                foreach (var item in result.OrderBy(x => x.Code))
                    Result.Add(new WarehouseVM(item));

                string Log = ViewBag.CompanyRFC + " ; " + ViewBag.FullUserName + " ; " + CurrentUserId + " ; " + DateTime.Now
             + "; Busqueda ; Catalogo Warehouse;";
                Utilities.SaveLogger(Log, CurrentPathFiles + "/" + CurrentCompanyId + "/Bitacora/");
            }
            catch { }


            return View(Result);
        }


        public ActionResult WarehouseItemMaxArt()
        { 
            ViewBag.Branch = _CompanyRepository.GetSingle(s => s.Id == CurrentCompanyId, i => i.CompanySystemAlteration)
                .CompanySystemAlteration.Branch;
            ViewBag.TypeWarehouse = _IComboBox.GetTypeWarehouse(true);
            ViewBag.TypeProduct = _IComboBox.GetTypeProduct(true);

            ViewBag.Zone = _IComboBox.GetZone(CurrentCompanyId, true);
            ViewBag.Division = _IComboBox.GetDivision(CurrentCompanyId, true);
            ViewBag.Plaza = _IComboBox.GetPlaza(CurrentCompanyId, true);
            ViewBag.BranchClassification = _IComboBox.GetBranchClassification(CurrentCompanyId, true);
            ViewBag.BranchType = _IComboBox.GetBranchType(CurrentCompanyId, true);
            ViewBag.State = _IComboBox.GetState(1, true);
            ViewBag.Warehouse = _IComboBox.GetWarehouse(CurrentCompanyId, true, false, null, null);

            ViewBag.CityId = "";
            ViewBag.PlazaId = "";
  

            return View( );
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult WarehouseItemMaxArt(
            DateTime DateStart,
            DateTime DateEnd,
            int? TypeWarehouse, 
            int? Zone, int? Division,
            int? State, int? City,
            int? Plaza, int? BranchClassification,
            int? BranchType, int? BranchOffice)
        { 

            ViewBag.Branch = _CompanyRepository.GetSingle(s => s.Id == CurrentCompanyId, i => i.CompanySystemAlteration)
                .CompanySystemAlteration.Branch;
            ViewBag.TypeWarehouse = _IComboBox.GetTypeWarehouse(true);
            ViewBag.TypeProduct = _IComboBox.GetTypeProduct(true);

            ViewBag.Zone = _IComboBox.GetZone(CurrentCompanyId, true);
            ViewBag.Division = _IComboBox.GetDivision(CurrentCompanyId, true);
            ViewBag.Plaza = _IComboBox.GetPlaza(CurrentCompanyId, true);
            ViewBag.BranchClassification = _IComboBox.GetBranchClassification(CurrentCompanyId, true);
            ViewBag.BranchType = _IComboBox.GetBranchType(CurrentCompanyId, true);
            ViewBag.State = _IComboBox.GetState(1, true);
            ViewBag.Warehouse = _IComboBox.GetWarehouse(CurrentCompanyId, true);

            ViewBag.CityId = City;
            ViewBag.PlazaId = Plaza;
            ICollection<WarehouseItemVM> Result = new List<WarehouseItemVM>();
            try
            {
                if (User.IsInRole("POS_Supervisor"))
                {
                    Plaza = CurrentUserPlazaId;
                    ViewBag.PlazaId = CurrentUserPlazaId;
                }
                ViewBag.Warehouse = _IComboBox.GetWarehouse(CurrentCompanyId, true, false, Plaza, null);

                var result = _WarehouseRepository.GetAll()
                .Where(a =>
                    a.Cat_CompanyId_FK == CurrentCompanyId
                    && (TypeWarehouse == null || a.Sys_TypeWarehouseId_FK == TypeWarehouse)
                    && (Zone == null || a.Cat_ZoneId_FK == Zone)
                    && (Division == null || a.Cat_DivisionId_FK == Division)
                    && (Plaza == null || a.Cat_PlazaId_FK == Plaza)
                    && (State == null || a.City.Cat_StateId_FK == State)
                    && (City == null || a.Cat_CityId_FK == City)
                    && (BranchOffice == null || a.Id == BranchOffice)
                    && (BranchClassification == null || a.Cat_BranchClassificationId_FK == BranchClassification)
                    && (BranchType == null || a.Cat_BranchTypeId_FK == BranchType)
                ).ToList();
                foreach (var item in result)
                {
                    List<MassTransferItemResult> lisSale = GetItemsReorder(item.Id, DateStart,DateEnd);
                    foreach (var wI in item.WarehouseItem)
                    {
                        var New = new WarehouseItemVM(wI);
                        if (lisSale.Any(w => w.ItemId == wI.Cat_ArticleId_FK))
                            New.MaxArt = Convert.ToInt32( lisSale.Single(w => w.ItemId == wI.Cat_ArticleId_FK).MaxArtCal); 
                        Result.Add(New);
                    }
                }
                 
            }
            catch (Exception e)
            { }


            return View(Result);
        }



        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult WarehouseItemMaxArtSave(
            ICollection<WarehouseItemVM> Result)
        {

            ViewBag.Branch = _CompanyRepository.GetSingle(s => s.Id == CurrentCompanyId, i => i.CompanySystemAlteration)
                .CompanySystemAlteration.Branch;
            ViewBag.TypeWarehouse = _IComboBox.GetTypeWarehouse(true);
            ViewBag.TypeProduct = _IComboBox.GetTypeProduct(true);

            ViewBag.Zone = _IComboBox.GetZone(CurrentCompanyId, true);
            ViewBag.Division = _IComboBox.GetDivision(CurrentCompanyId, true);
            ViewBag.Plaza = _IComboBox.GetPlaza(CurrentCompanyId, true);
            ViewBag.BranchClassification = _IComboBox.GetBranchClassification(CurrentCompanyId, true);
            ViewBag.BranchType = _IComboBox.GetBranchType(CurrentCompanyId, true);
            ViewBag.State = _IComboBox.GetState(1, true);
            ViewBag.Warehouse = _IComboBox.GetWarehouse(CurrentCompanyId, true);
            ViewBag.Convenios = _IComboBox.GetConvenios(CurrentCompanyId, true);
            ViewBag.Financial = _IComboBox.GetFinancial();
            ViewBag.CityId = "";
            ViewBag.PlazaId = "";
            try
            {
                List<int> Ids = Result.Select(s => s.Id).ToList();

                foreach (var Witem in _WarehouseItemRepository.GetAll().Where(w=> Ids.Contains(w.Id)))
                {
                    var item = Result.Single(s => s.Id == Witem.Id);
                    Witem.MaxArticle = item.MaxArt;
                    Witem.Modified_Date = DateTime.Now;
                    Witem.Modified_User = CurrentUserId;
                    _WarehouseItemRepository.Edit(Witem);
                }
                _unitOfWork.Commit(); 
            }
            catch { }


            return View("WarehouseItemMaxArt",Result);
        }

        public ActionResult CreateB()
        {
            ViewBag.ActionMenuUrl = "/Warehouses/Warehouse/Index";
            ViewBag.ActionMenuOperation = "Write";

            ViewBag.Title = Resource.New + " " + Resource.Warehouse;
            ViewBag.Action = "CreateB";

            ViewBag.TypeWarehouse = _IComboBox.GetTypeWarehouse(true);
            ViewBag.TypeProduct = _IComboBox.GetTypeProduct(true);
            ViewBag.Country = _IComboBox.GetCountry(true);
            ViewBag.Account = _IComboBox.GetAccount(CurrentCompanyId, true);

            ViewBag.Customer = _IComboBox.GetCustomer(CurrentCompanyId, true);

            ViewBag.Zone = _IComboBox.GetZone(CurrentCompanyId, true);
            ViewBag.Division = _IComboBox.GetDivision(CurrentCompanyId, true);
            ViewBag.Plaza = _IComboBox.GetPlaza(CurrentCompanyId, true);
            ViewBag.BranchClassification = _IComboBox.GetBranchClassification(CurrentCompanyId, true);
            ViewBag.BranchType = _IComboBox.GetBranchType(CurrentCompanyId, true);
            ViewBag.TemplatesCredito = _IComboBox.GetTemplateCredito(CurrentCompanyId, true);


            WarehouseVM vm = new WarehouseVM
            {
                Comlogistic = _CompanyRepository.GetSingle(s => s.Id == CurrentCompanyId, i => i.CompanySystemAlteration).CompanySystemAlteration.Logistic
            };

            ViewBag.Roles = _IComboBox.GetRoles();
            ViewBag.TimeZone = GetTimeZone();
            ViewBag.TypeTaxesInItem = _IComboBox.GetTypeTaxesinArticle();
            ViewBag.ValueTaxes = _IComboBox.GetValueTaxes(0, 0, true);
            ViewBag.Convenios = _IComboBox.GetConvenios(CurrentCompanyId, true);
            ViewBag.Financial = _IComboBox.GetFinancial();
            ViewBag.FiscalAddress = _IComboBox.GetFiscalAddress(CurrentCompanyId, true);
            return View("Branch", vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult CreateB(WarehouseVM vm)
        {
            ViewBag.ActionMenuUrl = "/Warehouses/Warehouse/Index";
            ViewBag.ActionMenuOperation = "Write"; 
            try
            {
                if (vm.Code != null)
                    if (_WarehouseRepository.CodeExists(vm.Code, null, CurrentCompanyId))
                        ModelState.AddModelError("Code", Resource.CodeExists);

                if (ModelState.IsValid)
                {
                    Warehouse NewWarehouse = new Warehouse();
                    NewWarehouse.UpdateWarehouseBranch(vm, CurrentCompanyId, CurrentUserId, true);

                    if (vm.JsonDevice != "" && vm.JsonDevice != null)
                    {
                        var ListItem = new JavaScriptSerializer().
                          Deserialize<List<WarehouseDeviceVM>>(vm.JsonDevice);

                        foreach (var i in ListItem)
                        {
                            WarehouseDevice WD = new WarehouseDevice();
                            WD.Cat_DeviceId_FK = i.Cat_DeviceId_FK;
                            NewWarehouse.WarehouseDevice.Add(WD);
                        
                        }
                    }


                    if (vm.JsonFinancial != "" && vm.JsonFinancial != null)
                    {
                        var ListItem = new JavaScriptSerializer().
                          Deserialize<List<WarehouseFinancialVM>>(vm.JsonFinancial);

                        foreach (var i in ListItem)
                        {
                            WarehouseFinancial WD = new WarehouseFinancial();
                            WD.Cat_FinancialId_FK = i.Cat_FinancialId.Value;
                            WD.Credential = i.Credential;
                            NewWarehouse.WarehouseFinancial.Add(WD);

                        }
                    }

                    _WarehouseRepository.Add(NewWarehouse);
                    _unitOfWork.Commit();

                    return RedirectToAction("Index");
                }
            }
            catch (Exception e) {
                ModelState.AddModelError("", e);
            }
            var xxx = ModelState.Where(a => a.Value.Errors.Count > 0);
            var yy = ModelState.Where(a => a.Value.Errors.Count > 0).Select(a => a.Value.Errors).ToList();
            ViewBag.Title = Resource.New + " " + Resource.Warehouse;
            ViewBag.Action = "CreateB";

            ViewBag.TypeWarehouse = _IComboBox.GetTypeWarehouse(true);
            ViewBag.TypeProduct = _IComboBox.GetTypeProduct(true);
            ViewBag.Country = _IComboBox.GetCountry(true);
            ViewBag.Account = _IComboBox.GetAccount(CurrentCompanyId, true);

            ViewBag.Customer = _IComboBox.GetCustomer(CurrentCompanyId, true);
            ViewBag.Zone = _IComboBox.GetZone(CurrentCompanyId, true);
            ViewBag.Division = _IComboBox.GetDivision(CurrentCompanyId, true);
            ViewBag.Plaza = _IComboBox.GetPlaza(CurrentCompanyId, true);
            ViewBag.BranchClassification = _IComboBox.GetBranchClassification(CurrentCompanyId, true);
            ViewBag.BranchType = _IComboBox.GetBranchType(CurrentCompanyId, true);
            ViewBag.TypeTaxesInItem = _IComboBox.GetTypeTaxesinArticle();
            ViewBag.ValueTaxes = _IComboBox.GetValueTaxes(0, 0, true);
            ViewBag.Convenios = _IComboBox.GetConvenios(CurrentCompanyId, true);
            ViewBag.Financial = _IComboBox.GetFinancial();
            ViewBag.FiscalAddress = _IComboBox.GetFiscalAddress(CurrentCompanyId, true);
            ViewBag.TemplatesCredito = _IComboBox.GetTemplateCredito(CurrentCompanyId, true);

            ViewBag.TimeZone = GetTimeZone();
            return View("Branch", vm);
        }

        public ActionResult EditB(int Id)
        {
            WarehouseVM vm = new WarehouseVM();
            try
            {
                var Warehouse = _WarehouseRepository.GetSingle(a => a.Id == Id && a.Cat_CompanyId_FK == CurrentCompanyId);
                if (Warehouse == null)
                    return RedirectToAction("Index");

         
                vm = new WarehouseVM(Warehouse);

             
            }
            catch { return RedirectToAction("Index"); }

            ViewBag.ActionMenuUrl = "/Warehouses/Warehouse/Index";
            ViewBag.ActionMenuOperation = "Edit";

            ViewBag.Title = Resource.Edit + " " + Resource.Warehouse + " " + vm.Code + " - " + vm.Name;
            ViewBag.Action = "EditB";

            ViewBag.TypeWarehouse = _IComboBox.GetTypeWarehouse(true);
            ViewBag.TypeProduct = _IComboBox.GetTypeProduct(true);
            ViewBag.Country = _IComboBox.GetCountry(true);
            ViewBag.Account = _IComboBox.GetAccount(CurrentCompanyId, true);
            ViewBag.Customer = _IComboBox.GetCustomer(CurrentCompanyId, true);


            ViewBag.Zone = _IComboBox.GetZone(CurrentCompanyId, true);
            ViewBag.Division = _IComboBox.GetDivision(CurrentCompanyId, true);
            ViewBag.Plaza = _IComboBox.GetPlaza(CurrentCompanyId, true);
            ViewBag.BranchClassification = _IComboBox.GetBranchClassification(CurrentCompanyId, true);
            ViewBag.BranchType = _IComboBox.GetBranchType(CurrentCompanyId, true);
            ViewBag.TypeTaxesInItem = _IComboBox.GetTypeTaxesinArticle();
            ViewBag.ValueTaxes = _IComboBox.GetValueTaxes(0, 0, true);
            ViewBag.TimeZone = GetTimeZone();
            ViewBag.Convenios = _IComboBox.GetConvenios(CurrentCompanyId, true);
            ViewBag.TemplatesCredito = _IComboBox.GetTemplateCredito(CurrentCompanyId, true, vm.Cre_TemplateCredito_FK);

            ViewBag.Financial = _IComboBox.GetFinancial();
            ViewBag.FiscalAddress = _IComboBox.GetFiscalAddress(CurrentCompanyId, true);
            return View("Branch", vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult EditB(WarehouseVM vm)
        {
            ViewBag.ActionMenuUrl = "/Warehouses/Warehouse/Index";
            ViewBag.ActionMenuOperation = "Edit";

            try
            {
                var WarehouseData = _WarehouseRepository.GetSingle(a => a.Id == vm.Id && 
                                                                        a.Cat_CompanyId_FK == CurrentCompanyId);
                if (WarehouseData == null)
                    ModelState.AddModelError("", Resource.AnUnexpectedError);

                if (vm.Code != null)
                    if (_WarehouseRepository.CodeExists(WarehouseData.Code, WarehouseData.Id, CurrentCompanyId))
                        ModelState.AddModelError("Code", Resource.CodeExists);

                if (ModelState.IsValid)
                {
                    
                    

                    _WarehouseTypeProductRepository.DeleteWhere(a => a.WHS_WarehouseId_FK == WarehouseData.Id);
                    _WarehouseRolesInChargerepository.DeleteWhere(a => a.WHS_WarehouseId_FK == WarehouseData.Id);
                    _WarehouseFinancialRepository.DeleteWhere(w => w.WHS_WarehouseId_FK == WarehouseData.Id);
                    _WarehouseDeviceRepository.DeleteWhere(w => w.WHS_WarehouseId_FK == WarehouseData.Id);
                    _unitOfWork.Commit();

                    #region Turn off Everything
                    ////////////if (Warehouse.WarehouseItem != null)
                    ////////////    foreach (var item in Warehouse.WarehouseItem)
                    ////////////        item.ActiveWarehouseItem(false, CurrentCompanyId);
                    #endregion

                    WarehouseData.UpdateWarehouseBranch(vm, CurrentCompanyId, CurrentUserId, false);


                    if (vm.JsonDevice != "" && vm.JsonDevice != null)
                    {
                        var ListItem = new JavaScriptSerializer().
                          Deserialize<List<WarehouseDeviceVM>>(vm.JsonDevice);

                        
                        foreach (var i in ListItem)
                        {
                            WarehouseDevice WD = new WarehouseDevice
                            {
                                Cat_DeviceId_FK = i.Cat_DeviceId_FK
                            };
                            WarehouseData.WarehouseDevice.Add(WD);

                        }
                    }
                     
           

                    if(vm.Financial_keys!=null && vm.Financial_keys.Count > 0)
                    {
                        var FInancialJesToAdd = vm.Financial_keys.Where(a=>a.Retail_FinancialKeyId!=null)
                                                                 .Select(f => new WarehouseFinancial()
                        {
                            WHS_WarehouseId_FK = WarehouseData.Id,
                            Cat_RetailFinancialKeysId_FK = f.Retail_FinancialKeyId
                        });
                        _WarehouseFinancialRepository.AddRange(FInancialJesToAdd);
                    }

                    if (vm.UploadTemplate != null)
                    {
                        IExcelDataReader reader;
                        reader = ExcelReaderFactory.CreateReader(vm.UploadTemplate.InputStream);
                        var conf = new ExcelDataSetConfiguration()
                        {
                            ConfigureDataTable = a => new ExcelDataTableConfiguration
                            {
                                UseHeaderRow = true
                            }
                        };
                        DataSet dataSet = reader.AsDataSet(conf);
                        var dataTable = dataSet.Tables[0];
                        int rowc = 0;
                        foreach (DataRow row in dataTable.Rows)
                        {
                            if (rowc != 0)
                            {
                                Warehouse_Ubication WU = new Warehouse_Ubication();
                                WU.Ubication_X = row.ItemArray[0].ToString();
                                WU.Ubication_Y = row.ItemArray[1].ToString();
                                WU.Ubication_Z = row.ItemArray[2].ToString();
                                WU.Volume = Convert.ToDecimal(row.ItemArray[3].ToString());
                                WU.In_use = false;
                                WU.Created_Date = DateTime.Now;
                                WU.Created_User = CurrentUserId;

                                if (!WarehouseData.Warehouse_Ubication.Any(a =>
                                 a.Ubication_X == WU.Ubication_X &&
                                 a.Ubication_Y == WU.Ubication_Y &&
                                 a.Ubication_Z == WU.Ubication_Z))

                                    WarehouseData.Warehouse_Ubication.Add(WU);
                            }
                            rowc++;
                        }
                    }

                    _WarehouseRepository.Edit(WarehouseData);
                    _unitOfWork.Commit();

                    if (vm.UploadTemplate != null)
                    {
                        return RedirectToAction("EditB", WarehouseData.Id);
                    }
                    return RedirectToAction("Index");
                }
            }
            catch (Exception e)
            { ModelState.AddModelError("", Resource.AnUnexpectedError); }

            ViewBag.Title = Resource.Edit + " " + Resource.Warehouse + " " + vm.Code + " - " + vm.Name;
            ViewBag.Action = "EditB";

            ViewBag.TypeWarehouse = _IComboBox.GetTypeWarehouse(true);
            ViewBag.TypeProduct = _IComboBox.GetTypeProduct(true);
            ViewBag.Country = _IComboBox.GetCountry(true);
            ViewBag.Account = _IComboBox.GetAccount(CurrentCompanyId, true);
            ViewBag.Customer = _IComboBox.GetCustomer(CurrentCompanyId, true);

            ViewBag.Zone = _IComboBox.GetZone(CurrentCompanyId, true);
            ViewBag.Division = _IComboBox.GetDivision(CurrentCompanyId, true);
            ViewBag.Plaza = _IComboBox.GetPlaza(CurrentCompanyId, true);
            ViewBag.BranchClassification = _IComboBox.GetBranchClassification(CurrentCompanyId, true);
            ViewBag.BranchType = _IComboBox.GetBranchType(CurrentCompanyId, true);
            ViewBag.TimeZone = GetTimeZone();
            ViewBag.TypeTaxesInItem = _IComboBox.GetTypeTaxesinArticle();
            ViewBag.ValueTaxes = _IComboBox.GetValueTaxes(0, 0, true);
            ViewBag.Convenios = _IComboBox.GetConvenios(CurrentCompanyId, true);
            ViewBag.Financial = _IComboBox.GetFinancial();
            ViewBag.FiscalAddress = _IComboBox.GetFiscalAddress(CurrentCompanyId,true); 
            ViewBag.TemplatesCredito = _IComboBox.GetTemplateCredito(CurrentCompanyId, true, vm.Cre_TemplateCredito_FK);

            return View("Branch", vm);
        }
         
        public ActionResult CloneB(int Id)
        {
            WarehouseVM vmw = new WarehouseVM();
            ViewBag.ActionMenuUrl = "/Warehouses/Warehouse/Index";
            try
            {
                var Warehouse = _WarehouseRepository.FindBy(a => a.Id == Id && a.Cat_CompanyId_FK == CurrentCompanyId).FirstOrDefault();
                if (Warehouse == null)
                    return RedirectToAction("Index");
                var TypeProductIs = _WarehouseTypeProductRepository.FindBy(a => a.WHS_WarehouseId_FK == Warehouse.Id).Select(a => a.Sys_TypeProductId_FK).ToList();
                var Articles = _ArticleRepository.FindBy(a => a.ArticleTypeProduct.Any(b => TypeProductIs.Contains(b.Sys_TypeProductId_FK)) && a.Cat_CompanyId_FK == CurrentCompanyId).ToList();
                var Selected = _WarehouseItemRepository.FindBy(a => a.WHS_WarehouseId_FK == Warehouse.Id && a.Active).Select(a => a.Cat_ArticleId_FK).ToList();
                 
                vmw = new WarehouseVM(Warehouse, Articles)
                {
                    Code = ""

                };
                foreach (var item in vmw.Item)
                    if (Selected.Contains(item.ArticleId))
                        item.Selected = true;
            }
            catch (Exception)
            {

                return RedirectToAction("Index");
            }

            ViewBag.Title = Resource.Clone + " " + Resource.Warehouse;
            ViewBag.Action = "CreateB";

            ViewBag.TypeWarehouse = _IComboBox.GetTypeWarehouse(true);
            ViewBag.TypeProduct = _IComboBox.GetTypeProduct(true);
            ViewBag.Country = _IComboBox.GetCountry(true);
            ViewBag.Account = _IComboBox.GetAccount(CurrentCompanyId, true);
            ViewBag.Customer = _IComboBox.GetCustomer(CurrentCompanyId, true);

            ViewBag.Zone = _IComboBox.GetZone(CurrentCompanyId, true);
            ViewBag.Division = _IComboBox.GetDivision(CurrentCompanyId, true);
            ViewBag.Plaza = _IComboBox.GetPlaza(CurrentCompanyId, true);
            ViewBag.BranchClassification = _IComboBox.GetBranchClassification(CurrentCompanyId, true);
            ViewBag.BranchType = _IComboBox.GetBranchType(CurrentCompanyId, true);
            ViewBag.TimeZone = GetTimeZone();
            ViewBag.TypeTaxesInItem = _IComboBox.GetTypeTaxesinArticle();
            ViewBag.ValueTaxes = _IComboBox.GetValueTaxes(0, 0, true);
            WarehouseVM vm = new WarehouseVM
            {
                Comlogistic = _CompanyRepository.GetSingle(s => s.Id == CurrentCompanyId, i => i.CompanySystemAlteration).CompanySystemAlteration.Logistic
            };

            ViewBag.Roles = _IComboBox.GetRoles();
            ViewBag.Convenios = _IComboBox.GetConvenios(CurrentCompanyId, true);
            ViewBag.Financial = _IComboBox.GetFinancial();
            ViewBag.FiscalAddress = _IComboBox.GetFiscalAddress(CurrentCompanyId, true);
            ViewBag.TemplatesCredito = _IComboBox.GetTemplateCredito(CurrentCompanyId, true);
            return View("Branch", vmw);
        }

        public ActionResult GetExcelIndexB(int? TypeWarehouse, int? Zone, int? Division,
            int? State, int? City, int? Plaza, int? BranchClassification,
            int? BranchType)
        {
            try
            {
                DataTable dt = new DataTable();

                dt.Columns.Add(Resource.Code, typeof(string));
                dt.Columns.Add(Resource.Name, typeof(string));
                dt.Columns.Add(Resource.PriceList, typeof(string));
                dt.Columns.Add(Resource.DiscountList, typeof(string));
                dt.Columns.Add(Resource.TypeWarehouse, typeof(string));
                dt.Columns.Add(Resource.Division, typeof(string));
                dt.Columns.Add(Resource.Zone, typeof(string));
                dt.Columns.Add(Resource.State, typeof(string));
                dt.Columns.Add(Resource.City, typeof(string));
                dt.Columns.Add(Resource.Plaza, typeof(string));
                dt.Columns.Add(Resource.BranchClassification, typeof(string));
                dt.Columns.Add(Resource.BranchType, typeof(string));
                dt.Columns.Add(Resource.Account, typeof(string));
                dt.Columns.Add(Resource.RolesInCharge, typeof(string));
                dt.Columns.Add(Resource.Active, typeof(string));

                var result = _WarehouseRepository.GetAll()
                .Where(a =>
                    a.Cat_CompanyId_FK == CurrentCompanyId
                    && (TypeWarehouse == null || a.Sys_TypeWarehouseId_FK == TypeWarehouse)
                    && (Zone == null || a.Cat_ZoneId_FK == Zone)
                    && (Division == null || a.Cat_DivisionId_FK == Division)
                    && (Plaza == null || a.Cat_PlazaId_FK == Plaza)
                    && (State == null || a.City.Cat_StateId_FK == State)
                    && (City == null || a.Cat_CityId_FK == City)
                    && (BranchClassification == null || a.Cat_BranchClassificationId_FK == BranchClassification)
                    && (BranchType == null || a.Cat_BranchTypeId_FK == BranchType)
                ).OrderBy(x => x.Code).ToList();


                foreach (var item in result)
                {
                    var Data = new WarehouseVM(item);

                    dt.Rows.Add(
                        Data.Code,
                        Data.Name,
                        Data.PriceList,
                        Data.PLSpecialOffer,
                        Data.TypeWarehouse,
                        Data.Division,
                        Data.Zona,
                        Data.State,
                        Data.City,
                        Data.Plaza,
                        Data.BranchClassification,
                        Data.BranchType,
                        Data.Account,
                        Data.RolesInCharge,
                        Data.Active ? "Si" : "No"
                        );
                }

                string FileName = string.Format("{0}", Resource.Warehouses);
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

        #endregion

        #region Ubication

        public ActionResult DeleteUbication(int UBID)
        {
            WarehouseVM vmw = new WarehouseVM(); 
            try
            {
                 _Warehouse_UbicationRepository.DeleteWhere(a => a.Id == UBID) ;
                _unitOfWork.Commit();
            }
            catch (Exception)
            {


                return Json(0);
            } 
            return Json(1);
        }
        public ActionResult EditUbication(WarehouseUbicationVM vm)
        {
            WarehouseVM vmw = new WarehouseVM();
            try
            {
                Warehouse_Ubication WU = _Warehouse_UbicationRepository.GetSingle(s => s.Id == vm.Id);

                Warehouse_Ubication WExist = _Warehouse_UbicationRepository.GetSingle(s => s.WHS_WarehouseId_FK == WU.WHS_WarehouseId_FK
                && s.Id != WU.Id
                && s.Ubication_X == vm.Ubication_X
                 && s.Ubication_Y == vm.Ubication_Y
                  && s.Ubication_Z == vm.Ubication_Z);

                if (WExist != null)
                {
                    return Json(0);
                }
                else
                if (WU.Volume <= 0)
                {
                    return Json(2);
                }

                WU.Ubication_X = vm.Ubication_X;
                WU.Ubication_Y = vm.Ubication_Y;
                WU.Ubication_Z = vm.Ubication_Z;
                WU.Volume = vm.Volume;
                _Warehouse_UbicationRepository.Edit(WU);
                _unitOfWork.Commit();
            }
            catch (Exception)
            { 
                return Json(0);
            }
            return Json(1);
        }
        public ActionResult DivUbication(WarehouseUbicationVM vm)
        {
            WarehouseVM vmw = new WarehouseVM();
            try
            {

                Warehouse_Ubication WU = _Warehouse_UbicationRepository.GetSingle(s => s.Id == vm.Id);

                Warehouse_Ubication WExist = _Warehouse_UbicationRepository.GetSingle(s => s.WHS_WarehouseId_FK == WU.WHS_WarehouseId_FK
                && s.Ubication_X == vm.Ubication_X
                 && s.Ubication_Y == vm.Ubication_Y
                  && s.Ubication_Z == vm.Ubication_Z);

                if (WExist != null)
                {
                    return Json(0);
                }
                else
                if (WU.Volume < vm.Volume && vm.New == false)
                {
                    return Json(2);
                }
                else
                if (WU.Volume <= 0 && vm.New == true)
                {
                    return Json(3);
                }
                Warehouse_Ubication NWU = new Warehouse_Ubication();
                NWU.Ubication_X = vm.Ubication_X;
                NWU.Ubication_Y = vm.Ubication_Y;
                NWU.Ubication_Z = vm.Ubication_Z;
                NWU.Volume = vm.Volume;
                NWU.In_use = false;
                NWU.WHS_WarehouseId_FK = WU.WHS_WarehouseId_FK;
                NWU.Created_Date = DateTime.Now;
                NWU.Created_User = CurrentUserId;

                if (!vm.New)
                {
                    WU.Volume -= vm.Volume; 
                    if (WU.Volume < 0)
                        WU.Volume = 0;

                    WU.Modified_Date = DateTime.Now;
                    WU.Modified_User = CurrentUserId;
                }

                _Warehouse_UbicationRepository.Edit(WU);
                _Warehouse_UbicationRepository.Add(NWU);
                _unitOfWork.Commit();
            }
            catch (Exception)
            {
                return Json(0);
            }
            return Json(1);
        }
        #endregion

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
                return Json(_IComboBox.GetPlaza(CurrentCompanyId, true));
            }
            catch { return Json(0); }
        }

        public ActionResult GetSociosForInversionista(int InversionistaId)
        {
            try
            {
                return Json(_IComboBox.GetSocioForInversionista(CurrentCompanyId, true, InversionistaId));
            }
            catch { return Json(0); }
        }
        public ActionResult GetSociosForConvenio(int ConvenioId)
        {
            try
            {
                return Json(_IComboBox.GetSocioForConvenio(CurrentCompanyId, true, ConvenioId));
            }
            catch { return Json(0); }
        }


        public ActionResult GetArticles(int WarehouseId, List<int> TypeProductIds)
        {
            try
            {
                WarehouseVM Result = new WarehouseVM();
                List<WarehouseItemVM> vm = new List<WarehouseItemVM>();
                var Articles = _ArticleRepository.FindBy(a => a.Cat_CompanyId_FK == CurrentCompanyId && a.ArticleTypeProduct.Any(b => TypeProductIds.Contains(b.Sys_TypeProductId_FK)));
                foreach (var item in Articles)
                    vm.Add(new WarehouseItemVM(item));

                if (WarehouseId != 0)
                {
                    var Selected = _WarehouseItemRepository.FindBy(a => a.WHS_WarehouseId_FK == WarehouseId && a.Active).Select(a => a.Cat_ArticleId_FK).ToList();

                    foreach (var item in vm)
                        if (Selected.Contains(item.ArticleId))
                            item.Selected = true;
                }

                Result.Item = vm;

                return PartialView("pvLoadArticle", Result);
            }
            catch { return Json(0); }
        }


        public ActionResult GetDevice()
        {
            List<SelectListItem> device = new List<SelectListItem>();
            try
            {
                device = _CompanyDevicesRepository.GetAll()
                    .Where(w => w.WarehouseDevice.Count() == 0 && w.CompanyId_FK == CurrentCompanyId)
                    .Select(s => new SelectListItem { Value = s.Id + "", Text = s.Name+" | "+s.Serial }).ToList();
               
            }
            catch {  }

            return Json(device);
        }

        public ActionResult GetFinances()
        {
            List<SelectListItem> device = new List<SelectListItem>();
            try
            {
                device = _FinancialRepository.GetAll()
                    .Where(w =>  w.Cat_CompanyId_FK == CurrentCompanyId).Select(s => new SelectListItem { Value = s.Id + "", Text = s.Name}).ToList();

            }
            catch { }

            return Json(device);
        }


        public ActionResult GetDataDevice(int Id)
        {
            List<WarehouseDeviceVM> device = new List<WarehouseDeviceVM>();
            try
            {
                foreach (var s in _WarehouseDeviceRepository.GetAll().Where(w => w.WHS_WarehouseId_FK == Id))
                {
                    device.Add(new WarehouseDeviceVM(s));
                }
            }
            catch { }

            return Json(device);
        }

        public ActionResult GetDataFinances(int Id)
        {

            List<WarehouseFinancialVM> device = new List<WarehouseFinancialVM>();
            try
            {
                foreach (var s in _WarehouseFinancialRepository.GetAll().Where(w => w.WHS_WarehouseId_FK == Id))
                {
                    device.Add(new WarehouseFinancialVM(s));
                }

            }
            catch { }

            return Json(device);
        }

        public ActionResult GetFinancialKeys(Model.System.enums.Retail.FinancialCompanies Financial)
        {
           return Json( _IComboBox.GetFinancialKeys(CurrentCompanyId, Financial, true));
        }

        #endregion


        public List<MassTransferItemResult> GetItemsReorder(int BranchId, DateTime Start, DateTime End)
        {

            List<MassTransferItemResult> Lst_Items = new List<MassTransferItemResult>();
            #region GruposValidos
            var Comp = _CompanyRepository.GetSingle(s => s.Id == CurrentCompanyId);
            int MassTransferSaleDay = Comp.CompanyConfigPOS.MassTransferSaleDay;
            int MassTransferRepositionDay = Comp.CompanyConfigPOS.MassTransferRepositionDay;
              
            #endregion
            var Sale = _SA_POSItemsRepository.GetAll().Where(w => w.SA_POS.Cat_BranchOfficeId_FK == BranchId
                   && (w.Created_Date >= Start && w.Created_Date <= DbFunctions.AddDays(End, 1)) 
                   ).ToList().GroupBy(g => g.Cat_ItemId_FK).Select(s => new
                   {
                       Name = s.Max(m => m.Article.GetFullName_POS),
                       Existence = 0,
                       Sale = s.Sum(q => q.Quantity),
                       Id = s.Key,
                       ItemId = s.Key,
                       Group = s.Max(m => m.Article.SubGroup.Group.Name),
                       Promedio = s.Sum(q => q.Quantity) / MassTransferSaleDay,
                       MaxArt = s.Max(m => m.Article.WarehouseItem.Where(w => w.WHS_WarehouseId_FK == BranchId).FirstOrDefault().MaxArticle),
                       
                   }
                   ).ToList();

            foreach (var item in Sale)
            {
                var i = new MassTransferItemResult
                {
                    Name = item.Name, 
                    Sale = item.Sale,
                    Id = item.Id,
                    ItemId = item.ItemId,
                    Group = item.Group,
                    Series = "",
                    LotFolio = 0,
                    LotItemId = 0,
                    Promedio = item.Promedio,
                    Reorder = Math.Round((item.Promedio == 0 ? 1 : item.Promedio) * MassTransferRepositionDay),
                    MaxArt = item.MaxArt,
                    MaxArtCal = Math.Round((item.Promedio == 0 ? 1 : item.Promedio) * MassTransferRepositionDay) * 2, 
                    BranchId = BranchId
                }; 
                    Lst_Items.Add(i);
            }

            return Lst_Items;

        }

    }
}