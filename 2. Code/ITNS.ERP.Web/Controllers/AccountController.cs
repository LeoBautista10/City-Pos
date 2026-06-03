using Hangfire;
using ITNS.ERP.Data.Extensions;
using ITNS.ERP.Data.Infrastructure;
using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Helpers;
using ITNS.ERP.Localization;
using ITNS.ERP.Model;
using ITNS.ERP.Services;
using ITNS.ERP.Services.Notification;
using ITNS.ERP.Web.Helpers;
using ITNS.ERP.Web.Helpers.MappingEntitiesToVM;
using ITNS.ERP.Web.Identity;
using ITNS.ERP.Web.Validations.Admin;
using ITNS.ERP.Web.ViewModels.Admin;
using Microsoft.AspNet.Identity;
using Microsoft.AspNet.Identity.Owin;
using Microsoft.Owin.Security;
using Newtonsoft.Json;
using NPOI.HSSF.UserModel;
using NPOI.SS.UserModel;
using NPOI.XSSF.UserModel;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.Entity;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net;
using System.Runtime.Serialization.Json;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;
using System.Web.SessionState;

namespace ITNS.ERP.Controllers
{
    [Authorize]
    public class AccountController : Controller
    {

        #region Members
        //public UserManager<ApplicationUser, int> UserManager { get; private set; }
        private readonly ApplicationUserManager _UserManager;
        private readonly ApplicationSignInManager _SignInManager;
        private readonly IEntityBaseRepository<User> _UserRepository;
        private readonly IEntityBaseRepository<Roles> _RolesRepository;
        private readonly IEntityBaseRepository<UserRole> _UserRoleRepository;
        private readonly IEntityBaseRepository<UserCompanyStructure> _UserCompanyStructureRepository;
        private readonly IEntityBaseRepository<Company> _CompanyRepository;
        private readonly IEntityBaseRepository<Parameter> _ParameterRepository;
        private readonly IEntityBaseRepository<Currency> _CurrencyRepository;
        private readonly IEntityBaseRepository<ErrorLog> _ErrorLogRepository;
        protected readonly IComboBox _IComboBox;
        private readonly INotificationServices _NotificationServices;
        protected readonly IUnitOfWork _UnitOfWork;
        private readonly PolicyService _IPolicyService;
        private readonly IEntityBaseRepository<CFDI_Invoice> _CFDI_InvoiceReporistory;
        private readonly IEntityBaseRepository<UserInCharge> _UsersInChargeRepository;
        private readonly IEntityBaseRepository<CompanyStructure> _CompanyStructureRepository;
        private readonly IEntityBaseRepository<UserGroup> _UserGroupRepository;
        private readonly IEntityBaseRepository<Warehouse> _WarehouseRepository;
        private readonly IEntityBaseRepository<Plaza> _PlazaRepository;
        private readonly IEntityBaseRepository<Zone> _ZoneRepository;
        private readonly Sqids.SqidsEncoder _sqids;
        private readonly IEntityBaseRepository<RolesByTime> _RolesByTimeRepository;
        #endregion

        #region Constructor

        public AccountController(
              IEntityBaseRepository<User> UserRepository
            , IEntityBaseRepository<Roles> RolesRepository
            , IEntityBaseRepository<UserRole> UserRoleRepository
            , IEntityBaseRepository<UserCompanyStructure> UserCompanyStructureRepository
            , IEntityBaseRepository<Company> CompanyRepository
            , IEntityBaseRepository<Parameter> ParameterRepository
            , IEntityBaseRepository<Currency> CurrencyRepository
            , IEntityBaseRepository<ErrorLog> ErrorLogRepository
            , PolicyService IPolicyService
            , IEntityBaseRepository<CFDI_Invoice> CFDI_InvoiceReporistory
            , IEntityBaseRepository<UserInCharge> UsersInChargeRepository
            , IEntityBaseRepository<CompanyStructure> CompanyStructureRepository
            , IEntityBaseRepository<UserGroup> UserGroupRepository
            , IEntityBaseRepository<Warehouse> WarehouseRepository
            , IEntityBaseRepository<Plaza> PlazaRepository
            , IEntityBaseRepository<Zone> ZoneRepository
            , IComboBox IComboBox
            , INotificationServices NotificationServices
            , IUnitOfWork unitOfWork
            , Sqids.SqidsEncoder sqids
            , ApplicationUserManager userManager
            , ApplicationSignInManager signInManager
            , IEntityBaseRepository<RolesByTime> ReleByTimeRepository
            )
        //: this(new UserManager<ApplicationUser, int>(new UserStore<ApplicationUser, CustomRole, int,
        //    CustomUserLogin, CustomUserRole, CustomUserClaim>(new ApplicationDbContext())))
        {
            _RolesRepository = RolesRepository;
            _UserRepository = UserRepository;
            _UserRoleRepository = UserRoleRepository;
            _UserCompanyStructureRepository = UserCompanyStructureRepository;
            _CompanyRepository = CompanyRepository;
            _CurrencyRepository = CurrencyRepository;
            _ParameterRepository = ParameterRepository;
            _IComboBox = IComboBox;
            _NotificationServices = NotificationServices;
            _UnitOfWork = unitOfWork;
            _ErrorLogRepository = ErrorLogRepository;

            _IPolicyService = IPolicyService;
            _CFDI_InvoiceReporistory = CFDI_InvoiceReporistory;
            _UsersInChargeRepository = UsersInChargeRepository;
            _CompanyStructureRepository = CompanyStructureRepository;
            _UserGroupRepository = UserGroupRepository;
            _WarehouseRepository = WarehouseRepository;
            _PlazaRepository = PlazaRepository;
            _ZoneRepository = ZoneRepository;

            _sqids = sqids;
            _UserManager = userManager;
            _SignInManager = signInManager;

            _UserManager.RegisterTwoFactorProvider("Email Code", new EmailTokenProvider<ApplicationUser, int>
            {
                Subject = "Security Code",
                BodyFormat = "{0}"
            });
            _RolesByTimeRepository = ReleByTimeRepository;
        }

        //public AccountController(UserManager<ApplicationUser, int> userManager)
        //{
        //    UserManager = userManager;
        //}

        public ApplicationSignInManager SignInManager
        {
            get
            {
                //return _SignInManager ?? HttpContext.GetOwinContext().Get<ApplicationSignInManager>();
                return _SignInManager ?? HttpContext.GetOwinContext().Get<ApplicationSignInManager>();
            }

        }

        public ApplicationUserManager UserManager
        {
            get
            {
                //return _UserManager ?? HttpContext.GetOwinContext().GetUserManager<ApplicationUserManager>();
                return _UserManager ?? HttpContext.GetOwinContext().GetUserManager<ApplicationUserManager>();
            }

        }

        #endregion

        #region Actions

        #region Login, Logoff

