using ITNS.ERP.Controllers;
using ITNS.ERP.Data.Extensions.Bank;
using ITNS.ERP.Data.Extensions.Finance;
using ITNS.ERP.Data.Infrastructure;
using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Localization;
using ITNS.ERP.Model;
using ITNS.ERP.Model.System.enums.Finance;
using ITNS.ERP.Services;
using ITNS.ERP.Web.Helpers;
using ITNS.ERP.Web.Helpers.MappingEntitiesToVM;
using ITNS.ERP.Web.Helpers.MappingEntitiesToVM.Finance;
using ITNS.ERP.Web.ViewModels.Bank;
using ITNS.ERP.Web.ViewModels.Finance;
using ITNS.ERP.Web.ViewModels.Sync;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Transactions;
using System.Web;
using System.Web.Mvc;

namespace ITNS.ERP.Web.Areas.Finance.Controllers
{
    public class PettyCashRequestsController : BaseController
    {
        #region Properties
        private readonly IEntityBaseRepository<TypeTransaction> _TypeTransactionRepository;
        private readonly IEntityBaseRepository<BankTransaction> _BankTransactionRepository;
        private readonly IEntityBaseRepository<Model.Bank> _BankRepository;
        private readonly IEntityBaseRepository<Company> _CompanyRepository;
        private readonly IEntityBaseRepository<CompanyStartFolio> _CompanyStartFolioRepository;
        private readonly IEntityBaseRepository<Folios> _FoliosRepository;
        private readonly IEntityBaseRepository<AssignedTechnicians> _AssignedTechniciansrepository;
        private readonly IEntityBaseRepository<PettyCashRequests> _PettyCashRequestsRepository;
        private readonly IEntityBaseRepository<Model.PettyCashRequestsFolios> _PettyCashRequestsFoliosRepository;
        private readonly IEntityBaseRepository<Account> _AccountRepository;
        private readonly IEntityBaseRepository<SyncPOL> _SyncPOLRepository;
        private readonly PolicyService _IPolicyService;
        private readonly IComboBox _ComboBoxExtensions;
        #endregion

        #region Constructor
        public PettyCashRequestsController(
         IEntityBaseRepository<Model.Bank> BankRepository
        , IEntityBaseRepository<TypeTransaction> TypeTransactionRepository
        , IEntityBaseRepository<BankTransaction> BankTransactionRepository
        , IEntityBaseRepository<Company> CompanyRepository
        , IEntityBaseRepository<CompanyStartFolio> CompanyStartFolioRepository
        , IEntityBaseRepository<Folios> FoliosRepository
        , IEntityBaseRepository<AssignedTechnicians> AssignedTechniciansrepository
        , IEntityBaseRepository<PettyCashRequests> PettyCashRequestsRepository
        , IEntityBaseRepository<Model.PettyCashRequestsFolios> PettyCashRequestsFoliosRepository
        , IEntityBaseRepository<SyncPOL> SyncPOLRepository
        , IEntityBaseRepository<Account> AccountRepository
        , PolicyService IPolicyService
        , IComboBox ComboBoxExtensions
        , IUnitOfWork unitOfWork) : base(unitOfWork)
        {
            _BankRepository = BankRepository;
            _TypeTransactionRepository = TypeTransactionRepository;
            _BankTransactionRepository = BankTransactionRepository;
            _CompanyRepository = CompanyRepository;
            _CompanyStartFolioRepository = CompanyStartFolioRepository;
            _FoliosRepository = FoliosRepository;
            _AssignedTechniciansrepository = AssignedTechniciansrepository;
            _PettyCashRequestsRepository = PettyCashRequestsRepository;
            _PettyCashRequestsFoliosRepository= PettyCashRequestsFoliosRepository; 
            _ComboBoxExtensions = ComboBoxExtensions;
            _AccountRepository = AccountRepository;
            _SyncPOLRepository = SyncPOLRepository;
            _IPolicyService = IPolicyService;
        }

