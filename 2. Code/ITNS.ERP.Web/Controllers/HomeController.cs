using ITNS.ERP.Controllers;
using ITNS.ERP.Data.Infrastructure;
using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Model;
using ITNS.ERP.Web.Helpers;
using ITNS.ERP.Web.Identity;
using ITNS.ERP.Web.ViewModels.Admin;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.Entity;
using System.Globalization;
using System.Linq;
using System.Threading;
using System.Web;
using System.Web.Mvc;
using System.Web.UI;

namespace ITNS.ERP.Web.Controllers
{
    [Authorize]
    [CustomActionFilter]
    public class HomeController : BaseController
    {
        #region Members 
        private readonly IEntityBaseRepository<Currency> _CurrencyRepository;
        private readonly IEntityBaseRepository<Company> _CompanyRepository;
        private readonly IEntityBaseRepository<User> _UserRepository;
        private readonly IEntityBaseRepository<Menu> _MenuRepository;
        private readonly IEntityBaseRepository<RoleMenu> _RoleMenuRepository;
        private readonly IEntityBaseRepository<UserRole> _UserRoleRepository;
        private readonly IEntityBaseRepository<SA_POS> _SA_POSRepository;
        private readonly IEntityBaseRepository<Warehouse> _WarehouseRepository;
        protected readonly IComboBox _IComboBox;
        #endregion

        #region Constructor
        public HomeController(IUnitOfWork unitOfWork, IEntityBaseRepository<Currency> CurrencyRepository
           , IEntityBaseRepository<Company> CompanyRepository
           , IEntityBaseRepository<User> UserRepository
            , IEntityBaseRepository<Menu> MenuRepository
            , IEntityBaseRepository<RoleMenu> RoleMenuRepository
            , IEntityBaseRepository<UserRole> UserRoleRepository
            , IEntityBaseRepository<SA_POS> SA_POSRepository
            , IEntityBaseRepository<Warehouse> WarehouseRepository
           , IComboBox IComboBox) : base(unitOfWork)
        {
            _CurrencyRepository = CurrencyRepository;
            _IComboBox = IComboBox;
            _CompanyRepository = CompanyRepository;
            _UserRepository = UserRepository;
            _MenuRepository = MenuRepository;
            _RoleMenuRepository = RoleMenuRepository;
            _UserRoleRepository = UserRoleRepository;
            _SA_POSRepository = SA_POSRepository;
            _WarehouseRepository = WarehouseRepository;
        }
  
        #endregion

        #region Action

        public ActionResult Index()
        { 
            ViewBag.PasswordChangeRequired = false;
            ViewBag.SaleEcommerceAny = false;
            ViewBag.SaleEcommerceList = new List<object>();
            HttpCookie CookieLanguage = HttpContext.Request.Cookies["Language"];
            int Language = 1;
            if (CookieLanguage != null && CookieLanguage.Value != null)
            {
                switch (CookieLanguage.Value)
                {
                    case "es-mx":
                        Language = 1;
                        break;
                    case "en-us":
                        Language = 2;
                        break;
                }
            }

            try
            {
                ViewBag.ThisUserisAnAdmin = User.IsInRole("Admin");
                 
                ViewBag.Currency = _CurrencyRepository.FindBy(s => s.Active == true)
                                                      .AsNoTracking()
                                                      .ToList();

                var dataCompany = _CompanyRepository.FindBy(a => a.Id == CurrentCompanyId)
                                                    .Include(a=>a.CompanySystemAlteration)
                                                    .AsNoTracking()
                                                    .FirstOrDefault();

                    if (dataCompany.CompanySystemAlteration.ChangePasswordsFromTimeToTime)
                        ViewBag.PasswordChangeRequired = _UserRepository.GetSingle(a => a.Id == CurrentUserId).PasswordChangeRequired;

                if (dataCompany.CompanySystemAlteration.Branch)
                {
                    var userData = _UserRepository.GetSingle(a => a.Id == CurrentUserId);
                    List<int> warehouseIds = null;
                    if (User.IsInRole("POS_Vendedor"))
                        warehouseIds = new List<int> { userData.WHS_WarehouseId_FK.Value };
                    if (User.IsInRole("POS_Supervisor"))
                        warehouseIds = _WarehouseRepository.FindBy(x => x.Cat_PlazaId_FK == userData.Cat_PlazaId_FK).Select(x => x.Id).ToList();
                    if (warehouseIds != null && warehouseIds.Any())
                    {
                        var lista = _SA_POSRepository
                                      .FindBy(x => x.Cat_CompanyId_FK == CurrentCompanyId
                                      && x.RetailTypeSaleId_FK == 32
                                      && warehouseIds.Contains(x.Cat_BranchOfficeId_FK)
                                      && x.Status == Model.System.enums.Retail.POSStatus.RecoleccionPendiente)
                                      .Select(x => new
                                      {
                                          Folio = x.Folio,
                                          Sucursal = x.Warehouse.Name,
                                          DateCreated = x.Created_Date,
                                          Days = DbFunctions.DiffDays(x.Created_Date, DateTime.Now)
                                      })
                                      .ToList();
                        if (lista.Any())
                        {
                            ViewBag.SaleEcommerceAny = true;
                            ViewBag.SaleEcommerceList = lista;
                        }
                    }
                }
                 






                string Log = ViewBag.CompanyRFC + " ; " + ViewBag.FullUserName + " ; " + CurrentUserId + " ; " + DateTime.Now
                    + "; Login ; Home;";
                Utilities.SaveLogger(Log, CurrentPathFiles + "/" + CurrentCompanyId + "/Login/");

            }
            catch
            { }

            //  Vista normal
            string DefaultView = "Index";
            if (User.IsInRole("POS_Coordinador") || User.IsInRole("POS_Supervisor") || 
                User.IsInRole("POS_Vendedor") || User.IsInRole("POS_Admin") ||  User.IsInRole("POS_Auditor") || User.IsInRole("POS_Almacen")
                || User.IsInRole("CRE_POSVenta") || User.IsInRole("CRE_Supevisor")
                )
            {
                // Vista con íconos
                DefaultView += "Icons";
            }
            ViewBag.Menu = _GetMenuForUser(CurrentUserId, Language);
            return View(DefaultView);
        }