        [AllowAnonymous]
        //[OutputCache(Duration = 28800, VaryByParam = "none", Location = OutputCacheLocation.Server)]
        public ActionResult Login(string ReturnUrl)
        {
 
            ViewBag.ReturnUrl = ReturnUrl;
            DefaultConfigLoginView();
            return View();
        }

        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Login(LoginViewModel model, string ReturnUrl)
        { 
            if (ReturnUrl == "/" || ReturnUrl == "" || ReturnUrl == null)
                ReturnUrl = "";

            if (!ModelState.IsValid)
                goto _return;

            

            var resultLogin = await _SignInManager.PasswordSignInAsync(model.UserName, model.Password, model.KeepMeSignedIn, shouldLockout: true);

            var UserData = await _UserManager.FindAsync(model.UserName, model.Password);
            int? UserId = UserData?.Id;

            #region Validar si es telefono
            bool Phone = false;
            if (model.navigator_userAgent.Contains("Android") || model.navigator_userAgent.Contains("iPhone")
                || model.navigator_userAgent.Contains("iPad") || model.navigator_userAgent.Contains("iPod")
                || model.navigator_userAgent.Contains("Windows Phone"))
            {
                Phone = true;
            }

            if (UserData != null)
            {
                if (Phone && UserData.LockedCellPhone)
                {
                    AuthenticationManager.SignOut(DefaultAuthenticationTypes.ApplicationCookie);
                    LogOffSession();
                    ModelState.AddModelError("UserName", "Este tipo de dispositivo no tiene permitido conectarse al sistema");
                    return View(model);
                }
            } 
            #endregion

            switch (resultLogin)
            {
                
                case SignInStatus.Success:

                    var RolesByUser = UserData.Roles.Select(a => a.RoleId);
                    var RolesWithTimeLogin = _RolesByTimeRepository.FindBy(a => RolesByUser.Contains(a.RolesId_Fk)).ToList();
                     if (RolesWithTimeLogin.Any())
                    {
                        var StartTimeData = RolesWithTimeLogin.Select(a => a.StartTime).OrderBy(a=>a.Hour).Min();
                        var EndTimeData= RolesWithTimeLogin.Select(a => a.EndTime).OrderBy(a => a.Hour).Max();

                        TimeSpan StartTime = new TimeSpan(StartTimeData.Hour, 0, 0); 
                        TimeSpan EndTime = new TimeSpan(EndTimeData.Hour, 0, 0); 
                        TimeSpan now = DateTime.Now.TimeOfDay;

                        bool OnTime = (now > StartTime) && (now < EndTime);

                        if (!OnTime)
                        {
                            _SignInManager.AuthenticationManager.SignOut(DefaultAuthenticationTypes.ApplicationCookie);
                            LogOffSession();
                            ModelState.AddModelError("Password", "Ingresando fuera de horario laboral");
                            goto _return;
                        }
                      
                    }
                    
                    await SignInAsync(UserData, model.KeepMeSignedIn);
                    
                    if (UserData.TwoFactorEnabled && !UserData.EmailConfirmed)
                    { 
                        AuthenticationManager.SignOut(DefaultAuthenticationTypes.ApplicationCookie);
                        LogOffSession();
                        ModelState.AddModelError("Password", "La cuenta  no ha sido validada, Le hemos enviado un correo con los pasos a seguir..");
                        SendEmailConfirmation(UserData.Id, UserData.Email, string.Format("{0} {1}", UserData.Name, UserData.LastName));
                        return View(model); 
                    } 
                    try
                    {
                        SyncCurrencyInvoices();
                        CheckPolizeCancelInvoices();
                    }
                    catch { }
                     
                    var userCias = _UserCompanyStructureRepository.FindBy(a => a.Admin_UserId_FK == UserId && a.CompanyStructure.Company.Active==true).ToList();

                    if (userCias == null || userCias.Count == 0)
                        return RedirectToAction("Create", "Company", new { ReturnUrl, Area = "Catalog" });

                    if (userCias.Count == 1)
                    {
                       var Language = userCias.First().CompanyStructure.Company.CompanySystemAlteration.DefaultLanguaje.GetDisplayName();
                        SetDefeaultLanguage(Language);
                        

                        if (ReturnUrl == "/" || ReturnUrl == "" || ReturnUrl == null || ReturnUrl.Contains("LogOff"))
                            return Redirect("/Home/Index");
                        else
                            return Redirect(ReturnUrl);
                    }
                    else
                    {
                        LogOffSession();//Delete any existing sessions   
                        SetSessionId(System.Web.HttpContext.Current, CreateSessionId(System.Web.HttpContext.Current));
                        return RedirectToAction("SelectCompany", "Account", new { ReturnUrl, Area = "" });
                    }
                case SignInStatus.LockedOut:
                    ModelState.AddModelError("Password", Resource.UserBlocked);
                    return View(model);
                case SignInStatus.RequiresVerification:
                    CheckPolizeCancelInvoices();
                    if (!UserData.EmailConfirmed)
                    { 
                        // AuthenticationManager.SignOut(DefaultAuthenticationTypes.ApplicationCookie);
                        _SignInManager.AuthenticationManager.SignOut(DefaultAuthenticationTypes.ApplicationCookie);
                        LogOffSession();
                        ModelState.AddModelError("Password", "La cuenta  no ha sido validada, Le hemos enviado un correo con los pasos a seguir..");
                        SendEmailConfirmation(UserData.Id, UserData.Email, string.Format("{0} {1}", UserData.Name, UserData.LastName));
                        return View(model);

                    }
                    

                    return RedirectToAction("LoginTwoStep", new { returnUrl = ReturnUrl, RememberMe = model.KeepMeSignedIn });

                case SignInStatus.Failure:
                default:
                    //ModelState.AddModelError("", "Invalid login attempt.");
                    ModelState.AddModelError("Password", Resource.InvalidUsernamePassword);
                    return View(model);
            } 
         


        _return:
            DefaultConfigLoginView();
            return View(model);
        }

        [AllowAnonymous]
        public ActionResult SelectCompany(string ReturnUrl)
        {
            ViewBag.ReturnUrl = ReturnUrl;
            ViewBag.Company = _IComboBox.GetUserCompany(CurrentUserId);

            if (_IComboBox.GetUserCompany(CurrentUserId).Count() == 0)
                return RedirectToAction("Create", "Company", new { Area = "Catalog" });
            return View();
        }

        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public ActionResult SelectCompany(int CompanyId, string ReturnUrl)
        {


            if (User != null)
            {
                _SignInManager.AuthenticationManager.SignOut(DefaultAuthenticationTypes.ExternalCookie);

                var company = _CompanyRepository.GetSingle(a => a.Id == CompanyId);
                ClaimsIdentity identity = User.Identity.SetCompany(CompanyId);
                if (company != null)
                {
                    bool ZeroRate = company.CompanySystemAlteration.ZeroRate == true ? company.CompanySystemAlteration.ZeroRateDefault : company.CompanySystemAlteration.ZeroRate;
                    string _DateFormat = company.CompanySystemAlteration.DateFormatt;
                    _DateFormat = (string.IsNullOrEmpty(_DateFormat) ? "yyyy-MM-dd" : _DateFormat);
                    User.Identity.SetCompany(CompanyId);
                    User.Identity.SetFormatDate(_DateFormat);
                    User.Identity.SetCfdiVersion(company.CompanySystemAlteration.CurrentCfdiVersion, CompanyId, ZeroRate, _DateFormat);

                    if (company.CompanySystemAlteration.ChangePasswordsFromTimeToTime)
                        User.Identity.SetRequireChangePassword(_UserRepository.GetSingle(a => a.Id == CurrentUserId).PasswordChangeRequired);
                    
                }
                 

                _SignInManager.AuthenticationManager.SignIn(new AuthenticationProperties() { IsPersistent = true }, identity);
                //AuthenticationManager.SignIn(new AuthenticationProperties() { IsPersistent = false }, identity);


                var Language = company.CompanySystemAlteration.DefaultLanguaje.GetDisplayName();
                SetDefeaultLanguage(Language);

                if (ReturnUrl == "/" || ReturnUrl == "" || ReturnUrl == null || ReturnUrl.Contains("LogOff"))
                    return Redirect("/Home/Index");
                else
                    return Redirect(ReturnUrl);
            }

            ViewBag.Company = _IComboBox.GetUserCompany(CurrentUserId);

            return Redirect("CompanyS");
        }

