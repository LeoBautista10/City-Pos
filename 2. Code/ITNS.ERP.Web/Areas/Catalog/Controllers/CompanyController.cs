using ITNS.ERP.Controllers;
using ITNS.ERP.Data.Extensions;
using ITNS.ERP.Data.Infrastructure;
using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Localization;
using ITNS.ERP.Model;
using ITNS.ERP.Model.System.enums;
using ITNS.ERP.Web.Helpers;
using ITNS.ERP.Web.Helpers.MappingEntitiesToVM;
using ITNS.ERP.Web.Identity;
using ITNS.ERP.Web.ViewModels.Catalog;
using Microsoft.AspNet.Identity;
using Microsoft.Owin.Security;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using System.Transactions;
using System.Web;
using System.Web.Mvc;
using System.Web.UI;

namespace ITNS.ERP.Web.Areas.Catalog.Controllers
{
    public class CompanyController : BaseController
    {
        #region Properties
        public UserManager<ApplicationUser, int> UserManager { get; private set; }

        private readonly IEntityBaseRepository<Company> _CompanyRepository;
        private readonly IEntityBaseRepository<CompanyGeneralAccount> _CompanyGeneralAccountRepository;
        private readonly IEntityBaseRepository<CompanyAuthorizationRange> _CompanyAuthorizationRangeRepository;
        private readonly IEntityBaseRepository<CompanyStructure> _CompanyStructureRepository;
        private readonly IEntityBaseRepository<UserCompanyStructure> _UserCompanyStructureRepository;
        private readonly IEntityBaseRepository<GeneralAccount> _GeneralAccountRepository;
        private readonly IEntityBaseRepository<Location> _LocationRepository;
        private readonly IEntityBaseRepository<Department> _DepartmentRepository;
        private readonly IEntityBaseRepository<Account> _AccountRepository;
        private readonly IEntityBaseRepository<Warehouse> _WarehouseRepository;
        private readonly IEntityBaseRepository<Parameter> _ParameterRepository;
        private readonly IEntityBaseRepository<CompanyLabel> _CompanyLabelRepository;
        protected readonly IComboBox _IComboBox;
        #endregion

        #region Constructor 
        public CompanyController(
            IEntityBaseRepository<Company> CompanyRepository
            ,IEntityBaseRepository<CompanyGeneralAccount> CompanyGeneralAccountRepository
            ,IEntityBaseRepository<CompanyAuthorizationRange> CompanyAuthorizationRangeRepository
            ,IEntityBaseRepository<CompanyStructure> CompanyStructureRepository
            ,IEntityBaseRepository<UserCompanyStructure> UserCompanyStructureRepository
            ,IEntityBaseRepository<GeneralAccount> GeneralAccountRepository
            ,IEntityBaseRepository<Location> LocationRepository
            ,IEntityBaseRepository<Department> DepartmentRepository
            ,IEntityBaseRepository<Account> AccountRepository
            ,IEntityBaseRepository<Warehouse> WarehouseRepository
            ,IEntityBaseRepository<Parameter> ParameterRepository
            , IEntityBaseRepository<CompanyLabel> CompanyLabelRepository
            , IComboBox IComboBox
            ,IUnitOfWork unitOfWork
            )
            : base(unitOfWork)

        {
            _CompanyRepository = CompanyRepository;
            _CompanyGeneralAccountRepository = CompanyGeneralAccountRepository;
            _CompanyAuthorizationRangeRepository = CompanyAuthorizationRangeRepository;
            _CompanyStructureRepository = CompanyStructureRepository;
            _UserCompanyStructureRepository = UserCompanyStructureRepository;
            _GeneralAccountRepository = GeneralAccountRepository;
            _LocationRepository = LocationRepository;
            _DepartmentRepository = DepartmentRepository;
            _AccountRepository = AccountRepository;
            _WarehouseRepository = WarehouseRepository;
            _ParameterRepository = ParameterRepository;
            _CompanyLabelRepository = CompanyLabelRepository;
            _IComboBox = IComboBox;
        }

        #endregion

