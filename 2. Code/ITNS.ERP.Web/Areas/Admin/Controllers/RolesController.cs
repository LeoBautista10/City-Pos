using ITNS.ERP.Controllers;
using ITNS.ERP.Data.Extensions;
using ITNS.ERP.Data.Infrastructure;
using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Localization;
using ITNS.ERP.Model;
using ITNS.ERP.Web.Helpers.MappingEntitiesToVM;
using ITNS.ERP.Web.ViewModels.Admin;
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;
using System;
using ITNS.ERP.Web.Helpers;

namespace ITNS.ERP.Web.Areas.Admin.Controllers
{
    public class RolesController : BaseController
    {
        #region Properties 
        private readonly IEntityBaseRepository<Roles> _RolesRepository;
        private readonly IEntityBaseRepository<Menu> _MenuRepository;
        private readonly IEntityBaseRepository<RoleMenu> _RoleMenuRepository;
        private readonly IEntityBaseRepository<User> _UserRepository;
        protected readonly IComboBox _IComboBox;
        #endregion

        #region Constructor 
        public RolesController(
             IEntityBaseRepository<Roles> RolesRepository
            , IEntityBaseRepository<Menu> MenuRepository
            , IEntityBaseRepository<RoleMenu> RoleMenuRepository
            , IEntityBaseRepository<User> UserRepository
            , IComboBox IComboBox
            , IUnitOfWork unitOfWork
            )
            : base(unitOfWork)
        {
            _RolesRepository = RolesRepository;
            _MenuRepository = MenuRepository;
            _RoleMenuRepository = RoleMenuRepository;
            _UserRepository = UserRepository;
            _IComboBox = IComboBox;
        }
        #endregion

        #region Action

