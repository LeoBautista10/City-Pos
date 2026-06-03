using ITNS.ERP.Controllers;
using ITNS.ERP.Data.Extensions;
using ITNS.ERP.Data.Infrastructure;
using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Localization;
using ITNS.ERP.Model;
using ITNS.ERP.Model.System.enums.Warehouse.Audit;
using ITNS.ERP.Services;
using ITNS.ERP.Web.Helpers;
using ITNS.ERP.Web.Helpers.MappingEntitiesToVM;
using ITNS.ERP.Web.ViewModels.Admin.CI;
using ITNS.ERP.Web.ViewModels.Warehouses.Inventory;
using ITNS.ERP.Web.ViewModels.Warehouses.Inventory.Audit;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.IO;
using System.Linq;
using System.Transactions;
using System.Web;
using System.Web.Mvc;

namespace ITNS.ERP.Web.Areas.Warehouses.Controllers.Audit
{
    public class AuditAnalysisController : BaseController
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
        private readonly IEntityBaseRepository<Parameter> _ParameterRepository;
        #endregion

        #region Constructor 
        public AuditAnalysisController(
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
            , IEntityBaseRepository<Parameter> ParameterRepository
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
            _ParameterRepository = ParameterRepository;

            _IComboBox = IComboBox;
        }
        #endregion
        #region Actions

