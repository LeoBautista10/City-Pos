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
using ITNS.ERP.Web.ViewModels.Warehouses;
using System.Web.Script.Serialization;
using System.Data.Entity;
using ITNS.ERP.Web.Identity;
using System.Web;
using Microsoft.AspNet.Identity.Owin;
using Microsoft.AspNet.Identity;

namespace ITNS.ERP.Web.Areas.Admin.Controllers
{
    public class SellerController : BaseController
    {
        #region Properties 
        private readonly ApplicationUserManager _UserManager;
        private readonly ApplicationSignInManager _SignInManager;
        private readonly IEntityBaseRepository<User> _UserRepository;
        private readonly IEntityBaseRepository<UserFinancial> _UserFinancialRepository;
        private readonly IEntityBaseRepository<Financial> _FinancialRepository;
        protected readonly IComboBox _IComboBox;
        protected readonly IUnitOfWork _UnitOfWork;
        #endregion

        #region Constructor 
        public SellerController(
              ApplicationUserManager userManager
            , ApplicationSignInManager signInManager
             ,IEntityBaseRepository<User> UserRepository
            , IEntityBaseRepository<UserFinancial> UserFinancialRepository
            , IEntityBaseRepository<Financial> FinancialRepository
            , IComboBox IComboBox
            , IUnitOfWork unitOfWork
            )
            : base(unitOfWork)
        {
            _UserManager = userManager;
            _SignInManager = signInManager;

            _UserRepository = UserRepository;
            _UserFinancialRepository = UserFinancialRepository;
            _FinancialRepository = FinancialRepository;
            _IComboBox = IComboBox;
            _UnitOfWork = unitOfWork;
        }
        public ApplicationUserManager UserManager
        {
            get
            {
                return _UserManager ?? HttpContext.GetOwinContext().GetUserManager<ApplicationUserManager>();
            }

        }
        #endregion

        #region Action

        public ActionResult Index()
        {
            ViewBag.ActionMenuOperation = "Detail";
            var result = new List<RegisterViewModel>();

            try
            {
                var us = _UserRepository.GetSingle(w => w.Id == CurrentUserId);
                bool isAdmin = us.UserRole.Any(r =>
                    r.Role.Name == "Admin" || r.Role.Name == "POS_VendedoresAdmin");

                var sellers = _UserRepository.GetSellers(isAdmin, us.Plaza);

                result = sellers.Select(u => new RegisterViewModel(u)).ToList();
            }
            catch
            {
               
            }

            return View(result);
        }





        [CustomActionFilter]
        public ActionResult Edit(int Id)
        { 
            ViewBag.ActionMenuOperation = "Edit";
            var us = _UserRepository.GetSingle(w => w.Id == CurrentUserId);
            bool isAdmin = us.UserRole.Any(r =>
                   r.Role.Name == "Admin" || r.Role.Name == "POS_VendedoresAdmin");
            try
            {

                var UpdateUser = _UserRepository.FindBy(a => a.Id == Id).FirstOrDefault();
                if (UpdateUser == null)
                    return RedirectToAction("Index");

                RegisterViewModel vm = new RegisterViewModel(UpdateUser);

                ViewBag.Title = Resource.Edit + " " + Resource.Seller + ": " + vm.UserName;
                ViewBag.Action = "Edit"; 
                ViewBag.Warehouse = _IComboBox.GetWarehouse(null, true); 
                ViewBag.Plaza = _IComboBox.GetPlaza(CurrentCompanyId, true);
                ViewBag.IsAdmin = isAdmin;
                return View("Edit", vm);
            }
            catch { return RedirectToAction("Index"); }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [CustomActionFilter]
        public ActionResult Edit(RegisterViewModel vm)
        { 
            ViewBag.ActionMenuOperation = "Edit";
            var us = _UserRepository.GetSingle(w => w.Id == CurrentUserId);
            bool isAdmin = us.UserRole.Any(r =>
                   r.Role.Name == "Admin" || r.Role.Name == "POS_VendedoresAdmin");
            try
            {
                var UpdateUser = _UserRepository.FindBy(a => a.Id == vm.Id).FirstOrDefault();
                if (UpdateUser == null)
                    return RedirectToAction("Index");

                _UserFinancialRepository.DeleteWhere(w => w.Adm_UserId_FK == UpdateUser.Id);
                _unitOfWork.Commit();

                if (vm.JsonFinancial != "" && vm.JsonFinancial != null)
                {
                    var ListItem = new JavaScriptSerializer().
                      Deserialize<List<WarehouseFinancialVM>>(vm.JsonFinancial);

                    foreach (var i in ListItem)
                    {
                        UserFinancial WD = new UserFinancial();
                        WD.Cat_FinancialId_FK = i.Cat_FinancialId.Value;
                        WD.Credential = i.Credential;
                        UpdateUser.UserFinancial.Add(WD);

                    }
                }

                UpdateUser.WHS_WarehouseId_FK = vm.WarehouseId;
                _UserManager.SetLockoutEnabled(vm.Id.Value, vm.Locked);

                if (isAdmin)
                    UpdateUser.Cat_PlazaId_FK = vm.Cat_PlazaId_FK;


                _UnitOfWork.Commit();

                ///UpdateUser.Locked = vm.Locked;
                if (vm.Locked)
                {
                    //if (!UserManager.IsLockedOut(vm.Id.Value))}
                    _UserManager.SetLockoutEndDate(vm.Id.Value, DateTime.Now.AddYears(15));
                }
                    else
                {
                    _UserManager.SetLockoutEndDate(vm.Id.Value, DateTime.Now.AddDays(-1));
                }

             

                return RedirectToAction("Index");
            }
            catch
            {
                ModelState.AddModelError("", Resource.AnUnexpectedError);
            }

            ViewBag.Title = Resource.Edit + " " + Resource.Seller + ": " + vm.UserName;
            ViewBag.Action = "Edit"; 
            ViewBag.Warehouse = _IComboBox.GetWarehouse(null, true); 
            ViewBag.Plaza = _IComboBox.GetPlaza(CurrentCompanyId, true);
            ViewBag.IsAdmin = isAdmin;
            return View("User", vm);
        }

        #endregion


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
        public ActionResult GetFinances()
        {
            List<SelectListItem> device = new List<SelectListItem>();
            try
            {
                device = _FinancialRepository.GetAll()
                    .Where(w => w.Cat_CompanyId_FK == CurrentCompanyId).Select(s => new SelectListItem { Value = s.Id + "", Text = s.Name }).ToList();

            }
            catch { }

            return Json(device);
        }
         
        public ActionResult GetDataFinances(int Id)
        {

            List<WarehouseFinancialVM> device = new List<WarehouseFinancialVM>();
            try
            {
                foreach (var s in _UserFinancialRepository.GetAll().Where(w => w.Adm_UserId_FK == Id))
                {
                    device.Add(new WarehouseFinancialVM(s));
                }

            }
            catch { }

            return Json(device);
        }
    }
}