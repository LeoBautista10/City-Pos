using ITNS.ERP.Controllers;
using ITNS.ERP.Data.Extensions;
using ITNS.ERP.Data.Infrastructure;
using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Localization;
using ITNS.ERP.Model;
using ITNS.ERP.Services;
using ITNS.ERP.Web.Helpers;
using ITNS.ERP.Web.Helpers.MappingEntitiesToVM;
using ITNS.ERP.Web.ViewModels.Warehouses;
using ITNS.ERP.Web.ViewModels.Warehouses.DocumentWarehouses;
using ITNSPDF;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Transactions;
using System.Web.Mvc;

namespace ITNS.ERP.Web.Areas.Warehouses.Controllers
{
    public class DocumentWarehousesController : BaseController
    {
        #region Properties
        private readonly IEntityBaseRepository<DocumentWarehouse> _DocumentWarehouseRepository;
        private readonly IEntityBaseRepository<DocumentWarehouseItemLot> _DocumentWarehouseItemLotRepository;
        private readonly IEntityBaseRepository<ReturnDocumentWarehouse> _ReturnDocumentWarehouseRepository;
        private readonly IEntityBaseRepository<ReturnDocumentWarehouseItem> _ReturnDocumentWarehouseItemRepository;
        private readonly IEntityBaseRepository<WarehouseItem> _WarehouseItemRepository;
        private readonly IEntityBaseRepository<Warehouse_LotItem> _Warehouse_LotItemRepository;
        private readonly IEntityBaseRepository<Warehouse_Historical> _Warehouse_HistoricalRepository;
        private readonly IEntityBaseRepository<Warehouse_Reserved> _Warehouse_ReservedRepository;
        //private readonly IEntityBaseRepository<Warehouse_Reserved_Historical> _Warehouse_Reserved_HistoricalRepository;
        private readonly IEntityBaseRepository<Maintenance> _MaintenanceRepository;
        private readonly IEntityBaseRepository<User> _UserRepository;
        private readonly IEntityBaseRepository<Company> _CompanyRepository;
        private readonly IEntityBaseRepository<DocumentWarehouseItem> _DocumentWarehouseItemRepository;
 
        private readonly IEntityBaseRepository<MaintenanceLog> _MaintenanceLogRepository;
        private readonly PolicyService _IPolicyService;
        protected readonly IComboBox _IComboBox;
        #endregion

        #region Constructor 
        public DocumentWarehousesController(
            IEntityBaseRepository<DocumentWarehouse> DocumentWarehouseRepository
            ,IEntityBaseRepository<DocumentWarehouseItemLot> DocumentWarehouseItemLotRepository
            ,IEntityBaseRepository<ReturnDocumentWarehouse> ReturnDocumentWarehouseRepository
            ,IEntityBaseRepository<ReturnDocumentWarehouseItem> ReturnDocumentWarehouseItemRepository
            ,IEntityBaseRepository<WarehouseItem> WarehouseItemRepository
            ,IEntityBaseRepository<Warehouse_LotItem> Warehouse_LotItemRepository
            ,IEntityBaseRepository<Warehouse_Historical> Warehouse_HistoricalRepository
            ,IEntityBaseRepository<Warehouse_Reserved> Warehouse_ReservedRepository
            //,IEntityBaseRepository<Warehouse_Reserved_Historical> Warehouse_Reserved_HistoricalRepository
            ,IEntityBaseRepository<Maintenance> MaintenanceRepository
            ,IEntityBaseRepository<User> UserRepository
            ,IEntityBaseRepository<Company> CompanyRepository
            , IEntityBaseRepository<DocumentWarehouseItem> DocumentWarehouseItemRepository
          
            , IEntityBaseRepository<MaintenanceLog> MaintenanceLogRepository
            , IComboBox IComboBox
            , PolicyService IPolicyService
            ,IUnitOfWork unitOfWork
            ) : base(unitOfWork)
        {
            _DocumentWarehouseRepository = DocumentWarehouseRepository;
            _DocumentWarehouseItemRepository = DocumentWarehouseItemRepository;
            _DocumentWarehouseItemLotRepository = DocumentWarehouseItemLotRepository;
            _ReturnDocumentWarehouseRepository = ReturnDocumentWarehouseRepository;
            _ReturnDocumentWarehouseItemRepository = ReturnDocumentWarehouseItemRepository;
            _WarehouseItemRepository = WarehouseItemRepository;
            _Warehouse_LotItemRepository = Warehouse_LotItemRepository;
            _Warehouse_HistoricalRepository = Warehouse_HistoricalRepository;
            _Warehouse_ReservedRepository = Warehouse_ReservedRepository;
            //_Warehouse_Reserved_HistoricalRepository = Warehouse_Reserved_HistoricalRepository;
            _MaintenanceRepository = MaintenanceRepository;
            _UserRepository = UserRepository;
            _CompanyRepository = CompanyRepository;
            _IPolicyService = IPolicyService;
            _MaintenanceLogRepository = MaintenanceLogRepository;
            _IComboBox = IComboBox;
        }
        #endregion

        #region Actions