        // GET: Warehouses/AuditAnalysis
        public ActionResult Index()
        {

            var DataCompany = _CompanyRepository.GetSingle(x => x.Id == CurrentCompanyId);
            ViewBag.RFC = DataCompany.RFC;
            ViewBag.Admin = (User.IsInRole("Admin")|| User.IsInRole("POS_Admin") || User.IsInRole("POS_AuditorAdmin")|| User.IsInRole("POS_AuditoriaAnalisis"));

            var DateStart = DateTime.Now.AddDays(-10);
            ViewBag.DateStart = DateStart;
            ViewBag.DateEnd = DateTime.Now;
            List<int> statusToShow = new List<int>
            {
                1,
                2,
                3,
                5,
                7,
                8,
                9
            };
      

            var Result = _InventoryRepository.GetInventories(DateStart, DateTime.Now, null, statusToShow, null, null, null, null, null, (int)Emun_TypeAudit.Auditoria,null)
                                              .Select(audit => new AuditVM(audit, CurrentUserId, CurrentUserFullName))
                                              .ToList();

            ViewBag.AdminBtn = User.IsInRole("Admin") || User.IsInRole("POS_AuditorAdmin") || User.IsInRole("POS_Auditor_Exceso");
            ViewBag.Users = _IComboBox.GetUser(CurrentCompanyId);

            ViewBag.Warehouse = _IComboBox.GetWarehouse(CurrentCompanyId, null);
            ViewBag.Auditors = _IComboBox.GetUserByCompanyAndRol(CurrentCompanyId, "POS_Auditor_Inventarios", null);
            ViewBag.AuditorAdmin = (User.IsInRole("POS_AuditorAdmin_Inventarios") || User.IsInRole("Admin"));
            ViewBag.Status = CbmStatus;
            ViewBag.ItemsSerialized = _IComboBox.GetArticleIsSerailized(CurrentCompanyId, true, true);
            ViewBag.Analisis_AuditInventarios = (User.IsInRole("POS_AuditoriaAnalisis") || User.IsInRole("Admin"));
            ViewBag.GroupsEnableAudit = _IComboBox.GetGroup(CurrentCompanyId, true, true);


            ViewBag.Zone = _IComboBox.GetZone(CurrentCompanyId, true);
            ViewBag.Division = _IComboBox.GetDivision(CurrentCompanyId, true);
            ViewBag.Plaza = _IComboBox.GetPlaza(CurrentCompanyId, true);
            ViewBag.BranchClassification = _IComboBox.GetBranchClassification(CurrentCompanyId, true);
            ViewBag.BranchType = _IComboBox.GetBranchType(CurrentCompanyId, true);
            ViewBag.State = _IComboBox.GetState(1, true);

            return View(Result);


        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Index(DateTime DateStart, DateTime DateEnd, int? Warehouse,List< int> Status,
                                   int? Zone, int? Division, int? State, int? City, int? Plaza)
        {
            var DataCompany = _CompanyRepository.GetSingle(x => x.Id == CurrentCompanyId);
            ViewBag.RFC = DataCompany.RFC;
            ViewBag.Admin = (User.IsInRole("Admin") || User.IsInRole("POS_Admin") || User.IsInRole("POS_AuditorAdmin") || User.IsInRole("POS_AuditoriaAnalisis"));


            var Result = _InventoryRepository.GetInventories(DateStart, DateEnd, Warehouse, Status, Zone, Division, State, City, Plaza, (int)Emun_TypeAudit.Auditoria,null)
                                                  .Select(audit => new AuditVM(audit, CurrentUserId, CurrentUserFullName));

            ViewBag.AdminBtn = User.IsInRole("Admin") || User.IsInRole("POS_AuditorAdmin") || User.IsInRole("POS_Auditor_Exceso");
            ViewBag.Users = _IComboBox.GetUser(CurrentCompanyId);

            ViewBag.Warehouse = _IComboBox.GetWarehouse(CurrentCompanyId, null);
            ViewBag.Auditors = _IComboBox.GetUserByCompanyAndRol(CurrentCompanyId, "POS_Auditor_Inventarios", null);
            ViewBag.AuditorAdmin = (User.IsInRole("POS_AuditorAdmin_Inventarios") || User.IsInRole("Admin"));
            ViewBag.Status = CbmStatus;
            ViewBag.ItemsSerialized = _IComboBox.GetArticleIsSerailized(CurrentCompanyId, true, true);
            ViewBag.Analisis_AuditInventarios = (User.IsInRole("POS_AuditoriaAnalisis") || User.IsInRole("Admin"));
            ViewBag.GroupsEnableAudit = _IComboBox.GetGroup(CurrentCompanyId, true, true);


            ViewBag.Zone = _IComboBox.GetZone(CurrentCompanyId, true);
            ViewBag.Division = _IComboBox.GetDivision(CurrentCompanyId, true);
            ViewBag.Plaza = _IComboBox.GetPlaza(CurrentCompanyId, true);
            ViewBag.BranchClassification = _IComboBox.GetBranchClassification(CurrentCompanyId, true);
            ViewBag.BranchType = _IComboBox.GetBranchType(CurrentCompanyId, true);
            ViewBag.State = _IComboBox.GetState(1, true);
            ViewBag.DateStart = DateStart;
            ViewBag.DateEnd = DateEnd;


            return View(Result);


        }

        
        public ActionResult Analysis(int Id)
        {


            InventoryVM Result = new InventoryVM();
            var inventory = _InventoryRepository.GetSingle(a => a.Id == Id && 
                                                                a.Warehouse.Cat_CompanyId_FK == CurrentCompanyId);
            if (inventory == null)
                return RedirectToAction("Index");

            Result = new InventoryVM(inventory, "", 0);
            ViewBag.Title = Resource.InventoryAnalysis;
            ViewBag.Action = "Analysis";
            ViewBag.DefaultPathFiles = Path.Combine(_ParameterRepository.GetParameter("Admin", "DefaultPathFiles"), CurrentCompanyId.ToString(), "InventoryAudit");
            ViewBag.Sellers = _IComboBox.GetUserSellers(CurrentCompanyId);
            return View(Result);
        }

        public ActionResult Detail(int Id)
        {
            InventoryVM Result = new InventoryVM();
            var inventory = _InventoryRepository.GetSingle(a => a.Id == Id &&
                                                                a.Warehouse.Cat_CompanyId_FK == CurrentCompanyId);
            if (inventory == null)
                return RedirectToAction("Index");
            Result = new InventoryVM(inventory, "", 0);
            ViewBag.Title = Resource.InventoryAnalysis;
            ViewBag.Action = "Detail";
            ViewBag.DefaultPathFiles = Path.Combine(_ParameterRepository.GetParameter("Admin", "DefaultPathFiles"), CurrentCompanyId.ToString(), "InventoryAudit");
            ViewBag.Sellers = _IComboBox.GetUserSellers(CurrentCompanyId);
            return View("Analysis", Result);
        }

        public ActionResult AddSanctions(int Id)
        {
            InventoryVM Result = new InventoryVM();
            var inventory = _InventoryRepository.GetSingle(a => a.Id == Id &&
                                                                a.Warehouse.Cat_CompanyId_FK == CurrentCompanyId &&
                                                                a.Sys_InventoryStatusId_FK==12);

            if (inventory == null)
                return RedirectToAction("Index");

            Result = new InventoryVM(inventory, "", 0);
            var MultasData = _MissingRepository.FindBy(x => x.Active == true && x.Cat_CompanyId_FK == CurrentCompanyId)
                                         .AsNoTracking()
                                         .ToList()
                                         .Select(a => new InventoryDifferenceVM() { 
                                             CatMissingId=a.Id, missingLabel=a.Name 
                                         }).ToList();
            Result.Multas = MultasData;

            ViewBag.Title = string.Format("{0}-{1}", Resource.InventoryAnalysis,"Multas");
            ViewBag.Action = "AddSanctions";
            ViewBag.DefaultPathFiles = Path.Combine(_ParameterRepository.GetParameter("Admin", "DefaultPathFiles"), CurrentCompanyId.ToString(), "InventoryAudit");
            ViewBag.Sellers = _IComboBox.GetUserSellers(CurrentCompanyId);
            return View("Analysis",Result);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult AddSanctions(InventoryVM vm)
        {
            try
            {
                var AuditData = _InventoryRepository.GetSingle(a => a.Id == vm.Id &&
                                                               a.Warehouse.Cat_CompanyId_FK == CurrentCompanyId &&
                                                               a.Sys_InventoryStatusId_FK == 12);
                                                    

                if (AuditData == null)
                    return RedirectToAction("Index");


                if (vm.Multas!=null && vm.Multas.Any(a=>a.MissingMoney>0))
                {
                    var NewSanctions = vm.Multas.Where(a=>a.MissingMoney>0).Select(a => new Model.InventoryDifference()
                    {
                        Inv_InventoryId_FK = vm.Id,
                        Cat_MissingId_FK = a.CatMissingId,
                        ToPay = a.MissingMoney,
                        Created_Date = DateTime.Now,
                        Created_User = CurrentUserId,
                    });
                    _InventoryDifferenceRepository.AddRange(NewSanctions);
                }

                AuditData.Sys_InventoryStatusId_FK = 7;
                AuditData.Modified_Date = DateTime.Now;
                AuditData.Modified_User = CurrentUserId;
                _unitOfWork.Commit();
                return RedirectToAction("Summary", new { vm.Id });
            }
            catch
            {

                ModelState.AddModelError("", Resource.AnUnexpectedError);
            }

            ViewBag.Title = string.Format("{0}-{1}", Resource.InventoryAnalysis, "Multas");
            ViewBag.Action = "AddSanctions";
            ViewBag.DefaultPathFiles = Path.Combine(_ParameterRepository.GetParameter("Admin", "DefaultPathFiles"), CurrentCompanyId.ToString(), "InventoryAudit");
            ViewBag.Sellers = _IComboBox.GetUserSellers(CurrentCompanyId);
            return View("Analysis", vm);
        }

        public ActionResult Summary(int Id)
        {
            InventoryVM Result = new InventoryVM();
            var AuditData = _InventoryRepository.GetSingle(a => a.Id == Id &&
                                                                a.Warehouse.Cat_CompanyId_FK == CurrentCompanyId &&
                                                                a.Sys_InventoryStatusId_FK == 7);
            if (AuditData == null)
                return RedirectToAction("Index");
            Result = new InventoryVM(AuditData, "", 0);
            ViewBag.Title = string.Format("{0}-{1}", Resource.InventoryAnalysis, Resource.Resume);
            ViewBag.Action = "Summary";
            ViewBag.DefaultPathFiles = Path.Combine(_ParameterRepository.GetParameter("Admin", "DefaultPathFiles"), CurrentCompanyId.ToString(), "InventoryAudit"); 
            ViewBag.Sellers = _IComboBox.GetUserSellers(CurrentCompanyId);
            return View("Analysis", Result);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Summary(InventoryVM vm)
        {
            try
            {
                var AuditData = _InventoryRepository.GetSingle(a => a.Id == vm.Id &&
                                                             a.Warehouse.Cat_CompanyId_FK == CurrentCompanyId &&
                                                             a.Sys_InventoryStatusId_FK == 7);


                if (AuditData == null)
                    return RedirectToAction("Index");

                if (vm.LstInventoryDifferenceVM == null)
                    ModelState.AddModelError("", "El resumen no pude ser vacio");

                if (ModelState.IsValid)
                {
                   var DifferencesData= _InventoryDifferenceRepository.FindBy(a => a.Inv_InventoryId_FK == vm.Id).ToList();

                    var NewLogs = new List<InventoryDifferenceLog>();
                    foreach(var item in vm.LstInventoryDifferenceVM)
                    {
                       var diference= DifferencesData.Where(a => a.Id == item.Id).FirstOrDefault();

                        if(diference.MissingMoney!=item.MissingMoney || diference.SpareMoney != item.SpareMoney)
                        {
                            NewLogs.Add(new InventoryDifferenceLog
                            {
                                InventoryDifferenceId_Fk = diference.Id,
                                OldMissing = diference.MissingMoney.Value,
                                NewMissing = item.MissingMoney.Value,
                                OldSpare = diference.SpareMoney.Value,
                                NewSpare = item.SpareMoney.Value,
                                Comments = "N/A",
                                Created_User = CurrentUserId,
                                Created_Date = DateTime.Now
                            }); 


                            diference.MissingMoney = item.MissingMoney;
                            diference.SpareMoney = item.SpareMoney;
                            diference.ToPay = item.SpareMoney - (-1) * item.MissingMoney;
                            diference.Modified_Date = DateTime.Now;
                            diference.Modified_User = CurrentUserId;
                            diference.Comments = item.Comments;


                            _InventoryDifferenceRepository.Edit(diference);
                        }


                    }

                    if (NewLogs.Count > 0)
                        _InventoryDifferenceLogRepository.AddRange(NewLogs);

                    AuditData.Sys_InventoryStatusId_FK = 11;
                    AuditData.Modified_Date = DateTime.Now;
                    AuditData.Modified_User = CurrentUserId;
                    _unitOfWork.Commit();
                    return RedirectToAction("Authorization", new { vm.Id });
                }
            }
            catch (Exception e)
            {

                ModelState.AddModelError("", Resource.AnUnexpectedError);

            }
            ViewBag.Title = string.Format("{0}-{1}", Resource.InventoryAnalysis, Resource.Resume);
            ViewBag.Action = "Summary";
            ViewBag.DefaultPathFiles = Path.Combine(_ParameterRepository.GetParameter("Admin", "DefaultPathFiles"), CurrentCompanyId.ToString(), "InventoryAudit");
            ViewBag.Sellers = _IComboBox.GetUserSellers(CurrentCompanyId);
            return View("Analysis", vm);
        }

        public ActionResult Authorization(int Id)
        {
            InventoryVM Result = new InventoryVM();
            var AuditData = _InventoryRepository.GetSingle(a => a.Id == Id &&
                                                                a.Warehouse.Cat_CompanyId_FK == CurrentCompanyId &&
                                                                a.Sys_InventoryStatusId_FK == 11);

            if (AuditData == null)
                return RedirectToAction("Index");

            Result = new InventoryVM(AuditData, "", 0);
            ViewBag.Title = string.Format("{0}-{1}", Resource.InventoryAnalysis, Resource.Authorization);
            ViewBag.Action = "Authorization";
            ViewBag.DefaultPathFiles = Path.Combine(_ParameterRepository.GetParameter("Admin", "DefaultPathFiles"), CurrentCompanyId.ToString(), "InventoryAudit");
            ViewBag.Sellers = _IComboBox.GetUser(CurrentCompanyId);

        
            return View("Analysis", Result);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Authorization(InventoryVM vm)
        {
            try
            {
                var AuditData = _InventoryRepository.GetSingle(a => a.Id == vm.Id &&
                                                             a.Warehouse.Cat_CompanyId_FK == CurrentCompanyId &&
                                                             a.Sys_InventoryStatusId_FK == 11);


                if (AuditData == null)
                    return RedirectToAction("Index");

                if (vm.LstInventorySellerVM == null)
                    ModelState.AddModelError("", "Debe de agregar almenos un vendedor");

                var TotalPercentage = vm.LstInventorySellerVM.Sum(x => x.Percentage);

                if (TotalPercentage < 100)
                    ModelState.AddModelError("LstInventorySellerVM", string.Format("{0} 100%", Resource.Required2));
                


                if (ModelState.IsValid)
                {

                    var SellerToProcess = vm.LstInventorySellerVM.Where(a => a.UserdId != 0);

                    if (SellerToProcess.Any())
                    {
                        foreach(var item in SellerToProcess)
                        {
                          var Seller= AuditData.InventorySellers.Where(a => a.UserId_Fk == item.UserdId).FirstOrDefault();
                            if (Seller == null)
                                continue;

                            Seller.Percentage = item.Percentage;
                            Seller.Quantity = item.Quantity;
                            _InventorySellersRepository.Edit(Seller);
                        }
                    }

                    AuditData.Sys_InventoryStatusId_FK = 9;
                    AuditData.Modified_Date = DateTime.Now;
                    AuditData.Modified_User = CurrentUserId;
                    _unitOfWork.Commit();
                    return RedirectToAction("UploadContract", new { vm.Id });

                }
            }
            catch 
            {

                ModelState.AddModelError("", Resource.AnUnexpectedError);

            }
            ViewBag.Title = string.Format("{0}-{1}", Resource.InventoryAnalysis, Resource.Authorization);
            ViewBag.Action = "Authorization";
            ViewBag.DefaultPathFiles = Path.Combine(_ParameterRepository.GetParameter("Admin", "DefaultPathFiles"), CurrentCompanyId.ToString(), "InventoryAudit");
            ViewBag.Sellers = _IComboBox.GetUser(CurrentCompanyId);
            return View("Analysis", vm);
        }


        public ActionResult UploadContract(int Id)
        {
            InventoryVM Result = new InventoryVM();
            var AuditData = _InventoryRepository.GetSingle(a => a.Id == Id &&
                                                                a.Warehouse.Cat_CompanyId_FK == CurrentCompanyId &&
                                                                a.Sys_InventoryStatusId_FK == 9);

            if (AuditData == null)
                return RedirectToAction("Index");

            Result = new InventoryVM(AuditData, "", 0);
            ViewBag.Title = string.Format("{0}-{1} {2}", Resource.InventoryAnalysis, Resource.Upload, Resource.Contract);
            ViewBag.Action = "UploadContract";
            ViewBag.DefaultPathFiles = Path.Combine(_ParameterRepository.GetParameter("Admin", "DefaultPathFiles"), CurrentCompanyId.ToString(), "InventoryAudit");
            ViewBag.Sellers = _IComboBox.GetUserSellers(CurrentCompanyId);
            return View("Analysis", Result);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult UploadContract(InventoryVM vm, HttpPostedFileBase fileUpload)
        {
            var AuditData = _InventoryRepository.GetSingle(a => a.Id == vm.Id &&
                                                            a.Warehouse.Cat_CompanyId_FK == CurrentCompanyId &&
                                                            a.Sys_InventoryStatusId_FK == 9);


            if (AuditData == null)
                return RedirectToAction("Index");


            if (fileUpload == null)
                ModelState.AddModelError("", "Contrato requerido");

            if (ModelState.IsValid)
            {
                string FilePath =Path.Combine( CurrentPathFiles, CurrentCompanyId.ToString(),"InventoryAudit",AuditData.Id.ToString());
                if (!Directory.Exists(FilePath))
                    Directory.CreateDirectory(FilePath);
                string fileName = fileUpload.FileName;
                fileUpload.SaveAs(Path.Combine(FilePath, fileName));

                InventoryFile NewFiles = new InventoryFile
                {
                    InventoryId_FK=AuditData.Id,
                    Created_User = CurrentUserId,
                    Created_Date = DateTime.Now,
                    Name = fileName
                };
                _InventoryFileRepository.Add(NewFiles);

                AuditData.Sys_InventoryStatusId_FK = 5;//conciliar
                AuditData.Modified_Date = DateTime.Now;
                AuditData.Modified_User = CurrentUserId;
                _InventoryRepository.Edit(AuditData);

                _unitOfWork.Commit();
                return RedirectToAction("Conciliation", new { vm.Id });
            }


            ViewBag.Title = string.Format("{0}-{1} {2}", Resource.InventoryAnalysis, Resource.Upload, Resource.Contract);
            ViewBag.Action = "UploadContract";
            ViewBag.DefaultPathFiles = Path.Combine(_ParameterRepository.GetParameter("Admin", "DefaultPathFiles"), CurrentCompanyId.ToString(), "InventoryAudit");
            ViewBag.Sellers = _IComboBox.GetUserSellers(CurrentCompanyId);
            return View("Analysis", vm);
        }

        public ActionResult Conciliation(int Id)
        {
            InventoryVM Result = new InventoryVM();
            var AuditData = _InventoryRepository.GetSingle(a => a.Id == Id &&
                                                                a.Warehouse.Cat_CompanyId_FK == CurrentCompanyId &&
                                                                a.Sys_InventoryStatusId_FK == 5);
            if (AuditData == null)
                return RedirectToAction("Index");

            Result = new InventoryVM(AuditData, "", 0);
            ViewBag.Title = string.Format("{0}-{1}", Resource.InventoryAnalysis, Resource.Concilation);
            ViewBag.Action = "Conciliation";
            ViewBag.DefaultPathFiles = Path.Combine(_ParameterRepository.GetParameter("Admin", "DefaultPathFiles"), CurrentCompanyId.ToString(), "InventoryAudit");
            ViewBag.Sellers = _IComboBox.GetUserSellers(CurrentCompanyId);
            return View("Analysis", Result);
        }

   

        #endregion
        #region Ajax

        [OutputCache(Duration = 3600, VaryByParam = "*")]
        public ActionResult GetCountAudit(int Id)
        {
            InventoryVM Result = new InventoryVM();
            var inventory = _InventoryRepository.GetSingle(a => a.Id == Id &&
                                                                a.Warehouse.Cat_CompanyId_FK == CurrentCompanyId);




            Result.LstInventoryArticleVM = inventory.InventoryItem.
                                   Where(a => a.SeriesFoundInAnotherWarehouse != true)
                                  .OrderBy(a => a.Warehouse_LotItem_Original?.Warehouse_Lot.WarehouseItem.Cat_ArticleId_FK)
                                  .ThenBy(a => a.Warehouse_LotItem_Original?.Folio)
                                  .ToList()
                                  .Select(a => new InventoryArticleVM(a, false)).ToList();


            
            Result = new InventoryVM(inventory, CurrentUserId);

            return PartialView("_pv_CountTBody", Result);
        }

        [OutputCache(Duration = 3600, VaryByParam = "*")]
        public ActionResult GetConciliationAudit(int Id)
        {
            InventoryVM Result = new InventoryVM();
            var inventory = _InventoryRepository.GetSingle(a => a.Id == Id &&
                                                                a.Warehouse.Cat_CompanyId_FK == CurrentCompanyId);




            Result.LstInventoryArticleVM = inventory.InventoryItem.
                                   Where(a => a.SeriesFoundInAnotherWarehouse != true)
                                  .OrderBy(a => a.Warehouse_LotItem_Original?.Warehouse_Lot.WarehouseItem.Cat_ArticleId_FK)
                                  .ThenBy(a => a.Warehouse_LotItem_Original?.Folio)
                                  .ToList()
                                  .Select(a => new InventoryArticleVM(a, false)).ToList();



            Result = new InventoryVM(inventory, CurrentUserId);

            return PartialView("_pv_ConciliationTBody", Result);
        }

        [OutputCache(Duration = 3600, VaryByParam = "*")]
        public ActionResult GetAuditItems(int Id, int PageNumber=1)
        {

            int ToTalPages = 0, pageSize = 1000;

            if (PageNumber == 1) {
                int TotalRecords = _InventoryItemRepository.FindBy(a => a.Inv_InventoryId_FK == Id && a.SeriesFoundInAnotherWarehouse != true)
                                                          .Count();

                     ToTalPages = Utilities.GetPaggingCount(TotalRecords, pageSize);
            }

         var AuditItems=   _InventoryItemRepository.FindBy(a => a.Inv_InventoryId_FK == Id &&
                                            a.SeriesFoundInAnotherWarehouse != true &&
                                            a.WarehouseItem != null)
                                    .OrderBy(a => a.Id)
                                    .Skip((PageNumber - 1) * pageSize)
                                    .Take(pageSize)
                                    .ToList()
                                    .Select(a => new
                                    {
                                        Group = a.WarehouseItem.Article.SubGroup.Group.Name,
                                        SubGroup = a.WarehouseItem.Article.SubGroup.Name,
                                        Subgroup3 = a.WarehouseItem.Article.ThirdGroup?.Name,
                                        ItemCode = a.WarehouseItem.Article.Code,
                                        Item = a.WarehouseItem.Article.Name,
                                        ItemDescription = a.WarehouseItem.Article.Description,
                                        ItemUM = a.WarehouseItem.Article.UnitOfMeasure.Code,
                                        LastPOCost = a.WarehouseItem.Article.AverageCost,
                                        Stock = a.CurrentQuantity,
                                        a.Warehouse_LotItem_Original?.Shelf,
                                        //Lot = Utilities.GetLotItemParent( a.Warehouse_LotItem_Original)?.Warehouse_Lot.Lot,
                                        Serie = a.Warehouse_LotItem_Original?.NoSerie,


                                    });

            return Json(new { Data= AuditItems ,ToTalPages});

        }

        public ActionResult GetSellersByAudit(int Id)
        {
           return Json( _InventorySellersRepository.FindBy(a => a.InventoryId_Fk == Id)
                                                   .Select(a => a.UserId_Fk));
        }

        public ActionResult AddSellerToAudit(int AuditId, List<int>SellerIds)
        {
           var SellerToDelete= _InventorySellersRepository.FindBy(a => a.InventoryId_Fk == AuditId).ToList();
            _InventorySellersRepository.RemoveRange(SellerToDelete);

            var NewSellers = SellerIds.Select(a => new InventorySellers()
            {
                InventoryId_Fk = AuditId,
                UserId_Fk = a
            });
            _InventorySellersRepository.AddRange(NewSellers);
            _unitOfWork.Commit();

            var Sellers = _InventorySellersRepository.FindBy(a => a.InventoryId_Fk == AuditId)
                                                     .Include(a=>a.User)
                                                     .Include(a=>a.Inventory)
                                                     .AsNoTracking()
                                                     .ToList();

            var vm = new InventoryVM
            {
                LstInventorySellerVM = Sellers.Select(seller => new InventorySellerVM(seller)).ToList()
            };


            return PartialView("_pv_AutorizationPaySellerTBody", vm);


        }

       public ActionResult DeleteSellerToAudit(int AuditId, int SellerId)
        {
           var UserToRemove= _InventorySellersRepository.FindBy(a => a.InventoryId_Fk == AuditId && a.UserId_Fk == SellerId).FirstOrDefault();
            if (UserToRemove == null)
                return Json(0);

            _InventorySellersRepository.Delete(UserToRemove);
            _unitOfWork.Commit();

            return Json(1);
        }
        #endregion
        #region Private
        private IEnumerable<SelectListItem> CbmStatus
        {
            get
            {
                yield return new SelectListItem { Text = Resource.Initiated, Value = "1" };
                yield return new SelectListItem { Text =Resource.Count, Value = "2" };
                yield return new SelectListItem { Text =string.Format("{0} 2",Resource.Count), Value = "3" };
                yield return new SelectListItem { Text = Resource.Resume, Value = "7" };
                yield return new SelectListItem { Text = Resource.Authorized, Value = "8" };
                yield return new SelectListItem { Text = Resource.UploadFiles, Value = "9" };
                yield return new SelectListItem { Text = Resource.Conciliate, Value = "5" };
                yield return new SelectListItem { Text = Resource.Cancelled, Value = "6" };

            }
        }
        #endregion
    }
}