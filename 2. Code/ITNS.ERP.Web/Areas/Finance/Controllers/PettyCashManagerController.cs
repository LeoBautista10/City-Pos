using ITNS.ERP.Controllers;
using ITNS.ERP.Data.Extensions;
using ITNS.ERP.Data.Extensions.Bank;
using ITNS.ERP.Data.Extensions.Finance;
using ITNS.ERP.Data.Infrastructure;
using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Localization;
using ITNS.ERP.Model;
using ITNS.ERP.Model.System.enums.Bank;
using ITNS.ERP.Model.System.enums.Finance;
using ITNS.ERP.Services;
using ITNS.ERP.Web.Helpers;
using ITNS.ERP.Web.Helpers.MappingEntitiesToVM;
using ITNS.ERP.Web.Helpers.MappingEntitiesToVM.Finance;
using ITNS.ERP.Web.ViewModels.Bank;
using ITNS.ERP.Web.ViewModels.Finance;
using ITNS.ERP.Web.ViewModels.Finance.PettyCashRequests;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Transactions;
using System.Web;
using System.Web.Mvc;

namespace ITNS.ERP.Web.Areas.Finance.Controllers
{
    public class PettyCashManagerController : BaseController
    {
        #region Properties
        private readonly IEntityBaseRepository<PettyCashRequests> _PettyCashRequestsRepository;
        private readonly IEntityBaseRepository<Model.Bank> _BankRepository;
        private readonly IEntityBaseRepository<PettyCash_MgrExpenseReport> _PettyCash_MgrExpenseReportRepository;
        private readonly IEntityBaseRepository<CompanyStartFolio> _CompanyStartFolioRepository;
        private readonly IComboBox _ComboBoxExtensions;