        [AllowAnonymous]
        public async Task<ActionResult> LoginTwoStep(string returnUrl)
        {


            TwoFactor twoFactor;
            try
            {
                
                var userId = await _SignInManager.GetVerifiedUserIdAsync();
                if (userId == 0)
                {
                    return RedirectToAction("ErrorGotoLogin", "Error", new { Area = "" });

                }

                var user = _UserManager.FindById(userId);

                var userFactors = await _UserManager.GetValidTwoFactorProvidersAsync(userId);

                var factorOptions = userFactors.Select(purpose => new SelectListItem { Text = purpose, Value = purpose }).ToList();

                var token = await _UserManager.GenerateTwoFactorTokenAsync(userId, "Email Code");

                bool emailResponse = _NotificationServices.SendToken2AF(user.Email, string.Format("{0} {1}", user.Name, user.LastName), token);

                twoFactor = new TwoFactor
                {
                    ReturnUrl = returnUrl
                };
            }
            catch (Exception e)
            {
                Console.WriteLine("xxx");
                throw;
            }
            return View(twoFactor);
        }

        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> LoginTwoStep(TwoFactor twoFactor)
        {
            if (!ModelState.IsValid)
            {

                return View(twoFactor); ;
            }

            var userId = await _SignInManager.GetVerifiedUserIdAsync();
            if (userId == 0)
                return RedirectToAction("Login");
            


            var result = await _SignInManager.TwoFactorSignInAsync("Email Code", twoFactor.TwoFactorCode, twoFactor.RememberBrowser, twoFactor.RememberBrowser);


            switch (result)
            {
                case SignInStatus.Success:
                  

                    var userData = await _UserManager.FindByIdAsync(userId);
                    LogOffSession();//Delete any existing sessions   
                    SetSessionId(System.Web.HttpContext.Current, CreateSessionId(System.Web.HttpContext.Current));
                    

                    _UserManager.ResetAccessFailedCount(userId);


                    await SignInAsync(userData, twoFactor.RememberBrowser);

                    

                    var _User = await _UserRepository.FindBy(a => a.Id == userId)
                                                    .Include(a => a.CompanyStructure)
                                                    .AsNoTracking()
                                                    .FirstOrDefaultAsync();



                    var Companies = _User.UserCompanyStructure.Where(w=> w.CompanyStructure.Company.Active==true).GroupBy(a => a.CompanyStructure.Cat_CompanyId_FK).ToList();


                    if (Companies.Count > 1)
                    {
                        LogOffSession();//Delete any existing sessions   
                        var newSessionId = CreateSessionId(System.Web.HttpContext.Current); //Create a new SessionId
                        SetSessionId(System.Web.HttpContext.Current, newSessionId);

                        return RedirectToAction("SelectCompany", "Account", new { twoFactor.ReturnUrl, Area = "" });
                    }


                    if (twoFactor.ReturnUrl == "/" || string.IsNullOrEmpty(twoFactor.ReturnUrl) || twoFactor.ReturnUrl.Contains("LogOff"))
                        return Redirect("/Home/Index");
                    else
                        return Redirect(twoFactor.ReturnUrl);



                case SignInStatus.LockedOut:
                    return View("Lockout");
                case SignInStatus.Failure:
                default:

                    var isLocket = await _UserManager.IsLockedOutAsync(userId);
                    
                
                    
                    var xd = _UserManager.GetLockoutEnabled(userId);
                    if (_UserManager.SupportsUserLockout && xd)
                    {

                        var userDataToLock = await _UserManager.FindByIdAsync(userId);
                        userDataToLock.AccessFailedCount += 1;
                    }
                    ModelState.AddModelError("TwoFactorCode", "Token Invalido");
                    return View(twoFactor);
            }





        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult LogOff()
        {
            _SignInManager.AuthenticationManager.SignOut(DefaultAuthenticationTypes.ApplicationCookie);
            //AuthenticationManager.SignOut(DefaultAuthenticationTypes.ApplicationCookie);

            LogOffSession();
            return RedirectToAction("Login", "Account", new { Area = "" });
        }

        #endregion

        #region Account

        [CustomActionFilter]
        public ActionResult Users()
        {
            ICollection<RegisterViewModel> Result = new List<RegisterViewModel>();
            ViewBag.ActionMenuUrl = "/Account/Users";
            ViewBag.ActionMenuOperation = "Detail";

            try
            {
                foreach (var item in _UserRepository.GetAll())
                    Result.Add(new RegisterViewModel(item, true));
            }
            catch { }

            ViewBag.Company = _IComboBox.GetCompany(true);
            ViewBag.TypeUser = CmbTypeUser;
            return View(Result);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [CustomActionFilter]
        public ActionResult Users(int? CompanyId, int? TypeUser, bool? Foreign)
        {

            //////ViewBag.ActionMenuUrl = "/Account/Users";  
            //////ViewBag.ActionMenuOperation = "Detail";

            ICollection<RegisterViewModel> Result = new List<RegisterViewModel>();
            try
            {


                //var Users = _UserRepository.GetAll()
                //                    .Where(m =>
                //                    (CompanyId == null ||
                //         m.UserCompanyStructure.Any(b => b.CompanyStructure.Cat_CompanyId_FK == CompanyId) && (_System == null || m.Locked == _System)))
                //                    .OrderBy(a => a.Name);

                var Users = _UserRepository.GetAll()
                    .Where(a =>
                        (CompanyId == null || a.UserCompanyStructure.Any(b => b.CompanyStructure.Cat_CompanyId_FK == CompanyId))
                        && (TypeUser == null || a.Admin_User_TypeId_FK == TypeUser.Value)
                        && (Foreign == null || a.Locked == Foreign))

                     .OrderBy(a => a.Name);

                foreach (var item in Users)
                    Result.Add(new RegisterViewModel(item, true));
                //Result.Add(new RegisterViewModel(item));
            }
            catch { }


            ViewBag.Company = _IComboBox.GetCompany(true);
            ViewBag.TypeUser = CmbTypeUser;

            return View(Result);
        }

        [CustomActionFilter]
        public ActionResult Create()
        {


            ViewBag.Convenios = _IComboBox.GetConvenios(CurrentCompanyId, true);
            ViewBag.Title = Resource.New + " " + Resource.User;
            ViewBag.Action = "Create";

            ViewBag.Role = _IComboBox.GetRoles();
            ViewBag.CompanyStructure = _IComboBox.GetCompanyStructure(null);
            ViewBag.Warehouse = _IComboBox.GetWarehouse(null, true);
            ViewBag.Group = _IComboBox.GetGroup(CurrentCompanyId, true);
            ViewBag.Plaza = _IComboBox.GetPlaza(CurrentCompanyId, true);
            ViewBag.Zone = _IComboBox.GetZone(CurrentCompanyId, true);

            ViewBag.ActionMenuUrl = "/Account/Users";
            ViewBag.ActionMenuOperation = "Write";
            ViewBag.Users = _IComboBox.GetUserByCompany(CurrentCompanyId);
            ViewBag.SystemRole = _IComboBox.GetRoles(true, null);
            ViewBag.TypeUser = CmbTypeUser;
            ViewBag.isThisUserAnAdmin = User.IsInRole("Admin");
            var CompanyData= _CompanyRepository.GetSingle(x => x.Id == CurrentCompanyId);

            ViewBag.Credit = CompanyData.CompanySystemAlteration.Credit;
            ViewBag.POS = CompanyData.CompanyConfigPOS != null;
            RegisterViewModel vm = new RegisterViewModel()
            {
                Credit = CompanyData.CompanySystemAlteration.Credit
            };

            if (!User.IsInRole("Admin"))
                vm.UserTypeId = 1;


            return View("User", vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [CustomActionFilter]
        public ActionResult Create(RegisterViewModel vm)
        {
            if (_UserRepository.UserNameExists(vm.UserName, null))
                ModelState.AddModelError("UserName", Resource.UsernameExists);

            if (ModelState.IsValid)
            {
                try
                {
                    var user = new ApplicationUser()
                    {
                        UserName = vm.UserName
                        , Email = vm.Email
                        , Name = vm.Name
                        , LastName = vm.LastName
                        , PhoneNumber = vm.Phone
                        , CellPhone = vm.CellPhone
                        , CURP = vm.CURP
                        , Admin_User_TypeId_FK = (User.IsInRole("Admin") ? vm.UserTypeId.Value : 1)
                        , Created_User = CurrentUserId
                        , Created_Date = DateTime.Now
                        , LockoutEnabled = vm.Locked
                        , Cat_PlazaId_FK = vm.Cat_PlazaId_FK
                        , Cat_ZoneId_FK = vm.Cat_ZoneId_FK
                        , WHS_WarehouseId_FK = vm.WarehouseId.Value
                        , TwoFactorEnabled = vm.TwoFactorEnabled
                       , SalesClerkId = vm.SalesClerkId
                       , LockedCellPhone = vm.LockedCellPhone
                       , NoEmployee = vm.NoEmployee
                       , UserBranch = vm.UserBranch
                    };

                    string Password = (vm.FromClone ? "123456" : GeneratePassword);

                    var result = UserManager.Create(user, Password);

                    if (result.Succeeded)
                    {

                        foreach (var r in vm.RoleIds)
                        {
                            UserRole ur = new UserRole
                            {
                                Admin_RoleId_FK = r
                                , Admin_UserId_FK = user.Id
                            };
                            _UserRoleRepository.Add(ur);
                        }

                        foreach (var i in vm.CompanyIds)
                        {
                            UserCompanyStructure CU = new UserCompanyStructure
                            {
                                Admin_UserId_FK = user.Id
                                , Cat_CompanyStructureId_FK = i
                                , Created_User = 1
                                , Created_Date = DateTime.Now
                            };
                            _UserCompanyStructureRepository.Add(CU);
                        }

                        if (vm.UserInCharge != null)
                        {
                            foreach (var item in vm.UserInCharge)
                            {
                                _UsersInChargeRepository.Add(new UserInCharge()
                                {
                                    UserParentId_FK = user.Id,
                                    UserChildId_Fk = item,
                                    Created_Date = DateTime.Now,
                                    Created_User = CurrentUserId
                                });
                            }
                        }
                        if (vm.GroupIds != null)
                        {
                            foreach (var j in vm.GroupIds)
                            {
                                UserGroup ug = new UserGroup
                                {
                                    Admin_UserId_FK = user.Id,
                                    Tb_Cat_GroupId_FK = j,
                                    Created_User = CurrentUserId,
                                    Created_Date = DateTime.Now,
                                };
                                _UserGroupRepository.Add(ug);
                            }
                        }


                        _UnitOfWork.Commit();
                        UserManager.SetTwoFactorEnabled(user.Id, vm.TwoFactorEnabled);

                        _NotificationServices.NewUser(user.Id, Password);

                        return RedirectToAction("Users");
                    }
                    else
                        AddErrors(result);
                }
                catch { ModelState.AddModelError("", Resource.AnUnexpectedError); }
            }

            ViewBag.Title = Resource.New + " " + Resource.User;
            ViewBag.Action = "Create";

            ViewBag.Role = _IComboBox.GetRoles();
            ViewBag.CompanyStructure = _IComboBox.GetCompanyStructure(null);
            ViewBag.Warehouse = _IComboBox.GetWarehouse(null, true);
            ViewBag.Group = _IComboBox.GetGroup(CurrentCompanyId, true);

            ViewBag.ActionMenuUrl = "/Account/Users";
            ViewBag.ActionMenuOperation = "Write";
            ViewBag.Users = _IComboBox.GetUserByCompany(CurrentCompanyId);
            ViewBag.SystemRole = _IComboBox.GetRoles(true, null);
            ViewBag.TypeUser = CmbTypeUser;
            ViewBag.isThisUserAnAdmin = User.IsInRole("Admin");
            ViewBag.Plaza = _IComboBox.GetPlaza(CurrentCompanyId, true);
            ViewBag.Zone = _IComboBox.GetZone(CurrentCompanyId, true);
            

            var CompanyData = _CompanyRepository.GetSingle(x => x.Id == CurrentCompanyId);
            ViewBag.Credit = CompanyData.CompanySystemAlteration.Credit;
            ViewBag.POS = CompanyData.CompanyConfigPOS != null;

            return View("User", vm);
        }


        [CustomActionFilter]
        public ActionResult Clone(int Id)
        {
            ViewBag.ActionMenuUrl = "/Account/Users";
            ViewBag.ActionMenuOperation = "Edit";

            try
            {

                var UpdateUser = _UserRepository.FindBy(a => a.Id == Id).First();
                if (UpdateUser == null)
                    return RedirectToAction("Index");
                var CompanyData = _CompanyRepository.GetSingle(x => x.Id == CurrentCompanyId);
                RegisterViewModel vm = new RegisterViewModel(UpdateUser)
                {
                    Credit = CompanyData.CompanySystemAlteration.Credit
                };

                vm.UserName = "";
                vm.Name = "";
                vm.FullName = "";
                vm.LastName = "";
                vm.Email = "";
                vm.Phone = "";
                vm.CellPhone = "";
                vm.NoEmployee = "";
                vm.Id = 0;
                vm.FromClone = true;
                ViewBag.Title = Resource.Clone + " " + Resource.User + ": " + vm.UserName;
                ViewBag.Action = "Create";

                ViewBag.Role = _IComboBox.GetRoles();
                ViewBag.CompanyStructure = _IComboBox.GetCompanyStructure(null);
                ViewBag.Warehouse = _IComboBox.GetWarehouse(null, true);
                ViewBag.Group = _IComboBox.GetGroup(CurrentCompanyId, true);
                ViewBag.Users = _IComboBox.GetUserByCompany(CurrentCompanyId);
                ViewBag.SystemRole = _IComboBox.GetRoles(true, null);
                ViewBag.TypeUser = CmbTypeUser;
                ViewBag.isThisUserAnAdmin = User.IsInRole("Admin");
                ViewBag.Plaza = _IComboBox.GetPlaza(CurrentCompanyId, true);
                ViewBag.Zone = _IComboBox.GetZone(CurrentCompanyId, true);
                
                ViewBag.Convenios = _IComboBox.GetConvenios(CurrentCompanyId, true);
                
                ViewBag.Credit = CompanyData.CompanySystemAlteration.Credit;
                ViewBag.POS = CompanyData.CompanyConfigPOS != null;

                return View("User", vm);
            }
            catch { return RedirectToAction("Index"); }
        }

        [CustomActionFilter]
        public ActionResult Edit(int Id)
        {
            ViewBag.ActionMenuUrl = "/Account/Users";
            ViewBag.ActionMenuOperation = "Edit";

            try
            {

                var UpdateUser = _UserRepository.FindBy(a => a.Id == Id).First();
                if (UpdateUser == null)
                    return RedirectToAction("Index");

                var CompanyData = _CompanyRepository.GetSingle(x => x.Id == CurrentCompanyId);

                RegisterViewModel vm = new RegisterViewModel(UpdateUser)
                {
                    TwoFactorEnabled = UserManager.GetTwoFactorEnabled(Id),
                    Credit = CompanyData.CompanySystemAlteration.Credit
                };

                ViewBag.Title = Resource.Edit + " " + Resource.User + ": " + vm.UserName;
                ViewBag.Action = "Edit";

                ViewBag.Role = _IComboBox.GetRoles();
                ViewBag.CompanyStructure = _IComboBox.GetCompanyStructure(null);
                ViewBag.Warehouse = _IComboBox.GetWarehouse(null, true);
                ViewBag.Group = _IComboBox.GetGroup(CurrentCompanyId, true);
                ViewBag.Users = _IComboBox.GetUserByCompany(CurrentCompanyId);
                ViewBag.SystemRole = _IComboBox.GetRoles(true, null);
                ViewBag.TypeUser = CmbTypeUser;
                ViewBag.isThisUserAnAdmin = User.IsInRole("Admin");
                ViewBag.Zone = _IComboBox.GetZone(CurrentCompanyId, true);
                ViewBag.Plaza = _IComboBox.GetPlaza(CurrentCompanyId, true);
                ViewBag.Convenios = _IComboBox.GetConvenios(CurrentCompanyId, true);
                
                ViewBag.Credit = CompanyData.CompanySystemAlteration.Credit;
                ViewBag.POS = CompanyData.CompanyConfigPOS != null;

                return View("User", vm);
            }
            catch { return RedirectToAction("Index"); }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [CustomActionFilter]
        public ActionResult Edit(RegisterViewModel vm)
        {
            ViewBag.ActionMenuUrl = "/Account/Users";
            ViewBag.ActionMenuOperation = "Edit";
            try
            {
                var UpdateUser = _UserRepository.FindBy(a => a.Id == vm.Id).FirstOrDefault();
                if (UpdateUser == null)
                    return RedirectToAction("Index");

                if (ModelState.IsValid)
                {
                    _UsersInChargeRepository.DeleteWhere(a => a.UserParentId_FK == vm.Id);
                    _UserRoleRepository.DeleteWhere(w => w.Admin_UserId_FK == vm.Id);
                    _UserCompanyStructureRepository.DeleteWhere(w => w.Admin_UserId_FK == vm.Id);
                    _UserGroupRepository.DeleteWhere(w => w.Admin_UserId_FK == vm.Id);

                    UpdateUser.UpdateUser(vm, UpdateUser.Id, CurrentUserId);
                    if (User.IsInRole("Admin"))
                    {
                        UpdateUser.UserName = vm.UserName;
                    }
                    _UserManager.SetTwoFactorEnabled(vm.Id.Value, vm.TwoFactorEnabled);
                    _UserManager.SetLockoutEnabled(vm.Id.Value, vm.Locked);
                   
                    
                    
                    if (User.IsInRole("Admin"))
                        UpdateUser.Admin_User_TypeId_FK = vm.UserTypeId.Value;

                    _UnitOfWork.Commit();

                    if (vm.Locked)
                    {
                        //if (!UserManager.IsLockedOut(vm.Id.Value))}
                        _UserManager.SetLockoutEndDate(vm.Id.Value, DateTime.Now.AddYears(15));
                    }
                    else
                    {
                        _UserManager.SetLockoutEndDate(vm.Id.Value, DateTime.Now.AddDays(-1));
                    }

                    _UnitOfWork.Commit();
                    return RedirectToAction("Users");
                }

            }
            catch
            {
                ModelState.AddModelError("", Resource.AnUnexpectedError);
            }

            ViewBag.Title = Resource.Edit + " " + Resource.User + ": " + vm.UserName;
            ViewBag.Action = "Edit";

            ViewBag.Role = _IComboBox.GetRoles();
            ViewBag.CompanyStructure = _IComboBox.GetCompanyStructure(null);
            ViewBag.Warehouse = _IComboBox.GetWarehouse(null, true);
            ViewBag.Group = _IComboBox.GetGroup(CurrentCompanyId, true);
            ViewBag.Users = _IComboBox.GetUserByCompany(CurrentCompanyId);
            ViewBag.SystemRole = _IComboBox.GetRoles(true, null);
            ViewBag.TypeUser = CmbTypeUser;
            ViewBag.isThisUserAnAdmin = User.IsInRole("Admin");
            ViewBag.Plaza = _IComboBox.GetPlaza(CurrentCompanyId, true);
            ViewBag.Zone = _IComboBox.GetZone(CurrentCompanyId, true);
            ViewBag.Convenios = _IComboBox.GetConvenios(CurrentCompanyId, true);

            var CompanyData = _CompanyRepository.GetSingle(x => x.Id == CurrentCompanyId);
            ViewBag.Credit = CompanyData.CompanySystemAlteration.Credit;
            ViewBag.POS = CompanyData.CompanyConfigPOS != null;

            return View("User", vm);
        }

        [CustomActionFilter]
        public ActionResult UserProfile()
        {
            var UpdateUser = _UserRepository.GetSingle(a => a.Id == CurrentUserId);
            if (UpdateUser == null)
                return RedirectToAction("Index", "Home", null);

            RegisterViewModel Model = new RegisterViewModel(UpdateUser);
            List<int> CompID = _UserCompanyStructureRepository
                .FindBy(s =>
                    s.Admin_UserId_FK == CurrentUserId
                    && s.CompanyStructure.Company.Active==true
                )
                .GroupBy(a => a.CompanyStructure.Cat_CompanyId_FK)
                .Select(s => s.Key).ToList();

            List<Company> company = _CompanyRepository.GetAll().Where(s => CompID.Contains(s.Id)).ToList();
            foreach (var c in company)
            {
                ViewBag.Companys = c.Name + " , " + ViewBag.Companys;
            }

            return View(Model);
        }

        public ActionResult Upload()
        {
            try
            {
                string DefaultPath = Path.Combine(CurrentPathFiles, "Admin/UserImagen/");

                for (int i = 0; i < Request.Files.Count; i++)
                {
                    if (!Directory.Exists(DefaultPath))
                        Directory.CreateDirectory(DefaultPath);

                    User User = _UserRepository.GetSingle(s => s.Id == CurrentUserId);
                    if (User.UserImagenPath != null && User.UserImagenPath != "")
                    {
                        string OldPhysicalPath = Path.Combine(DefaultPath, User.UserImagenPath);
                        if (System.IO.File.Exists(OldPhysicalPath))
                            System.IO.File.Delete(OldPhysicalPath);
                    }

                    HttpPostedFileBase file = Request.Files[i];
                    int fileSize = file.ContentLength;
                    string fileName = file.FileName;
                    string mimeType = file.ContentType;
                    System.IO.Stream fileContent = file.InputStream;
                    string NewPhysicalPath = Path.Combine(DefaultPath, fileName);
                    file.SaveAs(NewPhysicalPath);

                    User us = _UserRepository.GetSingle(s => s.Id == CurrentUserId);
                    User.UserImagenPath = fileName;
                    User.Modified_Date = DateTime.Now;
                    User.Modified_User = CurrentUserId;
                    _UserRepository.Edit(User);
                    _UnitOfWork.Commit();
                }
                return Content("success", "text/plain");
            }
            catch
            { return Content("error", "text/plain"); }
        }

        public ActionResult CreateCI()
        {
            ViewBag.Title = string.Format("Carga inicial {0}", Resource.Users);
            ViewBag.Action = "CreateCI";
            ViewBag.FileName = "Layout_CI_usurios";
            return View("CreateCI");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult CreateCI(HttpPostedFileBase FileUpload)
        {

            #region Read Excel



            string FileExtension = "";
            if (FileUpload == null)
                ModelState.AddModelError("", Resource.YouMustSelectAFile);
            else
            {
                FileExtension = Path.GetExtension(FileUpload.FileName);
                if (FileExtension != ".xls" && FileExtension != ".xlsx")
                    ModelState.AddModelError("", Resource.ExcelError);
            }
            List<RegisterViewModel> LstUsers = new List<RegisterViewModel>();


            #region preparingData
            ISheet sheet_ItemUsers;

            if (FileExtension == ".xls")
            {
                HSSFWorkbook hssfwb = new HSSFWorkbook(FileUpload.InputStream);
                sheet_ItemUsers = hssfwb.GetSheetAt(0);//GetSheet("Layout Users");
            }
            else
            {
                XSSFWorkbook hssfwb = new XSSFWorkbook(FileUpload.InputStream);
                sheet_ItemUsers = hssfwb.GetSheetAt(0);//.GetSheet("Layout Users");
            }

            #endregion

            #region GetInfo
            for (int row = 1; row < sheet_ItemUsers.LastRowNum + 1; row++)
            {
                int _Index = 0;

                try
                {
                    if (sheet_ItemUsers.GetRow(row) != null)
                    {
                        string indx = Utilities.ValidateTextCellNPOI(sheet_ItemUsers.GetRow(row).GetCell(0));

                        if (string.IsNullOrEmpty(indx))
                            break;

                        _Index = int.Parse(indx);

                        string UserName = Utilities.ValidateTextCellNPOI(sheet_ItemUsers.GetRow(row).GetCell(1));
                        string Name = Utilities.ValidateTextCellNPOI(sheet_ItemUsers.GetRow(row).GetCell(2));
                        string LastName = Utilities.ValidateTextCellNPOI(sheet_ItemUsers.GetRow(row).GetCell(3));
                        string Email = Utilities.ValidateTextCellNPOI(sheet_ItemUsers.GetRow(row).GetCell(4));
                        string Phone = Utilities.ValidateTextCellNPOI(sheet_ItemUsers.GetRow(row).GetCell(5));
                        string CellPhone = Utilities.ValidateTextCellNPOI(sheet_ItemUsers.GetRow(row).GetCell(6));

                        string WarehouseCode = Utilities.ValidateTextCellNPOI(sheet_ItemUsers.GetRow(row).GetCell(7));
                        string CodigoPlaza = Utilities.ValidateTextCellNPOI(sheet_ItemUsers.GetRow(row).GetCell(8));
                        string CodigoZona = Utilities.ValidateTextCellNPOI(sheet_ItemUsers.GetRow(row).GetCell(9));
                        string UserRol = Utilities.ValidateTextCellNPOI(sheet_ItemUsers.GetRow(row).GetCell(10));
                        string Company = Utilities.ValidateTextCellNPOI(sheet_ItemUsers.GetRow(row).GetCell(11));
                        string Curp = Utilities.ValidateTextCellNPOI(sheet_ItemUsers.GetRow(row).GetCell(12));




                        RegisterViewModel Verify = new RegisterViewModel()
                        {
                            Id = _Index,
                            Name = Name,
                            LastName = LastName,
                            UserName = UserName,
                            Email = Email,
                            Phone = Phone,
                            CellPhone = CellPhone,
                            //WarehouseId = WareHouseName?.Id,
                            Warehouse = WarehouseCode,
                            Plaza = CodigoPlaza,
                            ZOne = CodigoZona,
                            Locked = true,
                            Companies = Company,
                            //CompanyIds = CompanyId,
                            //RoleIds = RolId,
                            Roles = UserRol,
                            UserTypeId = 1,
                            CURP = Curp,



                        };

                        LstUsers.Add(Verify);


                    }





                }
                catch (Exception ex)
                {
                    ModelState.AddModelError("", "Index " + _Index + ": " + ex.Message);
                }
            }

            #endregion

            #region Searh ids

            if (LstUsers.Count() > 0)
            {

                foreach (var _userRolesin in LstUsers.GroupBy(a => a.Roles))
                {
                    if (string.IsNullOrEmpty(_userRolesin.Key))
                        continue;

                    var Roles = _userRolesin.Key.Split(';');
                    var LstRoles = Roles.Where(a => !string.IsNullOrEmpty(a)).ToList();

                    var RoleIds = _RolesRepository.FindBy(a => LstRoles.Contains(a.Name))?.Select(a => a.Id).ToList();

                    if (LstRoles.Count != RoleIds.Count)
                    {
                        ModelState.AddModelError("", string.Format("Uno o varios roles no se encontraron {0}", Roles));
                        continue;
                    }

                    foreach (var _user in LstUsers.Where(a => a.Roles == _userRolesin.Key))
                    {
                        _user.RoleIds = RoleIds;
                    }


                }

                foreach (var userCompany in LstUsers.GroupBy(a => a.Companies))
                {
                    if (string.IsNullOrEmpty(userCompany.Key))
                        continue;

                    var cias = userCompany.Key.Split(';');

                    var LstCias = cias.Where(a => !string.IsNullOrEmpty(a)).ToList();
                    var ciasIds = _CompanyRepository.FindBy(a => LstCias.Contains(a.Code))?.Select(a => a.Id).ToList();

                    if (LstCias.Count != ciasIds.Count)
                    {
                        ModelState.AddModelError("", string.Format("una o varias companias no se localizaron {0}", userCompany));
                        continue;
                    }

                    foreach (var _userCia in LstUsers.Where(a => a.Companies == userCompany.Key))
                    {
                        _userCia.CompanyIds = ciasIds;
                    }
                }


                foreach (var WarehouseCode in LstUsers.GroupBy(a => a.Warehouse))
                {
                    string WarehouseK = "";
                    if (WarehouseCode.Key.Length == 1)
                        WarehouseK = string.Format("00{0}", WarehouseCode.Key);
                    else
                        WarehouseK = (WarehouseCode.Key.Length < 3 ? string.Format("0{0}", WarehouseCode.Key) : WarehouseCode.Key);

                    var WareHouseName = _WarehouseRepository.GetSingle(a => a.Code == WarehouseK);

                    if (WareHouseName == null)
                    {
                        ModelState.AddModelError("", string.Format("Almacen no localizado {0}", WarehouseCode.Key));
                        continue;
                    }


                    foreach (var _userCia in LstUsers.Where(a => a.Warehouse == WarehouseCode.Key))
                    {
                        _userCia.WarehouseId = WareHouseName.Id;
                    }
                }


                foreach (var plazaTxt in LstUsers.GroupBy(a => a.Plaza))
                {
                    if (string.IsNullOrEmpty(plazaTxt.Key) || string.IsNullOrWhiteSpace(plazaTxt.Key))
                        continue;

                    string Plaza = plazaTxt.Key.Trim();
                    var plazaData = _PlazaRepository.GetSingle(a => a.Name == Plaza);

                    if (plazaData == null)
                    {
                        ModelState.AddModelError("", string.Format("Plaza no localizado {0}", plazaTxt.Key));
                        continue;
                    }

                    foreach (var _userPlaza in LstUsers.Where(a => a.Plaza == plazaTxt.Key))
                    {
                        _userPlaza.Cat_PlazaId_FK = plazaData.Id;
                    }
                }

                foreach (var zoneTxt in LstUsers.GroupBy(a => a.ZOne))
                {
                    if (string.IsNullOrEmpty(zoneTxt.Key) || string.IsNullOrWhiteSpace(zoneTxt.Key))
                        continue;

                    string _zoneTxt = zoneTxt.Key.Trim();
                    var zoneData = _ZoneRepository.GetSingle(a => a.Name == _zoneTxt);

                    if (zoneData == null)
                    {
                        ModelState.AddModelError("", string.Format("Zona no localizado {0}", zoneTxt.Key));
                        continue;
                    }

                    foreach (var _userPlaza in LstUsers.Where(a => a.ZOne == zoneTxt.Key))
                    {
                        _userPlaza.Cat_ZoneId_FK = zoneData.Id;
                    }
                }




            }
            #endregion

            #endregion

            #region Validations 


            List<string> errores = new List<string>();
            foreach (var item in LstUsers)
            {

                var Utility = item.GetNames();
                RegisterViewModelValidator Validator = new RegisterViewModelValidator();
                var Result = Validator.Validate(item);


                if (_UserRepository.UserNameExists(item.UserName, null))
                    errores.Add(string.Format("Index: {0}, {1} {2}", item.Id, Resource.UsernameExists, item.UserName));

                foreach (var err in Result.Errors)
                {
                    ModelState.AddModelError("", string.Format("Index: {0}, Columna: {1}, Error: {2}", item.Id, Utility[err.PropertyName], err.ErrorMessage));

                }

            }
            #endregion

            if (ModelState.IsValid)
            {
                foreach (var vm in LstUsers)
                {
                    var user = new ApplicationUser()
                    {
                        UserName = vm.UserName,
                        Email = vm.Email,
                        Name = vm.Name,
                        LastName = vm.LastName,
                        PhoneNumber = vm.Phone,
                        CellPhone = vm.CellPhone,
                        CURP = vm.CURP,
                        Admin_User_TypeId_FK = (User.IsInRole("Admin") ? vm.UserTypeId.Value : 1),
                        Created_User = CurrentUserId,
                        Created_Date = DateTime.Now,
                        LockoutEnabled = vm.Locked,
                        Cat_PlazaId_FK = vm.Cat_PlazaId_FK,
                        Cat_ZoneId_FK = vm.Cat_ZoneId_FK,
                        WHS_WarehouseId_FK = vm.WarehouseId.Value,
                    };

                    string Password = "123456";

                    var result = UserManager.Create(user, Password);

                    if (result.Succeeded)
                    {
                        if (vm.RoleIds != null && vm.RoleIds.Count() > 0)
                        {
                            List<UserRole> UserRoles = new List<UserRole>();

                            UserRoles = vm.RoleIds.Select(a => new UserRole()
                            {
                                Admin_RoleId_FK = a,
                                Admin_UserId_FK = user.Id
                            }).ToList();
                         

                            _UserRoleRepository.AddRange(UserRoles);
                        }

                        if (vm.CompanyIds != null && vm.CompanyIds.Any())
                        {
                            List<UserCompanyStructure> UserCompanyStructures = new List<UserCompanyStructure>();

                            foreach (var companyId in vm.CompanyIds)
                            {
                                var companyStructure = _CompanyStructureRepository
                                    .GetSingle(x => x.Cat_CompanyId_FK == companyId && x.Active); 

                                if (companyStructure != null)
                                {
                                    UserCompanyStructures.Add(new UserCompanyStructure()
                                    {
                                        Admin_UserId_FK = user.Id,
                                        Cat_CompanyStructureId_FK = companyStructure.Id, // guardaba el id de la cia , debe ser el id de companyStructure
                                        Created_User = 1, 
                                        Created_Date = DateTime.Now
                                    });
                                }
                            }

                            _UserCompanyStructureRepository.AddRange(UserCompanyStructures);
                        }

                        if (vm.UserInCharge != null && vm.UserInCharge.Count() > 0)
                        {
                            List<UserInCharge> UserInCharges = new List<UserInCharge>();
                            UserInCharges = vm.UserInCharge.Select(_UserInCharge => new UserInCharge()
                            {
                                UserParentId_FK = user.Id,
                                UserChildId_Fk = _UserInCharge,
                                Created_Date = DateTime.Now,
                                Created_User = CurrentUserId
                            }).ToList();

                      

                            _UsersInChargeRepository.AddRange(UserInCharges);

                        }

                        if (vm.GroupIds != null && vm.GroupIds.Count() > 0)
                        {
                            List<UserGroup> UserGroups = new List<UserGroup>();
                            UserGroups = vm.GroupIds.Select(userG => new UserGroup()
                            {
                                Admin_UserId_FK = user.Id,
                                Tb_Cat_GroupId_FK = userG,
                                Created_User = CurrentUserId,
                                Created_Date = DateTime.Now,
                            }).ToList();

                           
                            _UserGroupRepository.AddRange(UserGroups);
                        }

                        _UnitOfWork.Commit();
                    }
                    else
                    {
                        ModelState.AddModelError("", string.Format("Index: {0}, Errores=> {1}", user.Id, string.Join(",", result.Errors)));
                    }
                }
            }
            if (errores.Any())
            {
                foreach (var err in errores)
                    ModelState.AddModelError("", err);

            }

            ViewBag.Title = string.Format("Carga inicial {0}", Resource.Users);
            ViewBag.Action = "CreateCI";
            ViewBag.FileName = "Layout_CI_usurios";
            return View("CreateCI");
        }

        [AllowAnonymous]
        public async Task<ActionResult> ConfirmEmail(string User, string Token)
        {
            if (string.IsNullOrEmpty(User) || string.IsNullOrEmpty(Token))
            {
                return RedirectToAction("Login");
                //return View("Error");
            }

            int UserId = _sqids.Decode(User).Single();
            var provider = new MachineKeyProtectionProvider();
            UserManager.UserTokenProvider = new DataProtectorTokenProvider<ApplicationUser, int>(provider.Create("EmailConfirmation")) as IUserTokenProvider<ApplicationUser, int>;
            var result = await UserManager.ConfirmEmailAsync(UserId, Token);
            if (result.Succeeded)
            {
                var UserData = UserManager.FindById(UserId);

                ViewBag.UserName = string.Format("{0} {1}", UserData.Name, UserData.LastName);
                return View("SuccesComfirm");
            }

            else
                return RedirectToAction("ErrorGotoLogin", "Error", new { Area = "" });


        }
        [AllowAnonymous]
        public ActionResult SuccesComfirm(string UserName = "")
        {
            ViewBag.UserName = UserName;
            return View();
        }  
        public ActionResult GetExcelAccount(int? CompanyId, int? TypeUser, bool? Foreign)
        {
            try
            {
                DataTable DT = new DataTable();

                DT.Columns.Add(Resource.User, typeof(string));
                DT.Columns.Add(Resource.Name, typeof(string));
                DT.Columns.Add(Resource.Email, typeof(string));
                DT.Columns.Add(Resource.Company, typeof(string));
                DT.Columns.Add(Resource.IsThisUserASystemUser, typeof(string));
                DT.Columns.Add(Resource.Locked, typeof(string));
                DT.Columns.Add(Resource.Warehouse, typeof(string));

                var Data = _UserRepository.FindBy(a => (CompanyId == null || a.UserCompanyStructure.Any(b => b.CompanyStructure.Cat_CompanyId_FK == CompanyId)) &&
                (TypeUser == null || a.Admin_User_TypeId_FK == TypeUser.Value) &&
                (Foreign == null || a.Locked == Foreign)).OrderBy(a => a.Name);


                foreach (var item in Data)
                {
                    var DataVM = new RegisterViewModel(item);


                    DT.Rows.Add(
                        DataVM.UserName,
                        DataVM.Name,
                        DataVM.Email,
                        DataVM.Companies,
                        DataVM.IsSystemUser ? "Si" : "No",
                        DataVM.Locked ? "Si" : "No",
                        DataVM.Warehouse
                        );
                }

                string FileName = string.Format(Resource.Users);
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

        #region Password

        [CustomActionFilter]
        public ActionResult ChangePassword()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [CustomActionFilter]
        public async Task<ActionResult> ChangePassword(ChangePasswordViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }
            var result = await UserManager.ChangePasswordAsync(CurrentUserId, model.OldPassword, model.NewPassword);
            if (result.Succeeded)
                return RedirectToAction("Index", "Home", null);

            AddErrors(result);
            return View(model);
        }

        public async Task<ActionResult> ResetUserPassword(int Id)
        {
            bool passChange = false;

            try
            {
                var User = UserManager.FindById(Id);
                if (User != null)
                {
                    string NewPassword = GeneratePassword;

                    var provider = new MachineKeyProtectionProvider();
                    UserManager.UserTokenProvider = new DataProtectorTokenProvider<ApplicationUser, int>(provider.Create("ResetPasswordPurpose")) as IUserTokenProvider<ApplicationUser, int>;

                    string code = UserManager.GeneratePasswordResetToken(User.Id);

                    var result = await UserManager.ResetPasswordAsync(User.Id, code, NewPassword);
                    if (result.Succeeded)
                    {
                        passChange = true;
                        _NotificationServices.ResetPasswordUser(User.Id, NewPassword);
                    }
                }
            }
            catch { passChange = false; }

            return Json(passChange);
        }

        [AllowAnonymous]
        public ActionResult ForgotPassword(string UserName)
        {
            ViewBag.UserName = UserName;

            return View();
        }

        [AllowAnonymous]
        [HttpPost]
        public async Task<ActionResult> ResetUserPasswordFromMail(string Email, string UserName)
        {
            string passChange = Resource.Error + ": " + Resource.PasswordResetFailed;
            try
            {
                var User = _UserRepository.GetSingle(a => a.UserName == UserName);
                if (User != null)
                {
                    if (User.Email != Email)
                        return Json(1);


                    string NewPassword = GeneratePassword;
                    var provider = new MachineKeyProtectionProvider();
                    UserManager.UserTokenProvider = new DataProtectorTokenProvider<ApplicationUser, int>(provider.Create("ResetPasswordPurpose")) as IUserTokenProvider<ApplicationUser, int>;
                    string code = UserManager.GeneratePasswordResetToken(User.Id);
                    var result = await UserManager.ResetPasswordAsync(User.Id, code, NewPassword);

                    if (result.Succeeded)
                        _NotificationServices.ResetPasswordUser(User.Id, NewPassword);
                }

                return Json(1);
            }
            catch { return Json(0); }
        }

        #endregion

        #region Config

        [CustomActionFilter]
        public ActionResult ChangeColors()
        {
            ViewBag.ActionView = "Account/ChangeColors";

            return View();
        }

        #endregion

        

        #endregion

        #region Helpers

        public void AddErrors(IdentityResult result)
        {
            foreach (var error in result.Errors)
            {
                ModelState.AddModelError("", error);
            }
        }

        public IAuthenticationManager AuthenticationManager
        {
            get
            {
                return Request.GetOwinContext().Authentication;
                ///return HttpContext.GetOwinContext().Authentication;
            }
        }

        public int CurrentUserId
        {
            get
            {

              

                if (User != null  )
                    return int.Parse(Microsoft.AspNet.Identity.IdentityExtensions.GetUserId(User.Identity));
                return -1;
            }
        }

        public int CurrentCompanyId
        {
            get
            {
                if (User != null)
                    return int.Parse(User.Identity.GetCompanyId());
                return -1;
            }
        }

        public bool CurrentUserShowCost
        {
            get
            {
                return User != null && User.IsInRole("DoNotShowTheCost");

            }
        }


        public string CurrentPathFiles
        {
            get
            {
                string DefaultPathFiles = _ParameterRepository.GetParameter("Admin", "DefaultPathFiles");
                string DefaultPhysicalPathFiles = DefaultPathFiles;

                if (DefaultPathFiles[0] == '~')
                    DefaultPhysicalPathFiles = Server.MapPath(DefaultPathFiles);

                return DefaultPhysicalPathFiles;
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

        
        private async Task SignInAsync(ApplicationUser user, bool isPersistent)
        {

            _SignInManager.AuthenticationManager.SignOut(DefaultAuthenticationTypes.ExternalCookie, DefaultAuthenticationTypes.TwoFactorCookie);

            var _Identity = await _UserManager.CreateIdentityAsync(user, DefaultAuthenticationTypes.ApplicationCookie);

            

            var customClaimsToremove = _Identity.Claims.ToList().FindAll(i => i.Type.StartsWith("CustomClaim."));
            foreach (var Claim in customClaimsToremove)
                _Identity.TryRemoveClaim(Claim);


            string DefaultPathFiles = _ParameterRepository.GetParameter("Admin", "DefaultPathFiles");
           string DefaultPhysicalPathFiles = DefaultPathFiles;

           if (DefaultPathFiles[0] == '~')
               DefaultPhysicalPathFiles = Server.MapPath(DefaultPathFiles);

           bool _DoNotShowTheCost = await _UserManager.IsInRoleAsync(user.Id, "NO_Mostrar_Costos");
            bool RequireChangePassword = false;
            #region Nuevos claims
            string CompanyId = "", _CurrentCfdiVersion = "", _CurrentZeroRate = "",_DateFormat="";


            var UserCompanies = _UserCompanyStructureRepository.FindBy(m => m.Admin_UserId_FK == user.Id && m.CompanyStructure.Company.Active==true)
                                                               .GroupBy(a => a.CompanyStructure.Cat_CompanyId_FK).ToList();


            if (UserCompanies.Count() == 1)
            {
                var company = _UserCompanyStructureRepository.GetSingle(w => w.Admin_UserId_FK == user.Id).CompanyStructure.Company;
                CompanyId = company.Id.ToString();
                _CurrentCfdiVersion=company.CompanySystemAlteration.CurrentCfdiVersion.ToString();
                _CurrentZeroRate= company.CompanySystemAlteration.ZeroRate == true ? company.CompanySystemAlteration.ZeroRateDefault.ToString() : company.CompanySystemAlteration.ZeroRate.ToString();
                _DateFormat = company.CompanySystemAlteration.DateFormatt;
                _DateFormat = (string.IsNullOrEmpty(_DateFormat) ? "yyyy-MM-dd" : _DateFormat);
                if (company.CompanySystemAlteration.ChangePasswordsFromTimeToTime)
                    RequireChangePassword = user.PasswordChangeRequired;
            }



            var customClaims = new[]
            {
                new Claim("CustomClaim.ShowTheCost", (!_DoNotShowTheCost).ToString()),
                 new Claim("CustomClaim.FullName", string.Format("{0} {1}", user.Name, user.LastName)),
            new Claim("CustomClaim.UserId", user.Id.ToString()),
            new Claim("CustomClaim.DefaultPhysicalPathFiles", DefaultPhysicalPathFiles),
            new Claim("CustomClaim.UserWarehouseId", user.WHS_WarehouseId_FK.ToString()),
            new Claim("CustomClaim.PlazaId", user.Cat_PlazaId_FK.ToString()),
            new Claim("CustomClaim.ZoneId", user.Cat_ZoneId_FK.ToString()),
             new Claim("CustomClaim.CompanyId", CompanyId),
             new Claim("CustomClaim.CurrentCfdiVersion", _CurrentCfdiVersion),
             new Claim("CustomClaim.CurrentZeroRate", _CurrentZeroRate),
             new Claim("CustomClaim.DateFormat", _DateFormat),
             new Claim("CustomClaim.RequireChangePassword", RequireChangePassword.ToString())

            };


            _Identity.AddClaims(customClaims);


            _SignInManager.AuthenticationManager
                          .AuthenticationResponseGrant = new AuthenticationResponseGrant(
                                                    new ClaimsPrincipal(_Identity),
                                                    new AuthenticationProperties() { IsPersistent = true }
                                                );
            


          

            #endregion


          
        }


        public void LogOffSession()
        {
            
            Session.Clear();
            Session.Abandon();
            Session.RemoveAll();
            
            if (Request.Cookies["ASP.NET_SessionId"] != null)
            {
                Response.Cookies["ASP.NET_SessionId"].Value = string.Empty;
                Response.Cookies["ASP.NET_SessionId"].Expires = DateTime.Now.AddMonths(-20);
            }
        }

        private static string CreateSessionId(HttpContext httpContext)
        {
            var manager = new SessionIDManager();

            string newSessionId = manager.CreateSessionID(httpContext);

            return newSessionId;
        }

        public static void SetSessionId(HttpContext httpContext, string newSessionId)
        {
            var manager = new SessionIDManager();

            manager.SaveSessionID(httpContext, newSessionId, out bool redirected, out bool cookieAdded);
        }

        private void CheckPolizeCancelInvoices()
        {
            var data = _CFDI_InvoiceReporistory.FindBy(
                                                        a => (a.StatusCancelPolicy == false || a.StatusCancelPolicy == null)&& 
                                                        (a.InvoiceStatusId_FK == 9 || a.InvoiceStatusId_FK == 10) &&
                                                        a.Created_Date.Year>2025 &&
                                                        a.Total > 1 
                                                        ).ToList();

            if (data == null)
                return;

            foreach (var item in data)
            {
                try
                {
                    switch (item.Cat_TypeInvoiceId_FK)
                    {
                        case 1://Factura

                            _IPolicyService.CreatePolicy(115, item.Id, item.Cat_CompanyId_FK);
                            item.StatusCancelPolicy = true;
                            _CFDI_InvoiceReporistory.Edit(item);
                            _UnitOfWork.Commit();

                            break;
                        case 2://Nota de Credito Financiera

                            _IPolicyService.CreatePolicy(112, item.Id, item.Cat_CompanyId_FK);
                            item.StatusCancelPolicy = true;
                            _CFDI_InvoiceReporistory.Edit(item);
                            _UnitOfWork.Commit();

                            break;
                        case 3://Nota de Credito devolucion

                            _IPolicyService.CreatePolicy(112, item.Id, item.Cat_CompanyId_FK);
                            item.StatusCancelPolicy = true;
                            _CFDI_InvoiceReporistory.Edit(item);
                            _UnitOfWork.Commit();

                            break;
                        case 4://Anticipo
                        case 5://Servicio
                            _IPolicyService.CreatePolicy(115, item.Id, item.Cat_CompanyId_FK);
                            item.StatusCancelPolicy = true;
                            _CFDI_InvoiceReporistory.Edit(item);
                            _UnitOfWork.Commit();
                            break;
                        case 6://Pago
                            _IPolicyService.CreatePolicy(113, item.Id, item.Cat_CompanyId_FK);
                            item.StatusCancelPolicy = true;
                            _CFDI_InvoiceReporistory.Edit(item);
                            _UnitOfWork.Commit();
                            break;
                    }
                }
                catch
                {


                }

            }
        }
        #endregion

        #region GetInfo
        Response Get_TC_FIX(string Type, int Asueto)
        {
            Response jsonResponse = new Response();
            try
            {
                string url = "";
                if (Type == "USD")
                {
                    if (DateTime.Now.DayOfWeek == DayOfWeek.Monday || DateTime.Now.DayOfWeek == DayOfWeek.Tuesday)
                    {
                        url = ConfigurationManager.AppSettings["BMX_GET_FIX"] + DateTime.Now.AddDays(-(4 + Asueto)).ToString("yyy-MM-dd") + "/" + DateTime.Now.AddDays(-(4 + Asueto)).ToString("yyy-MM-dd");
                    }
                    else
                    if (DateTime.Now.DayOfWeek == DayOfWeek.Sunday)
                    {
                        url = ConfigurationManager.AppSettings["BMX_GET_FIX"] + DateTime.Now.AddDays(-(3 + Asueto)).ToString("yyy-MM-dd") + "/" + DateTime.Now.AddDays(-(3 + Asueto)).ToString("yyy-MM-dd");
                    }
                    else
                    {
                        url = ConfigurationManager.AppSettings["BMX_GET_FIX"] + DateTime.Now.AddDays(-(2 + Asueto)).ToString("yyy-MM-dd") + "/" + DateTime.Now.AddDays(-(2 + Asueto)).ToString("yyy-MM-dd");
                    }
                }
                else if (Type == "EUR")
                {
                    url = ConfigurationManager.AppSettings["BMX_GET_FIX_EUR"];
                }
                string Webkey = ConfigurationManager.AppSettings["BMX_Token"];
                System.Net.ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
                HttpWebRequest request = WebRequest.Create(url) as HttpWebRequest;
                request.Accept = "application/json";
                request.Headers["Bmx-Token"] = Webkey;
                HttpWebResponse response = request.GetResponse() as HttpWebResponse;
                if (response.StatusCode == HttpStatusCode.OK)
                {

                    DataContractJsonSerializer jsonSerializer = new DataContractJsonSerializer(typeof(Response));
                    object objResponse = jsonSerializer.ReadObject(response.GetResponseStream());
                    jsonResponse = objResponse as Response;

                    Serie serie = jsonResponse.SeriesResponse.series[0];
                    if (serie.Data == null)
                        jsonResponse = Get_TC_FIX(Type, Asueto + 2);
                }
                return jsonResponse;
            }
            catch (Exception e)
            {
                return new Response();
            }
        }

        #endregion

        #region Ajax

        public ActionResult GetRolePerCompany(string CompanyStrucrtureId)
        {
            try
            {
                if (string.IsNullOrEmpty(CompanyStrucrtureId))
                    return Json(0);
                List<int> _CompanyStrucrtureId = JsonConvert.DeserializeObject<List<int>>(CompanyStrucrtureId);


                var CompanyStrucrture = _CompanyStructureRepository.FindBy(a => _CompanyStrucrtureId.Contains(a.Id));

                if (CompanyStrucrture == null)
                    return Json(0);

                List<int> CompaniesId = new List<int>();
                CompaniesId = CompanyStrucrture.Select(a => a.Cat_CompanyId_FK).Distinct().ToList();

                var Roles = _RolesRepository.FindBy(a => a.CompanyId_FK != null && CompaniesId.Contains(a.CompanyId_FK.Value));

                List<SelectListItem> Lst_Roles = new List<SelectListItem>();
                foreach (var Rol in Roles)
                {
                    Lst_Roles.Add(new SelectListItem()
                    {
                        Text = Rol.Name,
                        Value = Rol.Id.ToString()
                    });
                }

                return Json(Lst_Roles);


            }
            catch
            {

                return Json(0);
            }

        }


        [HttpPost]
        public ActionResult GetWHXPlaza(int? Plazaid)
        {
            List<SelectListItem> WH = new List<SelectListItem>();
            try
            {
                WH = _IComboBox.GetWarehouse(CurrentCompanyId, true, null, Plazaid).ToList();

            }
            catch
            {
            }
            return Json(WH);

        }


        [HttpPost]
        public ActionResult GetPlazaZone(int? Zoneid)
        {
            List<SelectListItem> WH = new List<SelectListItem>();
            try
            {
                WH = _IComboBox.GetPlaza(CurrentCompanyId, true, Zoneid ?? 0).ToList();

            }
            catch
            {
            }
            return Json(WH);

        }

        [HttpPost]
        //[ValidateAntiForgeryToken]
        public ActionResult GetGroupsByCompanies(List<int> CompanyStructure)
        {
            try
            {


                CompanyStructure = CompanyStructure ?? new List<int>();

                var CompanyStrucrture = _CompanyStructureRepository.FindBy(a => CompanyStructure.Contains(a.Id));

                if (CompanyStrucrture == null)
                    return Json(0);

                List<int> CompaniesId = new List<int>();
                CompaniesId = CompanyStrucrture.Select(a => a.Cat_CompanyId_FK).Distinct().ToList();


                return Json(_IComboBox.GetGroup(CompaniesId, true));

            }
            catch
            {

                return Json(0);
            }

        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        [CustomActionFilter]
        public async Task<ActionResult> ChangePassword_Ajax(ChangePasswordViewModel model)
        {
            StringBuilder errors;
            Dictionary<string, string> Errors = new Dictionary<string, string>();
            if (!string.IsNullOrEmpty(model.OldPassword))
            {
                var UserData = UserManager.Users.Where(a => a.Id == CurrentUserId).FirstOrDefault();

                var ValidCurrentPassword = await UserManager.CheckPasswordAsync(UserData, model.OldPassword);

                if (!ValidCurrentPassword)
                    ModelState.AddModelError("OldPassword", Resource.InvalidPassword);
            }

            if (!ModelState.IsValid)
            {
                Errors = new Dictionary<string, string>();
                foreach (KeyValuePair<string, ModelState> state in ModelState)
                {
                    if (state.Value.Errors.Count > 0)
                    {
                        errors = new StringBuilder();
                        foreach (ModelError err in state.Value.Errors)
                            errors.AppendLine(err.ErrorMessage);
                        Errors.Add(state.Key, errors.ToString());
                    }
                }
                return Json(new { success = false, issue = model, errors = Errors });

            }


            var result = await UserManager.ChangePasswordAsync(CurrentUserId, model.OldPassword, model.NewPassword);

            if (result.Succeeded)
            {
                var userData = _UserRepository.GetSingle(a => a.Id == CurrentUserId);
                userData.PasswordChangeRequired = false;
                userData.LastPasswordUpdate = DateTime.Now;

                _UserRepository.Edit(userData);
                _UnitOfWork.Commit();
            }

            return Json(new { success = result.Succeeded, issue = model, errors = result.Errors });






        }
        #endregion

        #region Private

        //hay que migrarlo a hangfire
        private void SyncCurrencyInvoices()
        {
            CheckPolizeCancelInvoices();
            #region tipoCambio 
            var ListC = _CurrencyRepository.FindBy(s => s.Code != "MXN" && s.Id != 4).ToList();
            bool UpdatedSync = false;
            foreach (var currency in ListC)
            {
                bool ActEx = currency.Modified_Date == null ? true : currency.Modified_Date.Value.ToShortDateString() != DateTime.Now.ToShortDateString() ? true : false;
                decimal USD = 0;
                if (ActEx)
                {
                    #region Actualizacion Moneda
                    try
                    {
                        Response result = Get_TC_FIX(currency.Code, 0);
                        if (result.SeriesResponse != null)
                        {
                            Serie serie = result.SeriesResponse.series[0];
                            foreach (DataSerie dataSerie in serie.Data)
                            {
                                if (dataSerie.Data.Equals("N/E")) continue;
                                USD = Convert.ToDecimal(dataSerie.Data);
                            }
                        }
                        if (USD != 0)
                        {
                            ExchangeRateHistoric ER = new ExchangeRateHistoric();

                            ER.ExchangeRate = USD;
                            ER.Created_Date = DateTime.Now.Date;
                            ER.Created_User = 1;// _User.Id;

                            currency.ExchangeRateHistoric.Add(ER);
                            currency.ExchangeRate = USD;
                            currency.Modified_Date = DateTime.Now;
                            _CurrencyRepository.Edit(currency);

                            _UnitOfWork.Commit();
                        }
                    }
                    catch (Exception e)
                    {
                        ErrorLog err = new ErrorLog
                        {
                            AppName = "ERP",
                            ControllerName = "Banxico",
                            ErrorDescription = e.Message,
                            Created_Date = DateTime.Now,
                            Created_User = 1

                        };
                        _ErrorLogRepository.Add(err);
                        _UnitOfWork.Commit();
                    }
                    #endregion

                    #region Sincronizador de Facturas(SAT) y polizas
                    if (!UpdatedSync)
                    {
                        UpdatedSync = true;
                        try
                        {
                            Synchronizer.Program.CheckInvoiceSAT();

                        }
                        catch (Exception e)
                        {

                            ErrorLog err = new ErrorLog
                            {
                                AppName = "ERP",
                                ControllerName = "Sincronizador_FacturasCanceladas_PolizasCancelacion",
                                ErrorDescription = e.Message,
                                Created_Date = DateTime.Now,
                                Created_User = 1

                            };
                            _ErrorLogRepository.Add(err);
                            _UnitOfWork.Commit();
                        }
                    }

                    #endregion
                }
            }
            #endregion
        }
        private void SendEmailConfirmation(int UserId, string Email, string UserName)
        {

            var provider = new MachineKeyProtectionProvider();
            UserManager.UserTokenProvider = new DataProtectorTokenProvider<ApplicationUser, int>(provider.Create("EmailConfirmation")) as IUserTokenProvider<ApplicationUser, int>;

            var Token = UserManager.GenerateEmailConfirmationToken(UserId);

            string _Url = Url.Action("ConfirmEmail", "Account", new { User = _sqids.Encode(UserId), Token }, Request.Url.Scheme);
            _NotificationServices.SendCodeEmailConfirmation(Email, UserName, Token, _Url);

        }

        private IEnumerable<SelectListItem> CmbTypeUser
        {
            get
            {
                yield return new SelectListItem { Text = Resource.User, Value = 1.ToString() };
                yield return new SelectListItem { Text = Resource.System, Value = 4.ToString() };
                           }
        }

        private void DefaultConfigLoginView()
        {
          

            string defaultLogo = "/Content/img/logo.png";
            string defaultBackImage = "";

           

            DirectoryInfo di = new DirectoryInfo(CurrentPathFiles + "Admin/LoginConfig/Logo/");
            string Logo = "";
            if (di.Exists)
                Logo = di.GetFiles().Select(fi => fi.Name).FirstOrDefault(name => name != "Thumbs.db");


            di = new DirectoryInfo(CurrentPathFiles + "Admin/LoginConfig/Back");
            string Back = "";
            if (di.Exists)
                Back = di.GetFiles().Select(fi => fi.Name).FirstOrDefault(name => name != "Thumbs.db");


            if (Logo == "" || Logo == null)
                ViewBag.logo = defaultLogo;
            else
                ViewBag.logo = Utilities.ConvertImageToBase64(CurrentPathFiles + "Admin/LoginConfig/Logo/" + Logo);

            if (Back == "" || Back == null)
                ViewBag.back = defaultBackImage;
            else
                ViewBag.back = Utilities.ConvertImageToBase64(CurrentPathFiles + "Admin/LoginConfig/Back/" + Back);

          
        }

        private void SetDefeaultLanguage(string Language)
        {
            Thread.CurrentThread.CurrentCulture = CultureInfo.CreateSpecificCulture(Language);
            Thread.CurrentThread.CurrentUICulture = new CultureInfo(Language);
            bool SSL = bool.Parse(ConfigurationManager.AppSettings["SSL"]);
            HttpCookie cookie = new HttpCookie("Language", Language);

            if (SSL)
                cookie.Secure = true;

            HttpContext.Response.Cookies.Add(cookie);
        }
        #endregion
    }
}