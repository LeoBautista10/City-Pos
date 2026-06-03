using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Localization;
using ITNS.ERP.Model;
using ITNS.ERP.Web.Identity;
using ITNS.ERP.Web.ViewModels.Admin;
using ITNS.ERP.Web.ViewModels.Logistic;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.Routing;


namespace ITNS.ERP.Web.Helpers
{
    public class CustomActionFilter : ActionFilterAttribute
    {
        public IEntityBaseRepository<Menu> _MenuRepository { get; set; }
        public IEntityBaseRepository<RoleMenu> _RoleMenuRepository { get; set; }
        public IEntityBaseRepository<UserRole> _UserRoleRepository { get; set; }
        public IEntityBaseRepository<User> _UserRepository { get; set; }
        public IEntityBaseRepository<Currency> _CurrencyRepository { get; set; }
        public IEntityBaseRepository<Company> _CompanyRepository { get; set; }
        public IEntityBaseRepository<NextAction> _NextActionRepository { get; set; }


        public override void OnActionExecuting(ActionExecutingContext filterContext)
        {
            try
            {  
               
                HttpCookie CookieLanguage = HttpContext.Current.Request.Cookies["Language"];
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

                string SupportURL = ConfigurationManager.AppSettings["SupportURL"];
                string FullUserName = filterContext.HttpContext.User.Identity.GetFullName();
                filterContext.Controller.ViewBag.FullUserName = FullUserName;
                

                int UserId = int.Parse(filterContext.HttpContext.User.Identity.GetUserId());
                filterContext.Controller.ViewBag.UserId = UserId;
                int CompanyId = int.Parse(filterContext.HttpContext.User.Identity.GetCompanyId());
                int CompanyIdExist = _UserRepository.GetSingle(s => s.Id == UserId, i=> i.UserCompanyStructure).UserCompanyStructure.Where(w=> w.CompanyStructure.Company.Active==true).Count();



                var User = _UserRepository.GetSingle(s => s.Id == UserId); 
                var Company = _CompanyRepository.GetSingle(s => s.Id == CompanyId);

                int? DecimalPrecision = Company.CompanySystemAlteration.DecimalPrecision;
                filterContext.Controller.ViewBag.PosType = Company == null ? "0" : Company.CompanySystemAlteration.POSType+"";
                filterContext.Controller.ViewBag.CompanyRFC = Company == null ? "" : Company.RFC;
                filterContext.Controller.ViewBag.CompanyCount = User.UserCompanyStructure.Where(w => w.CompanyStructure.Company.Active == true).Count();
                filterContext.Controller.ViewBag.CompanyName = Company == null ? "" : Company.Name;
                filterContext.Controller.ViewBag.CompanyColorPDF = Company == null ? "#005C8B" :string.IsNullOrEmpty( Company.ColorPDF)? "#005C8B" : Company.ColorPDF;
                filterContext.Controller.ViewBag.RequireChangePassword = filterContext.HttpContext.User.Identity.GetRequireChangePassword();
                filterContext.Controller.ViewBag.DecimalPrecision = DecimalPrecision;

                var logoPath = (Company == null ? "" : "/Files/" + Company.Id + "/LoginConfig/" + (Company.LogoUrl ?? ""));

                if (string.IsNullOrEmpty(logoPath))
                    logoPath = "~/Content/img/logo.png";
                else
                {
                    if(!System.IO.File.Exists(HttpContext.Current.Server.MapPath( logoPath)))
                        logoPath = "~/Content/img/logo.png";
                }

                filterContext.Controller.ViewBag.CompanyLogo = logoPath;
                if (Company != null)
                    filterContext.Controller.ViewBag.SuppotURL = SupportURL + Company.Ticket_Key + "&UserName=" + FullUserName + "&UserEmail=" + User.Email;
                else
                    filterContext.Controller.ViewBag.SuppotURL = "";

                filterContext.Controller.ViewBag.NextAction = _NextActionRepository.GetAll().Where(w => w.Completed == false && w.Assigned_UserID == UserId).ToList()
                    .Select(s=> new NextActionVM(s)).ToList();

               string PathFiles = filterContext.HttpContext.User.Identity.GetPathFiles();
                if (User.UserImagenPath == null || User.UserImagenPath == "")
                    filterContext.Controller.ViewBag.ImagenPath = Utilities.ConvertImageToBase64(filterContext.HttpContext.Server.MapPath("~/Content/img/user.png"));
                else
                {
                    var UserImage = Utilities.ConvertImageToBase64(PathFiles + "Admin/UserImagen/" + User.UserImagenPath);
                    if (UserImage == "")
                        filterContext.Controller.ViewBag.ImagenPath = Utilities.ConvertImageToBase64(filterContext.HttpContext.Server.MapPath("~/Content/img/user.png"));
                    else
                        filterContext.Controller.ViewBag.ImagenPath = UserImage;
                }
                    

                string ActionMenu = filterContext.Controller.ViewBag.ActionView;
                //filterContext.Controller.ViewBag.Menu = GetMenuForUser(UserId, Language);

                filterContext.Controller.ViewBag.DefaultHeaderBackGroundColor = CompanyDefaultColors.HeaderBackGroundColor;// "#757574";
                filterContext.Controller.ViewBag.DefaultOptionsBackGroundColor = CompanyDefaultColors.OptionsBackGroundColor;// "#012a73";
                filterContext.Controller.ViewBag.DefaultBodyBackGroundColor = CompanyDefaultColors.BodyBackgroundColor;// "#ecf0f5";
                filterContext.Controller.ViewBag.HomeIconSectionBackGroundColor = CompanyDefaultColors.HomeIconSectionBackGroundColor;// "#ecf0f5";
                filterContext.Controller.ViewBag.HomeIconBackColor = CompanyDefaultColors.HomeIconColor;// "#012a73";
                var xxx= filterContext.HttpContext.User.Identity.GetFormatDate();
                if (Company != null)
                {
                    if (!string.IsNullOrEmpty(Company.HeaderBackGroundColor))
                    {
                        filterContext.Controller.ViewBag.DefaultHeaderBackGroundColor = Company.HeaderBackGroundColor;
                    }
                    if (!string.IsNullOrEmpty(Company.OptionsBackGroundColor))
                    {
                        filterContext.Controller.ViewBag.DefaultOptionsBackGroundColor = Company.OptionsBackGroundColor;
                    }
                    if (!string.IsNullOrEmpty(Company.HomeIconSectionBackGroundColor))
                    {
                        filterContext.Controller.ViewBag.HomeIconSectionBackGroundColor = Company.HomeIconSectionBackGroundColor;
                    }
                    if (!string.IsNullOrEmpty(Company.HomeIconForeColor))
                    {
                        filterContext.Controller.ViewBag.HomeIconBackColor = Company.HomeIconForeColor;
                    }
                }

                 
                filterContext.Controller.ViewBag.DefaultLanguaje = Company.CompanySystemAlteration.DefaultLanguaje;
                filterContext.Controller.ViewBag.Language = Language;



                filterContext.Controller.ViewBag.Classification1 = Resource.Classification1;
                filterContext.Controller.ViewBag.Classification2 = Resource.Classification2;
                filterContext.Controller.ViewBag.Classification3 = Resource.Classification3;
                filterContext.Controller.ViewBag.Classification4 = Resource.Classification4;
                filterContext.Controller.ViewBag.Classification5 = Resource.Classification5;
                filterContext.Controller.ViewBag.Classification6 = Resource.Type;
                filterContext.Controller.ViewBag.Classification7 = Resource.Class;

                //new 
                filterContext.Controller.ViewBag.Classification8 = Resource.Classification6;
                filterContext.Controller.ViewBag.Classification9 = Resource.Classification7;
                filterContext.Controller.ViewBag.Classification10 = Resource.Classification8;
                filterContext.Controller.ViewBag.Classification11 = Resource.Classification9;
                filterContext.Controller.ViewBag.Classification12 = Resource.Classification10;
                filterContext.Controller.ViewBag.Classification13 = Resource.Classification11;
                filterContext.Controller.ViewBag.Classification14 = Resource.Classification12;
                filterContext.Controller.ViewBag.Classification15 = Resource.Classification13;
                filterContext.Controller.ViewBag.Classification16 = Resource.Classification14;
                filterContext.Controller.ViewBag.Classification17 = Resource.Classification15;


                ///aseet
                filterContext.Controller.ViewBag.Classification18 = Resource.Extra + " 1";
                filterContext.Controller.ViewBag.Classification19 = Resource.Extra + " 2";
                filterContext.Controller.ViewBag.Classification20 = Resource.Extra + " 3";
                filterContext.Controller.ViewBag.Classification21 = Resource.Extra + " 4";
                filterContext.Controller.ViewBag.Classification22 = Resource.Extra + " 5";
                filterContext.Controller.ViewBag.Classification23 = Resource.Extra + " 6";

                if (Company !=null)
                if (Company.CompanyLabel.Count() != 0)
                {
                        if (Company.CompanyLabel.FirstOrDefault().ArticleLabel1ES != null || Company.CompanyLabel.FirstOrDefault().ArticleLabel18ES != null)
                        {
                            if (Language == 1)
                            {
                                filterContext.Controller.ViewBag.Classification1 = Company.CompanyLabel.FirstOrDefault().ArticleLabel1ES;
                                filterContext.Controller.ViewBag.Classification2 = Company.CompanyLabel.FirstOrDefault().ArticleLabel2ES;
                                filterContext.Controller.ViewBag.Classification3 = Company.CompanyLabel.FirstOrDefault().ArticleLabel3ES;
                                filterContext.Controller.ViewBag.Classification4 = Company.CompanyLabel.FirstOrDefault().ArticleLabel4ES;
                                filterContext.Controller.ViewBag.Classification5 = Company.CompanyLabel.FirstOrDefault().ArticleLabel5ES;
                                filterContext.Controller.ViewBag.Classification6 = Company.CompanyLabel.FirstOrDefault().ArticleLabel6ES;
                                filterContext.Controller.ViewBag.Classification7 = Company.CompanyLabel.FirstOrDefault().ArticleLabel7ES;

                                filterContext.Controller.ViewBag.Classification8 = Company.CompanyLabel.FirstOrDefault().ArticleLabel8ES;
                                filterContext.Controller.ViewBag.Classification9 = Company.CompanyLabel.FirstOrDefault().ArticleLabel9ES;
                                filterContext.Controller.ViewBag.Classification10 = Company.CompanyLabel.FirstOrDefault().ArticleLabel10ES;
                                filterContext.Controller.ViewBag.Classification11 = Company.CompanyLabel.FirstOrDefault().ArticleLabel11ES;
                                filterContext.Controller.ViewBag.Classification12 = Company.CompanyLabel.FirstOrDefault().ArticleLabel12ES;
                                filterContext.Controller.ViewBag.Classification13 = Company.CompanyLabel.FirstOrDefault().ArticleLabel13ES;
                                filterContext.Controller.ViewBag.Classification14 = Company.CompanyLabel.FirstOrDefault().ArticleLabel14ES;
                                filterContext.Controller.ViewBag.Classification15 = Company.CompanyLabel.FirstOrDefault().ArticleLabel15ES;
                                filterContext.Controller.ViewBag.Classification16 = Company.CompanyLabel.FirstOrDefault().ArticleLabel16ES;
                                filterContext.Controller.ViewBag.Classification17 = Company.CompanyLabel.FirstOrDefault().ArticleLabel17ES;
                                filterContext.Controller.ViewBag.Classification18 = Company.CompanyLabel.FirstOrDefault().ArticleLabel18ES;
                                filterContext.Controller.ViewBag.Classification19 = Company.CompanyLabel.FirstOrDefault().ArticleLabel19ES;
                                filterContext.Controller.ViewBag.Classification20 = Company.CompanyLabel.FirstOrDefault().ArticleLabel20ES;
                                filterContext.Controller.ViewBag.Classification21 = Company.CompanyLabel.FirstOrDefault().ArticleLabel21ES;
                                filterContext.Controller.ViewBag.Classification22 = Company.CompanyLabel.FirstOrDefault().ArticleLabel22ES;
                                filterContext.Controller.ViewBag.Classification23 = Company.CompanyLabel.FirstOrDefault().ArticleLabel23ES;
                            }
                            else
                            {
                                filterContext.Controller.ViewBag.Classification1 = Company.CompanyLabel.FirstOrDefault().ArticleLabel1EN;
                                filterContext.Controller.ViewBag.Classification2 = Company.CompanyLabel.FirstOrDefault().ArticleLabel2EN;
                                filterContext.Controller.ViewBag.Classification3 = Company.CompanyLabel.FirstOrDefault().ArticleLabel3EN;
                                filterContext.Controller.ViewBag.Classification4 = Company.CompanyLabel.FirstOrDefault().ArticleLabel4EN;
                                filterContext.Controller.ViewBag.Classification5 = Company.CompanyLabel.FirstOrDefault().ArticleLabel5EN;
                                filterContext.Controller.ViewBag.Classification6 = Company.CompanyLabel.FirstOrDefault().ArticleLabel6EN;
                                filterContext.Controller.ViewBag.Classification7 = Company.CompanyLabel.FirstOrDefault().ArticleLabel7EN;


                                filterContext.Controller.ViewBag.Classification8 = Company.CompanyLabel.FirstOrDefault().ArticleLabel8EN;
                                filterContext.Controller.ViewBag.Classification9 = Company.CompanyLabel.FirstOrDefault().ArticleLabel9EN;
                                filterContext.Controller.ViewBag.Classification10 = Company.CompanyLabel.FirstOrDefault().ArticleLabel10EN;
                                filterContext.Controller.ViewBag.Classification11 = Company.CompanyLabel.FirstOrDefault().ArticleLabel11EN;
                                filterContext.Controller.ViewBag.Classification12 = Company.CompanyLabel.FirstOrDefault().ArticleLabel12EN;
                                filterContext.Controller.ViewBag.Classification13 = Company.CompanyLabel.FirstOrDefault().ArticleLabel13EN;
                                filterContext.Controller.ViewBag.Classification14 = Company.CompanyLabel.FirstOrDefault().ArticleLabel14EN;
                                filterContext.Controller.ViewBag.Classification15 = Company.CompanyLabel.FirstOrDefault().ArticleLabel15EN;
                                filterContext.Controller.ViewBag.Classification16 = Company.CompanyLabel.FirstOrDefault().ArticleLabel16EN;
                                filterContext.Controller.ViewBag.Classification17 = Company.CompanyLabel.FirstOrDefault().ArticleLabel17EN;
                                filterContext.Controller.ViewBag.Classification18 = Company.CompanyLabel.FirstOrDefault().ArticleLabel18EN;
                                filterContext.Controller.ViewBag.Classification19 = Company.CompanyLabel.FirstOrDefault().ArticleLabel19EN;
                                filterContext.Controller.ViewBag.Classification20 = Company.CompanyLabel.FirstOrDefault().ArticleLabel20EN;
                                filterContext.Controller.ViewBag.Classification21 = Company.CompanyLabel.FirstOrDefault().ArticleLabel21EN;
                                filterContext.Controller.ViewBag.Classification22 = Company.CompanyLabel.FirstOrDefault().ArticleLabel22EN;
                                filterContext.Controller.ViewBag.Classification23 = Company.CompanyLabel.FirstOrDefault().ArticleLabel23EN;

                            }
                        }
                }
            }
            catch { }
        }

