using ITNS.ERP.Controllers;
using ITNS.ERP.Data.Extensions.Finance;
using ITNS.ERP.Data.Infrastructure;
using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Localization;
using ITNS.ERP.Model;
using ITNS.ERP.Model.System.enums.Finance;
using ITNS.ERP.Web.Helpers;
using ITNS.ERP.Web.Helpers.MappingEntitiesToVM.Finance;
using ITNS.ERP.Web.ViewModels.Finance;

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace ITNS.ERP.Web.Areas.Finance.Controllers
{
    public class PettyCashExpenseReportController : BaseController
    {

        #region Properties
        private readonly IEntityBaseRepository<Model.Bank> _BankRepository;
        private readonly IEntityBaseRepository<Company> _CompanyRepository;
        private readonly IEntityBaseRepository<CompanyStartFolio> _CompanyStartFolioRepository;
        private readonly IEntityBaseRepository<Folios> _FoliosRepository;
        private readonly IEntityBaseRepository<AssignedTechnicians> _AssignedTechniciansrepository;
        private readonly IEntityBaseRepository<PettyCashRequests> _PettyCashRequestsRepository;
        private readonly IEntityBaseRepository<PettyCashRequestsFolios> _PettyCashRequestsFoliosRepository;
        private readonly IEntityBaseRepository<PettyCashRequest_ExpenseReport> _PettyCashRequest_ExpenseReportRepository;
        private readonly IEntityBaseRepository<PettyCashRequest_ExpenseReportItems> _PettyCashRequest_ExpenseReportItemsRepository;
        private readonly IEntityBaseRepository<PettyCashRequest_ExpenseReportFolios> _PettyCashRequest_ExpenseReportFoliosRepository;
        private readonly IComboBox _ComboBoxExtensions;
        #endregion

        #region Constructor
        public PettyCashExpenseReportController(
         IEntityBaseRepository<Model.Bank> BankRepository
        , IEntityBaseRepository<Company> CompanyRepository
        , IEntityBaseRepository<CompanyStartFolio> CompanyStartFolioRepository
        , IEntityBaseRepository<Folios> FoliosRepository
        , IEntityBaseRepository<AssignedTechnicians> AssignedTechniciansrepository
        , IEntityBaseRepository<PettyCashRequests> PettyCashRequestsRepository
        , IEntityBaseRepository<Model.PettyCashRequestsFolios> PettyCashRequestsFoliosRepository
        , IEntityBaseRepository<PettyCashRequest_ExpenseReport> PettyCashRequest_ExpenseReportRepository
        , IEntityBaseRepository<PettyCashRequest_ExpenseReportItems> PettyCashRequest_ExpenseReportItemsRepository
        , IEntityBaseRepository<PettyCashRequest_ExpenseReportFolios> PettyCashRequest_ExpenseReportFoliosRepository
        , IComboBox ComboBoxExtensions
        , IUnitOfWork unitOfWork) : base(unitOfWork)
        {
            _BankRepository = BankRepository;
            _CompanyRepository = CompanyRepository;
            _CompanyStartFolioRepository = CompanyStartFolioRepository;
            _FoliosRepository = FoliosRepository;
            _AssignedTechniciansrepository = AssignedTechniciansrepository;
            _PettyCashRequestsRepository = PettyCashRequestsRepository;
            _PettyCashRequestsFoliosRepository = PettyCashRequestsFoliosRepository;
            _ComboBoxExtensions = ComboBoxExtensions;
            _PettyCashRequest_ExpenseReportRepository = PettyCashRequest_ExpenseReportRepository;
            _PettyCashRequest_ExpenseReportItemsRepository = PettyCashRequest_ExpenseReportItemsRepository;
            _PettyCashRequest_ExpenseReportFoliosRepository = PettyCashRequest_ExpenseReportFoliosRepository;
        }

        #endregion

        // GET: Finance/PettyCashExpenseReport
        public ActionResult Index()
        {
            ICollection<PettyCashRequest_ExpenseReportVM> Lst_ER = new List<PettyCashRequest_ExpenseReportVM>();
            DateTime DateStart = DateTime.Now.AddMonths(-1);
            DateTime DateEnd = DateTime.Now;

            int? UserId = null;

            if (!User.IsInRole("Admin"))
                UserId = CurrentUserId;

            _PettyCashRequest_ExpenseReportRepository.GetPettyCashExpenseReports(DateStart, DateEnd, CurrentCompanyId, null, null, UserId, null)
                                                     .ToList()
                                                     .ForEach(er => Lst_ER.Add(new PettyCashRequest_ExpenseReportVM(er)));
            ViewBag.DateStart = DateStart;
            ViewBag.DateEnd = DateEnd;
            ViewBag.PettyCashs = _ComboBoxExtensions.GetPettyCash(CurrentCompanyId, true,null);
            ViewBag.Status = GetStatus;
            ViewBag.Action = "Index";
            ViewBag.ActionMenuUrl = "/Finance/PettyCashExpenseReport";
            ViewBag.ActionMenuOperation = "Detail";

            return View(Lst_ER);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Index(DateTime DateStart, DateTime DateEnd, PettyCashRequestExpense_Status? Status,int? PettyCashId,int? Folio)
        {
            ICollection<PettyCashRequest_ExpenseReportVM> Lst_ER = new List<PettyCashRequest_ExpenseReportVM>();
            try
            {

                int? UserId = null;

                if (!User.IsInRole("Admin"))
                    UserId = CurrentUserId;

                _PettyCashRequest_ExpenseReportRepository.GetPettyCashExpenseReports(DateStart, DateEnd, CurrentCompanyId,Status,PettyCashId,UserId,Folio)
                                                         .ToList()
                                                         .ForEach(er => Lst_ER.Add(new PettyCashRequest_ExpenseReportVM(er)));
              

              
            }
            catch 
            {

                
            }

            ViewBag.DateStart = DateStart;
            ViewBag.DateEnd = DateEnd;
            ViewBag.PettyCashs = _ComboBoxExtensions.GetPettyCash(CurrentCompanyId, true, null);
            ViewBag.Status = GetStatus;
            ViewBag.Action = "Index";
            ViewBag.ActionMenuUrl = "/Finance/PettyCashExpenseReport";
            ViewBag.ActionMenuOperation = "Detail";

            return View(Lst_ER);
        }

        public ActionResult IndexManager()
        {
            ICollection<PettyCashRequest_ExpenseReportVM> Lst_ER = new List<PettyCashRequest_ExpenseReportVM>();
            DateTime DateStart = DateTime.Now.AddMonths(-1);
            DateTime DateEnd = DateTime.Now;

            int? UserId = null;
            List<int> PettyCashIdinCharge = new List<int>();
            if (!User.IsInRole("Admin"))
            {
                PettyCashIdinCharge = _BankRepository.FindBy(a => a.Is_PettyCash && a.PettyCash.PettyCashManagerId_FK == CurrentUserId).Select(a => a.Id).ToList();
                UserId = CurrentUserId;
            }
            
                

            
        
            _PettyCashRequest_ExpenseReportRepository.GetPettyCashExpenseReportsManager(DateStart, DateEnd, CurrentCompanyId,PettyCashRequestExpense_Status.Requested, PettyCashIdinCharge, null)
                                                     .ToList()
                                                     .ForEach(er => Lst_ER.Add(new PettyCashRequest_ExpenseReportVM(er)));
            ViewBag.DateStart = DateStart;
            ViewBag.DateEnd = DateEnd;
            ViewBag.PettyCashs = _ComboBoxExtensions.GetPettyCash(CurrentCompanyId, true, UserId);
            ViewBag.Status = GetStatus;
            ViewBag.Action = "IndexManager";
            ViewBag.ActionMenuUrl = "/Finance/PettyCashExpenseReport/IndexManager";
            ViewBag.ActionMenuOperation = "Detail";
            return View("Index",Lst_ER);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult IndexManager(DateTime DateStart, DateTime DateEnd, PettyCashRequestExpense_Status? Status, int? PettyCashId, int? Folio)
        {
            ICollection<PettyCashRequest_ExpenseReportVM> Lst_ER = new List<PettyCashRequest_ExpenseReportVM>();


            int? UserId = null;
            List<int> PettyCashIdinCharge = new List<int>();
       
                if (!User.IsInRole("Admin"))
                {
                    PettyCashIdinCharge = _BankRepository.FindBy(a => a.Is_PettyCash && a.PettyCash.PettyCashManagerId_FK == CurrentUserId).Select(a => a.Id).ToList();
                    UserId = CurrentUserId;
                }



                _PettyCashRequest_ExpenseReportRepository.GetPettyCashExpenseReportsManager(DateStart, DateEnd, CurrentCompanyId, Status, PettyCashIdinCharge, Folio)
                                                         .ToList()
                                                         .ForEach(er => Lst_ER.Add(new PettyCashRequest_ExpenseReportVM(er)));


            ViewBag.DateStart = DateStart;
            ViewBag.DateEnd = DateEnd;
            ViewBag.PettyCashs = _ComboBoxExtensions.GetPettyCash(CurrentCompanyId, true, UserId);
            ViewBag.Status = GetStatus;
            ViewBag.Action = "IndexManager";
            ViewBag.ActionMenuUrl = "/Finance/PettyCashExpenseReport/IndexManager";
            ViewBag.ActionMenuOperation = "Detail";

            return View("Index", Lst_ER);
        }

        public ActionResult Create(int? Id)
        {
            PettyCashRequest_ExpenseReportVM VM = new PettyCashRequest_ExpenseReportVM();
            try
            {

                if (Id != null)
                {
                    int? UserId = null;
                    if (!User.IsInRole("Admin"))
                        UserId = CurrentUserId;

                    var PCR_Data = _PettyCashRequestsRepository.GetSingle(a => a.Id == Id &&
                                                                               a.CompanyId_FK == CurrentCompanyId &&
                                                                               a.RequestsStatus == PettyCashRequestsStatus.Approved || a.RequestsStatus == PettyCashRequestsStatus.PartialChecked &&
                                                                               (UserId == null || a.Created_User == UserId)
                                                                               );
                    if (PCR_Data == null)
                        return RedirectToAction("Index");
                    VM.PettyCashId = PCR_Data.PettyCashId_FK;
                    VM.PettyCashRequestId = PCR_Data.Id;
                    VM.TotalRequest = PCR_Data.AmountRequest;
                    VM.ReturnCash = false;
                    VM.FoliosRequired = !PCR_Data.Company.CompanySystemAlteration.Branch;

                }
                else
                {
                    VM.FoliosRequired =!_CompanyRepository.GetSingle(a => a.Id == CurrentCompanyId).CompanySystemAlteration.Branch;
                }

            }
            catch (Exception)
            {

                return RedirectToAction("Index");
            }
            ViewBag.Action = "Create";
            ViewBag.Title = string.Format("{0} {1} ({2})",Resource.Create,  Resource.ExpenseReport, Resource.PettyCash.ToLower());
            ViewBag.PettyCash = _ComboBoxExtensions.GetPettyCash(CurrentCompanyId, true, null);
            ViewBag.ExpenseType =_ComboBoxExtensions. GetExpenseType(CurrentCompanyId,true);
            ViewBag.ActionMenuUrl = "/Finance/PettyCashExpenseReport";
            ViewBag.ActionMenuOperation = "Write";
            return View(VM);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(PettyCashRequest_ExpenseReportVM vm)
        {
            
            try
            {

                int? UserId = null;
                if (!User.IsInRole("Admin"))
                    UserId = CurrentUserId;

                PettyCashRequests PCR_Data = new PettyCashRequests();
                if (ModelState.IsValid)
                {
                     PCR_Data = _PettyCashRequestsRepository.GetSingle(a => a.Id == vm.PettyCashRequestId &&
                                                                     a.CompanyId_FK == CurrentCompanyId &&
                                                                     a.RequestsStatus == PettyCashRequestsStatus.Approved || a.RequestsStatus == PettyCashRequestsStatus.PartialChecked &&
                                                                     (UserId == null || a.Created_User == UserId)
                                                                     );
                    if (PCR_Data == null)
                        ModelState.AddModelError("", Resource.AnUnexpectedError);

                    decimal TotalExpenseReports = PCR_Data.PettyCashRequest_ExpenseReport.Where(a => a.Status == PettyCashRequestExpense_Status.Authorized)
                                                                               .ToList().Sum(b => b.TotalExpenseReport);
                  decimal TotalExpenseReport=  vm.Lst_ExpenseReportItems.Sum(a => a.Amount)??0;
                    if ((TotalExpenseReports + TotalExpenseReport) > PCR_Data.AmountRequest)
                        ModelState.AddModelError("", "Esta tratando de reportar mas de lo solicitado");
                }

                

                if (ModelState.IsValid)
                {
                 
                    vm.Folio= _PettyCashRequest_ExpenseReportRepository.NextFolio(_CompanyStartFolioRepository, CurrentCompanyId);
                    string pathString = Path.Combine(CurrentPathFiles, CurrentCompanyId.ToString(),"Finance", "PettyCash","Request", PCR_Data.Folio.ToString(), "ExpenseReports",  vm.Folio.ToString());
                    if (!Directory.Exists(pathString))
                        Directory.CreateDirectory(pathString);

                    PettyCashRequest_ExpenseReport NewExpenseReport = new PettyCashRequest_ExpenseReport();
                    NewExpenseReport.New(vm, CurrentUserId, CurrentCompanyId, true, pathString);
                    _PettyCashRequest_ExpenseReportRepository.Add(NewExpenseReport);
                    _unitOfWork.Commit();


                    return RedirectToAction("Index");
                }



            }
            catch (Exception e)
            {

                 ModelState.AddModelError("", Resource.AnUnexpectedError);
            }
            ViewBag.Action = "Create";
            ViewBag.Title = string.Format("{0} {1} ({2})", Resource.Create, Resource.ExpenseReport, Resource.PettyCash.ToLower());
            ViewBag.PettyCash = _ComboBoxExtensions.GetPettyCash(CurrentCompanyId, true, null);
            ViewBag.ExpenseType = _ComboBoxExtensions.GetExpenseType(CurrentCompanyId, true);
            ViewBag.ActionMenuUrl = "/Finance/PettyCashExpenseReport";
            ViewBag.ActionMenuOperation = "Write";
            return View(vm);
        }

        public ActionResult Edit(int Id)
        {
            PettyCashRequest_ExpenseReportVM vm = new PettyCashRequest_ExpenseReportVM();
            try
            {
                int? UserId = null;
                if (!User.IsInRole("Admin"))
                    UserId = CurrentUserId;
                var data = _PettyCashRequest_ExpenseReportRepository.GetSingle(a => a.Id == Id &&
                                                                                  a.CompanyId_FK == CurrentCompanyId &&
                                                                                  (UserId == null || a.Created_User == UserId) &&
                                                                                  a.Status == PettyCashRequestExpense_Status.Created ||
                                                                                  a.Status == PettyCashRequestExpense_Status.Rejected
                                                                                  );
                if (data == null)
                    return RedirectToAction("Index");
                vm = new PettyCashRequest_ExpenseReportVM(data);

            }
            catch 
            {

                return RedirectToAction("Index");
            }
            ViewBag.Action = "Edit";
            ViewBag.Title = string.Format("{0} {1} ({2})", Resource.Edit, Resource.ExpenseReport, Resource.PettyCash.ToLower());
            ViewBag.PettyCash = _ComboBoxExtensions.GetPettyCash(CurrentCompanyId, true, null);
            ViewBag.ExpenseType = _ComboBoxExtensions.GetExpenseType(CurrentCompanyId, true);
            ViewBag.ActionMenuUrl = "/Finance/PettyCashExpenseReport";
            ViewBag.ActionMenuOperation = "Edit";
            return View("Create",vm);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(PettyCashRequest_ExpenseReportVM vm)
        {
            try
            {

                int? UserId = null;
                if (!User.IsInRole("Admin"))
                    UserId = CurrentUserId;
                var data = _PettyCashRequest_ExpenseReportRepository.GetSingle(a => a.Id == vm.Id &&
                                                                                  a.CompanyId_FK == CurrentCompanyId &&
                                                                                  (UserId == null || a.Created_User == UserId) &&
                                                                                  a.Status == PettyCashRequestExpense_Status.Created ||
                                                                                  a.Status==PettyCashRequestExpense_Status.Rejected
                                                                                  );


                if (ModelState.IsValid)
                {

                    data.Status = vm.SendExpense ? PettyCashRequestExpense_Status.Requested : PettyCashRequestExpense_Status.Created;
                    data.Description = vm.Description;
                    data.Modified_Date = DateTime.Now;
                    data.Modified_User = CurrentUserId;

                    if (data.ReturnCash)
                        goto savePettyCashRequest_ExpenseReport;

                    string pathString = Path.Combine(CurrentPathFiles, CurrentCompanyId.ToString(),"Finance" ,"PettyCash", "ExpenseReports", vm.Folio.ToString());
                    if (!Directory.Exists(pathString))
                        Directory.CreateDirectory(pathString);
                    //Update folios 
                    if (data.PettyCashRequest_ExpenseReportFolios.Any())
                    {
                        foreach(var folio in vm.Lst_ExpenseReportFolios)
                        {
                            var _ERFolios = _PettyCashRequest_ExpenseReportFoliosRepository.GetSingle(a => a.Id == folio.Id);
                            if (_ERFolios == null)
                                continue;

                                _ERFolios.Percentage = folio.AllocationPercentage.Value;
                                _ERFolios.Amount = folio.Amount.Value;

                                _ERFolios.Modified_Date = DateTime.Now;
                                _ERFolios.Modified_User = CurrentUserId;
                                _PettyCashRequest_ExpenseReportFoliosRepository.Edit(_ERFolios);
                            
                        }
                    }
                    else
                    {
                        ICollection<PettyCashRequest_ExpenseReportFolios> lst_folios = new List<PettyCashRequest_ExpenseReportFolios>();
                        vm.Lst_ExpenseReportFolios?.ForEach(folio => lst_folios.Add(new PettyCashRequest_ExpenseReportFolios()
                        {
                            PettyCashRequest_ExpenseReportId_FK = data.Id,
                            PettyCashRequest_FolioId_FK = folio.Id,
                            Percentage = folio.AllocationPercentage.Value,
                            Amount = folio.Amount.Value,
                            Created_Date = DateTime.Now,
                            Created_User = CurrentUserId
                        }));
                        data.PettyCashRequest_ExpenseReportFolios = lst_folios;
                    }


                    var ItemsToUpdate = vm.Lst_ExpenseReportItems.Where(a => a.Id != null);
                    //deletItems

                    List<int> idsItemToDelete = new List<int>();
                    foreach (var item in data.PettyCashRequest_ExpenseReportItems)
                    {
                        if (!ItemsToUpdate.Any(a => a.Id == item.Id))
                            idsItemToDelete.Add(item.Id);
                        
                    }

                    if(idsItemToDelete.Count>0)
                        _PettyCashRequest_ExpenseReportItemsRepository.DeleteWhere(a => idsItemToDelete.Contains(a.Id));
                    

                    //add new Items
                    foreach(var item in vm.Lst_ExpenseReportItems.Where(a => a.Id == null))
                    {
                        var NewItem = new PettyCashRequest_ExpenseReportItems()
                        {
                            PettyCashRequest_ExpenseReportId_FK = data.Id,
                            VoucherDate = item.VoucherDate.Value,
                            VoucherFile = item.FileV?.FileName,
                            Cat_ExpenseTypeId_FK = item.Cat_ExpenseTypeId.Value,
                            Description = item.Description,
                            Amount = item.Amount.Value,
                            Created_Date = DateTime.Now,
                            Created_User = CurrentUserId
                        };
                        _PettyCashRequest_ExpenseReportItemsRepository.Add(NewItem);

                        if (item.FileV == null)
                            continue;

                        string FileName = Path.GetFileName(item.FileV.FileName);
                        var physicalPath = Path.Combine(pathString, FileName);
                        item.FileV.SaveAs(physicalPath);
                    }

                    //update items
                    foreach (var item in ItemsToUpdate)
                    {
                        var DataItem = _PettyCashRequest_ExpenseReportItemsRepository.GetSingle(a => a.Id == item.Id);

                        if (DataItem == null)
                            continue;
                        if (item.FileV != null && DataItem.VoucherFile!=null)
                        {
                            string VoucherPath = Path.Combine(pathString, DataItem.VoucherFile);
                            if (System.IO.File.Exists(VoucherPath))
                            {
                                try
                                {
                                    System.IO.File.Delete(VoucherPath);
                                }
                                catch 
                                {

                                    
                                }
                            }
                        }

                        DataItem.Modified_Date = DateTime.Now;
                        DataItem.Modified_User = CurrentUserId;
                        DataItem.VoucherDate = item.VoucherDate.Value;
                        if(item.FileV!=null)
                            DataItem.VoucherFile = item.FileV.FileName;

                        DataItem.Cat_ExpenseTypeId_FK = item.Cat_ExpenseTypeId.Value;
                        DataItem.Description = item.Description;
                        DataItem.Amount = item.Amount.Value;
                        _PettyCashRequest_ExpenseReportItemsRepository.Edit(DataItem);

                        if (item.FileV == null)
                            continue;

                        string FileName = Path.GetFileName(item.FileV.FileName);
                        var physicalPath = Path.Combine(pathString, FileName);
                        item.FileV.SaveAs(physicalPath);
                    }

                    savePettyCashRequest_ExpenseReport:
                    _PettyCashRequest_ExpenseReportRepository.Edit(data);
                    _unitOfWork.Commit();
                    return RedirectToAction("Index");

                }
            }
            catch (Exception e)
            {

                ModelState.AddModelError("", Resource.AnUnexpectedError);
            }

            ViewBag.Action = "Edit";
            ViewBag.Title = string.Format("{0} {1} ({2})", Resource.Edit, Resource.ExpenseReport, Resource.PettyCash.ToLower());
            ViewBag.PettyCash = _ComboBoxExtensions.GetPettyCash(CurrentCompanyId, true, null);
            ViewBag.ExpenseType = _ComboBoxExtensions.GetExpenseType(CurrentCompanyId, true);
            ViewBag.ActionMenuUrl = "/Finance/PettyCashExpenseReport";
            ViewBag.ActionMenuOperation = "Edit";

            return View("Create", vm);
        }
        public ActionResult Detail(int Id,bool FromManager)
        {
            PettyCashRequest_ExpenseReportVM vm = new PettyCashRequest_ExpenseReportVM();
            try
            {
             
                var data = _PettyCashRequest_ExpenseReportRepository.GetSingle(a => a.Id == Id &&
                                                                                  a.CompanyId_FK == CurrentCompanyId 
                                                                            );
                if (data == null)
                    return RedirectToAction("Index");

                vm = new PettyCashRequest_ExpenseReportVM(data);

            }
            catch
            {

                return RedirectToAction("Index");
            }
            ViewBag.Action = "Detail";
            ViewBag.Title = string.Format("{0} {1} ({2})", Resource.Detail, Resource.ExpenseReport, Resource.PettyCash.ToLower());
            ViewBag.PettyCash = _ComboBoxExtensions.GetPettyCash(CurrentCompanyId, true, null);
            ViewBag.ExpenseType = _ComboBoxExtensions.GetExpenseType(CurrentCompanyId, true);
            //ViewBag.ActionMenuUrl = "/Finance/PettyCashExpenseReport";
            ViewBag.ActionMenuOperation = "Detail";
            ViewBag.FromManager = FromManager;
            return View("Create", vm);
        }

        public ActionResult Authorize(int Id)
        {
            PettyCashRequest_ExpenseReportVM vm = new PettyCashRequest_ExpenseReportVM();
            try
            {
                var ExpenseReportData = _PettyCashRequest_ExpenseReportRepository.GetSingle(a => a.Id == Id && 
                                                                                                 a.Status==PettyCashRequestExpense_Status.Requested&&
                                                                                                 a.CompanyId_FK == CurrentCompanyId
                                                                                                 );
                if (ExpenseReportData == null)
                    return RedirectToAction("IndexManager");

                vm = new PettyCashRequest_ExpenseReportVM(ExpenseReportData);
            }
            catch 
            {
                return RedirectToAction("IndexManager");

            }

            ViewBag.Action = "Authorize";
            ViewBag.Title = string.Format("{0} {1} ({2})", Resource.Authorize, Resource.ExpenseReport, Resource.PettyCash.ToLower());
            ViewBag.PettyCash = _ComboBoxExtensions.GetPettyCash(CurrentCompanyId, true, null);
            ViewBag.ExpenseType = _ComboBoxExtensions.GetExpenseType(CurrentCompanyId, true);
            ViewBag.ActionMenuUrl = "/Finance/PettyCashExpenseReport/IndexManager";
            ViewBag.ActionMenuOperation = "Edit";
            return View("Create", vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Authorize(PettyCashRequest_ExpenseReportVM vm)
        {
            try
            {
                var CurrentExpenseReportData = _PettyCashRequest_ExpenseReportRepository.GetSingle(a => a.Id == vm.Id && 
                                                                                                 a.Status == PettyCashRequestExpense_Status.Requested &&
                                                                                                 a.CompanyId_FK==CurrentCompanyId
                                                                                                 );
                if (CurrentExpenseReportData == null)
                    return RedirectToAction("IndexManager");


                if (vm.Authorize == PettyCashRequestExpense_Status.Rejected && string.IsNullOrEmpty(vm.CommentsAuthorization))
                    ModelState.AddModelError("CommentsAuthorization", Resource.CustomerRequestError2);

                if (ModelState.IsValid)
                {
   

                    if (vm.Authorize == PettyCashRequestExpense_Status.Authorized)
                    {
                        decimal AmountRequest = CurrentExpenseReportData.PettyCashRequests.AmountRequest;
                        decimal TotalExpenseReports =vm.ReturnCash==true?vm.AmountToBeReturned.Value: CurrentExpenseReportData.PettyCashRequests.PettyCashRequest_ExpenseReport.Where(a => a.Status == PettyCashRequestExpense_Status.Authorized)
                                                                                                     .ToList()
                                                                                                     .Sum(b => b.TotalExpenseReport);


                        CurrentExpenseReportData.PettyCashRequests.RequestsStatus = ((CurrentExpenseReportData.TotalExpenseReport+ TotalExpenseReports) >= AmountRequest) ? PettyCashRequestsStatus.Checked : PettyCashRequestsStatus.PartialChecked;
                        _PettyCashRequestsRepository.Edit(CurrentExpenseReportData.PettyCashRequests);

                    }

                    CurrentExpenseReportData.Status = vm.Authorize.Value;

                    CurrentExpenseReportData.User_AuthorizerId_FK = CurrentUserId;
                    CurrentExpenseReportData.CommentsAuthorization = vm.CommentsAuthorization;
                    CurrentExpenseReportData.DateAuthorization = DateTime.Now;

                    _PettyCashRequest_ExpenseReportRepository.Edit(CurrentExpenseReportData);
                    _unitOfWork.Commit();
                    return RedirectToAction("IndexManager");

                }
            }
            catch (Exception e)
            {

                ModelState.AddModelError("", Resource.AnUnexpectedError);
            }

            ViewBag.Action = "Authorize";
            ViewBag.Title = string.Format("{0} {1} ({2})", Resource.Authorize, Resource.ExpenseReport, Resource.PettyCash.ToLower());
            ViewBag.PettyCash = _ComboBoxExtensions.GetPettyCash(CurrentCompanyId, true, null);
            ViewBag.ExpenseType = _ComboBoxExtensions.GetExpenseType(CurrentCompanyId, true);
            ViewBag.ActionMenuUrl = "/Finance/PettyCashExpenseReport/IndexManager";
            ViewBag.ActionMenuOperation = "Edit";
            return View("Create", vm);
        }
        
        public ActionResult DownloadVoucher(int RequestItem_ExpenseReportId )
        {
            try
            {
                var RER_Data = _PettyCashRequest_ExpenseReportItemsRepository.GetSingle(a => a.Id == RequestItem_ExpenseReportId && a.PettyCashRequest_ExpenseReport. CompanyId_FK==CurrentCompanyId);
                if (RER_Data == null)
                    return Content(Resource.NoDataFound);
              

                string pathString = Path.Combine(CurrentPathFiles, 
                                                 CurrentCompanyId.ToString(), 
                                                 "Finance",
                                                 "PettyCash", 
                                                 "Request", 
                                                 RER_Data.PettyCashRequest_ExpenseReport.PettyCashRequests.Folio.ToString(), 
                                                 "ExpenseReports", 
                                                 RER_Data.PettyCashRequest_ExpenseReport.Folio.ToString(), 
                                                 RER_Data.VoucherFile
                                                 );
                //string fullPath = Server.MapPath(pathString);

                if (!System.IO.File.Exists(pathString))
                    return Content(Resource.NoDataFound);

                byte[] fileBytes = System.IO.File.ReadAllBytes(pathString);

                return File(fileBytes, System.Net.Mime.MediaTypeNames.Application.Octet, RER_Data.VoucherFile);
            }
            catch
            {
                return Content(Resource.AnUnexpectedError);
            }
        }
        #region Ajax

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult GetPettyCashRequests(int PettyCashId)
        {
            try
            {
                List<SelectListItem> Lst_requests = new List<SelectListItem>();

                int? UserId = null;
                if (!User.IsInRole("Admin"))
                    UserId = CurrentUserId;

                var Prefix = _CompanyRepository.GetSingle(a => a.Id == CurrentCompanyId)?.CompanyStartFolio.PrefixPettyCashRequests;

                var PettyCashRequests = _PettyCashRequestsRepository.FindBy(a => a.PettyCashId_FK == PettyCashId &&
                                                           a.CompanyId_FK == CurrentCompanyId &&
                                                           (a.RequestsStatus == PettyCashRequestsStatus.Approved ||
                                                           a.RequestsStatus == PettyCashRequestsStatus.PartialChecked) &&
                                                           (UserId == null || a.Created_User == UserId)
                                                      ).ToList();
                
                bool Selected = PettyCashRequests.Count() == 1;

                foreach (var request in PettyCashRequests)
                    Lst_requests.Add(new SelectListItem()
                    {
                        Value = request.Id.ToString(),
                        Text = string.Format("{0}{1}-{2}", Prefix, request.Folio, request.RequestDescription),
                        Selected= Selected
                    });


                return Json(Lst_requests);
            }
            catch 
            {

                return Json(0);
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult GetPettyCashRequestTotal(int PettyCashRequestId)
        {
            try
            {
                var PettyCashRequest = _PettyCashRequestsRepository.GetSingle(a => a.Id == PettyCashRequestId && a.CompanyId_FK == CurrentCompanyId);

                if (PettyCashRequest == null)
                    return Json(0);
                decimal TotalExpenseReport=PettyCashRequest.PettyCashRequest_ExpenseReport.Where(a => a.Status == PettyCashRequestExpense_Status.Authorized)
                                                               .ToList().Sum(b => b.TotalExpenseReport);

                decimal RemainingToReport = PettyCashRequest.AmountRequest - TotalExpenseReport;
                RemainingToReport = RemainingToReport < 0 ? 0 : RemainingToReport;

                return Json(new { PettyCashRequest.AmountRequest, TotalExpenseReport, RemainingToReport });
            }
            catch (Exception)
            {

                return Json(0);
            }

        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult GetFoliosByRequest(int PettyCashRequestId)
        {
            try
            {
                var PettyCashRequest = _PettyCashRequestsRepository.GetSingle(a => a.Id == PettyCashRequestId && 
                                                                                   a.CompanyId_FK == CurrentCompanyId);

                if (PettyCashRequest == null)
                    return Json(0);

                var requestFolios = new List<PettyCashRequest_ExpenseReportFoliosVM>();
                decimal percentage =100/PettyCashRequest.PettyCashRequestsFolios.Count();

                PettyCashRequest.PettyCashRequestsFolios.ToList()
                                                        .ForEach(folio => requestFolios
                                                        .Add(new PettyCashRequest_ExpenseReportFoliosVM(folio,percentage)));
                PettyCashRequest_ExpenseReportVM requestsVM = new PettyCashRequest_ExpenseReportVM
                {
                    Lst_ExpenseReportFolios = requestFolios
                };
                
                //new PettyCashRequestsVM(PettyCashRequest);
                return PartialView("_pvTbodyFolios", requestsVM);
            }
            catch (Exception)
            {

                return Json(0);
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult CancelExpenseRequest(int ExpenseReportId)
        {
            try
            {
                var DataExpenseReport = _PettyCashRequest_ExpenseReportRepository.GetSingle(a => 
                                                                                            a.Id == ExpenseReportId && 
                                                                                            a.CompanyId_FK == CurrentCompanyId&&
                                                                                            a.Status==PettyCashRequestExpense_Status.Created || a.Status==PettyCashRequestExpense_Status.Requested
                                                                                            );

                if (DataExpenseReport == null)
                    return Json(0);

                DataExpenseReport.Status = PettyCashRequestExpense_Status.Cancelled;
                DataExpenseReport.Modified_Date = DateTime.Now;
                DataExpenseReport.Modified_User = CurrentUserId;
                _PettyCashRequest_ExpenseReportRepository.Edit(DataExpenseReport);
                _unitOfWork.Commit();

                return Json(1);
            }
            catch
            {
                return Json(0);
            }
        }
        #endregion

        #region Private 

        public IEnumerable<SelectListItem> GetStatus
        {
            get
            {
                yield return new SelectListItem { Text = Resource.Created, Value = "1" };
                yield return new SelectListItem { Text = Resource.Requested, Value = "2" };
                yield return new SelectListItem { Text = Resource.Rejected, Value = "3" };
                yield return new SelectListItem { Text = Resource.Authorized, Value = "4" };
                yield return new SelectListItem { Text = Resource.Cancelled, Value = "2" };
            }
        }


        #endregion
    }
}