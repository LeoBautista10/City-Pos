using ITNS.ERP.Controllers;
using ITNS.ERP.Data.Extensions;
using ITNS.ERP.Data.Infrastructure;
using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Localization;
using ITNS.ERP.Model;
using ITNS.ERP.Services;
using ITNS.ERP.Web.Helpers.MappingEntitiesToVM;
using ITNS.ERP.Web.ViewModels.Admin;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Web.Mvc;
using Utilities = ITNS.ERP.Web.Helpers.Utilities;

namespace ITNS.ERP.Web.Areas.Admin.Controllers
{
    public class MenuController : BaseController
    {
        #region Properties
        private readonly IEntityBaseRepository<Menu> _MenuRepository;
        #endregion

        #region Constructor
        public MenuController(
            IEntityBaseRepository<Menu> MenuRepository
            ,IUnitOfWork _unitOfWork
            )
            : base(_unitOfWork)
        {
            _MenuRepository = MenuRepository;
        }
        #endregion

        #region Actions

        public ActionResult Index()
        {
            if (User.IsInRole("Admin"))
            {
                ViewBag.ActionView = "Menu/Index";
                ViewBag.ConfigMenu = _GetMenu();
                ViewBag.MenuItems = Json(_MenuItems());
                return View();
            }
            return RedirectToAction("Index", "Home", new { area = "" });
        }