        public ActionResult Index()
        {
            ICollection<RolesVM> result = new List<RolesVM>();
            ViewBag.ActionMenuUrl = "/Admin/Roles/Index";
            ViewBag.ActionMenuOperation = "Detail";
            ViewBag.Company = _IComboBox.GetCompany(true);
            ViewBag.ThisUserisAnAdmin = User.IsInRole("Admin");
            try
            {
                bool ItIsThisUserAnAdmin= User.IsInRole("Admin"); 

                foreach (var item in _RolesRepository.GetAll().Where(a=> (ItIsThisUserAnAdmin == true || a.CompanyId_FK == CurrentCompanyId)).OrderBy(a => a.Name ))
                    result.Add(new RolesVM(item));

                string Log = ViewBag.CompanyRFC + " ; " + ViewBag.FullUserName + " ; " + CurrentUserId + " ; " + DateTime.Now
                 + "; Busqueda ; Catalogo Roles";
                Utilities.SaveLogger(Log, CurrentPathFiles + "/" + CurrentCompanyId + "/Bitacora/");
            }
            catch { }
            ViewBag.SystemFilterValue = 3;
            return View(result);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Index(int? CompanyId, bool? System)
        {
            ICollection<RolesVM> result = new List<RolesVM>();
            ViewBag.ActionMenuUrl = "/Admin/Roles/Index";
            ViewBag.ActionMenuOperation = "Detail";
            ViewBag.Company = _IComboBox.GetCompany(true);
            ViewBag.ThisUserisAnAdmin = User.IsInRole("Admin");
            try {

                //bool? _System=null;

                //switch (System)
                //{
                //    case 1:
                //        _System = true;
                //        break;
                //    case 2:
                //        _System = false;
                //        break;
                //    default:
                //        break;
                //}

                var DataRoles = _RolesRepository.GetAll()
                                                    .Where(m => (CompanyId==null||m.CompanyId_FK== CompanyId)  && (System == null || m.System == System))
                                                    .OrderBy(a => a.Name);

                foreach(var item in DataRoles)
                    result.Add(new RolesVM(item));


            }
            catch { }
            ViewBag.SystemFilterValue = System;
            return View(result);
        }

        public ActionResult Create()
        {
            ViewBag.Title = Resource.New + " " + Resource.Role;
            ViewBag.Action = "Create";
            ViewBag.Actiontype = "Create";
            ViewBag.ActionMenuUrl = "/Admin/Roles/Index";
            ViewBag.ActionMenuOperation = "Detail";
            ViewBag.ThisUserisAnAdmin = User.IsInRole("Admin");
            ViewBag.Company = _IComboBox.GetCompany(true);
            return View("Role",new RolesVM(){ System=false});
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(RolesVM vm)
        {
            try
            {
              

                if (_RolesRepository.RolNameExists(vm.Name.Trim(), null, vm.CompanyId))
                    ModelState.AddModelError("Name",Resource.ThisRoleAlreadyExists);
                
                
                if (ModelState.IsValid)
                {

                    Roles newRole = new Roles
                    {
                        Name = vm.Name,
                        Observation=vm.Observation,
                        CompanyId_FK = User.IsInRole("Admin")? vm.CompanyId:CurrentCompanyId,
                        System = User.IsInRole("Admin") && vm.System
                    };
                    //if (!vm.System)
                        //newRole.CompanyId_FK = CurrentCompanyId;

                    _RolesRepository.Add(newRole);

                        _unitOfWork.Commit();

                        return RedirectToAction("Index");
                  
                }         
                
            }
            catch
            {
                ModelState.AddModelError("", Resource.AnUnexpectedError);
            }

            ViewBag.Title = Resource.Add + " " + Resource.Role;
            ViewBag.Action = "Create";
            ViewBag.Actiontype = "Create";
            ViewBag.ActionMenuUrl = "/Admin/Roles/Index";
            ViewBag.ActionMenuOperation = "Write";
            ViewBag.ThisUserisAnAdmin = User.IsInRole("Admin");
            ViewBag.Company = _IComboBox.GetCompany(true);
            return View("Role", vm);
        }

        public ActionResult Edit(int Id)
        {
            try
            {
                var UpdateRoles = _RolesRepository.GetAll().FirstOrDefault(a => a.Id == Id);
                if (UpdateRoles == null)
                    return RedirectToAction("Index");

                if(UpdateRoles.System && !User.IsInRole("Admin"))
                    return RedirectToAction("Index");

                RolesVM Model = new RolesVM(UpdateRoles);

                ViewBag.Title = Resource.Edit + " " + Resource.Role;
                ViewBag.Action = "Edit";
                ViewBag.Actiontype = "Edit";
                ViewBag.ActionMenuUrl = "/Admin/Roles/Index";
                ViewBag.ActionMenuOperation = "Write";
                ViewBag.ThisUserisAnAdmin = User.IsInRole("Admin");
                ViewBag.Company = _IComboBox.GetCompany(true);

                return View("Role", Model);
            }
            catch { return RedirectToAction("Index"); }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(RolesVM vm)
        {
            try
            {

                var UpdateRolesEdit = _RolesRepository.GetAll().FirstOrDefault(a => a.Id == vm.Id);

                if (UpdateRolesEdit == null)
                    return RedirectToAction("Index");

                if (ModelState.IsValid)
                {
                    UpdateRolesEdit.UpdateRoles(vm);

                    _RolesRepository.Edit(UpdateRolesEdit);
                    _unitOfWork.Commit();
                    return RedirectToAction("Index");
                }
            }
            catch
            {
                ModelState.AddModelError("", Resource.AnUnexpectedError);
            }

            ViewBag.Title = Resource.Edit + " " + Resource.Role;
            ViewBag.Action = "Edit";
            ViewBag.Actiontype = "Edit";
            ViewBag.ActionMenuUrl = "/Admin/Roles/Index";
            ViewBag.ActionMenuOperation = "Edit";
            ViewBag.ThisUserisAnAdmin = User.IsInRole("Admin");
            ViewBag.Company = _IComboBox.GetCompany(true);
            return View("Role", vm);
        }

        public ActionResult RoleMenu(int Id, bool? Admin)
        {
            try
            {
                ICollection<MenuVM> Result = new List<MenuVM>();

                var Role = _RolesRepository.GetSingle(a => a.Id == Id);
                if (Role == null)
                    return RedirectToAction("Index");

                if (Role.System)
                    if (Admin == null || !Admin.Value)
                        return RedirectToAction("Index");

                var MenuParentIds = _MenuRepository.FindBy(a => a.Active).Select(a => a.ParentId).Distinct();
                var MenuNoParentIds = _MenuRepository
                    .FindBy(a =>
                        a.Active
                        && !MenuParentIds.Contains(a.Id)
                    )
                    .Select(a => a.Id);

                var RoleMenuIds = _RoleMenuRepository
                    .FindBy(a => 
                        a.Admin_RoleId_FK == Role.Id
                        && MenuNoParentIds.Contains(a.Admin_MenuId_FK)
                    )
                    .Select(a => a.Admin_MenuId_FK);

                foreach (var item in _MenuRepository.FindBy(a => a.Active && a.ParentId == null).OrderBy(a => a.Order))
                    Result.Add(new MenuVM(item, 1, RoleMenuIds, true));

                ViewBag.Step1 = Result;
                ViewBag.RoleId = Role.Id;
                ViewBag.Title = Resource.Menu + ": " + Role.Name;
            }
            catch { return RedirectToAction("Index"); }

            ViewBag.ActionMenuUrl = "/Admin/Roles/Index";
            ViewBag.ActionMenuOperation = "Edit";

            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult RoleMenu(IEnumerable<RoleMenuVM> vm)
        {
            ViewBag.ActionMenuUrl = "/Admin/Roles/Index";
            ViewBag.ActionMenuOperation = "Edit";
            try
            {
                foreach (var item in vm)
                {
                    var RoleMenu = _RoleMenuRepository.GetSingle(a => a.Admin_RoleId_FK == item.RoleId && a.Admin_MenuId_FK == item.MenuId);
                    if (RoleMenu != null)
                        RoleMenu.ConfigRoleMenu(item);
                }

                _unitOfWork.Commit();

                return RedirectToAction("Index");
            }
            catch { return RedirectToAction("Index"); }


        }

        [HttpPost]
        public ActionResult SaveRoleMenu(int RoleId, List<int> MenuIds)
        {
            ViewBag.ActionMenuUrl = "/Admin/Roles/Index";
            ViewBag.ActionMenuOperation = "Edit";

            try
            {
                var Role = _RolesRepository.GetSingle(a => a.Id == RoleId);
                if (Role == null)
                    return Json(0);

                var NoDeleteMenuIds = _RoleMenuRepository.FindBy(a => a.Admin_RoleId_FK == Role.Id && MenuIds.Contains(a.Admin_MenuId_FK)).Select(a => a.Admin_MenuId_FK);
                _RoleMenuRepository.DeleteWhere(a => a.Admin_RoleId_FK == Role.Id && !MenuIds.Contains(a.Admin_MenuId_FK));

                foreach (var item in MenuIds.Where(a => !NoDeleteMenuIds.Contains(a)))
                {
                    RoleMenu NewRoleMenu = new RoleMenu();
                    NewRoleMenu.AddRoleMenu(RoleId, item, CurrentUserId);
                    _RoleMenuRepository.Add(NewRoleMenu);
                }

                _unitOfWork.Commit();

                ICollection<RoleMenuVM> Result = new List<RoleMenuVM>();
                foreach (var item in _RoleMenuRepository.FindBy(a => a.Admin_RoleId_FK == Role.Id))
                    Result.Add(new RoleMenuVM(item, 1));

                return PartialView("dtRoleMenu", Result);
            }
            catch { return Json(0); }
       
        }

        public ActionResult RoleByUser()
        {
            ViewBag.User = _IComboBox.GetUserByCompany(CurrentCompanyId);
            ViewBag.Role = _IComboBox.GetRoles();
            return View();
        }

        [HttpPost]
        public ActionResult RoleByUser(int? Role, int? User)
        {
            ICollection<UserVM> Result = new List<UserVM>();
            try
            {
                var data = _RolesRepository.FindBy(a => (Role == null || a.Id == Role) 
                && (User == null || a.UserRole.Any(b => b.Admin_UserId_FK == User))
                );
                
                foreach (var item in data) 
                        Result.Add(new UserVM(item, User));
            }
            catch { ModelState.AddModelError("", Resource.AnUnexpectedError); }

            ViewBag.User = _IComboBox.GetUserByCompany(CurrentCompanyId);
            ViewBag.Role = _IComboBox.GetRoles();

            return View(Result);
        }
        #endregion
      
    }
}