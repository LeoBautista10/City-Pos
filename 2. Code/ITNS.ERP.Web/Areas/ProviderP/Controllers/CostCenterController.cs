using ITNS.ERP.Controllers;
using ITNS.ERP.Data.Infrastructure;
using ITNS.ERP.Data.Repositories; 
using ITNS.ERP.Model;
using ITNS.ERP.Web.Helpers; 
using System;
using System.Collections.Generic;
using System.Linq; 
using System.Web.Mvc; 
using ITNS.ERP.Web.ViewModels.ProviderP; 
using ITNS.ERP.Services.Notification;
using ITNS.ERP.Data.Extensions; 
using ITNS.ERP.Services; 
using System.Data;
using Newtonsoft.Json;
using ITNS.ERP.Localization;
using System.Web;
using ExcelDataReader;
using System.Web.Script.Serialization;
using ITNS.ERP.Web.ViewModels.Bank;
using ITNS.ERP.Web.ViewModels.Sync;

namespace ITNS.ERP.Web.Areas.ProviderP.Controllers
{
    public class CostCenterController : BaseController
    {
        #region Properties          
        private readonly IEntityBaseRepository<PurchaseOrder> _PurchaseOrderRepository;
        private readonly IEntityBaseRepository<Company> _CompanyRepository; 
        private readonly IEntityBaseRepository<PPInvoice> _PPInvoiceRepository; 
        private readonly IEntityBaseRepository<User> _UserRepository;
        private readonly IEntityBaseRepository<Currency> _CurrencyRepository;
        private readonly IEntityBaseRepository<Parameter> _ParameterRepository;
        private readonly IEntityBaseRepository<SyncPOL> _SyncPOLRepository;
        private readonly IEntityBaseRepository<SyncPOLDetail> _SyncPOLDetailRepository;
        private readonly IEntityBaseRepository<Company> _Company; 
        private readonly IEntityBaseRepository<Department> _DepartmentProvider;
        private readonly IEntityBaseRepository<Account> _Account;
        private readonly IEntityBaseRepository<Kpi_CenterCostExp> _Kpi_CenterCostExp;
        protected readonly IComboBox _IComboBox;
        private readonly INotificationServices _NotificationServices;
        private readonly PolicyService _IPolicyService;

        #endregion

        #region Constructor 
        public CostCenterController(
            IEntityBaseRepository<PurchaseOrder> PurchaseOrderRepository
            , IEntityBaseRepository<Company> CompanyRepository 
            , IEntityBaseRepository<PPInvoice> PPInvoiceRepository 
            , IEntityBaseRepository<User> UserRepository
            , IEntityBaseRepository<Currency> CurrencyRepository
            , IEntityBaseRepository<Parameter> ParameterRepository
            , IEntityBaseRepository<SyncPOL> SyncPOLRepository 
            , IEntityBaseRepository<Company> Company
            , IEntityBaseRepository<Department> Department
            , IEntityBaseRepository<SyncPOLDetail> SyncPOLDetailRepository
            , IEntityBaseRepository<Account> Account
            , IEntityBaseRepository<Kpi_CenterCostExp> Kpi_CenterCostExp
            , IComboBox IComboBox
            , INotificationServices NotificationServices
            , PolicyService IPolicyService
            , IUnitOfWork unitOfWork 
            ) : base(unitOfWork)
        {
            _Account = Account;
            _PurchaseOrderRepository = PurchaseOrderRepository;
            _CompanyRepository = CompanyRepository; 
            _PPInvoiceRepository = PPInvoiceRepository; 
            _UserRepository = UserRepository;
            _IComboBox = IComboBox;
            _Company = Company;
            _NotificationServices = NotificationServices;
            _CurrencyRepository = CurrencyRepository;
            _IPolicyService = IPolicyService; 
            _ParameterRepository = ParameterRepository;
            _SyncPOLRepository = SyncPOLRepository;
            _SyncPOLDetailRepository = SyncPOLDetailRepository;
            _DepartmentProvider = Department;
            _Kpi_CenterCostExp = Kpi_CenterCostExp;
        }
        #endregion