        #endregion
        // GET: Finance/PettyCashRequests
        #region Actions
        public ActionResult Index()
        {
            ICollection<PettyCashRequestsVM> Lst_PettyCashRequests = new List<PettyCashRequestsVM>();
            DateTime DateStart = DateTime.Now.AddMonths(-1);
            DateTime DateEnd = DateTime.Now;
            bool Admin = User.IsInRole("Admin") || User.IsInRole("PettyCash_Manager");
            try
            {
                
                int? UserId = null, UserManagerId=null;
                
                if (!Admin)
                    UserId = CurrentUserId;

                PettyCashRequestsStatus? Status = null;
                if (User.IsInRole("PettyCash_Manager"))
                {
                    UserManagerId = CurrentUserId;
                    Status= PettyCashRequestsStatus.Requested;
                }

                _PettyCashRequestsRepository.GetPettyCashRequests(DateStart, DateEnd, CurrentCompanyId, null, null,Status, UserManagerId, UserId)
                                            .ForEach(PCR => Lst_PettyCashRequests
                                            .Add(new PettyCashRequestsVM(PCR)));
            }
            catch(Exception e)
            {

                
            }
            ViewBag.DateStart = DateStart;
            ViewBag.DateEnd = DateEnd;
            ViewBag.PettyCashs = _ComboBoxExtensions.GetPettyCash(CurrentCompanyId, true, null);
            ViewBag.IsthisUserManager = Admin;
            ViewBag.Status = GetStatusRequest;
            ViewBag.ActionMenuUrl = "/Finance/PettyCashRequests";
            ViewBag.ActionMenuOperation = "Detail";

            return View(Lst_PettyCashRequests);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Index(DateTime DateStart, DateTime DateEnd, int? PettyCashId, int? Folio, PettyCashRequestsStatus? Status)
        {
            ICollection<PettyCashRequestsVM> Lst_PettyCashRequests = new List<PettyCashRequestsVM>();

            bool Admin = User.IsInRole("Admin") || User.IsInRole("PettyCash_Manager");
            try
            {

                
                int? UserId = null, UserManagerId = null;

                if (!Admin)
                    UserId = CurrentUserId;

                if (User.IsInRole("PettyCash_Manager"))
                    UserManagerId = CurrentUserId;
                    
                

                _PettyCashRequestsRepository.GetPettyCashRequests(DateStart, DateEnd, CurrentCompanyId, PettyCashId,Folio, Status,UserManagerId, UserId)
                                            .ForEach(PCR => Lst_PettyCashRequests
                                            .Add(new PettyCashRequestsVM(PCR)));
            }
            catch
            {


            }
            ViewBag.DateStart = DateStart;
            ViewBag.DateEnd = DateEnd;
            ViewBag.PettyCashs = _ComboBoxExtensions.GetPettyCash(CurrentCompanyId, true, null);
            ViewBag.IsthisUserManager = Admin;

            ViewBag.Status = GetStatusRequest;
            ViewBag.ActionMenuUrl = "/Finance/PettyCashRequests";
            ViewBag.ActionMenuOperation = "Detail";
            return View(Lst_PettyCashRequests);
        }

        public ActionResult Create()
        {

            ViewBag.PettyCash = _ComboBoxExtensions.GetPettyCash(CurrentCompanyId, true, null);
            ViewBag.Folios = GetFoliosByCurrentUser();
            ViewBag.Action = "Create";
            ViewBag.Title =string.Format("{0} {1}",Resource.New2, Resource.Request2.ToLower());
            ViewBag.ActionMenuUrl = "/Finance/PettyCashRequests";
            ViewBag.ActionMenuOperation = "Write";

            PettyCashRequestsVM vm = new PettyCashRequestsVM
            {
                FoliosRequired = !_CompanyRepository.GetSingle(a => a.Id == CurrentCompanyId).CompanySystemAlteration.Branch
            };

            return View(vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(PettyCashRequestsVM vm)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    PettyCashRequests NewRequest = new PettyCashRequests();
                   vm.Folio=_PettyCashRequestsRepository.NextFolio(_CompanyStartFolioRepository, CurrentCompanyId);
                    NewRequest.NewOrUpdate(vm, CurrentUserId, CurrentCompanyId, true);
                    _PettyCashRequestsRepository.Add(NewRequest);
                    _unitOfWork.Commit();

                    return RedirectToAction("Index");
                }
            }
            catch 
            {

                ModelState.AddModelError("", Resource.AnUnexpectedError);
            }
            ViewBag.PettyCash = _ComboBoxExtensions.GetPettyCash(CurrentCompanyId, true,null);
            ViewBag.Folios = GetFoliosByCurrentUser();
            ViewBag.Action = "Create";
            ViewBag.Title = string.Format("{0} {1}", Resource.New2, Resource.Request2.ToLower());
            ViewBag.ActionMenuUrl = "/Finance/PettyCashRequests";
            ViewBag.ActionMenuOperation = "Write";

            return View(vm);
        }