        public ActionResult AccessDenied()
        {
            return View();
        }

        public ActionResult ChangeLanguage(string Language, string ReturnUrl)
        {
            if (Language != null)
            {
                Thread.CurrentThread.CurrentCulture = CultureInfo.CreateSpecificCulture(Language);
                Thread.CurrentThread.CurrentUICulture = new CultureInfo(Language);
            }

            bool SSL = bool.Parse(ConfigurationManager.AppSettings["SSL"]);

            HttpCookie cookie = new HttpCookie("Language", Language);

            if (SSL)
                cookie.Secure = true;

            HttpContext.Response.Cookies.Add(cookie);

            if (ReturnUrl != "" && ReturnUrl != "/")
                return Redirect(ReturnUrl);
            else
                return RedirectToAction("Index", "Home", new { Area = "" });

        }

        public ActionResult DownloadManual()
        {
            try
            {
                string DefaultFolder = "~/App_Data";
                string FilePath = DefaultFolder + "/Manual_ERP.pdf";
                string FullPath = Server.MapPath(FilePath);
                byte[] FileBytes = System.IO.File.ReadAllBytes(FullPath);
                return File(FileBytes, System.Net.Mime.MediaTypeNames.Application.Octet, "Manual_ERP.pdf");
            }
            catch
            {
                return Content("No file name provided");
            }
        }

        
        public ActionResult IndexIcons()
        {
            ViewBag.USDTC = "";
            ViewBag.EURTC = "";
            ViewBag.PasswordChangeRequired = false;
            int Language = 1;
            try
            {
                ViewBag.ThisUserisAnAdmin = User.IsInRole("Admin");

                ViewBag.USDTC = _CurrencyRepository.GetSingle(s => s.Code == "USD").ExchangeRate;
                ViewBag.EURTC = _CurrencyRepository.GetSingle(s => s.Code == "EUR").ExchangeRate;
                var dataCompany = _CompanyRepository.GetSingle(a => a.Id == CurrentCompanyId);

                if (dataCompany != null)
                {
                    if (dataCompany.CompanySystemAlteration.ChangePasswordsFromTimeToTime)
                    {
                        var dataUser = _UserRepository.GetSingle(a => a.Id == CurrentUserId && a.PasswordChangeRequired);
                        ViewBag.PasswordChangeRequired = dataUser != null;

                        if (User.IsInRole("Admin") && dataUser != null)
                        {
                            dataUser.PasswordChangeRequired = false;
                            _UserRepository.Edit(dataUser);
                            _unitOfWork.Commit();
                        }
                    }
                }


                string Log = ViewBag.CompanyRFC + " ; " + ViewBag.FullUserName + " ; " + CurrentUserId + " ; " + DateTime.Now
                    + "; Login ; Home;";
                Utilities.SaveLogger(Log, CurrentPathFiles + "/" + CurrentCompanyId + "/Login/");

                
                HttpCookie CookieLanguage = HttpContext.Request.Cookies["Language"];
                if (CookieLanguage != null && CookieLanguage.Value != null)
                {
                    switch (CookieLanguage.Value)
                    {
                        case "es-mx":
                            Language = 1;
                            break;
                        case "en-us":
                            Language = 2;
                            break;
                    }
                }
            }
            catch
            { }
            ViewBag.Menu  = _GetMenuForUser(CurrentUserId, Language).ToList();
            return View();
        }



        #endregion
        #region Ajax
        [HttpGet]
        [OutputCache(Duration = 3600, VaryByParam = "UserId", Location = OutputCacheLocation.Client)]
        public ActionResult GetMenuForUser(int UserId)
        {
            ICollection<MenuVM> Menu = new List<MenuVM>();

            try
            {
           
                int Language = 1;
                HttpCookie CookieLanguage = HttpContext.Request.Cookies["Language"];
                if (CookieLanguage != null && CookieLanguage.Value != null)
                {
                    switch (CookieLanguage.Value)
                    {
                        case "es-mx":
                            Language = 1;
                            break;
                        case "en-us":
                            Language = 2;
                            break;
                    }
                }

                Menu = _GetMenuForUser(UserId, Language).ToList();

            }
            catch { }

            return PartialView("_Menu2", Menu);
        }
        
        #endregion
        #region Private
        private IEnumerable<MenuVM> _GetMenuForUser(int UserId, int Language)
        {

            ICollection<MenuVM> Menu = new List<MenuVM>();
            try
            {
                var UserRoleIds = _UserRoleRepository.FindBy(a => a.Admin_UserId_FK == UserId).Select(a => a.Admin_RoleId_FK);
                var UserMenuIds = _RoleMenuRepository.FindBy(a => UserRoleIds.Contains(a.Admin_RoleId_FK)).Select(a => a.Admin_MenuId_FK).Distinct();
                var MenuParents = _MenuRepository.FindBy(a => UserMenuIds.Contains(a.Id) && a.ParentId == null && a.Active);

                foreach (var item in MenuParents.OrderBy(a => a.Order))
                    Menu.Add(new MenuVM(item, Language, UserMenuIds));

            }
            catch { }

            return Menu;
        }
        
        private void _SaleEcommerce()
        {

        }
        
        #endregion
    }
}