        #region Action 
        [OutputCache(Duration = 1000, Location = OutputCacheLocation.Server)]
        public ActionResult Index()
        {
            ViewBag.ActionMenuUrl = "/Catalog/Company/Index";

            
          
               var Result= _CompanyRepository.GetAll().AsNoTracking().ToList().Select(a => new CompanyVM(a));
            

                string Log = ViewBag.CompanyRFC + " ; " + ViewBag.FullUserName + " ; " + CurrentUserId + " ; " + DateTime.Now
               + "; Busqueda ; Catalogo  Compañia ;";
                Utilities.SaveLogger(Log, CurrentPathFiles + "/" + CurrentCompanyId + "/Bitacora/");
                return View(Result);
        
            
        }

        public ActionResult Create()
        {
            ViewBag.ActionMenuUrl = "/Catalog/Company/Index";
            ViewBag.ActionMenuOperation = "Write";

            ViewBag.Location = _IComboBox.GetLocation(CurrentCompanyId, true);
            ViewBag.Department = _IComboBox.GetDepartment(CurrentCompanyId, true);
            ViewBag.User = _IComboBox.GetUserByCompany(CurrentCompanyId);
            ViewBag.Country = _IComboBox.GetCountry(true);
            ViewBag.Segment = CbmSegments;
            ViewBag.CfdiVersion = CfdiVersion();
            ViewBag.PACs = PACs();
            ViewBag.Pol_diario = _IComboBox.GetPolDiario(CurrentCompanyId, true);
            ViewBag.Group = _IComboBox.GetGroup(CurrentCompanyId, true);
            ViewBag.PO_StatusId = CbmStatusPO;
            ViewBag.SA_StatusId = CmbStatusSale; 

            ViewBag.Title = Resource.New + " " + Resource.Company;
            ViewBag.Action = "Create";
            GetViewBags();

            return View("Company", new CompanyVM());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(CompanyVM vm)
        {
            try
            {
                if (vm.Code != null && vm.Code != "")
                    if (_CompanyRepository.CodeExists(vm.Code, null))
                        ModelState.AddModelError("Code", Resource.CodeExists);

                if (vm.SystemAlteration.PurchaseOrderExternal == true && vm.StartFolio.PurchaseOrder!=null) 
                {
                    if (vm.StartFolio.PurchaseOrder < 50000000)
                        ModelState.AddModelError("StartFolio.PurchaseOrder", Resource.GreaterThan + " 50000000");
                }

                if (vm.SystemAlteration.PurchaseOrderExternal == true)
                {
                    if (string.IsNullOrEmpty(vm.StartFolio.PrefixINCPO))
                        ModelState.AddModelError("StartFolio.PrefixINCPO", Resource.Required);
                }

                
                if (ModelState.IsValid)
                {
                    using (TransactionScope scope = new TransactionScope())
                    {
                        #region Add Company
                        Company NewCompany = new Company();
                        NewCompany.UpdateCompany(vm, CurrentUserId, true);

                        _CompanyRepository.Add(NewCompany);

                        _unitOfWork.Commit();

                        #endregion

                        #region Account
                        Account NewAccount = new Account
                        {
                            Cat_CompanyId_FK = NewCompany.Id
                            ,Cat_Account_ParentId_FK = null
                            ,Position1 = vm.Default.Account_Position_1
                            ,Position2 = vm.Default.Account_Position_2 == null ? "" : vm.Default.Account_Position_2
                            ,Position3 = vm.Default.Account_Position_3 == null ? "" : vm.Default.Account_Position_3
                            ,Position4 = vm.Default.Account_Position_4 == null ? "" : vm.Default.Account_Position_4
                            ,Description = vm.Default.Account_Description
                            ,Type = 1
                            ,Active = true
                            ,Nature = 0
                            ,Affectable = false
                            ,AgrSat = ""
                            ,CtaMayor = 1
                            ,Created_User = CurrentUserId
                            ,Created_Date = DateTime.Now
                            ,InitialBalance=0
                        };

                        _AccountRepository.Add(NewAccount);

                        _unitOfWork.Commit();

                        #endregion

                        #region Department

                        Department NewDepartment = new Department
                        {
                            Cat_CompanyId_FK = NewCompany.Id
                            ,Code = vm.Default.Department_Code
                            ,Name = vm.Default.Department_Name
                            ,Description = ""
                            ,Active = true
                            ,Created_User = CurrentUserId
                            ,Created_Date = DateTime.Now
                        };
                        _DepartmentRepository.Add(NewDepartment);

                        #endregion

                        #region Warehouses

                        Warehouse NewWarehousePT = new Warehouse();
                        NewWarehousePT.AddWarehousePT(vm.Default, NewCompany.Id, NewAccount.Id, CurrentUserId);

                        Warehouse NewWarehouseMP = new Warehouse();
                        NewWarehouseMP.AddWarehouseMP(vm.Default, NewCompany.Id, NewAccount.Id, CurrentUserId);

                        _WarehouseRepository.Add(NewWarehousePT);
                        _WarehouseRepository.Add(NewWarehouseMP);

                        _unitOfWork.Commit();

                        #endregion

                        #region Location

                        Location NewLocation = new Location
                        {
                            Cat_CompanyId_FK = NewCompany.Id
                            ,Code = vm.Default.Location_Code
                            ,Name = vm.Default.Location_Name
                            ,Description = ""
                            ,WHS_Warehouse_PTId_FK = NewWarehousePT.Id
                            ,WHS_Warehouse_MPId_FK = NewWarehouseMP.Id
                            ,Active = true
                            ,Created_User = CurrentUserId
                            ,Created_Date = DateTime.Now
                            
                        };

                        _LocationRepository.Add(NewLocation);

                        _unitOfWork.Commit();

                        #endregion

                        #region Company Structure

                        CompanyStructure NewCompanyStructure = new CompanyStructure
                        {
                            Cat_CompanyId_FK = NewCompany.Id
                            ,Cat_LocationId_FK = NewLocation.Id
                            ,Cat_DepartmentId_FK = NewDepartment.Id
                            ,Admin_UserId_FK = CurrentUserId
                            ,Active = true
                            ,Created_User = CurrentUserId
                            ,Created_Date = DateTime.Now
                        };

                        _CompanyStructureRepository.Add(NewCompanyStructure);

                        _unitOfWork.Commit();

                        #endregion


                        #region Company Label

                        CompanyLabel NewCompanyLabel = new CompanyLabel
                        {
                            Cat_CompanyId_FK = NewCompany.Id
                            ,
                            ArticleLabel1ES = vm.CompanyLabel.ArticleLabel1ES
                            ,
                            ArticleLabel2ES = vm.CompanyLabel.ArticleLabel2ES
                            ,
                            ArticleLabel3ES = vm.CompanyLabel.ArticleLabel3ES
                            ,
                            ArticleLabel4ES = vm.CompanyLabel.ArticleLabel4ES
                            ,
                            ArticleLabel5ES = vm.CompanyLabel.ArticleLabel5ES
                            ,
                            ArticleLabel6ES = vm.CompanyLabel.ArticleLabel6ES
                            ,
                            ArticleLabel7ES = vm.CompanyLabel.ArticleLabel7ES
                            ,
                            ArticleLabel1EN = vm.CompanyLabel.ArticleLabel1EN
                            ,
                            ArticleLabel2EN = vm.CompanyLabel.ArticleLabel2EN
                            ,
                            ArticleLabel3EN = vm.CompanyLabel.ArticleLabel3EN
                            ,
                            ArticleLabel4EN = vm.CompanyLabel.ArticleLabel4EN
                            ,
                            ArticleLabel5EN = vm.CompanyLabel.ArticleLabel5EN
                            ,
                            ArticleLabel6EN = vm.CompanyLabel.ArticleLabel6EN
                            ,
                            ArticleLabel7EN = vm.CompanyLabel.ArticleLabel7EN
                            ,
                            ArticleLabel8EN = vm.CompanyLabel.ArticleLabel8EN,
                            ArticleLabel9EN = vm.CompanyLabel.ArticleLabel9EN,
                            ArticleLabel10EN = vm.CompanyLabel.ArticleLabel10EN,
                            ArticleLabel11EN = vm.CompanyLabel.ArticleLabel11EN,
                            ArticleLabel12EN = vm.CompanyLabel.ArticleLabel12EN,
                            ArticleLabel13EN = vm.CompanyLabel.ArticleLabel13EN,
                            ArticleLabel14EN = vm.CompanyLabel.ArticleLabel14EN,
                            ArticleLabel15EN = vm.CompanyLabel.ArticleLabel15EN,
                            ArticleLabel16EN = vm.CompanyLabel.ArticleLabel16EN,
                            ArticleLabel17EN = vm.CompanyLabel.ArticleLabel17EN,
                            ArticleLabel18EN = vm.CompanyLabel.ArticleLabel18EN,
                            ArticleLabel19EN = vm.CompanyLabel.ArticleLabel19EN,
                            ArticleLabel20EN = vm.CompanyLabel.ArticleLabel20EN,
                            ArticleLabel21EN = vm.CompanyLabel.ArticleLabel21EN,

                            ArticleLabel8ES = vm.CompanyLabel.ArticleLabel8ES,
                            ArticleLabel9ES = vm.CompanyLabel.ArticleLabel9ES,
                            ArticleLabel10ES = vm.CompanyLabel.ArticleLabel10ES,
                            ArticleLabel11ES = vm.CompanyLabel.ArticleLabel11ES,
                            ArticleLabel12ES = vm.CompanyLabel.ArticleLabel12ES,
                            ArticleLabel13ES = vm.CompanyLabel.ArticleLabel13ES,
                            ArticleLabel14ES = vm.CompanyLabel.ArticleLabel14ES,
                            ArticleLabel15ES = vm.CompanyLabel.ArticleLabel15ES,
                            ArticleLabel16ES = vm.CompanyLabel.ArticleLabel16ES,
                            ArticleLabel17ES = vm.CompanyLabel.ArticleLabel17ES,
                            ArticleLabel18ES = vm.CompanyLabel.ArticleLabel18ES,
                            ArticleLabel19ES = vm.CompanyLabel.ArticleLabel19ES,
                            ArticleLabel20ES = vm.CompanyLabel.ArticleLabel20ES,
                            ArticleLabel21ES = vm.CompanyLabel.ArticleLabel21ES,

                            Created_User = CurrentUserId
                            ,
                            Created_Date = DateTime.Now
                        };

                        _CompanyLabelRepository.Add(NewCompanyLabel);

                        _unitOfWork.Commit();

                        #endregion
 

                        #region Add User Company Structure

                        UserCompanyStructure NewUserCompanyStructure = new UserCompanyStructure
                        {
                            Admin_UserId_FK = CurrentUserId
                            ,Cat_CompanyStructureId_FK = NewCompanyStructure.Id
                            ,Created_User = CurrentUserId
                            ,Created_Date = DateTime.Now
                        };

                        _UserCompanyStructureRepository.Add(NewUserCompanyStructure);

                        _unitOfWork.Commit();

                        #endregion

                        #region Logo 
                        if (vm.File != null)
                        {
                            var InputFileName = Path.GetFileName(vm.File.FileName);
                            if (InputFileName.Length > 0)
                            {
                                var ServerSavePath = Path.Combine(CurrentPathFiles + NewCompany.Id+"/LoginConfig/"+ InputFileName);
                                DirectoryInfo di = new DirectoryInfo(CurrentPathFiles + NewCompany.Id + "/LoginConfig/");
                                foreach (FileInfo f in di.GetFiles())
                                {
                                    f.Delete();
                                }
                                NewCompany.LogoUrl = InputFileName;
                                NewCompany.ColorPDF = vm.ColorPDF;
                                vm.File.SaveAs(ServerSavePath);
                            }
                        }
                        #endregion

                        scope.Complete();
                    }
                    Response.RemoveOutputCacheItem(Url.Action("Index", "Company", new { RetailTypeSaleId = vm.Id, Area = "Catalog" }));

                    return RedirectToAction("Index");
                }
            }
            catch(Exception e) 
            { ModelState.AddModelError("", Resource.AnUnexpectedError); }

            ViewBag.ActionMenuUrl = "/Catalog/Company/Index";
            ViewBag.ActionMenuOperation = "Write";
            ViewBag.Group = _IComboBox.GetGroup(CurrentCompanyId, true);
            ViewBag.PO_StatusId = CbmStatusPO;
            ViewBag.SA_StatusId = CmbStatusSale;
            ViewBag.Location = _IComboBox.GetLocation(CurrentCompanyId, true);
            ViewBag.Department = _IComboBox.GetDepartment(CurrentCompanyId, true);
            ViewBag.User = _IComboBox.GetUserByCompany(CurrentCompanyId);
            ViewBag.Country = _IComboBox.GetCountry(true);
            ViewBag.Segment = CbmSegments;
            ViewBag.CfdiVersion = CfdiVersion();
            ViewBag.PACs = PACs();
            ViewBag.Pol_diario = _IComboBox.GetPolDiario(CurrentCompanyId, true);
            ViewBag.Title = Resource.New + " " + Resource.Company;
            ViewBag.Action = "Create";
            GetViewBags();
            return View("Company", vm);
        }

        public ActionResult Edit(int Id, int? TabNumber)
        {
            ViewBag.ActionMenuUrl = "/Catalog/Company/Index";
            ViewBag.ActionMenuOperation = "Edit";

            CompanyVM vm = new CompanyVM();
            try
            {
                var Company = _CompanyRepository.GetSingle(a => a.Id == Id);
                if (Company == null)
                    return RedirectToAction("Index");

                vm = new CompanyVM(Company)
                {
                    TabNumber = TabNumber == null ? 1 : TabNumber.Value
                };
                var ServerSavePath = "/Files/"+vm.Id + "/LoginConfig/" + (vm.LogoUrl==null?"":vm.LogoUrl);
                vm.Logo_Url = ServerSavePath;
            }
            catch { }

            ViewBag.Location = _IComboBox.GetLocation(vm.Id, true);
            
            ViewBag.Department = _IComboBox.GetDepartment(vm.Id, true);
            ViewBag.User = _IComboBox.GetUserByCompany(vm.Id);
            ViewBag.Country = _IComboBox.GetCountry(true);
            ViewBag.TypeField = _IComboBox.GetTypeField(true);
            ViewBag.CfdiVersion = CfdiVersion();
            ViewBag.PACs = PACs();
            ViewBag.Pol_diario = _IComboBox.GetPolDiario(CurrentCompanyId, true);
            ViewBag.Title = Resource.Edit + " " + Resource.Company + ": " + vm.Name;
            ViewBag.Group = _IComboBox.GetGroup(CurrentCompanyId, true);
            ViewBag.PO_StatusId = CbmStatusPO;
            ViewBag.SA_StatusId = CmbStatusSale;
            ViewBag.Action = "Edit";
            GetViewBags();
            return View("Company", vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(CompanyVM vm, HttpPostedFileBase File)
        {
            ViewBag.ActionMenuUrl = "/Catalog/Company/Index";
            ViewBag.ActionMenuOperation = "Edit";

            try
            {
                var Company = _CompanyRepository.GetSingle(a => a.Id == vm.Id);
                if (Company == null)
                    return RedirectToAction("Index");

                if (vm.Code != null && vm.Code != "")
                    if (_CompanyRepository.CodeExists(vm.Code, vm.Id))
                        ModelState.AddModelError("Code", Resource.CodeExists);

                if (vm.SystemAlteration.PurchaseOrderExternal == true && vm.StartFolio.PurchaseOrder != null)
                {
                    if (vm.StartFolio.PurchaseOrder < 50000000)
                        ModelState.AddModelError("StartFolio.PurchaseOrder", Resource.GreaterThan + " 50000000");
                }

                if (vm.SystemAlteration.PurchaseOrderExternal == true)
                {
                    if (string.IsNullOrEmpty(vm.StartFolio.PrefixINCPO))
                        ModelState.AddModelError("StartFolio.PrefixINCPO", Resource.Required);
                }

                if (ModelState.IsValid)
                {
                    if (vm.SetDefaultCompanyColors) {
                        vm.BodyBackgroundColor = CompanyDefaultColors.BodyBackgroundColor;
                        vm.OptionsBackGroundColor = CompanyDefaultColors.OptionsBackGroundColor;
                        vm.HeaderBackGroundColor = CompanyDefaultColors.HeaderBackGroundColor;
                        vm.HomeIconBackColor = CompanyDefaultColors.HomeIconColor;
                        vm.HomeIconSectionBackGroundColor = CompanyDefaultColors.HomeIconSectionBackGroundColor;
                    }

                    var tempCurrentCFDIDB = Company.CompanySystemAlteration.CurrentCfdiVersion;
                    Company.UpdateCompany(vm, CurrentUserId, false);

                    _unitOfWork.Commit();

                    #region Logo 
                    if (File != null)
                    {
                        var InputFileName = Path.GetFileName(File.FileName);
                        if (InputFileName.Length > 0)
                        {
                            var ServerSavePath = Path.Combine(CurrentPathFiles + Company.Id + "/LoginConfig/" + InputFileName);
                            if (!Directory.Exists(CurrentPathFiles + Company.Id + "/LoginConfig/"))
                            {
                                Directory.CreateDirectory(CurrentPathFiles + Company.Id + "/LoginConfig/");
                            }
                            File.SaveAs(ServerSavePath);
                            Company.LogoUrl = InputFileName;
                            Company.ColorPDF = vm.ColorPDF;
                        }
                    }
                    else
                    {
                        Company.ColorPDF = vm.ColorPDF; 
                    }
                    #endregion
                    _CompanyRepository.Edit(Company);
                    _unitOfWork.Commit();


                    bool ZeroRate = Company.CompanySystemAlteration.ZeroRate == true ? Company.CompanySystemAlteration.ZeroRateDefault : Company.CompanySystemAlteration.ZeroRate; 
                    string _DateFormat = Company.CompanySystemAlteration.DateFormatt;
                    _DateFormat = (string.IsNullOrEmpty(_DateFormat) ? "yyyy-MM-dd" : _DateFormat);
                    if (tempCurrentCFDIDB != vm.SystemAlteration.CurrentCfdiVersion)
                    {
                        AuthenticationManager.SignOut(DefaultAuthenticationTypes.ExternalCookie); 
                        ClaimsIdentity identity = User.Identity.SetCfdiVersion(vm.SystemAlteration.CurrentCfdiVersion, CurrentCompanyId, ZeroRate, _DateFormat); 
                        AuthenticationManager.SignIn(new AuthenticationProperties() { IsPersistent = true }, identity);
                    }
                    if (CurrentZeroRate != ZeroRate)
                    {
                        AuthenticationManager.SignOut(DefaultAuthenticationTypes.ExternalCookie);
                        ClaimsIdentity identity = User.Identity.SetCfdiVersion(vm.SystemAlteration.CurrentCfdiVersion, CurrentCompanyId, ZeroRate, _DateFormat); 
                        AuthenticationManager.SignIn(new AuthenticationProperties() { IsPersistent = true }, identity);
                    }


                    Response.RemoveOutputCacheItem(Url.Action("Index", "Company", new { RetailTypeSaleId = vm.Id, Area = "Catalog" }));
                    return RedirectToAction("Index");
                }
            }

            catch (Exception e)
            {
                ModelState.AddModelError("", Resource.AnUnexpectedError);
            }

            ViewBag.Title = Resource.Edit + " " + Resource.Company + ": " + vm.Name;
            ViewBag.Action = "Edit";

            ViewBag.Group = _IComboBox.GetGroup(CurrentCompanyId, true);
            ViewBag.PO_StatusId = CbmStatusPO;
            ViewBag.SA_StatusId = CmbStatusSale;
            ViewBag.Location = _IComboBox.GetLocation(vm.Id, true);
            ViewBag.Department = _IComboBox.GetDepartment(vm.Id, true);
            ViewBag.User = _IComboBox.GetUserByCompany(vm.Id);
            ViewBag.Country = _IComboBox.GetCountry(true);
            ViewBag.TypeField = _IComboBox.GetTypeField(true);
            ViewBag.CfdiVersion = CfdiVersion();
            ViewBag.PACs = PACs();
            ViewBag.Pol_diario = _IComboBox.GetPolDiario(CurrentCompanyId, true);
            GetViewBags();

            return View("Company", vm);
        }

        public ActionResult GeneralAccount()
        {
            ViewBag.ActionMenuUrl = "/Catalog/Company/GeneralAccount";
            ViewBag.ActionMenuOperation = "Write";

            ICollection<GeneralAccountVM> Result = new List<GeneralAccountVM>();
            try
            {
                var CompanyGeneralAccount = _CompanyGeneralAccountRepository.FindBy(a => a.Cat_CompanyId_FK == CurrentCompanyId).ToList();
                var items = _GeneralAccountRepository.FindBy(a => a.Active && a.CompanyGeneralAccount.Where(b => b.Cat_CompanyId_FK == CurrentCompanyId).Any());
                foreach (var item in items)
                    Result.Add(new GeneralAccountVM(item, CompanyGeneralAccount));
            }
            catch { }

            ViewBag.Account = _IComboBox.GetAccount(CurrentCompanyId, true);

            return View(Result);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult GeneralAccount(IEnumerable<GeneralAccountVM> vm)
        {
            ViewBag.ActionMenuUrl = "/Catalog/Company/GeneralAccount";
            ViewBag.ActionMenuOperation = "Write";

            try
            {
                if (ModelState.IsValid)
                {
                    _CompanyGeneralAccountRepository.DeleteWhere(a => a.Cat_CompanyId_FK == CurrentCompanyId);

                    foreach (var item in vm)
                    {
                        CompanyGeneralAccount NewCompanyGeneralAccount = new CompanyGeneralAccount();
                        NewCompanyGeneralAccount.UpdateCompanyGeneralAccount(item, CurrentCompanyId, CurrentUserId);

                        _CompanyGeneralAccountRepository.Add(NewCompanyGeneralAccount);
                    }

                    _unitOfWork.Commit();
                }
            }
            catch { }

            ViewBag.Account = _IComboBox.GetAccount(CurrentCompanyId, true);

            return View(vm);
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

        #endregion

        #region Private




        private void GetViewBags()
        {
            var cultureInfo = new CultureInfo("es-ES");
            ViewBag.Warehouse = _IComboBox.GetWarehouse(CurrentCompanyId, true);
            ViewBag.Days = Enum.GetValues(typeof(DayOfWeek))
                               .Cast<DayOfWeek>()
                               .Select(day => new SelectListItem
                               {
                                   Value = ((int)day).ToString(),
                                   Text = cultureInfo.DateTimeFormat.GetDayName(day)
                               })
                               .ToList();

            ViewBag.Group = _IComboBox.GetGroup(CurrentCompanyId, true);
            ViewBag.PO_StatusId = CbmStatusPO;
            ViewBag.SA_StatusId = CmbStatusSale;
            ViewBag.Banks = _IComboBox.GetBank(CurrentCompanyId,true);
            ViewBag.Languages = _IComboBox.GetLanguages();
            ViewBag.TaxRegime = _IComboBox.GetSatTaxRegime(true);
        }



        private IEnumerable<SelectListItem> CbmSegments
        {
            get
            {
                yield return new SelectListItem { Text = "1", Value = "1" };
                yield return new SelectListItem { Text = "2", Value = "2" };
                yield return new SelectListItem { Text = "3", Value = "3" };
                yield return new SelectListItem { Text = "4", Value = "4" };
            }
        }

        public string GeneratePassword
        {
            get
            {
                string Code = "";

                try
                {
                    var length = 14;
                    var Characters = _ParameterRepository.GetParameter("Admin", "CharactersForPassword");

                    StringBuilder res = new StringBuilder();
                    using (RNGCryptoServiceProvider rng = new RNGCryptoServiceProvider())
                    {
                        byte[] uintBuffer = new byte[sizeof(uint)];

                        while (length-- > 0)
                        {
                            rng.GetBytes(uintBuffer);
                            uint num = BitConverter.ToUInt32(uintBuffer, 0);
                            res.Append(Characters[(int)(num % (uint)Characters.Length)]);
                        }

                        Code = res.ToString();
                    }
                }
                catch { }

                return Code;
            }
        }


        private IEnumerable<SelectListItem> CfdiVersion()
        {

            

            List<SelectListItem> lst_versions = new List<SelectListItem>();

            foreach(CfdiVersion item in Enum.GetValues(typeof(CfdiVersion)))
            {
                lst_versions.Add(new SelectListItem { 
                Value=((int)item).ToString(),
                Text=item.ToString()

                });
            }

            return lst_versions;
            /*
            get
            {
                yield return new SelectListItem { Text = "3.3", Value = "3.3" };
                yield return new SelectListItem { Text = "4.0", Value = "4.0" };
                
            }*/
        }

        private IEnumerable<SelectListItem> PACs()
        {



            List<SelectListItem> lst_pacs = new List<SelectListItem>();

            foreach (PacTimbrado item in Enum.GetValues(typeof(PacTimbrado)))
            {
                lst_pacs.Add(new SelectListItem
                {
                    Value = ((int)item).ToString(),
                    Text = item.ToString()

                });
            }

            return lst_pacs;
            /*
            get
            {
                yield return new SelectListItem { Text = "3.3", Value = "3.3" };
                yield return new SelectListItem { Text = "4.0", Value = "4.0" };
                
            }*/
        }


        private IAuthenticationManager AuthenticationManager
        {
            get
            {
                return HttpContext.GetOwinContext().Authentication;
            }
        }

        #endregion

        public ActionResult AddExtraField(int Id)
        {
            try
            {
                Company Com = _CompanyRepository.GetSingle(s => s.Id == Id, i => i.ExtraField);

                ExtraField AP = new ExtraField
                {
                    Active = false,
                    Requerid = false,
                    Filter = false,
                    Sys_TypeFieldId_FK = 1,
                    Code = "",
                    Name_MX = "",
                    Name_US = "",
                    DefaultValue = "",

                    Created_Date = DateTime.Now,
                    Created_User = CurrentUserId
                };

                Com.ExtraField.Add(AP);
                _CompanyRepository.Edit(Com);
                _unitOfWork.Commit();
                return Json(1);
            }
            catch { return Json(0); }
        }


        private IEnumerable<SelectListItem> CbmStatusPO
        {
            get
            {
                yield return new SelectListItem { Text = Resource.Created, Value = "20" };
                yield return new SelectListItem { Text = Resource.InAuthorization + "1", Value = "21" };
                yield return new SelectListItem { Text = Resource.InAuthorization + "2", Value = "22" };
                yield return new SelectListItem { Text = Resource.InAuthorization + "3", Value = "23" };
                yield return new SelectListItem { Text = Resource.Authorized, Value = "24" };
                yield return new SelectListItem { Text = Resource.Rejected, Value = "25" };
                yield return new SelectListItem { Text = Resource.Cancelled, Value = "26" };

            }
        }
        private IEnumerable<SelectListItem> CmbStatusSale
        {
            get
            {
                yield return new SelectListItem { Text = Resource.Created, Value = 1.ToString() };
                yield return new SelectListItem { Text = Resource.Authorized, Value = 2.ToString() };
                yield return new SelectListItem { Text = Resource.Rejected, Value = 3.ToString() };
                yield return new SelectListItem { Text = Resource.PickingList + " " + Resource.Partial, Value = 4.ToString() };
                yield return new SelectListItem { Text = Resource.PickingList + " " + Resource.End, Value = 5.ToString() };
                yield return new SelectListItem { Text = Resource.Cancelled, Value = 7.ToString() };
                yield return new SelectListItem { Text = Resource.Suspended, Value = 8.ToString() };
            }
        }

    }
}