        public ActionResult Index()
        {
            ViewBag.ActionMenuUrl = "/Warehouses/DocumentWarehouses/Index";

            ICollection<DocumentWarehouseVM> Result = new List<DocumentWarehouseVM>();
            try
            {
                var Users = _UserRepository.GetAll().ToList();

                foreach (var item in _DocumentWarehouseRepository.GetDocumentWarehouses(DateTime.Now.AddMonths(-1), DateTime.Now, CurrentCompanyId, null, null, null, null))
                    Result.Add(new DocumentWarehouseVM(item, Users));

                string Log = ViewBag.CompanyRFC + " ; " + ViewBag.FullUserName + " ; " + CurrentUserId + " ; " + DateTime.Now
                 + "; Busqueda ; Catalogo DocumentWarehouses;";
                Utilities.SaveLogger(Log, CurrentPathFiles + "/" + CurrentCompanyId + "/Bitacora/");

            }
            catch(Exception e) { ModelState.AddModelError("", e.Message); }

            ViewBag.Location = _IComboBox.GetLocation(CurrentCompanyId, true);
            ViewBag.Department = _IComboBox.GetDepartment(CurrentCompanyId, true);
            ViewBag.Warehouse = _IComboBox.GetWarehouse(CurrentCompanyId, true);
            ViewBag.Status = CbmStatus;
            ViewBag.EditRole = User.IsInRole("ValeEdit") || User.IsInRole("Admin") ? true : false;

            ViewBag.Action = "Index";
            ViewBag.Title = Resource.DocumentWarehouse;

            return View(Result);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Index(DateTime DateStart, DateTime DateEnd, int? Location, int? Department, int? Warehouse, int? Status)
        {
            ViewBag.ActionMenuUrl = "/Warehouses/DocumentWarehouses/Index";

            ICollection<DocumentWarehouseVM> Result = new List<DocumentWarehouseVM>();
            try
            {
                var Users = _UserRepository.GetAll().ToList();

                foreach (var item in _DocumentWarehouseRepository.GetDocumentWarehouses(DateStart, DateEnd, CurrentCompanyId, Location, Department, Warehouse, Status))
                    Result.Add(new DocumentWarehouseVM(item, Users));
            }
            catch (Exception e) { ModelState.AddModelError("", e.Message); }

            ViewBag.Location = _IComboBox.GetLocation(CurrentCompanyId, true);
            ViewBag.Department = _IComboBox.GetDepartment(CurrentCompanyId, true);
            ViewBag.Warehouse = _IComboBox.GetWarehouse(CurrentCompanyId, true);
            ViewBag.Status = CbmStatus;
            ViewBag.EditRole = User.IsInRole("ValeEdit") || User.IsInRole("Admin") ? true:false;

            ViewBag.Action = "Index";
            ViewBag.Title = Resource.DocumentWarehouse;

            return View(Result);
        }

        public ActionResult Create()
        {
            ViewBag.ActionMenuUrl = "/Warehouses/DocumentWarehouses/Index";
            ViewBag.ActionMenuOperation = "Write";

            if (User.IsInRole("Admin") || User.IsInRole("Vale_Almacen_Admin"))
                ViewBag.Location = _IComboBox.GetLocation(CurrentCompanyId, true);
            else
                ViewBag.Location = _IComboBox.GetLocationForUser(CurrentCompanyId, CurrentUserId, true);

            ViewBag.Warehouse = _IComboBox.GetWarehouse(CurrentCompanyId, true);

            ViewBag.Title = Resource.New + " " + Resource.DocumentWarehouse;
            ViewBag.Action = "Create";

            return View("DocumentWarehouse");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(DocumentWarehouseVM vm)
        {
            
            if (!User.IsInRole("Mtto_Tecnico"))
            {
                ViewBag.ActionMenuUrl = "/Warehouses/DocumentWarehouses/Index";
                ViewBag.ActionMenuOperation = "Write";
            }
            try
            {
                if (ModelState.IsValid)
                {
                    int Folio = _DocumentWarehouseRepository.NextFolio(_CompanyRepository, CurrentCompanyId);
                    DocumentWarehouse NewDocumentWarehouse = new DocumentWarehouse();
                    NewDocumentWarehouse.UpdateDocumentWarehouse(vm, Folio, CurrentCompanyId, CurrentUserId, true);
                    _DocumentWarehouseRepository.Add(NewDocumentWarehouse);

                    _unitOfWork.Commit();
                    if (vm.MaintenanceId.HasValue && vm.MaintenanceId > 0  && User.IsInRole("Mtto_Tecnico"))
                    {
                 
                        var maintenance = _MaintenanceRepository.GetSingle(x=>x.Id==vm.MaintenanceId.Value);

                        if (maintenance != null)
                        {
                            var lastLog = maintenance.MaintenanceLog
                                .OrderByDescending(a => a.Created_Date)
                                .FirstOrDefault();

                            
                            maintenance.MaintenanceLog.Add(new MaintenanceLog()
                            {
                                MA_MaintenanceId_FK = maintenance.Id,
                                Description = $"Vale solicitado (Folio: {NewDocumentWarehouse.Folio})",
                                Sys_MaintenanceStatusId_FK = maintenance.Sys_MaintenanceStatusId_FK, 
                                Created_User = CurrentUserId,
                                Created_Date = DateTime.Now,
                                EventTypeEnum = Model.System.enums.EventType.COMMENT,
                                Hours = GetHours(DateTime.Now, lastLog)
                            });

                            _unitOfWork.Commit();
                        }

                        return RedirectToAction("Detail", "MaintenanceWorkOrder", new
                        {
                            Id = NewDocumentWarehouse.MA_MaintenanceId_FK,
                            Area = "MaintenanceWorkOrder"
                        });
                    }
                    return RedirectToAction("Detail", new { NewDocumentWarehouse.Id });
                }
            }
            catch { ModelState.AddModelError("", Resource.AnUnexpectedError); }

            if (User.IsInRole("Admin") || User.IsInRole("Vale_Almacen_Admin"))
                ViewBag.Location = _IComboBox.GetLocation(CurrentCompanyId, true);
            else
                ViewBag.Location = _IComboBox.GetLocationForUser(CurrentCompanyId, CurrentUserId, true);

            ViewBag.Warehouse = _IComboBox.GetWarehouse(CurrentCompanyId, true);

            ViewBag.Title = Resource.New + " " + Resource.DocumentWarehouse;
            ViewBag.Action = "Create";

            return View("DocumentWarehouse", vm);
        }

        public ActionResult CreateFromPlanning(int Id, bool? SaleProject)
        {
            //ViewBag.ActionMenuUrl = "/Warehouses/DocumentWarehouses/Index";
            //ViewBag.ActionMenuOperation = "Write";


            ViewBag.Location = _IComboBox.GetLocation(CurrentCompanyId, true);
            ViewBag.Warehouse = _IComboBox.GetWarehouse(CurrentCompanyId, true);
            DocumentWarehouseVM vm = new DocumentWarehouseVM();
            try
            {
                if (SaleProject == true)
                {
                    vm.PlanningHeadId = Id;
                }
                else
                {
                    var Users = _UserRepository.GetAll().ToList();

                    var DW = _DocumentWarehouseRepository.FindBy(a => a.Pln_PlanningHeadId_FK == Id).FirstOrDefault();
                    vm = new DocumentWarehouseVM(DW, Users);
                }
            }
            catch { }

            ViewBag.Title = Resource.New + " " + Resource.DocumentWarehouse;
            ViewBag.Action = "Create";

            return View("DocumentWarehouse", vm);
        }

        public ActionResult CreateFromMaintenance(int Id)
        {
            //ViewBag.ActionMenuUrl = "/Warehouses/DocumentWarehouses/Index";
            //ViewBag.ActionMenuOperation = "Write";


            ViewBag.Location = _IComboBox.GetLocation(CurrentCompanyId, true);
            ViewBag.Warehouse = _IComboBox.GetWarehouse(CurrentCompanyId, true);
            DocumentWarehouseVM vm = new DocumentWarehouseVM();
            try
            {
                var Maintenance = _MaintenanceRepository.FindBy(a => a.Id == Id).FirstOrDefault();
                if (Maintenance == null)
                    return RedirectToAction("Index", "Maintenances", new { Area = "Maintenances" });

                vm.MaintenanceId = Maintenance.Id;
            }
            catch { }

            ViewBag.Title = Resource.New + " " + Resource.DocumentWarehouse;
            ViewBag.Action = "Create";

            return View("DocumentWarehouse", vm);
        }

        public ActionResult Detail(int Id)
        {
            ViewBag.ActionMenuUrl = "/Warehouses/DocumentWarehouses/Index";
            ViewBag.ActionMenuOperation = "Detail";

            DocumentWarehouseVM vm = new DocumentWarehouseVM();
            try
            {
                var DocumentWarehouse = _DocumentWarehouseRepository.FindBy(a => a.Id == Id).FirstOrDefault();
                if (DocumentWarehouse == null)
                    return RedirectToAction("Index");

                var Users = _UserRepository.GetAll().ToList();
                vm = new DocumentWarehouseVM(DocumentWarehouse, Users);
            }
            catch { return RedirectToAction("Index"); }

            ViewBag.Location = _IComboBox.GetLocation(CurrentCompanyId, null);
            ViewBag.Warehouse = _IComboBox.GetWarehouse(CurrentCompanyId, null);

            ViewBag.Title = Resource.Detail + " " + Resource.DocumentWarehouse + " " + Resource.Folio + ": " + vm.PrefixFolio;
            ViewBag.Action = "Detail";
            ViewBag.WarehouseInInventory = false;

            return View("DocumentWarehouse", vm);
        }

        public ActionResult DetailFromReturnMaterials(int Id)
        {
            try
            {
                var dataAdjust = _ReturnDocumentWarehouseRepository.GetSingle(a=>a.Id==Id);

                if(dataAdjust==null)
                    return RedirectToAction("Index");

                return RedirectToAction("Detail", new {Id=dataAdjust.DcW_DocumentWarehouseId_FK });
            }
            catch 
            {

                return RedirectToAction("Index");
            }
        }
        public ActionResult Edit(int Id)
        {
            ViewBag.ActionMenuUrl = "/Warehouses/DocumentWarehouses/Index";
            ViewBag.ActionMenuOperation = "Detail";

            DocumentWarehouseVM vm = new DocumentWarehouseVM();
            try
            {
                var DocumentWarehouse = _DocumentWarehouseRepository.FindBy(a => a.Id == Id).FirstOrDefault();
                if (DocumentWarehouse == null)
                    return RedirectToAction("Index");

                var Users = _UserRepository.GetAll().ToList();
                vm = new DocumentWarehouseVM(DocumentWarehouse, Users);
            }
            catch { return RedirectToAction("Index"); }

            ViewBag.Location = _IComboBox.GetLocation(CurrentCompanyId, null);
            ViewBag.Warehouse = _IComboBox.GetWarehouse(CurrentCompanyId, null);

            ViewBag.Title = Resource.Edit + " " + Resource.DocumentWarehouse + " " + Resource.Folio + ": " + vm.PrefixFolio;
            ViewBag.Action = "Edit";
            ViewBag.WarehouseInInventory = false;

            return View("DocumentWarehouse", vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(DocumentWarehouseVM vm)
        {
            ViewBag.ActionMenuUrl = "/Warehouses/DocumentWarehouses/Index";
            ViewBag.ActionMenuOperation = "Write";

            try
            {
                foreach (var key in ModelState.Keys.ToList().Where(key => ModelState.ContainsKey(key)))
                { 
                    ModelState[key].Errors.Clear(); 
                } 

                int r = 0;
                if (vm.Lot != null)
                    foreach (var i in vm.Lot)
                    {
                        if (i.ToleranceA != null || i.ToleranceB != null)
                        {
                            if (i.ToleranceA == null)
                                ModelState.AddModelError("Lot[" + r + "].ToleranceA", Resource.Required);
                            if (i.ToleranceB == null)
                                ModelState.AddModelError("Lot[" + r + "].ToleranceB", Resource.Required);
                            if (i.ToleranceB < i.ToleranceA)
                                ModelState.AddModelError("Lot[" + r + "].ToleranceB", Resource.ToleranceBError);
                        }
                    }
                r = 0;
                if (vm.Item != null)
                    foreach (var i in vm.Item)
                    {
                        if (i.ToleranceA != null || i.ToleranceB != null)
                        {
                            if (i.ToleranceA == null)
                                ModelState.AddModelError("Item[" + r + "].ToleranceA", Resource.Required);
                            if (i.ToleranceB == null)
                                ModelState.AddModelError("Item[" + r + "].ToleranceB", Resource.Required);
                            if (i.ToleranceB < i.ToleranceA)
                                ModelState.AddModelError("Item[" + r + "].ToleranceB", Resource.ToleranceBError);
                        }
                    }

                if (ModelState.IsValid)
                {
                    var DocumentWarehouse = _DocumentWarehouseRepository.FindBy(a => a.Id == vm.Id).FirstOrDefault();
                    if (vm.Lot != null)
                        foreach (var i in vm.Lot)
                        {
                            var DocumentLot = _DocumentWarehouseItemRepository.GetSingle(s => s.Id == i.ItemId);
                            DocumentLot.ToleranceA = i.ToleranceA == null ? 0 : i.ToleranceA;
                            DocumentLot.ToleranceB = i.ToleranceB == null ? 0 : i.ToleranceB;
                            _DocumentWarehouseItemRepository.Edit(DocumentLot);
                            _unitOfWork.Commit();
                        }
                    if (vm.Item != null)
                        foreach (var i in vm.Item)
                        {
                            var DocumentLot = _DocumentWarehouseItemRepository.GetSingle(s => s.Id == i.Id);
                            DocumentLot.ToleranceA = i.ToleranceA == null ? 0 : i.ToleranceA;
                            DocumentLot.ToleranceB = i.ToleranceB == null ? 0 : i.ToleranceB;
                            _DocumentWarehouseItemRepository.Edit(DocumentLot);
                            _unitOfWork.Commit();
                        }

                    return RedirectToAction("Detail", new { vm.Id });
                }
            }
            catch { ModelState.AddModelError("", Resource.AnUnexpectedError); }

            ViewBag.Location = _IComboBox.GetLocation(CurrentCompanyId, null);
            ViewBag.Warehouse = _IComboBox.GetWarehouse(CurrentCompanyId, null);

            ViewBag.Title = Resource.Edit + " " + Resource.DocumentWarehouse;
            ViewBag.Action = "Edit";

            return View("DocumentWarehouse", vm);
        }

        public ActionResult SupplyIndex()
        {
            ViewBag.ActionMenuUrl = "/Warehouses/DocumentWarehouses/SupplyIndex";

            ICollection<DocumentWarehouseVM> Result = new List<DocumentWarehouseVM>();
            try
            {
                var Users = _UserRepository.GetAll().ToList();

                foreach (var item in _DocumentWarehouseRepository.GetDocumentWarehouses(DateTime.Now.AddMonths(-1), DateTime.Now, CurrentCompanyId, null, null, null, null))
                    Result.Add(new DocumentWarehouseVM(item, Users));
            }
            catch { }

            ViewBag.Location = _IComboBox.GetLocation(CurrentCompanyId, true);
            ViewBag.Department = _IComboBox.GetDepartment(CurrentCompanyId, true);
            ViewBag.Warehouse = _IComboBox.GetWarehouse(CurrentCompanyId, true);
            ViewBag.Status = CbmStatus;

            ViewBag.Action = "SupplyIndex";
            ViewBag.Title = Resource.SupplyReturnDocumentWarehouse;
            //ViewBag.First = 1;
            ViewBag.EditRole = User.IsInRole("ValeEdit") || User.IsInRole("Admin") ? true : false;

            return View("Index", Result);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult SupplyIndex(DateTime DateStart, DateTime DateEnd, int? Location, int? Department, int? Warehouse, int? Status)
        {
            ViewBag.ActionMenuUrl = "/Warehouses/DocumentWarehouses/SupplyIndex";

            ICollection<DocumentWarehouseVM> Result = new List<DocumentWarehouseVM>();            
            try
            {
                var Users = _UserRepository.GetAll().ToList();

                foreach (var item in _DocumentWarehouseRepository.GetDocumentWarehouses(DateStart, DateEnd, CurrentCompanyId, Location, Department, Warehouse, Status))
                    Result.Add(new DocumentWarehouseVM(item, Users));
            }
            catch { }

            ViewBag.Location = _IComboBox.GetLocation(CurrentCompanyId, true);
            ViewBag.Department = _IComboBox.GetDepartment(CurrentCompanyId, true);
            ViewBag.Warehouse = _IComboBox.GetWarehouse(CurrentCompanyId, true);
            ViewBag.Status = CbmStatus;
            ViewBag.EditRole = User.IsInRole("ValeEdit") || User.IsInRole("Admin") ? true : false;
            ViewBag.Action = "SupplyIndex";
            ViewBag.Title = Resource.SupplyReturnDocumentWarehouse;

            return View("Index", Result);
        }

        public ActionResult Supply(int Id)
        {
            ViewBag.ActionMenuUrl = "/Warehouses/DocumentWarehouses/SupplyIndex";
            ViewBag.ActionMenuOperation = "Write";

            SupplyDocumentWarehouseVM vm = new SupplyDocumentWarehouseVM();
            try
            {
                var DocumentWarehouse = _DocumentWarehouseRepository.FindBy(a => a.Id == Id).FirstOrDefault();
                if (DocumentWarehouse == null || DocumentWarehouse.Sys_DocumentWarehouseStatusId_FK != 1)
                    return RedirectToAction("SupplyIndex");

                
                vm = new SupplyDocumentWarehouseVM(DocumentWarehouse);
                ViewBag.WarehouseInInventory = DocumentWarehouse.Warehouse.DoingInventory;
            }
            catch { return RedirectToAction("SupplyIndex"); }

            var Company = _CompanyRepository.GetSingle(a => a.Id == CurrentCompanyId, a => a.CompanySystemAlteration);
            if (Company == null)
                return RedirectToAction("SupplyIndex");

            ViewBag.MaximumAssorted = Company.CompanySystemAlteration.MaximumAssortedWarehouseVoucher;

            ViewBag.Title = Resource.Supply + " " + Resource.DocumentWarehouse + " " + Resource.Folio + ": " + vm.PrefixFolio;
            ViewBag.Action = "Supply";
            

            return View("SupplyDocumentWarehouse", vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Supply(SupplyDocumentWarehouseVM vm)
        {
            ViewBag.ActionMenuUrl = "/Warehouses/DocumentWarehouses/SupplyIndex";
            ViewBag.ActionMenuOperation = "Write";

            bool Completed = false;
            int DWId = 0;
            try
            {
                var DocumentWarehouse = _DocumentWarehouseRepository.FindBy(a => a.Id == vm.Id).FirstOrDefault();
                if (DocumentWarehouse == null || DocumentWarehouse.Sys_DocumentWarehouseStatusId_FK != 1)
                    ModelState.AddModelError("", Resource.AnUnexpectedError);

                if (!vm.Item.Any(a => a.ToDeliver != null && a.ToDeliver != 0))
                    ModelState.AddModelError("", Resource.SupplyDocumentWarehouseError1);

                ViewBag.WarehouseInInventory = DocumentWarehouse.Warehouse.DoingInventory;

                if (DocumentWarehouse.Warehouse.DoingInventory)
                    ModelState.AddModelError("", Resource.WarehouseInventory);


                if (vm.Item != null)
                {
                    foreach (var item in vm.Item)
                    {
                        if (item.JsonLot != null && item.JsonLot != "")
                        {
                            var records = JsonConvert.DeserializeObject<List<SupplyHelper>>(item.JsonLot);
                            var WarehouseItem = _WarehouseItemRepository.GetSingle(a => a.WHS_WarehouseId_FK == vm.WarehouseId && a.Cat_ArticleId_FK == item.ArticleId);
                            if (WarehouseItem == null)
                            {
                                ModelState.AddModelError("", Resource.AnUnexpectedError);
                                break;
                            }

                            if (records != null && records.Count > 0)
                            {
                                foreach (var json in records)
                                {
                                    var LotItem = _Warehouse_LotItemRepository.GetSingle(a => a.Id == json.LotItemId);
                                    if (LotItem != null)
                                    {
                                        if (LotItem.Consolidated == true)
                                            ModelState.AddModelError("", string.Format("{0}: {1}", Resource.Error, Resource.ErrorPickingConsolidated));
                                    }
                                }
                            }
                        }
                    }
                }


                if (ModelState.IsValid)
                {

                    ///guardar por cada iteracion, y agregarle un roolback por si sale algo mal
                    ///

                    foreach (var item in vm.Item.Where(a => a.ToDeliver > 0))
                    {
                        var records = JsonConvert.DeserializeObject<List<SupplyHelper>>(item.JsonLot);
                        var WarehouseItem = _WarehouseItemRepository.GetSingle(a => a.WHS_WarehouseId_FK == vm.WarehouseId && a.Cat_ArticleId_FK == item.ArticleId);
                        if (WarehouseItem == null)
                        {
                            ModelState.AddModelError("", Resource.AnUnexpectedError);
                            break;
                        }

                        decimal Total = 0;

                        if (records != null && records.Count > 0)
                        {
                            foreach (var json in records)
                            {
                                var LotItem = _Warehouse_LotItemRepository.GetSingle(a => a.Id == json.LotItemId);
                                if (LotItem != null)
                                {
                                    decimal AverageCost = LotItem.Warehouse_Lot.WarehouseItem.Article.AverageCost;

                                    if (json.Quantity > LotItem.CurrentQuantity)
                                    {
                                        ModelState.AddModelError("", Resource.AnUnexpectedError);
                                        break;
                                    }

                                    DocumentWarehouseItemLot NewDWIL = new DocumentWarehouseItemLot();
                                    NewDWIL.AddDocumentWarehouseItemLot(item.Id, json.LotItemId, json.Quantity, AverageCost, CurrentUserId);
                                    _DocumentWarehouseItemLotRepository.Add(NewDWIL);

                                    #region Warehouse_Historical
                                    Warehouse_Historical NewHistorical = new Warehouse_Historical();
                                    NewHistorical.AddWarehouseHistorical(LotItem, 6, DocumentWarehouse.Id, LotItem.CurrentQuantity, json.Quantity, false, CurrentUserId, DocumentWarehouse.Folio, LotItem.Warehouse_Lot.WarehouseItem.Quantity, AverageCost, AverageCost);
                                    if (vm.MaintenanceId != null) // solamente para los vales mantenimientos
                                        NewHistorical.Ubication = string.IsNullOrWhiteSpace(NewHistorical.Ubication)? string.Format("{0}-{1}", vm.Maintenance, vm.Machine) : $"{NewHistorical.Ubication} | {vm.Maintenance}-{vm.CodeMachine}";
                                    
                                    _Warehouse_HistoricalRepository.Add(NewHistorical);
                                    #endregion

                                    #region Update LotItem
                                    decimal NewValue = LotItem.CurrentQuantity - json.Quantity;
                                    LotItem.UpdateWarehouseLotItemValue(NewValue, CurrentUserId);
                                    #endregion

                                    #region From Planning

                                    if (DocumentWarehouse.Pln_PlanningHeadId_FK != null)
                                    {
                                        var Reserverd = _Warehouse_ReservedRepository.GetSingle(a => a.WHS_WarehouseLotItemId_FK == LotItem.Id);
                                        if (Reserverd == null)
                                        {
                                            Warehouse_Reserved NewReserved = new Warehouse_Reserved();
                                            NewReserved.UpdateWarehouseReserved(LotItem.Id, json.Quantity, 0, 6, DocumentWarehouse.Id, CurrentUserId, true, true, DocumentWarehouse.Folio);
                                            _Warehouse_ReservedRepository.Add(NewReserved);
                                        }
                                        else
                                            Reserverd.UpdateWarehouseReserved(LotItem.Id, json.Quantity, Reserverd.Quantity, 6, DocumentWarehouse.Id, CurrentUserId, false, true, DocumentWarehouse.Folio);
                                    }

                                    #endregion

                                    Total += json.Quantity;
                                }
                            }

                            if (Total > WarehouseItem.Quantity)
                            {
                                ModelState.AddModelError("", Resource.AnUnexpectedError);
                                break;
                            }

                            var NewQuantity = WarehouseItem.Quantity - Total;
                            WarehouseItem.ChangeQuantityWarehouseItem(NewQuantity, CurrentUserId);
                        }
                    }

                    DocumentWarehouse.SupplyDocumentWarehouse(CurrentUserId);

                    _unitOfWork.Commit();

                    Completed = true;
                    DWId = DocumentWarehouse.Id;
                }
            }
            catch { ModelState.AddModelError("", Resource.AnUnexpectedError); }

            #region Try Policy

            try
            {
                if (Completed)
                {
                    var DWTotal = _DocumentWarehouseItemLotRepository
                        .FindBy(a => a.DocumentWarehouseItem.DocumentWarehouse.Id == DWId
                            && a.DocumentWarehouseItem.DocumentWarehouse.Pln_PlanningHeadId_FK == null
                            && a.Warehouse_LotItem.Warehouse_Lot.WarehouseItem.Article.ArticleTypeProduct.Any(b => b.Sys_TypeProductId_FK != 5)
                        )
                        .Select(a => a.Quantity * a.Warehouse_LotItem.Warehouse_Lot.WarehouseItem.Article.AverageCost)
                        .DefaultIfEmpty(0)
                        .Sum();

                    if (DWTotal > 0)
                    {
                        int ERPOperation = 130;
                        _IPolicyService.CreatePolicy(ERPOperation, DWId, CurrentCompanyId);
                    }

                    return RedirectToAction("SupplyIndex");
                }
            }
            catch { return RedirectToAction("SupplyIndex"); }

            #endregion

            var Company = _CompanyRepository.GetSingle(a => a.Id == CurrentCompanyId, a => a.CompanySystemAlteration);
            if (Company == null)
                return RedirectToAction("SupplyIndex");

            ViewBag.MaximumAssorted = Company.CompanySystemAlteration.MaximumAssortedWarehouseVoucher;

            ViewBag.Title = Resource.Supply + " " + Resource.DocumentWarehouse + " " + Resource.Folio + ": " + vm.PrefixFolio;
            ViewBag.Action = "Supply";

            return View("SupplyDocumentWarehouse", vm);
        }



        #region supply with scanner


        public ActionResult SupplyIndexWithScanner()
        {
            ViewBag.ActionMenuUrl = "/Warehouses/DocumentWarehouses/SupplyIndexWithScanner";

            ICollection<DocumentWarehouseVM> Result = new List<DocumentWarehouseVM>();
            try
            {
                var Users = _UserRepository.GetAll().ToList();

                foreach (var item in _DocumentWarehouseRepository.GetDocumentWarehouses(DateTime.Now.AddMonths(-1), DateTime.Now, CurrentCompanyId, null, null, null, null))
                    Result.Add(new DocumentWarehouseVM(item, Users));
            }
            catch { }

            ViewBag.Location = _IComboBox.GetLocation(CurrentCompanyId, true);
            ViewBag.Department = _IComboBox.GetDepartment(CurrentCompanyId, true);
            ViewBag.Warehouse = _IComboBox.GetWarehouse(CurrentCompanyId, true);
            ViewBag.Status = CbmStatus;

            ViewBag.Action = "SupplyIndexWithScanner";
            ViewBag.Title = Resource.SupplyReturnDocumentWarehouse + " " + Resource.With+" Scanner";
            //ViewBag.First = 1;
            ViewBag.EditRole = User.IsInRole("ValeEdit") || User.IsInRole("Admin") ? true : false;

            return View("SupplyIndexWithScanner", Result);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult SupplyIndexWithScanner(DateTime DateStart, DateTime DateEnd, int? Location, int? Department, int? Warehouse, int? Status)
        {
            ViewBag.ActionMenuUrl = "/Warehouses/DocumentWarehouses/SupplyIndexWithScanner";

            ICollection<DocumentWarehouseVM> Result = new List<DocumentWarehouseVM>();
            try
            {
                var Users = _UserRepository.GetAll().ToList();

                foreach (var item in _DocumentWarehouseRepository.GetDocumentWarehouses(DateStart, DateEnd, CurrentCompanyId, Location, Department, Warehouse, Status))
                    Result.Add(new DocumentWarehouseVM(item, Users));
            }
            catch { }

            ViewBag.Location = _IComboBox.GetLocation(CurrentCompanyId, true);
            ViewBag.Department = _IComboBox.GetDepartment(CurrentCompanyId, true);
            ViewBag.Warehouse = _IComboBox.GetWarehouse(CurrentCompanyId, true);
            ViewBag.Status = CbmStatus;
            ViewBag.EditRole = User.IsInRole("ValeEdit") || User.IsInRole("Admin") ? true : false;
            ViewBag.Action = "SupplyIndexWithScanner";
            ViewBag.Title = Resource.SupplyReturnDocumentWarehouse + " " + Resource.With + " Scanner";

            return View("SupplyIndexWithScanner", Result);
        }



        public ActionResult SupplyWithScanner(int Id)
        {
            ViewBag.ActionMenuUrl = "/Warehouses/DocumentWarehouses/SupplyIndexWithScanner";
            ViewBag.ActionMenuOperation = "Write";

            SupplyDocumentWarehouseVM vm = new SupplyDocumentWarehouseVM();
            try
            {
                var DocumentWarehouse = _DocumentWarehouseRepository.FindBy(a => a.Id == Id).FirstOrDefault();
                if (DocumentWarehouse == null || DocumentWarehouse.Sys_DocumentWarehouseStatusId_FK != 1)
                    return RedirectToAction("SupplyIndexWithScanner");


                vm = new SupplyDocumentWarehouseVM(DocumentWarehouse);
                ViewBag.WarehouseInInventory = DocumentWarehouse.Warehouse.DoingInventory;
            }
            catch { return RedirectToAction("SupplyIndexWithScanner"); }

            var Company = _CompanyRepository.GetSingle(a => a.Id == CurrentCompanyId, a => a.CompanySystemAlteration);
            if (Company == null)
                return RedirectToAction("SupplyIndexWithScanner");

            ViewBag.MaximumAssorted = Company.CompanySystemAlteration.MaximumAssortedWarehouseVoucher;

            ViewBag.Title = Resource.Supply + " " + Resource.DocumentWarehouse + " " + Resource.With+ " Scanner " + Resource.Folio + ": " + vm.PrefixFolio;
            ViewBag.Action = "SupplyWithScanner";


            return View("SupplyDocumentWarehouseWithScanner", vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult SupplyWithScanner(SupplyDocumentWarehouseVM vm)
        {
            ViewBag.ActionMenuUrl = "/Warehouses/DocumentWarehouses/SupplyIndexWithScanner";
            ViewBag.ActionMenuOperation = "Write";

            bool Completed = false;
            int DWId = 0;
            try
            {
                var DocumentWarehouse = _DocumentWarehouseRepository.FindBy(a => a.Id == vm.Id).FirstOrDefault();
                if (DocumentWarehouse == null || DocumentWarehouse.Sys_DocumentWarehouseStatusId_FK != 1)
                    ModelState.AddModelError("", Resource.AnUnexpectedError);

                if (!vm.Item.Any(a => a.ToDeliver != null && a.ToDeliver != 0))
                    ModelState.AddModelError("", Resource.SupplyDocumentWarehouseError1);

                ViewBag.WarehouseInInventory = DocumentWarehouse.Warehouse.DoingInventory;

                if (DocumentWarehouse.Warehouse.DoingInventory)
                    ModelState.AddModelError("", Resource.WarehouseInventory);


                if (vm.Item != null)
                {
                    foreach (var item in vm.Item)
                    {
                        if (item.JsonLot != null && item.JsonLot != "")
                        {
                            var records = JsonConvert.DeserializeObject<List<SupplyHelper>>(item.JsonLot);
                            var WarehouseItem = _WarehouseItemRepository.GetSingle(a => a.WHS_WarehouseId_FK == vm.WarehouseId && a.Cat_ArticleId_FK == item.ArticleId);
                            if (WarehouseItem == null)
                            {
                                ModelState.AddModelError("", Resource.AnUnexpectedError);
                                break;
                            }

                            if (records != null && records.Count > 0)
                            {
                                foreach (var json in records)
                                {
                                    var LotItem = _Warehouse_LotItemRepository.GetSingle(a => a.Id == json.LotItemId);
                                    if (LotItem != null)
                                    {
                                        if (LotItem.Consolidated == true)
                                            ModelState.AddModelError("", string.Format("{0}: {1}", Resource.Error, Resource.ErrorPickingConsolidated));
                                    }
                                }
                            }
                        }
                    }
                }


                if (ModelState.IsValid)
                {

                    ///guardar por cada iteracion, y agregarle un roolback por si sale algo mal
                    ///

                    foreach (var item in vm.Item.Where(a => a.ToDeliver > 0))
                    {
                        var records = JsonConvert.DeserializeObject<List<SupplyHelper>>(item.JsonLot);
                        var WarehouseItem = _WarehouseItemRepository.GetSingle(a => a.WHS_WarehouseId_FK == vm.WarehouseId && a.Cat_ArticleId_FK == item.ArticleId);
                        if (WarehouseItem == null)
                        {
                            ModelState.AddModelError("", Resource.AnUnexpectedError);
                            break;
                        }

                        decimal Total = 0;

                        if (records != null && records.Count > 0)
                        {
                            foreach (var json in records)
                            {
                                var LotItem = _Warehouse_LotItemRepository.GetSingle(a => a.Id == json.LotItemId);
                                if (LotItem != null)
                                {
                                    decimal AverageCost = LotItem.Warehouse_Lot.WarehouseItem.Article.AverageCost;

                                    if (json.Quantity > LotItem.CurrentQuantity)
                                    {
                                        ModelState.AddModelError("", Resource.AnUnexpectedError);
                                        break;
                                    }

                                    DocumentWarehouseItemLot NewDWIL = new DocumentWarehouseItemLot();
                                    NewDWIL.AddDocumentWarehouseItemLot(item.Id, json.LotItemId, json.Quantity, AverageCost, CurrentUserId);
                                    _DocumentWarehouseItemLotRepository.Add(NewDWIL);

                                    #region Warehouse_Historical
                                    Warehouse_Historical NewHistorical = new Warehouse_Historical();
                                    NewHistorical.AddWarehouseHistorical(LotItem, 6, DocumentWarehouse.Id, LotItem.CurrentQuantity, json.Quantity, false, CurrentUserId, DocumentWarehouse.Folio, LotItem.Warehouse_Lot.WarehouseItem.Quantity, AverageCost, AverageCost);
                                    _Warehouse_HistoricalRepository.Add(NewHistorical);
                                    #endregion

                                    #region Update LotItem
                                    decimal NewValue = LotItem.CurrentQuantity - json.Quantity;
                                    LotItem.UpdateWarehouseLotItemValue(NewValue, CurrentUserId);
                                    #endregion

                                    #region From Planning

                                    if (DocumentWarehouse.Pln_PlanningHeadId_FK != null)
                                    {
                                        var Reserverd = _Warehouse_ReservedRepository.GetSingle(a => a.WHS_WarehouseLotItemId_FK == LotItem.Id);
                                        if (Reserverd == null)
                                        {
                                            Warehouse_Reserved NewReserved = new Warehouse_Reserved();
                                            NewReserved.UpdateWarehouseReserved(LotItem.Id, json.Quantity, 0, 6, DocumentWarehouse.Id, CurrentUserId, true, true, DocumentWarehouse.Folio);
                                            _Warehouse_ReservedRepository.Add(NewReserved);
                                        }
                                        else
                                            Reserverd.UpdateWarehouseReserved(LotItem.Id, json.Quantity, Reserverd.Quantity, 6, DocumentWarehouse.Id, CurrentUserId, false, true, DocumentWarehouse.Folio);
                                    }

                                    #endregion

                                    Total += json.Quantity;
                                }
                            }

                            if (Total > WarehouseItem.Quantity)
                            {
                                ModelState.AddModelError("", Resource.AnUnexpectedError);
                                break;
                            }

                            var NewQuantity = WarehouseItem.Quantity - Total;
                            WarehouseItem.ChangeQuantityWarehouseItem(NewQuantity, CurrentUserId);
                        }
                    }

                    DocumentWarehouse.SupplyDocumentWarehouse(CurrentUserId);

                    _unitOfWork.Commit();

                    Completed = true;
                    DWId = DocumentWarehouse.Id;
                }
            }
            catch { ModelState.AddModelError("", Resource.AnUnexpectedError); }

            #region Try Policy

            try
            {
                if (Completed)
                {
                    var DWTotal = _DocumentWarehouseItemLotRepository
                        .FindBy(a => a.DocumentWarehouseItem.DocumentWarehouse.Id == DWId
                            && a.DocumentWarehouseItem.DocumentWarehouse.Pln_PlanningHeadId_FK == null
                            && a.Warehouse_LotItem.Warehouse_Lot.WarehouseItem.Article.ArticleTypeProduct.Any(b => b.Sys_TypeProductId_FK != 5)
                        )
                        .Select(a => a.Quantity * a.Warehouse_LotItem.Warehouse_Lot.WarehouseItem.Article.AverageCost)
                        .DefaultIfEmpty(0)
                        .Sum();

                    if (DWTotal > 0)
                    {
                        int ERPOperation = 130;
                        _IPolicyService.CreatePolicy(ERPOperation, DWId, CurrentCompanyId);
                    }

                    return RedirectToAction("SupplyIndexWithScanner");
                }
            }
            catch { return RedirectToAction("SupplyIndexWithScanner"); }

            #endregion

            var Company = _CompanyRepository.GetSingle(a => a.Id == CurrentCompanyId, a => a.CompanySystemAlteration);
            if (Company == null)
                return RedirectToAction("SupplyIndexWithScanner");

            ViewBag.MaximumAssorted = Company.CompanySystemAlteration.MaximumAssortedWarehouseVoucher;

            ViewBag.Title = Resource.Supply + " " + Resource.DocumentWarehouse + " " + Resource.With + " Scanner " + Resource.Folio + ": " + vm.PrefixFolio;
            ViewBag.Action = "SupplyWithScanner";

            return View("SupplyDocumentWarehouseWithScanner", vm);
        }





        #endregion


        public ActionResult Return(int Id)
        {
            ReturnDocumentWarehouseVM vm = new ReturnDocumentWarehouseVM();
            try
            {
                var DW = _DocumentWarehouseRepository.FindBy(a => a.Id == Id).FirstOrDefault();
                if (DW == null || DW.Sys_DocumentWarehouseStatusId_FK != 2)
                    return RedirectToAction("SupplyIndex");
                ViewBag.WarehouseInInventory = DW.Warehouse.DoingInventory;
                vm = new ReturnDocumentWarehouseVM(DW);
            }
            catch { }

            ViewBag.Title = Resource.ReturnDocumentWarehouse + " " + Resource.Folio + ": " + vm.PrefixFolio;

            return View(vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Return(ReturnDocumentWarehouseVM vm)
        {
            try
            {
                var DW = _DocumentWarehouseRepository.FindBy(a => a.Id == vm.DocumentWarehouseId).FirstOrDefault();
                if (DW == null || DW.Sys_DocumentWarehouseStatusId_FK != 2)
                    ModelState.AddModelError("", Resource.AnUnexpectedError);

                ViewBag.WarehouseInInventory = DW.Warehouse.DoingInventory;

                foreach (var item in vm.Item.Where(a => a.ToReturn != null && a.ToReturn > 0))
                {
                    var LotItem = _Warehouse_LotItemRepository.GetSingle(a => a.Id == item.LotItemId);
                    if (LotItem != null)
                    {
                        if (LotItem.Consolidated == true)
                            ModelState.AddModelError("", Resource.ErrorPickingConsolidated);
                    }
                }

                if (ModelState.IsValid)
                {
                    bool Valid = true;
                    int NewReturnDWId = 0;

                    using (TransactionScope scope = new TransactionScope())
                    {
                        int Folio = _ReturnDocumentWarehouseRepository.NextFolio(_CompanyRepository, CurrentCompanyId);
                        ReturnDocumentWarehouse NewReturnDW = new ReturnDocumentWarehouse();
                        NewReturnDW.AddReturnDocumentWarehouse(vm, Folio, CurrentUserId);
                        _ReturnDocumentWarehouseRepository.Add(NewReturnDW);

                        _unitOfWork.Commit();

                        NewReturnDWId = NewReturnDW.Id;

                        #region Update LotItem

                        foreach (var item in vm.Item.Where(a => a.ToReturn != null && a.ToReturn > 0))
                        {
                            var LotItem = _Warehouse_LotItemRepository.GetSingle(a => a.Id == item.LotItemId, a => a.Warehouse_Lot.WarehouseItem.Article);
                            if (LotItem != null)
                            {
                                var DWLot = _DocumentWarehouseItemLotRepository.GetSingle(a => a.Id == item.Id, a => a.ReturnDocumentWarehouseItem);
                                decimal Returned = DWLot.ReturnDocumentWarehouseItem.Select(a => a.Quantity).DefaultIfEmpty(0).Sum() - item.ToReturn.Value;

                                decimal ToReturn = DWLot.Quantity - Returned;
                                if (item.ToReturn.Value > ToReturn)
                                {
                                    Valid = false;
                                    ModelState.AddModelError("", Resource.AnUnexpectedError);
                                    break;
                                }

                                //Historical
                                decimal AverageCost = LotItem.Warehouse_Lot.WarehouseItem.Article.AverageCost;
                                Warehouse_Historical NewHistorical = new Warehouse_Historical();
                                NewHistorical.AddWarehouseHistorical(LotItem, 7, NewReturnDW.Id, LotItem.CurrentQuantity, item.ToReturn.Value, true, CurrentUserId, NewReturnDW.Folio, LotItem.Warehouse_Lot.WarehouseItem.Quantity, AverageCost, AverageCost);
                                _Warehouse_HistoricalRepository.Add(NewHistorical);

                                //New value for LotItem
                                decimal NewValue = LotItem.CurrentQuantity + item.ToReturn.Value;
                                LotItem.UpdateWarehouseLotItemValue(NewValue, CurrentUserId);

                                //New value for WarehouseItem
                                decimal NewGeneralValue = LotItem.Warehouse_Lot.WarehouseItem.Quantity + item.ToReturn.Value;
                                LotItem.Warehouse_Lot.WarehouseItem.ChangeQuantityWarehouseItem(NewGeneralValue, CurrentUserId);

                                #region From Planning

                                if (DW.Pln_PlanningHeadId_FK != null)
                                {
                                    var Reserved = _Warehouse_ReservedRepository.GetSingle(a => a.WHS_WarehouseLotItemId_FK == LotItem.Id);
                                    if (Reserved != null)
                                        Reserved.UpdateWarehouseReserved(LotItem.Id, item.ToReturn.Value, Reserved.Quantity, 7, NewReturnDW.Id, CurrentUserId, false, false, NewReturnDW.Folio);
                                }

                                #endregion
                            }
                            else
                            {
                                Valid = false;
                                ModelState.AddModelError("", Resource.AnUnexpectedError);
                                break;
                            }
                        }

                        _unitOfWork.Commit();

                        #endregion

                        if (Valid)
                            scope.Complete();
                    }

                    #region Policy

                    if (Valid)
                    {
                        var Regreso = _ReturnDocumentWarehouseRepository.FindBy(a => a.Id == NewReturnDWId).FirstOrDefault();
                        if (Regreso != null && Regreso.DocumentWarehouse.Pln_PlanningHeadId_FK == null)
                        {
                            var TotalRegreso = Regreso.ReturnDocumentWarehouseItem
                                .Where(a => a.DocumentWarehouseItemLot.Warehouse_LotItem.Warehouse_Lot.WarehouseItem.Article.ArticleTypeProduct.Any(b => b.Sys_TypeProductId_FK != 5))
                                .Select(a => a.Quantity * a.DocumentWarehouseItemLot.DocumentWarehouseItem.Article.AverageCost)
                                .DefaultIfEmpty(0)
                                .Sum();

                            if (TotalRegreso > 0)
                            {
                                int ERPOperation = 131;
                                _IPolicyService.CreatePolicy(ERPOperation, Regreso.Id, CurrentCompanyId);
                            }
                        }

                        return RedirectToAction("SupplyIndex");
                    }

                    #endregion
                }
            }
            catch { ModelState.AddModelError("", Resource.AnUnexpectedError); }

            ViewBag.Title = Resource.ReturnDocumentWarehouse + " " + Resource.Folio + ": " + vm.PrefixFolio;

            return View(vm);
        }


        public ActionResult PDFDocumentWarehouse(int Id)
        {
            PDFDocumentWarehouseVM vm = new PDFDocumentWarehouseVM();
            try
            {
                var dato = _DocumentWarehouseRepository.FindBy(a => a.Id == Id).FirstOrDefault();

                if (dato == null)
                    return RedirectToAction("Index");

                vm = new PDFDocumentWarehouseVM(dato, _CompanyRepository.CompanyPrefix(CurrentCompanyId, CompanyExtensions.PrefixCompany.PrefixDocumentWarehouse));
            }
            catch
            {
                return RedirectToAction("Index");
            }
            
            var builder = new PDFResult(this, "PDF_DocumentWarehouse", vm, true, "");
            return builder.GetPdf();
        }
         

        #endregion

        #region Ajax

        public ActionResult GetDepartments(int LocationId)
        {
            try
            {
                if (User.IsInRole("Admin") || User.IsInRole("Requisicion_Admin"))
                    return Json(_IComboBox.GetDepartmentByLocation(LocationId, true,CurrentUserId));
                else
                    return Json(_IComboBox.GetDepartmentByLocationForUser(CurrentCompanyId, LocationId, CurrentUserId, true));
            }
            catch { return Json(0); }
        }

        public ActionResult GetWarehouseItem(int Warehouse)
        {
            try
            {
                return Json(_IComboBox.GetWarehouseItem(Warehouse, null, true));
            }
            catch { return Json(0); }
        }

        public ActionResult CancelDocumentWarehouse(int DocumentWarehouse)
        {
            try
            {
                var _DocumentWarehouse = _DocumentWarehouseRepository.GetSingle(a => a.Id == DocumentWarehouse);
                if (_DocumentWarehouse == null || _DocumentWarehouse.Sys_DocumentWarehouseStatusId_FK != 1 || _DocumentWarehouse.Cat_CompanyId_FK != CurrentCompanyId)
                    return Json(0);

                _DocumentWarehouse.CancelDocumentWarehouse(CurrentUserId);

                _unitOfWork.Commit();

                return Json(1);
            }
            catch { return Json(0); }
        }

        [HttpPost]
        public ActionResult GetArticleDetail(int Warehouse, int Article)
        {
            ICollection<WarehouseLotVM> Result = new List<WarehouseLotVM>();
            try
            {
                foreach (var item in _Warehouse_LotItemRepository.GetArticleByWarehouseArticle(Warehouse, Article, true).Where(a=>a.Consolidated!=true))
                    Result.Add(new WarehouseLotVM(item));

                if (Result != null && Result.Count > 0)
                    return PartialView("dtDetailArticle", Result);
                else
                    return Json(-1);
            }
            catch { return Json(0); }
        }
        [HttpPost]
        public ActionResult GetArticleDetailWithScanner(int Warehouse, int Article)
        {
            ICollection<WarehouseLotVM> Result = new List<WarehouseLotVM>();
            try
            {
                foreach (var item in _Warehouse_LotItemRepository.GetArticleByWarehouseArticle(Warehouse, Article, true).Where(a => a.Consolidated != true))
                    Result.Add(new WarehouseLotVM(item));

                if (Result != null && Result.Count > 0)
                    return PartialView("dtDetailArticleWithScanner", Result);
                else
                    return Json(-1);
            }
            catch { return Json(0); }
        }

        #endregion

        #region Private

        private IEnumerable<SelectListItem> CbmStatus
        {
            get
            {
                yield return new SelectListItem { Text = Resource.Created, Value = "1" };
                yield return new SelectListItem { Text = Resource.Delivered, Value = "2" };
                yield return new SelectListItem { Text = Resource.Cancelled, Value = "3" };

            }
        }
        decimal GetHours(DateTime now, MaintenanceLog last)
        {
            if (last == null)
                return 0;

            return Math.Round((decimal)(now - last.Created_Date).TotalHours, 2);
        }

        #endregion
    }
}