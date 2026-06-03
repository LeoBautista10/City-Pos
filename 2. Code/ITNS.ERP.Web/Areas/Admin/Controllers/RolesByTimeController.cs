using ITNS.ERP.Controllers;
using ITNS.ERP.Data.Extensions.Admin;
using ITNS.ERP.Data.Infrastructure;
using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Localization;
using ITNS.ERP.Model;
using ITNS.ERP.Web.Helpers;
using ITNS.ERP.Web.ViewModels.Admin;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.Security;
using System.Globalization;

namespace ITNS.ERP.Web.Areas.Admin.Controllers
{
    public class RolesByTimeController : BaseController
    {

        #region Properties 
        private readonly IEntityBaseRepository<RolesByTime> _RolesByTimeRepository;
        protected readonly IComboBox _IComboBox;
        #endregion

        #region Constructor 
        public RolesByTimeController(
             IEntityBaseRepository<RolesByTime> RolesByTimeRepository
            , IComboBox IComboBox
            , IUnitOfWork unitOfWork
            )
            : base(unitOfWork)
        {
            _RolesByTimeRepository = RolesByTimeRepository;
            _IComboBox = IComboBox;
        }
        #endregion

        #region Action

        public ActionResult Index()
        {
            IEnumerable<RolesByTimeVM> result = new List<RolesByTimeVM>();
            //ViewBag.ActionMenuUrl = "/Admin/RolesByTime/Index";
            //ViewBag.ActionMenuOperation = "Detail";
            
            ViewBag.ThisUserisAnAdmin = User.IsInRole("Admin");
            try
            {
                bool ItIsThisUserAnAdmin = User.IsInRole("Admin");
               result = _RolesByTimeRepository.FindBy(a => (ItIsThisUserAnAdmin == true || a.Roles.CompanyId_FK == CurrentCompanyId))
                                                     .OrderBy(a => a.Roles.Name)
                                                     .ToList()
                                                     .Select(item =>new RolesByTimeVM(item));

                    

                string Log = ViewBag.CompanyRFC + " ; " + ViewBag.FullUserName + " ; " + CurrentUserId + " ; " + DateTime.Now
                 + "; Busqueda ; Catalogo Roles Tiempo";
                Utilities.SaveLogger(Log, CurrentPathFiles + "/" + CurrentCompanyId + "/Bitacora/");
            }
            catch { }
            return View(result);
        }


        public ActionResult Create()
        {
            ViewBag.Title = Resource.Catalog + " " + Resource.Roles + " " + Resource.Time;
            ViewBag.Action = "Create";
            //ViewBag.ActionMenuUrl = "/Admin/RolesByTime/Index";
            //ViewBag.ActionMenuOperation = "Detail";
            ViewBag.ThisUserisAnAdmin = User.IsInRole("Admin");
            ViewBag.Roles = _IComboBox.GetRoles();
            return View();
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(RolesByTimeVM vm)
        {
            try
            {


                if (_RolesByTimeRepository.RolExists(vm.RolesId.Value))
                    ModelState.AddModelError("RolesId", Resource.RolAssigend);


                if (ModelState.IsValid)
                {

                    RolesByTime newRole = new RolesByTime
                    {
                        RolesId_Fk = vm.RolesId.Value,
                        Description = vm.Description,
                        StartTime = vm.StartTime.Value,
                        EndTime = vm.EndTime.Value,
                        Active = vm.Active,
                        Created_User = CurrentUserId,
                        Created_Date = DateTime.Now
                    
                    };
                   

                    _RolesByTimeRepository.Add(newRole);

                    _unitOfWork.Commit();

                    return RedirectToAction("Index");

                }

            }
            catch
            {
               // ModelState.AddModelError("", Resource.AnUnexpectedError);
            }

            ViewBag.Title = Resource.Catalog + " " + Resource.Roles + " " + Resource.Time;
            ViewBag.Action = "Create";
            //ViewBag.ActionMenuUrl = "/Admin/Roles/Index";
            //ViewBag.ActionMenuOperation = "Write";
            ViewBag.ThisUserisAnAdmin = User.IsInRole("Admin");
            ViewBag.Roles = _IComboBox.GetRoles();
            return View("Create", vm);
        }

        public ActionResult Edit(int Id)
        {
            try
            {
                var UpdateRoles = _RolesByTimeRepository.GetSingle(a => a.Id == Id);
                if (UpdateRoles == null)
                    return RedirectToAction("Index");

                if ( !User.IsInRole("Admin"))
                    return RedirectToAction("Index");

                RolesByTimeVM Model = new RolesByTimeVM(UpdateRoles);

                ViewBag.Title = Resource.Edit + " " +  Resource.Roles + " " + Resource.Time;
                ViewBag.Action = "Edit";
                //ViewBag.ActionMenuUrl = "/Admin/Roles/Index";
                //ViewBag.ActionMenuOperation = "Write";
                ViewBag.ThisUserisAnAdmin = User.IsInRole("Admin");
                ViewBag.Roles = _IComboBox.GetRoles();

                return View("Create", Model);
            }
            catch { return RedirectToAction("Index"); }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(RolesByTimeVM vm)
        {
            try
            {
              
                var UpdateRolesEdit = _RolesByTimeRepository.GetSingle(a => a.Id == vm.Id);

                if (UpdateRolesEdit == null)
                    return RedirectToAction("Index");
                

                
                var existingRole = _RolesByTimeRepository.GetSingle(a => a.RolesId_Fk == vm.RolesId && a.Id != vm.Id);
                if (existingRole != null)
                {
                    ModelState.AddModelError("", "El rol con este ID de rol ya existe. No se puede duplicar.");
                   
                    goto _return;
                }

                
                if (ModelState.IsValid)
                {

                    UpdateRolesEdit.RolesId_Fk = vm.RolesId.Value;
                    UpdateRolesEdit.Description = vm.Description;
                    UpdateRolesEdit.StartTime = vm.StartTime.Value;
                    UpdateRolesEdit.EndTime = vm.EndTime.Value;
                    UpdateRolesEdit.Active = vm.Active;
                    UpdateRolesEdit.Modified_User = CurrentUserId;
                    UpdateRolesEdit.Modified_Date = DateTime.Now; 

            
                    _RolesByTimeRepository.Edit(UpdateRolesEdit);
                    _unitOfWork.Commit();


                    return RedirectToAction("Index");
                }
            }
            catch
            {
                ModelState.AddModelError("", Resource.AnUnexpectedError);
            }
            _return:
            ViewBag.Title = Resource.Edit + " " + Resource.Role;
            ViewBag.Action = "Edit";
            ViewBag.ThisUserisAnAdmin = User.IsInRole("Admin");
            ViewBag.Roles = _IComboBox.GetRoles();
            return View("Create", vm);
        }



        #endregion
    }
}