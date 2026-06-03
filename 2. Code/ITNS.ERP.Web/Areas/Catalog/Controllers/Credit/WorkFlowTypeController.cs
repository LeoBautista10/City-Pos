using ITNS.ERP.Controllers;
using ITNS.ERP.Data.Extensions.Catalog.Credit;
using ITNS.ERP.Data.Infrastructure;
using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Localization;
using ITNS.ERP.Model.Catalog.Credit;
using ITNS.ERP.Web.Helpers;
using ITNS.ERP.Web.Helpers.MappingEntitiesToVM;
using ITNS.ERP.Web.ViewModels.Catalog.Credit;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace ITNS.ERP.Web.Areas.Catalog.Controllers.Credit
{
    public class WorkFlowTypeController : BaseController
    {
        #region Properties
        private readonly IEntityBaseRepository<Cre_WorkFlow_Type> _CreWorkFlowTypeRepository;
        private readonly IComboBox _ComboBoxExtensiones;
        #endregion

        #region
        public WorkFlowTypeController(
              IEntityBaseRepository<Cre_WorkFlow_Type> CreWorkFlowTypeRepository
            , IComboBox ComboBoxExtensiones
            , IUnitOfWork _unitOfWork) : base(_unitOfWork)
        {
            _ComboBoxExtensiones = ComboBoxExtensiones;
            _CreWorkFlowTypeRepository = CreWorkFlowTypeRepository;
        }
        #endregion
        // GET: Catalog/WorkFlowType
        public ActionResult Index()
        {
            var WorkFlowType = _CreWorkFlowTypeRepository
                .FindBy(a => a.Cat_CompanyId_FK == CurrentCompanyId)
                .ToList()
                .Select(x=> new WorkFlowTypeVM(x));

            //ViewBag.ActionMenuUrl = "/Catalog/WorkFlowType/Index";
            //ViewBag.ActionMenuOperation = "Detail";
            return View(WorkFlowType);
        }

        public ActionResult Create()
        {
            ViewBag.Title = string.Format("{0}: {1} {2}", Resource.New,Resource.Type,Resource.WorkFlow);
            ViewBag.ActionView = "/Catalog/WorkFlowType/Index";
            ViewBag.ActionMenuOperation = "Write";
            ViewBag.Action = "Create";
            return View(new WorkFlowTypeVM());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(WorkFlowTypeVM model)
        {
            try
            {
                if (_CreWorkFlowTypeRepository.CodeExists(model.Code, null, CurrentCompanyId))
                    ModelState.AddModelError("Code", Resource.CodeExists);

                if (ModelState.IsValid)
                {
                    Cre_WorkFlow_Type newCre_WorkFlow_Type = new Cre_WorkFlow_Type();
                    newCre_WorkFlow_Type.UpdateWorkFlowType(model, CurrentUserId, CurrentCompanyId, true);
                    _CreWorkFlowTypeRepository.Add(newCre_WorkFlow_Type);



                    _unitOfWork.Commit();

                    return RedirectToAction("Index");
                }
            }
            catch { ModelState.AddModelError("", Resource.AnUnexpectedError); }

            ViewBag.Title = string.Format("{0}: {1} {2}", Resource.New, Resource.Type, Resource.WorkFlow);
            ViewBag.Action = "Create";
            ViewBag.ActionView = "/Catalog/WorkFlowType/Index";
            ViewBag.ActionMenuOperation = "Write";

            return View("Create", model);
        }
        public ActionResult Edit(int Id)
        {
            WorkFlowTypeVM vm = new WorkFlowTypeVM();
            try
            {
                var Data = _CreWorkFlowTypeRepository.GetSingle(a => a.Id == Id && a.Cat_CompanyId_FK == CurrentCompanyId);

                if (Data == null)
                    return RedirectToAction("Index");
                vm = new WorkFlowTypeVM(Data);
            }
            catch
            {
            }
            ViewBag.Title = string.Format("{0}: {1} {2}", Resource.Edit, Resource.Type, Resource.WorkFlow);
            ViewBag.Action = "Edit";
            ViewBag.Convenio = _ComboBoxExtensiones.GetConvenios(CurrentCompanyId, true);
            ViewBag.ActionView = "/Catalog/{1}/Index";
            ViewBag.ActionMenuOperation = "Write";
            return View("Create", vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(WorkFlowTypeVM vm)
        {

            try
            {
                var Data = _CreWorkFlowTypeRepository.GetSingle(a => a.Id == vm.Id && a.Cat_CompanyId_FK == CurrentCompanyId);
                if (Data == null)
                    ModelState.AddModelError("", Resource.NoDataFound);

                if (ModelState.IsValid)
                    if (_CreWorkFlowTypeRepository.CodeExists(vm.Code, vm.Id, CurrentCompanyId))
                        ModelState.AddModelError("Code", Resource.CodeExists);



                if (ModelState.IsValid)
                {

                    Data.UpdateWorkFlowType(vm, CurrentUserId, CurrentCompanyId, false);
                    _CreWorkFlowTypeRepository.Edit(Data);


                    _unitOfWork.Commit();
                    return RedirectToAction("Index");
                }
            }
            catch (Exception)
            {
                ModelState.AddModelError("", Resource.AnUnexpectedError);
            }


            ViewBag.Title = string.Format("{0}: {1}", Resource.Edit, Resource.Partner);
            ViewBag.Action = "Edit";
            ViewBag.Convenio = _ComboBoxExtensiones.GetConvenios(CurrentCompanyId, true);
            ViewBag.ActionView = "/Catalog/SocioCredit/Index";
            ViewBag.ActionMenuOperation = "Write";
            return View("Create", vm);
        }


    }
}