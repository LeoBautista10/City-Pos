using ITNS.ERP.Controllers;
using ITNS.ERP.Data.Extensions.Catalog;
using ITNS.ERP.Data.Infrastructure;
using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Localization;
using ITNS.ERP.Model;
using ITNS.ERP.Web.Helpers;
using ITNS.ERP.Web.Helpers.MappingEntitiesToVM;
using ITNS.ERP.Web.ViewModels.Catalog;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace ITNS.ERP.Web.Areas.Catalog.Controllers
{
    public class CostCenterController : BaseController
    {
        #region propiedades
        private readonly IEntityBaseRepository<Model.CostCenter> _CostCenterRepository;
        private readonly IComboBox _ComboBoxExtensiones;
        #endregion

        #region constructores
        public CostCenterController(IEntityBaseRepository<Model.CostCenter> CostCenterRepository,
            IComboBox ComboBoxExtensiones, IUnitOfWork _unitOfWork) : base(_unitOfWork)
        {
            _CostCenterRepository = CostCenterRepository;
            _ComboBoxExtensiones = ComboBoxExtensiones;
        }
        #endregion


        #region Actions
        // GET: Catalog/CostCenter
        public ActionResult Index()
        {
            List<CostCenterVM> lst_costcenters = new List<CostCenterVM>();
            try
            {
                var data = _CostCenterRepository.GetAll();


                foreach (var item in data)
                    lst_costcenters.Add(new CostCenterVM(item));

            }
            catch (Exception)
            {

                
            }
            return View(lst_costcenters);
        }
        
        public ActionResult Create()
        {
            ViewBag.Departaments = _ComboBoxExtensiones.GetDepartment(CurrentCompanyId, true);
            ViewBag.Action = "Create";
            ViewBag.Title = string.Format("{0} {1}" , Resource.Create, Resource.CostCenter);
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(CostCenterVM vm)
        {

            try
            {
                if (_CostCenterRepository.CodeExists(vm.Code, vm.Id, CurrentCompanyId))
                    ModelState.AddModelError("Code", Resource.CodeExists);

                if (ModelState.IsValid)
                {
                    CostCenter NewCostCenter = new CostCenter();
                    NewCostCenter.UpdateCostCenter(vm, CurrentUserId, CurrentCompanyId, true);
                    _CostCenterRepository.Add(NewCostCenter);
                    _unitOfWork.Commit();
                    return RedirectToAction("Index");
                }
            }
            catch 
            {
                ModelState.AddModelError("", Resource.AnUnexpectedError);
            }
            ViewBag.Departaments = _ComboBoxExtensiones.GetDepartment(CurrentCompanyId, true);
            ViewBag.Action = "Create";
            ViewBag.Title = string.Format("{0} {1}" , Resource.Create, Resource.CostCenter);
            return View();
        }

        public ActionResult Edit(int Id)
        {
            CostCenterVM vm = new CostCenterVM();
            try
            {
                var data = _CostCenterRepository.GetSingle(a => a.Id == Id);

                vm = new CostCenterVM(data);
            }
            catch 
            {

                
            }

            ViewBag.Departaments = _ComboBoxExtensiones.GetDepartment(CurrentCompanyId, true);
            ViewBag.Action = "Edit";
            ViewBag.Title = string.Format("{0} {1}: {2}" , Resource.Edit, Resource.CostCenter, vm.Code);
            return View("Create",vm);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(CostCenterVM vm)
        {
            try
            {
                if (_CostCenterRepository.CodeExists(vm.Code, vm.Id, CurrentCompanyId))
                    ModelState.AddModelError("Code", Resource.CodeExists);

                var CostData = _CostCenterRepository.GetSingle(a => a.Id==vm.Id && a.Cat_CompanyId_FK == CurrentCompanyId);

                if (CostData == null)
                    ModelState.AddModelError("", Resource.AnUnexpectedError);

                if (ModelState.IsValid)
                {
                    CostData.UpdateCostCenter(vm, CurrentUserId, CurrentCompanyId, false);
                    _CostCenterRepository.Edit(CostData);
                    _unitOfWork.Commit();
                    return RedirectToAction("Index");
                }
            }
            catch (Exception)
            {

                throw;
            }

            ViewBag.Departaments = _ComboBoxExtensiones.GetDepartment(CurrentCompanyId, true);
            ViewBag.Action = "Edit";
            ViewBag.Title = string.Format("{0} {1}: {2}" , Resource.Edit, Resource.CostCenter, vm.Code);
            return View("Create", vm);
        }


        #endregion
    }
}