        public ActionResult Edit(int Id)
        {
            PettyCashRequestsVM _RequestsVM = new PettyCashRequestsVM();
            try
            {
                int? UserId = null;
                if (!User.IsInRole("Admin"))
                    UserId = CurrentUserId;

                var RequestData = _PettyCashRequestsRepository.GetSingle(a => a.Id == Id && a.CompanyId_FK == CurrentCompanyId &&(UserId==null|| a.Created_User==UserId));

                if (RequestData == null)
                    return RedirectToAction("Index");

                _RequestsVM = new PettyCashRequestsVM(RequestData);
            }
            catch
            {
            }
            ViewBag.PettyCash = _ComboBoxExtensions.GetPettyCash(CurrentCompanyId, true, null);
            ViewBag.Folios = GetFoliosByCurrentUser();
            ViewBag.Action = "Edit";
            ViewBag.Title = string.Format("{0} {1}: {2}", Resource.Edit, Resource.Request2.ToLower(),_RequestsVM.PrefixFolio);
            ViewBag.ActionMenuUrl = "/Finance/PettyCashRequests";
            ViewBag.ActionMenuOperation = "Edit";
            return View("Create",_RequestsVM);

        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(PettyCashRequestsVM RequestsVM)
        {
        

            
            try
            {
                int? UserId = null;
                if (!User.IsInRole("Admin"))
                    UserId = CurrentUserId;

                var RequestData = _PettyCashRequestsRepository.GetSingle(a => a.Id == RequestsVM.Id && 
                                                                              a.CompanyId_FK == CurrentCompanyId && 
                                                                              (UserId == null || a.Created_User == UserId));

                if (RequestData == null)
                    return RedirectToAction("Index");

                if (ModelState.IsValid)
                {
                    _PettyCashRequestsFoliosRepository.DeleteWhere(a => a.PettyCashRequestId_FK == RequestsVM.Id);

                    RequestData.NewOrUpdate(RequestsVM, CurrentUserId, CurrentCompanyId, false);
                    _PettyCashRequestsRepository.Edit(RequestData);
                    _unitOfWork.Commit();
                    return RedirectToAction("Index");
                }
            }
            catch
            {
                ModelState.AddModelError("", Resource.AnUnexpectedError);
            }
            ViewBag.PettyCash = _ComboBoxExtensions.GetPettyCash(CurrentCompanyId, true, null);
            ViewBag.Folios = GetFoliosByCurrentUser();
            ViewBag.Action = "Edit";
            ViewBag.Title = string.Format("{0} {1}: {2}", Resource.Edit, Resource.Request2.ToLower(), RequestsVM.PrefixFolio);
            ViewBag.ActionMenuUrl = "/Finance/PettyCashRequests";
            ViewBag.ActionMenuOperation = "Edit";

            return View("Create", RequestsVM);
        }
        public ActionResult Detail(int Id)
        {
             PettyCashRequestsVM  vm= new PettyCashRequestsVM();
            var RequestData=_PettyCashRequestsRepository.GetSingle(a => a.Id == Id && a.CompanyId_FK == CurrentCompanyId);

            vm = new PettyCashRequestsVM(RequestData);

            ViewBag.PettyCash = _ComboBoxExtensions.GetPettyCash(CurrentCompanyId, true, null);
            ViewBag.Folios = GetFoliosByCurrentUser();
            ViewBag.Action = "Detail";
            ViewBag.Title = string.Format("{0} {1}:{2}", Resource.Detail, Resource.Request2.ToLower(),vm.PrefixFolio);
            ViewBag.ActionMenuUrl = "/Finance/PettyCashRequests";
            ViewBag.ActionMenuOperation = "Detail";
            return View("Create",vm);
        }

        /// <summary>
        /// Authorization no esta implementada aun
        /// </summary>
        /// <param name="Id"></param>
        /// <returns></returns>
        public ActionResult Authorize(int Id)
        {
            PettyCashRequestsVM vm = new PettyCashRequestsVM();

            int? UserId = null;
            if (!User.IsInRole("Admin"))
                UserId = CurrentUserId;

            var RequestData = _PettyCashRequestsRepository.GetSingle(a => a.Id == Id &&
                                                                          a.CompanyId_FK == CurrentCompanyId &&
                                                                          a.RequestsStatus == PettyCashRequestsStatus.Requested &&
                                                                          (UserId == null || a.PettyCash.PettyCash.PettyCashManagerId_FK == UserId)
                                                                          );

            vm = new PettyCashRequestsVM(RequestData);

            ViewBag.PettyCash = _ComboBoxExtensions.GetPettyCash(CurrentCompanyId, true, CurrentUserId);
            ViewBag.Folios = GetFoliosByCurrentUser();
            ViewBag.Action = "Authorize";
            ViewBag.Title = string.Format("{0} {1}:{2}", Resource.Authorization, Resource.Request2.ToLower(), vm.PrefixFolio);
            ViewBag.ActionMenuUrl = "/Finance/PettyCashRequests";
            ViewBag.ActionMenuOperation = "Edit";
            return View("Create", vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Authorize(PettyCashRequestsVM RequestVM)
        {
            try
            {

                bool Admin = User.IsInRole("Admin");
                int? UserId = null;
                if (!Admin)
                    UserId = CurrentUserId;

                var _Request = _PettyCashRequestsRepository.GetSingle(a => a.Id == RequestVM.Id && 
                                                                              a.CompanyId_FK==CurrentCompanyId&&
                                                                              a.RequestsStatus == PettyCashRequestsStatus.Requested&&
                                                                              (UserId==null || a.PettyCash.PettyCash.PettyCashManagerId_FK == UserId)
                                                                              );

                if (_Request == null)
                    return RedirectToAction("Index");

                if (RequestVM.Authorization == null)
                    ModelState.AddModelError("Authorization", Resource.Required);

                Model.Bank Bank = new Model.Bank();


                if (ModelState.IsValid)
                {
                    

                    if (RequestVM.Authorization == PettyCashRequestsStatus.Approved)
                    {
                        Bank = _BankRepository.GetSingle(a => a.Id == RequestVM.PettyCashId &&
                                                               a.Cat_CompanyId_FK == CurrentCompanyId &&
                                                               a.Is_PettyCash
                                                               );

                        if (Bank.Balance < RequestVM.AmountRequest.Value)
                            ModelState.AddModelError("", Resource.ThePettyCashDoesNotHaveEnoughBalanceToCarryOutThOperation);
                        
                    }
                }


                if (ModelState.IsValid)
                {
                    using (TransactionScope scope = new TransactionScope(TransactionScopeOption.RequiresNew, new TimeSpan(0, 5, 0)))
                    {
                        Account ChargeAccountId = new Account(), SubscriptionAccountId = new Account();


                        string pathString = Path.Combine(CurrentPathFiles, CurrentCompanyId.ToString(),"Finance", "PettyCash", "RequestsAuthorization", _Request.Folio.ToString());
                        if (!Directory.Exists(pathString))
                            Directory.CreateDirectory(pathString);


                        _Request.PettyCashRequestAuthorization(RequestVM, CurrentUserId, pathString);
                        _PettyCashRequestsRepository.Edit(_Request);
                        var TTransaction = _TypeTransactionRepository.GetSingle(s => s.Id == 2);//2=retiro

                        #region Operaciones en bancos

                        if (RequestVM.Authorization == PettyCashRequestsStatus.Approved)//descuento a caja chica
                        {

                            BankTransactionVM vm = new BankTransactionVM
                            {
                                Concept = string.Format("{0} {1}", Resource.BankDeposit, _Request.Folio.ToString()),
                                BankReferent = string.Format("{0} {1}", Resource.BankDeposit, _Request.Folio.ToString()),
                                BankId = RequestVM.PettyCashId,
                                TypeTransactionId = TTransaction.Id,
                                DateBank = DateTime.Now,
                            };

                            BankTransaction NewBT = new BankTransaction
                            {
                                Folio = _BankTransactionRepository.BankTransactionNextFolio(_CompanyStartFolioRepository, CurrentCompanyId)
                            };

                            ChargeAccountId = _AccountRepository.GetSingle(s => s.Id == Bank.Cat_AccountId_FK);
                            Bank.Balance -= RequestVM.AmountRequest.Value;
                            vm.Withdraw = RequestVM.AmountRequest.Value;
                            vm.Deposit = 0;

                            NewBT.UpdateBankTransaction(vm, CurrentUserId, true);
                            NewBT.Balance = Bank.Balance;
                            NewBT.ExchangeRate = vm.ExchangeRate;
                            Bank.BankTransaction.Add(NewBT);

                     
                                #region Póliza
                                /*
                                 *  Póliza Contable
                                 *  
                                 *  Parámetros enviados a la función:
                                 *  
                                 *      Id Compañía
                                 *      Cuenta contable Cargo
                                 *      Cuenta contable Abono
                                 *      Importe total de la póliza en moneda nacional
                                 *      Concepto de la póliza
                                 *      Tipo de póliza: AccountingPolicyType Diario | Egresos | Ingresos | Estadísticas | Orden
                                 *      
                                 */
                                string ChargeAccount = _IPolicyService._Helpers.GetAccountString(ChargeAccountId.Id); // pendiente definir cuenta contable

                                Policy Policy = new Policy
                                {
                                    Account = ChargeAccount,
                                    Concept = vm.Concept + " | Folio transacción: " + NewBT.Folio,
                                    PolicyType = 2//2==retiro,  //NewBT.TypeTransaction.Deposit ? 1 : 2
                                };
                                if (TTransaction.Code == "PLA")
                                    Policy.Sys_PolicyProcessTypeId_FK = 610;
                                else
                                    Policy.Sys_PolicyProcessTypeId_FK = 250;
                                Policy.OriginalDate = NewBT.Date_Bank;



                                int newId = _IPolicyService._Helpers.CreatePolicyWhitTemplate(CurrentCompanyId, Policy, NewBT.Id);
                                #endregion
                            

                        }
                        #endregion

                        scope.Complete();

                        return RedirectToAction("Index");
                    }
                
                }


            }
            catch (Exception)
            {

                ModelState.AddModelError("", Resource.AnUnexpectedError);
            }

            ViewBag.PettyCash = _ComboBoxExtensions.GetPettyCash(CurrentCompanyId, true, CurrentUserId);
            ViewBag.Folios = GetFoliosByCurrentUser();
            ViewBag.Action = "Authorize";
            ViewBag.Title = string.Format("{0} {1}:{2}", Resource.Authorization, Resource.Request2.ToLower(), RequestVM.PrefixFolio);
            RequestVM.Voucher = "";
            ViewBag.ActionMenuUrl = "/Finance/PettyCashRequests";
            ViewBag.ActionMenuOperation = "Edit";

            return View("Create", RequestVM);
        }


     
        #endregion

        #region Ajax
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult GetFolioDataById(int FolioId)
        {
            try
            {
                
                int? UserId = null;
                if (!User.IsInRole("Admin") && !User.IsInRole("PettyCashAdmin"))
                    UserId = CurrentUserId;

                var DataFolio = _FoliosRepository.GetSingle(a => a.Id == FolioId && 
                                                                 a.CompanyId_FK == CurrentCompanyId &&
                                                                 (a.EstatusId_Fk == 2 || a.EstatusId_Fk == 3 || a.EstatusId_Fk==4) &&
                                                                 a.ResponsibleDepartment!=Model.System.enums.ResponsibleDepartment.Alcoholimetros &&
                                                                 (UserId==null|| a.AssignedTechnicians.Any(b => b.Technical.UserId_Fk == CurrentUserId))
                                                                 );

                if (DataFolio == null)
                    return Json(0);

                var City = DataFolio.Contract_Series?.Warehouse_LotItem.Warehouse_Lot.WarehouseItem.Warehouse.City;
                var DataToReturn = new {
                    Folio = string.Format("{0}{1}", DataFolio.Company.CompanyStartFolio.PrefixHelpDesk, DataFolio.Folio),
                    DataFolio.Comment,
                    Address=City==null?"": string.Format("{0} {1}. {2}.", City.Name, City.State.Abbreviated, City.State.Country.Code)
                };
                return Json(DataToReturn);
            }
            catch 
            {

                return Json(0);
            }
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult CancelRequest(int RequestId)
        {
            try
            {
                int? UserId = null;
                if (!User.IsInRole("Admin"))
                    UserId = CurrentUserId;

                var RequestData = _PettyCashRequestsRepository.GetSingle(a => a.Id == RequestId &&
                                                                              a.RequestsStatus==PettyCashRequestsStatus.Created&&
                                                                              a.RequestsStatus==PettyCashRequestsStatus.Requested &&
                                                                              a.CompanyId_FK == CurrentCompanyId &&
                                                                              (UserId == null || a.Created_User == UserId)
                                                                              );
                
                if (RequestData == null)
                    return Json(0);

                RequestData.RequestsStatus = PettyCashRequestsStatus.Canceled;
                RequestData.Modified_Date = DateTime.Now;
                RequestData.Modified_User = CurrentUserId;

                _PettyCashRequestsRepository.Edit(RequestData);
                _unitOfWork.Commit();

                return Json(1);
            }
            catch
            {
                return Json(0);
            }
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult AwaitingSearch(DateTime DateStart, DateTime DateEnd, int? PettyCashId, int? UserRequestId)
        {
            AwaitingRequestsVM AwaitingVM = new AwaitingRequestsVM();
            try
            {
                bool Admin = User.IsInRole("Admin") || User.IsInRole("PettyCashAdmin");
                int? UserId = null;
                if (!Admin)
                    UserId = CurrentUserId;
                List<AwaitingRequestsItemsVM> lst_Requests = new List<AwaitingRequestsItemsVM>();
                var RequestAwaiting = _PettyCashRequestsRepository.GetPettyCashRequests(DateStart, DateEnd, CurrentCompanyId, PettyCashId, null, PettyCashRequestsStatus.Requested, UserId, UserRequestId);
                foreach(var item in RequestAwaiting)
                {
                    var awaiting = new AwaitingRequestsItemsVM(item)
                    {
                        Status = PettyCashRequestsStatus.NoAction
                    };
                    lst_Requests.Add(awaiting);

                }
        

                AwaitingVM.Lst_Items = lst_Requests;
            }
            catch (Exception)
            {

                return Json(0);
            }

            return PartialView("_pvTbodyAwaiting", AwaitingVM);
        }
        #endregion

        #region Private

        public IEnumerable<SelectListItem> GetStatusRequest
        {

            get
            {
                yield return new SelectListItem { Text = Resource.Created, Value = "1" };
                yield return new SelectListItem { Text = Resource.Requested, Value = "2" };
                yield return new SelectListItem { Text = Resource.Approved, Value = "3" };
                yield return new SelectListItem { Text = Resource.Rejected, Value = "4" };
                yield return new SelectListItem { Text = Resource.PartialCheck, Value = "5" };
                yield return new SelectListItem { Text = Resource.CompleteCheck, Value = "6" };
                yield return new SelectListItem { Text = Resource.Cancelled, Value = "7" };
            }
        }
        public IEnumerable<SelectListItem> GetFoliosByCurrentUser()
        {
            bool IsUserAdmin = User.IsInRole("Admin");
            var FoliosData = _FoliosRepository.FindBy(a => a.CompanyId_FK == CurrentCompanyId &&
                                                           a.ResponsibleDepartment!=Model.System.enums.ResponsibleDepartment.Alcoholimetros&&
                                                          (a.EstatusId_Fk == 2 || a.EstatusId_Fk == 3 || a.EstatusId_Fk==4) &&
                                                          (IsUserAdmin == true|| a.AssignedTechnicians.Any(b => b.Technical.UserId_Fk == CurrentUserId))
                                                     ).ToList();

            

            foreach (var folio in FoliosData)
                yield return new SelectListItem { Text =string.Format("{0}{1}",folio.Company.CompanyStartFolio.PrefixHelpDesk, folio.Folio), Value = folio.Id.ToString() };


        }

        public IEnumerable<SelectListItem> GetUserFromRequests(List<AwaitingRequestsItemsVM> requests)
        {
            foreach (var item in requests.GroupBy(a=>new { a.CretedUserId, a.CreateUser }).Distinct())
                yield return new SelectListItem { Text = item.Key.CreateUser, Value = item.Key.CretedUserId.ToString() };
        }
        #endregion
    }
}