        #region GetMenu

        
        private IEnumerable<MenuVM> GetMenuForUser(int UserId, int Language)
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

        #endregion

        public override void OnActionExecuted(ActionExecutedContext filterContext)
        {
            try
            {
                string MenuUrl = filterContext.Controller.ViewBag.ActionMenuUrl;
                string MenuOperation = filterContext.Controller.ViewBag.ActionMenuOperation;
                int UserId = int.Parse(filterContext.HttpContext.User.Identity.GetUserId());

                filterContext.Controller.ViewBag.ShowCosts = filterContext.HttpContext.User.Identity.GetUserShowCost();
                filterContext.Controller.ViewBag.FormatDate = filterContext.HttpContext.User.Identity.GetFormatDate();
                if (MenuUrl != null)
                {
                    var RoleMenu = _RoleMenuRepository.FindBy(a => a.Menu.Url == MenuUrl && a.Roles.UserRole.Any(b => b.Admin_UserId_FK == UserId)).ToList();

                 var Redirect=   new RedirectToRouteResult(
                                       new RouteValueDictionary
                                       {
                                            { "Controller", "Home" },
                                            { "Action", "AccessDenied" },
                                            { "Area", "" }
                                       });

                    if (MenuOperation != null)
                    {
                        switch (MenuOperation)
                        {
                            case "Write":
                                if (!RoleMenu.Any(a => a.Write == true))
                                    filterContext.Result = Redirect;
                                break;
                            case "Edit":
                                if (!RoleMenu.Any(a => a.Edit == true))
                                    filterContext.Result = Redirect;
                                break;
                            case "Detail":
                                if (!RoleMenu.Any(a => a.Detail == true))
                                    filterContext.Result = Redirect;
                                break;
                        }

                    }
                    else
                    {
                        if (RoleMenu == null || RoleMenu.Count() < 1)
                            filterContext.Result = Redirect;
                    }

                    filterContext.Controller.ViewBag.Edit = RoleMenu.First().Edit;
                    filterContext.Controller.ViewBag.Write = RoleMenu.First().Write;
                    filterContext.Controller.ViewBag.Detail = RoleMenu.First().Detail;
                    
                   
                }
            }
            catch { }
        }

       
    }

    public class AjaxAuthorizeAttribute : AuthorizeAttribute
    {
        protected override void HandleUnauthorizedRequest(AuthorizationContext filterContext)
        {
            if (filterContext.HttpContext.Request.IsAjaxRequest()) filterContext.HttpContext.Items["AjaxPermissionDenied"] = true;

            base.HandleUnauthorizedRequest(filterContext);
        }
    }
}