        #endregion
        #region Constructor
        public PettyCashManagerController(
             IEntityBaseRepository<PettyCashRequests> PettyCashRequestsRepository
            ,IEntityBaseRepository<Model.Bank> BankRepository
            , IEntityBaseRepository<PettyCash_MgrExpenseReport> PettyCash_MgrExpenseReportRepository
            , IEntityBaseRepository<CompanyStartFolio> CompanyStartFolioRepository
            , IComboBox ComboBoxExtensions
            , IUnitOfWork unitOfWork) : base(unitOfWork)
        {
            _PettyCashRequestsRepository = PettyCashRequestsRepository;
            _BankRepository = BankRepository;
            _ComboBoxExtensions = ComboBoxExtensions;
            _PettyCash_MgrExpenseReportRepository = PettyCash_MgrExpenseReportRepository;
            _CompanyStartFolioRepository = CompanyStartFolioRepository;
        }
        #endregion
        // GET: Finance/PettyCashManager
        public ActionResult Index()
        {
            DateTime DateStart = DateTime.Now.AddMonths(-1);
            DateTime DateEnd = DateTime.Now;
            ICollection<PettyCash_MgrExpenseReportVM> lst = new List<PettyCash_MgrExpenseReportVM>();
            bool Admin = User.IsInRole("Admin") || User.IsInRole("PettyCash_Admin");
            int? UserId = null;
            PettyCashRequestExpense_Status? Status = null;
            if (!Admin)
                UserId = CurrentUserId;
            else
                Status = PettyCashRequestExpense_Status.Requested;

            
            try
            {
                _PettyCash_MgrExpenseReportRepository.GetMgrExpenseReport(DateStart, DateEnd, CurrentCompanyId,null,  null, Status, UserId)
                                                     .ForEach(ereport => lst
                                                     .Add(new PettyCash_MgrExpenseReportVM(ereport)));

            }
            catch (Exception)
            {

                
            }
            ViewBag.DateStart = DateStart;
            ViewBag.DateEnd = DateEnd;
            ViewBag.PettyCashs = _ComboBoxExtensions.GetPettyCash(CurrentCompanyId, true, UserId);
            ViewBag.IsAdmin = Admin;
            ViewBag.Status = GetStatus;
            ViewBag.ActionMenuUrl = "/Finance/PettyCashManager";
            ViewBag.ActionMenuOperation = "Detail";



            return View(lst);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Index(DateTime DateStart, DateTime DateEnd, int? PettyCashId, int? Folio, PettyCashRequestExpense_Status? Status)
        {
             
            ICollection<PettyCash_MgrExpenseReportVM> lst = new List<PettyCash_MgrExpenseReportVM>();
            bool Admin = User.IsInRole("Admin") || User.IsInRole("PettyCash_Admin");
            int? UserId = null;
            if (!Admin)
                UserId = CurrentUserId;

            try
            {
                _PettyCash_MgrExpenseReportRepository.GetMgrExpenseReport(DateStart, DateEnd, CurrentCompanyId, PettyCashId, Folio, Status, UserId)
                                                     .ForEach(ereport => lst
                                                     .Add(new PettyCash_MgrExpenseReportVM(ereport)));

            }
            catch (Exception)
            {


            }
            ViewBag.DateStart = DateStart;
            ViewBag.DateEnd = DateEnd;
            ViewBag.PettyCashs = _ComboBoxExtensions.GetPettyCash(CurrentCompanyId, true, UserId);
            ViewBag.IsAdmin = Admin;
            ViewBag.Status = GetStatus;
            ViewBag.ActionMenuUrl = "/Finance/PettyCashManager";
            ViewBag.ActionMenuOperation = "Detail";



            return View(lst);
        }

        public ActionResult Create()
        {
            PettyCash_MgrExpenseReportVM vm = new PettyCash_MgrExpenseReportVM();
            ViewBag.Action = "Create";

            int? UserId = null;
            if (!User.IsInRole("Admin"))
                UserId = CurrentUserId;

            ViewBag.PettyCashs = _ComboBoxExtensions.GetPettyCash(CurrentCompanyId, true, UserId);
            ViewBag.Title = string.Format("{0} {1}", Resource.New, Resource.ExpenseVerification.ToLower());
            ViewBag.ActionMenuUrl = "/Finance/PettyCashManager";
            ViewBag.ActionMenuOperation = "Write";

            return View("CheckExpenses",vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(PettyCash_MgrExpenseReportVM vm)
        {
            try
            {
         

                if (vm.Items != null && !vm.Items.Any(a => a.Report == true))
                    ModelState.AddModelError("", Resource.CheckAtLeastOneExpense);


                if (ModelState.IsValid)
                {
                   int Folio= _PettyCash_MgrExpenseReportRepository.NextFolio(_CompanyStartFolioRepository, CurrentCompanyId);
                    vm.Folio = Folio;

                    PettyCash_MgrExpenseReport NewReport = new PettyCash_MgrExpenseReport();
                    NewReport.NewOrUpdate(vm, CurrentUserId, CurrentCompanyId, true);
                    _PettyCash_MgrExpenseReportRepository.Add(NewReport);

                   var LstRequestIds = NewReport.PettyCashRequest_MgrExpenseReportItems.Select(a => a.PettyCashRequestId_FK).ToList();
                   var Requests= _PettyCashRequestsRepository.FindBy(a => LstRequestIds.Contains(a.Id)).ToList();
                    
                    foreach(var request in Requests)
                    {
                        request.ManagerExpenseCheck = true;
                        _PettyCashRequestsRepository.Edit(request);
                    }

                    _unitOfWork.Commit();

                    return RedirectToAction("Index");
                }
            }
            catch (Exception e)
            {

                ModelState.AddModelError("", Resource.AnUnexpectedError);
            }

            int? UserId = null;
            if (!User.IsInRole("Admin"))
                UserId = CurrentUserId;

            ViewBag.Action = "Create";
            ViewBag.PettyCashs = _ComboBoxExtensions.GetPettyCash(CurrentCompanyId, true, UserId);
            ViewBag.Title = string.Format("{0} {1}", Resource.New, Resource.ExpenseVerification.ToLower());
            ViewBag.ActionMenuUrl = "/Finance/PettyCashManager";
            ViewBag.ActionMenuOperation = "Write";

            return View("CheckExpenses", vm);
        }

        public ActionResult Detail(int Id)
        {
            PettyCash_MgrExpenseReportVM vm = new PettyCash_MgrExpenseReportVM();


            int? UserId = null;
            if (!User.IsInRole("Admin"))
                UserId = CurrentUserId;
            try
            {
                var Data = _PettyCash_MgrExpenseReportRepository.GetSingle(a => a.Id == Id &&
                                                                                a.CompanyId_FK == CurrentCompanyId 
                                                                                //(UserId == null || a.Created_User == UserId)
                                                                                );

                if (Data == null)
                    return RedirectToAction("Index");

                vm = new PettyCash_MgrExpenseReportVM(Data);
            }
            catch (Exception)
            {

                throw;
            }

            ViewBag.Action = "Edit";
            ViewBag.PettyCashs = _ComboBoxExtensions.GetPettyCash(CurrentCompanyId, true, null);
            ViewBag.Title = string.Format("{0} {1}", Resource.New, Resource.ExpenseVerification.ToLower());
            ViewBag.ActionMenuUrl = "/Finance/PettyCashManager";
            ViewBag.ActionMenuOperation = "Detail";

            return View("CheckExpenses", vm);
        }

        public ActionResult Authorize(int Id)
        {
            PettyCash_MgrExpenseReportVM vm = new PettyCash_MgrExpenseReportVM();


            try
            {

                bool Admin = User.IsInRole("Admin") || User.IsInRole("PettyCash_Admin");
                                                                                     
                if (!Admin)
                    return RedirectToAction("Index");

                var Data = _PettyCash_MgrExpenseReportRepository.GetSingle(a => a.Id == Id &&
                                                                                a.CompanyId_FK == CurrentCompanyId&&
                                                                                a.Status == PettyCashRequestExpense_Status.Requested
                                                                                //(UserId == null || a.Created_User == UserId)
                                                                                );
                if (Data == null )
                    return RedirectToAction("Index");

                vm = new PettyCash_MgrExpenseReportVM(Data);
            }
            catch (Exception)
            {

            }

            ViewBag.Action = "Authorize";
            ViewBag.PettyCashs = _ComboBoxExtensions.GetPettyCash(CurrentCompanyId, true, null);
            ViewBag.Title = string.Format("{0} {1}", Resource.Authorize, Resource.ExpenseVerification.ToLower());
            ViewBag.ActionMenuUrl = "/Finance/PettyCashManager";
            ViewBag.ActionMenuOperation = "Edit";

            return View("CheckExpenses", vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Authorize(PettyCash_MgrExpenseReportVM vm)
        {
            try
            {
                bool Admin = User.IsInRole("Admin") || User.IsInRole("PettyCash_Admin");
                                                                                     
                if (!Admin)
                    return RedirectToAction("Index");


                if (ModelState.IsValid && vm.Authorize == null)
                    ModelState.AddModelError("Authorize", Resource.Required);

                var Data = _PettyCash_MgrExpenseReportRepository.GetSingle(a => a.Id == vm.Id &&
                                                                            a.CompanyId_FK == CurrentCompanyId &&
                                                                            a.Status==PettyCashRequestExpense_Status.Requested
                                                                            //(UserId == null || a.Created_User == UserId)
                                                                            );
                if (Data == null)
                    return RedirectToAction("Index");

                if (ModelState.IsValid)
                {
                    Data.Status = vm.Authorize.Value;
                    Data.CommentsAuthorization = vm.CommentsAuthorization;
                    Data.DateAuthorization = DateTime.Now;
                    Data.UserAuthorizationId_Fk = CurrentUserId;
                    _PettyCash_MgrExpenseReportRepository.Edit(Data);

                    _unitOfWork.Commit();
                    return RedirectToAction("Index");
                }
                    
                
            }
            catch (Exception)
            {

                ModelState.AddModelError("", Resource.AnUnexpectedError);
            }


            ViewBag.Action = "Authorize";
            ViewBag.PettyCashs = _ComboBoxExtensions.GetPettyCash(CurrentCompanyId, true, null);
            ViewBag.Title = string.Format("{0} {1}", Resource.Authorize, Resource.ExpenseVerification.ToLower());
            ViewBag.ActionMenuUrl = "/Finance/PettyCashManager";
            ViewBag.ActionMenuOperation = "Edit";

            return View("CheckExpenses", vm);
        }
    
        #region Ajax
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult GetTransactionByPettyCashId(int PettyCashId)
        {
            try
            {
                int? userId = null;
                if (User.IsInRole("Admin"))
                    userId = CurrentUserId;

                var listStatus = new List<PettyCashRequestsStatus>
                {
                    PettyCashRequestsStatus.Approved,
                    PettyCashRequestsStatus.PartialChecked,
                    PettyCashRequestsStatus.Checked
                };

                List<PettyCash_MgrExpenseReportItemVM> items = new List<PettyCash_MgrExpenseReportItemVM>();
            
                _PettyCashRequestsRepository.FindBy(a => listStatus.Contains(a.RequestsStatus) &&
                                                        a.PettyCashId_FK == PettyCashId &&
                                                        (userId == null || a.UserAuthorizationId_FK == userId) &&
                                                        a.ManagerExpenseCheck != true)
                                             .ToList()
                                             .ForEach(request => items
                                             .Add(new PettyCash_MgrExpenseReportItemVM(request)));
                //return Json(items);
                PettyCash_MgrExpenseReportVM vm = new PettyCash_MgrExpenseReportVM
                {
                    Items = items
                };
                return PartialView("pvTbodyManagerCheckExpenses", vm);
            }
            catch (Exception e)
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
                yield return new SelectListItem { Text = Resource.Cancelled, Value = "5" };
            }
        }
        #endregion
    }
}