        public ActionResult IndexB(int? Id)
        {
            ViewBag.Id = Id;
            ViewBag.ParentId = null;
            ViewBag.TopLevelMenu = "Menú Raíz";
            ViewBag.NavMenu = "Menú Raíz | ";
            if (User.IsInRole("Admin"))
            {
                ViewBag.ActionView = "Menu/Index";

                if(Id != null)
                {
                    var menu = _MenuRepository.All.AsNoTracking().Where(a => a.Id == Id.Value).FirstOrDefault();
                    if (menu != null)
                    {
                        ViewBag.ParentId = menu.ParentId;
                        ViewBag.TopLevelMenu = $"Menú {menu.Es_mx}";
                        _NavMenu(menu);
                        ViewBag.NavMenu += " @ " + menu.Es_mx + " | " + menu.Id;
                    }

                }

                return View(_MenuItemsB(Id));
            }
            return RedirectToAction("IndexB", "Home", new { area = "" });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Search(string q)
        {
            ViewBag.q = q;
            ViewBag.TopLevelMenu = $"Resultado de búsqueda para '{q}'";
            if (User.IsInRole("Admin"))
            {
                ViewBag.ActionView = "Menu/Index";
                return View("IndexB", _Search(q));
            }
            return RedirectToAction("IndexB", "Home", new { area = "" });
        }

        public ActionResult Create(int? Id)
        {
            if (User.IsInRole("Admin"))
            {
                ViewBag.ParentId = null;
                ViewBag.ParentName = null;
                ViewBag.MenuLocation = null;
                ViewBag.ActionView = "Menu/Index";
                ViewBag.NavMenu = "Menú Raíz | ";
                ViewBag.Tree = _GetMenu();

                MenuVM vm = new MenuVM();
                var parent = _MenuRepository.All.AsNoTracking().Where(b => b.Id == Id.Value).FirstOrDefault();
                _NavMenu(parent);
                if (parent != null)
                {
                    ViewBag.ParentId = parent.Id;
                    ViewBag.ParentName = parent?.Es_mx ?? "Menú Raíz";
                }
                ViewBag.MenuLocation = parent == null ? _MenuItemsB(null) : _MenuItemsB(parent.Id);
                if (ViewBag.ParentName == null)
                {
                    ViewBag.ParentName = "Menú Raíz";
                }
                if (ViewBag.ParentName != "Menú Raíz")
                {
                    ViewBag.NavMenu += " / " + ViewBag.ParentName + " | " + ViewBag.ParentId;
                }
                return View(vm);

            }
            return RedirectToAction("IndexB", "Home", new { area = "" });
        }
        
        public ActionResult Edit(int? Id)
        {
            if (User.IsInRole("Admin"))
            {
                ViewBag.ParentId = null;
                ViewBag.ParentName = null;
                ViewBag.MenuLocation = null;
                ViewBag.ActionView = "Menu/Index";
                ViewBag.NavMenu = "Menú Raíz | ";

                if (Id != null)
                {
                    MenuVM vm = null;
                    var a = _MenuRepository.All.AsNoTracking().Where(b=>b.Id == Id.Value).FirstOrDefault();
                    if(a != null)
                    {
                        vm = new MenuVM
                        {
                            Id = a.Id
                        ,
                            Name = a.Es_mx
                        ,
                            Url = a.Url
                        ,
                            Icon = a.Icon
                        ,
                            Active = a.Active
                        ,
                            ParentId = a.ParentId
                        ,
                            Submenu = _MenuItemsB(a.Id)
                        };
                        var parent = _MenuRepository.All.AsNoTracking().Where(b => b.Id == a.ParentId).FirstOrDefault();
                        _NavMenu(parent);
                        ViewBag.ParentId = a.ParentId;
                        ViewBag.ParentName = parent?.Es_mx ?? "Menú Raíz";
                        ViewBag.MenuLocation = parent == null ? _MenuItemsB(null) : _MenuItemsB(parent.Id);
                        if (ViewBag.ParentName != "Menú Raíz")
                        {
                            ViewBag.NavMenu += " / " + ViewBag.ParentName + " | " + ViewBag.ParentId;
                        }
                    }
                    ViewBag.Tree = _GetMenu(ExcludeMenu: Id);
                    return View(vm);
                }
            }
            return RedirectToAction("IndexB", "Home", new { area = "" });
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult CreateMenuItem(MenuVM vm, string menuItems)
        {
            if (User.IsInRole("Admin"))
            {

                Menu menu = new Menu();
                menu.Active = vm.Active;
                menu.Es_mx = vm.Name;
                menu.Icon = vm.Icon;
                menu.Url = vm.Url;
                menu.ParentId = vm.ParentId;
                menu.Created_User = CurrentUserId;
                menu.Created_Date = DateTime.Now;
                menu.Order = 0;
                _MenuRepository.Add(menu);
                _unitOfWork.Commit();

                int i = 0;
                var arr = menuItems.Split('|');
                foreach (var item in arr)
                {
                    if (string.IsNullOrEmpty(item)) continue;

                    i++;
                    int Id = Convert.ToInt32(item.Trim());
                    if (Id==0)
                    {
                        Id = menu.Id;
                        menu.Order = i;
                        _MenuRepository.Edit(menu);
                    }
                    else
                    {
                        var e = _MenuRepository.GetAll().FirstOrDefault(a => a.Id == Id);
                        if (e !=null)
                        {
                            e.Order = i;
                        }
                        _MenuRepository.Edit(e);
                    }
                }
                _unitOfWork.Commit();


                return RedirectToAction("IndexB", new { Id = vm.ParentId });
            }
            return RedirectToAction("Index", "Home", new { area = "" });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult UpdateMenuItem(MenuVM vm, string menuItems, string NewParentId = "")
        {
            if (User.IsInRole("Admin"))
            {
                var menu = _MenuRepository.GetAll().FirstOrDefault(a => a.Id == vm.Id);
                if (menu != null)
                {
                    menu.Active = vm.Active;
                    menu.Es_mx = vm.Name;
                    menu.Icon = vm.Icon;
                    menu.Url = vm.Url;
                    menu.ParentId = vm.ParentId;
                    menu.Modified_User = CurrentUserId;
                    menu.Modified_Date = DateTime.Now;
                    _MenuRepository.Edit(menu);
                    _unitOfWork.Commit();

                    int i = 0;
                    var arr = menuItems.Split('|');
                    foreach(var item in arr)
                    {
                        if (string.IsNullOrEmpty(item)) continue;

                        i++;
                        int Id = Convert.ToInt32(item.Trim());
                        menu = _MenuRepository.GetAll().FirstOrDefault(a => a.Id == Id);
                        menu.Order = i;
                        _MenuRepository.Edit(menu);
                    }
                    _unitOfWork.Commit();
                }
                return RedirectToAction("IndexB", new { Id = vm.ParentId });
            }
            return RedirectToAction("Index", "Home", new { area = "" });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult SetMenu(string id, string name, string url, string parentId, string icon, string active)
        {
            string result = "";
            if (User.IsInRole("Admin"))
            {
                int Id = Convert.ToInt32(id);
                bool Active = Convert.ToBoolean(active);
                int ParentId = Convert.ToInt32(parentId);
                try
                {
                    if (_MenuRepository.NameExists(name, Id))
                    {
                        result = "menu already exists";
                    }
                    else
                    {
                        var items = _MenuRepository.FindBy(a => a.ParentId == ParentId).Max(a => a.Order);
                        var order = items + 1;
                        var ThisMenu = _MenuRepository.GetAll().FirstOrDefault(a => a.Id == Id);
                        if (ThisMenu == null)
                        {
                            Model.Menu NewMenu = new Model.Menu();
                            NewMenu.Active = Active;
                            NewMenu.Es_mx = name;
                            NewMenu.Icon = icon;
                            NewMenu.Url = url;
                            NewMenu.ParentId = ParentId;
                            NewMenu.Created_User = CurrentUserId;
                            NewMenu.Created_Date = DateTime.Now;
                            NewMenu.Order = order;
                            _MenuRepository.Add(NewMenu);
                        }
                        else
                        {
                            ThisMenu.Active = Active;
                            ThisMenu.Es_mx = name;
                            ThisMenu.Icon = icon;
                            ThisMenu.Url = url;
                            ThisMenu.ParentId = ParentId;
                            ThisMenu.Modified_User = CurrentUserId;
                            ThisMenu.Modified_Date = DateTime.Now;
                            _MenuRepository.Edit(ThisMenu);
                        }
                        _unitOfWork.Commit();
                        result = "success";
                    }

                }
                catch (Exception ex)
                {
                    result = ex.Message;
                }
            }
            return Json(result);
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult UpdateMenu(string menuItems, string structure)
        {
            string result = "";
            if (User.IsInRole("Admin"))
            {
                List<Menu> menuList = JsonConvert.DeserializeObject<List<Menu>>(menuItems);
                List<SimpleTree> tree = JsonConvert.DeserializeObject<List<SimpleTree>>(structure);


                if (menuList!=null)
                    result += UpdateMenuItem(menuList);

                SetStructure(tree);

                _unitOfWork.Commit();

            }
            return Json(result);
        }


        #endregion

        #region Private

        private string UpdateMenuItem(List<Menu> menuList)
        {
            string result = "";

            for (int i = 0; i < menuList.Count(); i++)
            {
                Menu m = menuList[i];
                int Id = Convert.ToInt32(m.Id);
                bool Active = Convert.ToBoolean(m.Active);
                string name = m.Es_mx;
                string icon = m.Icon;
                string url = m.Url;
                try
                {

                    var ThisMenu = _MenuRepository.GetAll().FirstOrDefault(a => a.Id == Id);
                    if (ThisMenu == null)
                    {
                        Model.Menu NewMenu = new Model.Menu();
                        NewMenu.Active = Active;
                        NewMenu.Es_mx = name;
                        NewMenu.En_us = name;
                        NewMenu.Icon = icon;
                        NewMenu.Url = url;
                        /*
                         * Verificar si el nuevo elemento de menú depende de otro ya existente.
                         * Si m.ParentId == 0 entonces es un elemento de menú raíz (top level menu) 
                         * El valor de NewMenu.ParentId debe ser null
                         * 
                         * De lo contario, asignar en NewMenu.ParentId el valor correspondiente.
                         * 
                         */
                        if (m.ParentId != 0)
                        {
                            NewMenu.ParentId = m.ParentId != null ? Convert.ToInt32(m.ParentId) : m.ParentId;
                        }
                        NewMenu.Created_User = CurrentUserId;
                        NewMenu.Created_Date = DateTime.Now;
                        NewMenu.Order = 0;
                        _MenuRepository.Add(NewMenu);
                    }
                    else
                    {
                        ThisMenu.Active = Active;
                        ThisMenu.Es_mx = name;
                        ThisMenu.En_us = name;
                        ThisMenu.Icon = icon;
                        ThisMenu.Url = url;
                        ThisMenu.ParentId = m.ParentId != null ? Convert.ToInt32(m.ParentId) : m.ParentId;
                        ThisMenu.Modified_User = CurrentUserId;
                        ThisMenu.Modified_Date = DateTime.Now;
                        _MenuRepository.Edit(ThisMenu);
                    }


                    //if (_MenuRepository.NameExists(name, Id))
                    //{
                    //    result = "menu already exists";
                    //}
                    //else
                    //{
                    //    var ThisMenu = _MenuRepository.GetAll().FirstOrDefault(a => a.Id == Id);
                    //    if (ThisMenu == null)
                    //    {
                    //        Model.Menu NewMenu = new Model.Menu();
                    //        NewMenu.Active = Active;
                    //        NewMenu.Es_mx = name;
                    //        NewMenu.En_us = name;
                    //        NewMenu.Icon = icon;
                    //        NewMenu.Url = url;
                    //        /*
                    //         * Verificar si el nuevo elemento de menú depende de otro ya existente.
                    //         * Si m.ParentId == 0 entonces es un elemento de menú raíz (top level menu) 
                    //         * El valor de NewMenu.ParentId debe ser null
                    //         * 
                    //         * De lo contario, asignar en NewMenu.ParentId el valor correspondiente.
                    //         * 
                    //         */
                    //        if (m.ParentId != 0) {
                    //            NewMenu.ParentId = m.ParentId != null ? Convert.ToInt32(m.ParentId) : m.ParentId;
                    //        }
                    //        NewMenu.Created_User = CurrentUserId;
                    //        NewMenu.Created_Date = DateTime.Now;
                    //        NewMenu.Order = 0;
                    //        _MenuRepository.Add(NewMenu);
                    //    }
                    //    else
                    //    {
                    //        ThisMenu.Active = Active;
                    //        ThisMenu.Es_mx = name;
                    //        ThisMenu.En_us = name;
                    //        ThisMenu.Icon = icon;
                    //        ThisMenu.Url = url;
                    //        ThisMenu.ParentId = m.ParentId != null ? Convert.ToInt32(m.ParentId) : m.ParentId;
                    //        ThisMenu.Modified_User = CurrentUserId;
                    //        ThisMenu.Modified_Date = DateTime.Now;
                    //        _MenuRepository.Edit(ThisMenu);
                    //    }
                    //}

                }
                catch (Exception ex)
                {
                    result = ex.Message;
                }

            }

            return result;
        }
        private void SetStructure(List<SimpleTree> tree)
        {
            int i = 1;
            foreach (SimpleTree item in tree)
            {
                SetParent(item);

                //  Los elementos de primer nivel en List<SimpleTree> representan un menú en la raíz (top level menu).
                //  Por lo tanto, el valor ParentId debe ser null
                var ThisMenu = _MenuRepository.GetAll().FirstOrDefault(a => a.Id == item.Id);
                if (ThisMenu != null)
                {
                    ThisMenu.ParentId = null;
                    ThisMenu.Order = i;
                    i++;
                    _MenuRepository.Edit(ThisMenu);
                }

            }
        }
        private void SetParent(SimpleTree parent)
        {
            int i = 1;
            int parentId = parent.Id;
            foreach(SimpleTree item in parent.children)
            {
                int Id = item.Id;
                var ThisMenu = _MenuRepository.GetAll().FirstOrDefault(a => a.Id == Id);
                if (ThisMenu!=null)
                {
                    ThisMenu.ParentId = parentId;
                    ThisMenu.Order = i;
                    i++;
                    _MenuRepository.Edit(ThisMenu);
                    if (item.children.Count() > 0)
                        SetParent(item);
                }
            }

        }
        private IEnumerable<MenuVM> _MenuItems()
        {
            ICollection<MenuVM> Menu = new List<MenuVM>();
            try
            {
                var menu = _MenuRepository.GetAll();

                foreach (var a in menu)
                {
                    Menu.Add(new MenuVM
                    {
                        Id = a.Id
                        ,
                        Name = a.Es_mx
                        ,
                        Url = a.Url
                        ,
                        Icon = a.Icon
                        ,
                        Active = a.Active
                        ,
                        ParentId = a.ParentId
                    });
                }
            }
            catch { }

            return Menu;

        }
        private IEnumerable<MenuVM> _GetMenu(int? ExcludeMenu = 0)
        {
            ICollection<MenuVM> Menu = new List<MenuVM>();

            try
            {
                var menu = _MenuRepository.FindBy(a => a.ParentId == null && (a.Url == "" || a.Url == "#")).OrderBy(a => a.Order);

                foreach (var a in menu)
                {
                    if (a.Id == ExcludeMenu) continue;

                    Menu.Add(new MenuVM
                    {
                        Id = a.Id
                        ,
                        Name = a.Es_mx
                        ,
                        Url = a.Url
                        ,
                        Icon = a.Icon
                        ,
                        Active = a.Active
                        ,
                        ParentId = a.ParentId
                        ,
                        Submenu = _GetSubMenu(a.Id, ExcludeMenu)
                    });
                }
            }
            catch { }

            return Menu;
        }
        private IEnumerable<MenuVM> _GetSubMenu(int ParentID, int? ExcludeMenu = 0)
        {
            ICollection<MenuVM> SubMenu = new List<MenuVM>();

            try
            {
                var menu = _MenuRepository.FindBy(a => a.ParentId == ParentID && (a.Url == "" || a.Url == "#")).OrderBy(a => a.Order);

                foreach (var a in menu)
                {
                    if (a.Id == ExcludeMenu) continue;

                    SubMenu.Add(new MenuVM
                    {
                        Id = a.Id
                        ,
                        Name = a.Es_mx
                        ,
                        Url = a.Url
                        ,
                        Icon = a.Icon
                        ,
                        Active = a.Active
                        ,
                        ParentId = a.ParentId
                        ,
                        Submenu = _GetSubMenu(a.Id)
                    });
                }
            }
            catch { }

            return SubMenu;
        }

        private IEnumerable<MenuVM> _MenuItemsB(int? ParentId)
        {
            ICollection<MenuVM> Menu = new List<MenuVM>();
            try
            {
                var menu = _MenuRepository.All.AsNoTracking().Where(a=>a.ParentId == ParentId).OrderBy(a=>a.Order);
                foreach (var a in menu)
                {
                    var items = _MenuRepository.All.AsNoTracking().Where(b => b.ParentId == a.Id)?.Count();
                    Menu.Add(new MenuVM
                    {
                        Id = a.Id
                        ,
                        Name = a.Es_mx
                        ,
                        Url = a.Url
                        ,
                        Icon = a.Icon
                        ,
                        Active = a.Active
                        ,
                        ParentId = a.ParentId
                        ,
                        SubmenuItemsCount = items == null ? 0 : items.Value
                    });
                }
            }
            catch { }

            return Menu;

        }
        private IEnumerable<MenuVM> _Search(string Criteria)
        {
            ICollection<MenuVM> Menu = new List<MenuVM>();
            try
            {
                var menu = _MenuRepository.All.AsNoTracking().Where(a => a.Es_mx.Contains(Criteria) || a.Url.Contains(Criteria));
                foreach (var a in menu)
                {
                    var items = _MenuRepository.All.AsNoTracking().Where(b => b.ParentId == a.Id)?.Count();
                    Menu.Add(new MenuVM
                    {
                        Id = a.Id
                        ,
                        Name = a.Es_mx
                        ,
                        Url = a.Url
                        ,
                        Icon = a.Icon
                        ,
                        Active = a.Active
                        ,
                        ParentId = a.ParentId
                        ,
                        SubmenuItemsCount = items == null ? 0 : items.Value
                    }); ;
                }
            }
            catch { }

            return Menu;

        }

        private void _NavMenu(Menu m)
        {
            if (m == null) return;
            var parentMenu = m.ParentMenu;
            if (parentMenu != null)
            {
                ViewBag.NavMenu += " @ " + parentMenu.Es_mx + " | " + parentMenu.Id;
                _NavMenu(parentMenu);
            }
        }


        #endregion
    }
}