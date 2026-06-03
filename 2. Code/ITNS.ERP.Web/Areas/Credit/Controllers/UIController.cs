using ITNS.ERP.Controllers;
using ITNS.ERP.Data.Infrastructure;
using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Model;
using ITNS.ERP.Web.ViewModels.Admin;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace ITNS.ERP.Web.Areas.Credit.Controllers
{
    public class UIController : BaseController
    {

        

        private readonly IEntityBaseRepository<User> _UserRepository;
        private readonly IEntityBaseRepository<Menu> _MenuRepository;
        private readonly IEntityBaseRepository<RoleMenu> _RoleMenuRepository;
        private readonly IEntityBaseRepository<UserRole> _UserRoleRepository;

        public UIController(IUnitOfWork unitOfWork 
           , IEntityBaseRepository<User> UserRepository
            , IEntityBaseRepository<Menu> MenuRepository
            , IEntityBaseRepository<RoleMenu> RoleMenuRepository
            , IEntityBaseRepository<UserRole> UserRoleRepository) : base(unitOfWork)
        {
            _UserRepository = UserRepository;
            _MenuRepository = MenuRepository;
            _RoleMenuRepository = RoleMenuRepository;
            _UserRoleRepository = UserRoleRepository;

        }
        // GET: Credit/Default
        public ActionResult Index()
        {
            return View();
        }

        public ActionResult GetUserMenu()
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

            return View("/Views/Shared/_Citycell_Menu.cshtml", _GetUserMenu(CurrentUserId, Language));
        }

        public ActionResult GetComponent(string Id)
        {
            return Content(_AssembleComponent(Id), "text/javascript");
        }

        private IEnumerable<MenuVM> _GetUserMenu(int UserId, int Language)
        {

            ICollection<MenuVM> Menu = new List<MenuVM>();

            bool CreUser = (User.IsInRole("CRE_POSVenta") || User.IsInRole("CRE_Admin"));

            if (CreUser)
            {
                try
                {
                    var UserRoleIds = _UserRoleRepository.FindBy(a => a.Admin_UserId_FK == UserId).Select(a => a.Admin_RoleId_FK);
                    var UserMenuIds = _RoleMenuRepository.FindBy(a => UserRoleIds.Contains(a.Admin_RoleId_FK)).Select(a => a.Admin_MenuId_FK).Distinct();
                    var MenuParents = _MenuRepository.FindBy(a => UserMenuIds.Contains(a.Id) && a.ParentId == null && a.Active);

                    foreach (var item in MenuParents.OrderBy(a => a.Order))
                        Menu.Add(new MenuVM(item, Language, UserMenuIds));

                }
                catch { }

            }

            return Menu;
        }

        private string _AssembleComponent(string Id)
        {
            string js = Id + ".js";
            string ui = Id + ".html";

            string folderPath = Server.MapPath("~/Content/Components/Credit/" + Id);

            string jsPath = Path.Combine(folderPath, js);
            string uiPath = Path.Combine(folderPath, ui);

            string jsContent = System.IO.File.ReadAllText(jsPath);
            string uiContent = System.IO.File.ReadAllText(uiPath);

            jsContent = jsContent.Replace("__GUI__", uiContent);

            return jsContent;
        }

    }
}