        public ActionResult Invoice()
        {   
            ViewBag.Status = _IComboBox.GetStatusPPInvoice();
            ViewBag.Currency = _IComboBox.GetCurrency(true); 
            ViewBag.Typeinvoice = _IComboBox.GetTypeinvoiceProvider(true);
            ViewBag.TypeinvoiceNC = _IComboBox.GetTypeinvoiceProviderNC(true);
            ViewBag.Provider = _IComboBox.GetProvider(CurrentCompanyId, true, true);  
            ViewBag.User = _IComboBox.GetUserByCompany(CurrentCompanyId);
          
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Invoice(DateTime DateStart, DateTime DateEnd, int? Status, int? Currency, int? Provider,  
              int Policy ,  string PaymentMethod  , int? CreatedById)
        { 
            ICollection<PPInvoiceVM> Result = new List<PPInvoiceVM>();
            string prefixPO = _CompanyRepository.CompanyPrefix(CurrentCompanyId, CompanyExtensions.PrefixCompany.PrefixPurchaseOrder); 
            ViewBag.Status = _IComboBox.GetStatusPPInvoice();
            ViewBag.Currency = _IComboBox.GetCurrency(true);
            ViewBag.Typeinvoice = _IComboBox.GetTypeinvoiceProvider(true);
            ViewBag.TypeinvoiceNC = _IComboBox.GetTypeinvoiceProviderNC(true);
            ViewBag.Provider = _IComboBox.GetProvider(CurrentCompanyId, true, true);
            ViewBag.User = _IComboBox.GetUserByCompany(CurrentCompanyId);
           

            DateEnd = new DateTime(DateEnd.Year, DateEnd.Month, DateEnd.Day, 23, 29, 00); 
             
            try
            {
                List<string> CenterCostAccount = _Account.GetAll().Where(w => w.Cat_CompanyId_FK == CurrentCompanyId
                 && w.CenterCost == true && w.Active == true).Select(s => s.Position1 + s.Position2 + s.Position3 + s.Position4).ToList();

              var PoList =  _SyncPOLRepository.GetAll().Where(s =>  (s.Sys_PolicyProcessTypeId_FK == 220 || s.Sys_PolicyProcessTypeId_FK == 224)
                                                                && (s.Record_Original_Date >= DateStart && s.Record_Original_Date <= DateEnd)
                                                                && s.SyncPOLDetail.Any(a => CenterCostAccount.Contains(a.DETCTACODIGO))).Select(s=> s.ReferenceId).ToList();

                List<SelectListItem> Prov = new List<SelectListItem>();

                foreach (var item in _PPInvoiceRepository.FindBy(w => w.Cat_CompanyId_FK == CurrentCompanyId
                        && (w.InvoiceDate >= DateStart && w.InvoiceDate <= DateEnd)
                        && (w.PP_InvoiceStatusID_FK == Status || Status == null)
                        && (w.Cat_CurrencyId_FK == Currency || Currency == null)
                        && (w.Cat_ProviderId_FK == Provider || Provider == null)
                        && (w.SAT_PaymentMethod == PaymentMethod || PaymentMethod == null || PaymentMethod == "")
                        && (w.Created_User == CreatedById || CreatedById == null) 
                        && PoList.Contains(w.Id)
                        ).AsParallel())
                {
                    var ppInv = new PPInvoiceVM(item, CurrentPortalPURL);

                    Result.Add(ppInv);
                }

                if (Policy == 1)
                    Result = Result.Where(w => w.Policy == false && w.StatusID != 9 && w.StatusID != 13).ToList();
                if (Policy == 2)
                    Result = Result.Where(w => w.Policy == true).ToList();

            }
            catch (Exception E)
            { }

            return View(Result);
        }

        public ActionResult CreateCC(int Id)
        {
            PPInvoiceVM Result = new PPInvoiceVM(); 
           
            ViewBag.User = _IComboBox.GetCostCenterUser(CurrentCompanyId, true);
            ViewBag.CostCenter = _IComboBox.GetDepartmentCostCenter(CurrentCompanyId, true);

            try
            {
                var invo = _PPInvoiceRepository.GetSingle(s => s.Id == Id);
                Result = new PPInvoiceVM(invo);
            }
            catch
            { }

            return View(Result);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult CreateCC(PPInvoiceVM vm)
        {
            PPInvoiceVM Result = new PPInvoiceVM();

            ViewBag.User = _IComboBox.GetCostCenterUser(CurrentCompanyId, true);
            ViewBag.CostCenter = _IComboBox.GetDepartmentCostCenter(CurrentCompanyId, true);

            try
            {
                var invo = _PPInvoiceRepository.GetSingle(s => s.Id == vm.ID);
                if ((vm.JsonCenterCost == "" || vm.JsonCenterCost == null))
                {
                    ModelState.AddModelError("", Resource.CostCenter + " " + Resource.Required);

                    vm = new PPInvoiceVM(invo);
                    return View(vm);
                }
                else
                {

                    var ListItem = new JavaScriptSerializer().
                      Deserialize<List<CostCenterVM>>(vm.JsonCenterCost);

                    vm = new PPInvoiceVM(invo);
                    if (ListItem.Sum(s => s.Expenses) !=  vm.Subtotal)
                    {
                        ModelState.AddModelError("", Resource.CostCenterError4); 
                        return View(vm);
                    }

                    var lascost = _Kpi_CenterCostExp.GetAll().Where(w => w.PPInvoiceId_FK == invo.Id);
                    _Kpi_CenterCostExp.RemoveRange(lascost);
                    _unitOfWork.Commit();

                    List<string> CenterCostAccount = _Account.GetAll().Where(w => w.Cat_CompanyId_FK == CurrentCompanyId
                     && w.CenterCost == true && w.Active == true).Select(s => s.Position1 + s.Position2 + s.Position3 + s.Position4).ToList();

                    var pol = _SyncPOLDetailRepository.GetSingle(s => s.SyncPOL.ReferenceId == invo.Id && (s.SyncPOL.Sys_PolicyProcessTypeId_FK == 220 || s.SyncPOL.Sys_PolicyProcessTypeId_FK == 224) &&
                   CenterCostAccount.Contains(s.DETCTACODIGO));

                    foreach (var i in ListItem)
                    {
                        Kpi_CenterCostExp WD = new Kpi_CenterCostExp();
                        WD.Date = invo.InvoiceDate.Value;
                        WD.Cat_DepId_FK = i.CostCenterId;
                        WD.Cat_AccountId_FK = pol.IdCuentaContable.Value;
                        WD.CenterCost = i.CostCenter;
                        WD.UserId_FK = i.UserId;
                        WD.Total = invo.CreditNote? i.Expenses*-1:i.Expenses;
                        WD.PolicyFolio = pol.SyncPOL.Folio+"";
                        WD.Comment = i.Comments;
                        WD.Created_Date = DateTime.Now;
                        WD.Created_User = CurrentUserId;
                        invo.Kpi_CenterCostExp.Add(WD); 
                    }
                    _unitOfWork.Commit();

                    return RedirectToAction("Invoice");
                }
            }
            catch
            { }

            return View(vm);
        }

        public ActionResult NewManualCC()
        {
            ViewBag.User = _IComboBox.GetCostCenterUser(CurrentCompanyId, true);
            ViewBag.CostCenter = _IComboBox.GetDepartmentCostCenter(CurrentCompanyId, true);
            ViewBag.Account = _IComboBox.GetAccountCC(CurrentCompanyId, true, true);
            BankTransactionVM vm = new BankTransactionVM();

            vm.DateBank = DateTime.Now;
            vm.ExchangeRate = 1;
            return View(vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult NewManualCC(BankTransactionVM vm )
        {
            ViewBag.User = _IComboBox.GetCostCenterUser(CurrentCompanyId, true);
            ViewBag.CostCenter = _IComboBox.GetDepartmentCostCenter(CurrentCompanyId, true);
            ViewBag.Account = _IComboBox.GetAccountCC(CurrentCompanyId, true, true);

            ModelState.Clear();
            if (vm.Concept == "" || vm.Concept == null)
            {
                ModelState.AddModelError("Concept", Resource.Required);
            }
            if (  vm.DateBank == null)
            {
                ModelState.AddModelError("DateBank", Resource.Required);
            }
            if (vm.ExchangeRate == 0)
            {
                ModelState.AddModelError("ExchangeRate", Resource.Required);
            }

            try
            {
                var Period = _CompanyRepository.GetSingle(s => s.Id == CurrentCompanyId, i => i.CompanySystemAlteration).CompanySystemAlteration.PeriodMonth;


                if (Period == 0)
                {
                    DateTime StartDate = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1);
                    if (Convert.ToDateTime(vm.DateBank) < StartDate)
                        ModelState.AddModelError("DateBank", Resource.ErrorPeriod);
                }
                else
                {
                    DateTime StartDate = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1).AddMonths(Period.Value * -1);
                    if (Convert.ToDateTime(vm.DateBank) < StartDate)
                        ModelState.AddModelError("DateBank", Resource.ErrorPeriod);
                }

                if (ModelState.IsValid)
                {
                    int count = 1;
                    if (_SyncPOLRepository.GetAll().Any(w => w.Sys_PolicyProcessTypeId_FK == 251))
                        count = _SyncPOLRepository.GetAll().Where(w => w.Sys_PolicyProcessTypeId_FK == 251).Max(s => s.ReferenceId) + 1;

                    if (vm.PolicyVM.PolicyItems.Sum(s => s.Ammount1) == vm.PolicyVM.PolicyItems.Sum(s => s.Ammount2))
                    {
                        #region Póliza  

                        Policy Policy = new Policy();
                        Policy.Concept = vm.Concept;
                        Policy.PolicyType = Convert.ToInt32(AccountingPolicyType.Diario);
                        Policy.RecordType = 251;
                        Policy.Sys_PolicyProcessTypeId_FK = 251;
                        Policy.OriginalDate = vm.DateBank;

                        List<PolicyItem> PolicyItems = new List<PolicyItem>();
                        foreach (PolicyItemVM PolicyItemVM in vm.PolicyVM.PolicyItems)
                        {
                            PolicyItems.Add(new PolicyItem
                            {
                                Account = PolicyItemVM.Account,
                                Concept = PolicyItemVM.Concept == null ? vm.Concept : PolicyItemVM.Concept,
                                MovementType = PolicyItemVM.Ammount1 != 0 ? 1 : 2,
                                Ammount = PolicyItemVM.Ammount1 != 0 ? PolicyItemVM.Ammount1 : PolicyItemVM.Ammount2
                            });
                        }
                        Policy.PolicyItems = PolicyItems;


                        int newId = _IPolicyService._Helpers.CreatePolicyWhitTemplate(CurrentCompanyId, Policy, count);
                        if (newId != 0)
                        {
                          var pol =  _SyncPOLRepository.GetSingle(a => a.Id == newId);
                            foreach (var i in vm.CC)
                            {
                                Kpi_CenterCostExp WD = new Kpi_CenterCostExp();
                                WD.Date = Policy.OriginalDate.Value;
                                WD.Cat_DepId_FK = i.CostCenterId;
                                WD.Cat_AccountId_FK = i.IdCuentaContable;
                                WD.CenterCost = i.CostCenter;
                                WD.UserId_FK = i.UserId;
                                WD.Total = i.Expenses;
                                WD.PolicyFolio = pol.Folio + "";
                                WD.Comment = i.Comments;
                                WD.Created_Date = DateTime.Now;
                                WD.Created_User = CurrentUserId;
                                _Kpi_CenterCostExp.Add(WD);
                            }
                            _unitOfWork.Commit();

                            return RedirectToAction("Detail", "Accounting", new { id = newId, Area= "Sync" });
                        }
                        else
                        {
                            ModelState.AddModelError("", Resource.AnUnexpectedError);
                        }

                        #endregion
                    }
                    else
                    {
                        ModelState.AddModelError("", "El cargo y abono deben ser los mismos");
                    }
                }

            }
            catch
            { }
            return View(vm);
        }



        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult LoadManualCC(BankTransactionVM vm, HttpPostedFileBase ReclassInvoices)
        {
            try
            {
                ViewBag.User = _IComboBox.GetCostCenterUser(CurrentCompanyId, true);
                ViewBag.CostCenter = _IComboBox.GetDepartmentCostCenter(CurrentCompanyId, true);
                ViewBag.Account = _IComboBox.GetAccountCC(CurrentCompanyId, true, true);

                IExcelDataReader reader;
                reader = ExcelReaderFactory.CreateReader(ReclassInvoices.InputStream);

                var conf = new ExcelDataSetConfiguration()
                {
                    ConfigureDataTable = a => new ExcelDataTableConfiguration
                    {
                        UseHeaderRow = true
                    }
                };

                DataSet dataSet = reader.AsDataSet(conf);
                var dataTable = dataSet.Tables[0];
                vm.PolicyVM.PolicyItems = new List<PolicyItemVM>();
                vm.CC = new List<CostCenterVM>();
                foreach (DataRow row in dataTable.Rows)
                {
                    #region poliza

                    string AccountS = row.ItemArray[1].ToString().Replace("-", "");
                    decimal Ammount = Convert.ToDecimal(row.ItemArray[3].ToString());

                    Account Account = _Account.GetSingle(m => (m.Position1 + m.Position2 + m.Position3 + m.Position4) == AccountS && m.Cat_CompanyId_FK == CurrentCompanyId);
                    string CuentaContable = string.Format("{0}{1}{2}{3}"
                    , Account.Position1
                    , Account.Position2
                    , Account.Position3
                    , Account.Position4
                    );

                    int TipoMovimiento = Ammount < 0 ? 2 : 1;

                    PolicyItemVM PolicyItem = new PolicyItemVM
                    {
                        Id = vm.PolicyVM.PolicyItems.Count() + 1,
                        Account = CuentaContable,
                        AccountWithDescription = String.Format("{0} | {1}", CuentaContable, Account.Description),
                        Ammount = Ammount < 0 ? (Ammount * -1) : Ammount,
                        Ammount1 = Ammount > 0 ? (Ammount) : 0,
                        Ammount2 = Ammount < 0 ? (Ammount * -1) : 0,
                        Concept = row.ItemArray[2].ToString(),
                        MovementType = TipoMovimiento
                    };
                    vm.PolicyVM.PolicyItems.Add(PolicyItem);

                    #endregion
                    #region Centro de costos 
                    CostCenterVM item = new CostCenterVM();
                    item.CostCenter = row.ItemArray[0].ToString().Trim();
                    item.Expenses = Convert.ToDecimal(row.ItemArray[3].ToString());
                    item.Comments = row.ItemArray[2].ToString();
                    item.IdCuentaContable = Account.Id;

                    int numero = Convert.ToInt32(item.CostCenter);
                    int DepCode = (numero / 1000) * 1000;
                    int UsCode = numero % 1000;

                    string Dep = DepCode + "";
                    string UsNe = UsCode + "";

                    if (_DepartmentProvider.GetAll().Any(a => a.Code == Dep))
                    {
                        var E = _DepartmentProvider.GetAll().Single(a => a.Code == Dep);
                        item.CostCenterId = E.Id;
                        item.Department = E.Name;
                    }
                    if (Account.CenterCost)
                    {
                        if (UsNe != "0")
                            if (_UserRepository.GetAll().Any(a => a.NoEmployee == UsNe))
                            {
                                var B = _UserRepository.GetAll().Single(a => a.NoEmployee == UsNe);
                                item.UserId = B.Id;
                                item.User = B.FullName;

                            }
                        if (item.CostCenterId != 0)
                            vm.CC.Add(item);
                    }
                    #endregion
                }
            }
            catch
            { }
            return View("NewManualCC",vm);
        }

        public ActionResult Report()
        {
            ViewBag.User = _IComboBox.GetCostCenterUser(CurrentCompanyId, true);
            ViewBag.CostCenter = _IComboBox.GetDepartmentCostCenter(CurrentCompanyId, true);
            ViewBag.Account = _IComboBox.GetAccountCC(CurrentCompanyId, true,true);

            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Report(DateTime DateStart, DateTime DateEnd, int? User, int? Account, int? CostCenter, int? Type)
        {
            ICollection<CostCenterVM> Result = new List<CostCenterVM>();


            ViewBag.User = _IComboBox.GetCostCenterUser(CurrentCompanyId, true);
            ViewBag.CostCenter = _IComboBox.GetDepartmentCostCenter(CurrentCompanyId, true);
            ViewBag.Account = _IComboBox.GetAccountCC(CurrentCompanyId, true,true);
            DateEnd = new DateTime(DateEnd.Year, DateEnd.Month, DateEnd.Day, 23, 29, 00);

            try
            {
                
                foreach (var item in _Kpi_CenterCostExp.GetAll()
                    .Where(w=>( w.Date>= DateStart && w.Date <= DateEnd)
                    &&(w.UserId_FK == User || User==null)
                    && (w.Cat_AccountId_FK == Account || Account == null)
                    && (w.Cat_DepId_FK == CostCenter || CostCenter == null)
                    && ((w.PPInvoiceId_FK == null && w.BK_BankTransactionId_FK == null && Type == 1)
                    || (w.PPInvoiceId_FK  != null && Type == 2)
                    || (w.BK_BankTransactionId_FK != null && Type == 3)
                    || (  Type == 0))
                    )
                    )
                {
                    var ppInv = new CostCenterVM(item);

                    Result.Add(ppInv);
                }
                 

            }
            catch (Exception E)
            { }

            return View(Result);
        }

        public ActionResult LoadExcelBranch()
        {
            List<string> result = new List<string>();
            List<CostCenterVM> CC = new List<CostCenterVM>();
            try
            {
                int ID = Convert.ToInt32(Request.Form["ID"]);

                PPInvoice invo = _PPInvoiceRepository.GetSingle(s => s.Id == ID);
                var Inv = new PPInvoiceVM(invo);

                for (int i = 0; i < Request.Files.Count; i++)
                {
                    HttpPostedFileBase ReclassInvoices = Request.Files[i];

                    IExcelDataReader reader;
                    reader = ExcelReaderFactory.CreateReader(ReclassInvoices.InputStream);

                    var conf = new ExcelDataSetConfiguration()
                    {
                        ConfigureDataTable = a => new ExcelDataTableConfiguration
                        {
                            UseHeaderRow = true
                        }
                    };

                    DataSet dataSet = reader.AsDataSet(conf);
                    var dataTable = dataSet.Tables[0];
                    foreach (DataRow row in dataTable.Rows)
                    {
                        CostCenterVM item = new CostCenterVM();
                        item.CostCenter =  row.ItemArray[0].ToString().Trim() ; 
                        item.Expenses = Convert.ToDecimal(row.ItemArray[1].ToString());
                        item.Comments =row.ItemArray[2].ToString() ;

                        int numero = Convert.ToInt32(item.CostCenter); 
                        int DepCode = (numero / 1000) * 1000; 
                        int UsCode = numero % 1000; 

                        string Dep = DepCode + "";
                        string UsNe = UsCode + "";

                        if (_DepartmentProvider.GetAll().Any(a => a.Code == Dep))
                        {
                            var E = _DepartmentProvider.GetAll().Single(a => a.Code == Dep);
                            item.CostCenterId = E.Id;
                            item.Department = E.Name;
                        }

                        //var u = _UserRepository.GetAll().Where(w=> w.NoEmployee!=null).ToList();

                        if(UsNe!="0")
                        if (_UserRepository.GetAll().Any(a => a.NoEmployee == UsNe))
                        {
                            var B = _UserRepository.GetAll().Single(a => a.NoEmployee == UsNe);
                            item.UserId = B.Id;
                            item.User = B.FullName;

                        }
                        if (item.CostCenterId != 0)
                            CC.Add(item);
                    }
                     
                    if (CC.Sum(a => a.Expenses) != Inv.Subtotal)
                    {
                        result.Add("Los totales no coinciden");
                    } 
                }
                string jsonData = JsonConvert.SerializeObject(new { Error = result, List = CC });
                return Content(jsonData, "text/plain");
            }
            catch (Exception e)
            {
                result.Add(Resource.Required);
                string jsonData = JsonConvert.SerializeObject(new { Error = result, List = CC });
                return Content(jsonData, "text/plain");
            }
        }

        //Layout Articulos
        public ActionResult DownloadLayout()
        {
            try
            {
                string DefaultFolder = "~/App_Data";
                string FilePath = DefaultFolder + "/InvoiceCenterCost.xlsx";
                string FullPath = Server.MapPath(FilePath);
                byte[] FileBytes = System.IO.File.ReadAllBytes(FullPath);
                return File(FileBytes, System.Net.Mime.MediaTypeNames.Application.Octet, "InvoiceCenterCost.xlsx");
            }
            catch
            {
                return Content("No file name provided");
            }
        }


        [HttpPost]
        public ActionResult GetAccountData(string search)
        {
            List<SelectListItem> result = new List<SelectListItem>();
            try
            {
                var Data = _Account.GetAll().ToList()
                    .Where(w => (w.FullAccount.ToUpper() + "").Contains(search.ToUpper())
                    && w.Active == true
                    && w.Cat_CompanyId_FK == CurrentCompanyId
                    ).Take(50)
                    .Select(s => new SelectListItem
                    {
                        Text = string.Format("{0}-{1}-{2}-{3} | {4}", s.Position1, s.Position2, s.Position3, s.Position4, s.Description)
                       ,
                        Value = s.Id.ToString()
                    }).ToList();

                result = Data;
            }
            catch (Exception e)
            {

            }
            return Json(result);
        }

        public ActionResult DownloadPolicyLayout()
        {
            try
            {
                string DefaultFolder = "~/App_Data";
                string FilePath = DefaultFolder + "/PolicyCenterCost.xlsx";
                string FullPath = Server.MapPath(FilePath);
                byte[] FileBytes = System.IO.File.ReadAllBytes(FullPath);
                return File(FileBytes, System.Net.Mime.MediaTypeNames.Application.Octet, "PolicyCenterCost.xlsx");
            }
            catch
            {
                return Content("No file name provided");
            }
        }
    }
}