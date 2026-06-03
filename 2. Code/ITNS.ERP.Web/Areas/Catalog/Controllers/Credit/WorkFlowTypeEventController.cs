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
    public class WorkFlowTypeEventController : BaseController
    {
        #region Properties
        private readonly IEntityBaseRepository<Cre_WorkFlow_TypeEvent> _CreWorkFlowTypeEventRepository;
        private readonly IComboBox _ComboBoxExtensiones;
        #endregion

        #region Constructor
        public WorkFlowTypeEventController(
              IEntityBaseRepository<Cre_WorkFlow_TypeEvent> CreWorkFlowTypeEventRepository
            , IComboBox ComboBoxExtensiones
            , IUnitOfWork _unitOfWork) : base(_unitOfWork)
        {
            _CreWorkFlowTypeEventRepository = CreWorkFlowTypeEventRepository;
            _ComboBoxExtensiones = ComboBoxExtensiones;
        }
        #endregion
        // GET: Catalog/WorkFlowTypeEvent
        public ActionResult Index()
        {
            var WorkFlowTypeEvent = _CreWorkFlowTypeEventRepository
               .FindBy(a => a.Cat_CompanyId_FK == CurrentCompanyId)
               .ToList()
               .Select(x => new WorkFlowTypeEventVM(x));

            //ViewBag.ActionMenuUrl = "/Catalog/WorkFlowTypeEvent/Index";
            //ViewBag.ActionMenuOperation = "Detail";
            return View(WorkFlowTypeEvent);
        }
        public ActionResult Create()
        {
            ViewBag.WorkFlowType = _ComboBoxExtensiones.GetWorkFlowType(CurrentCompanyId, true);
            ViewBag.Title = string.Format("{0}: {1} {2} {3}", Resource.New, Resource.Type, Resource.Event, Resource.WorkFlow);
            ViewBag.ActionView = "/Catalog/WorkFlowTypeEvent/Index";
            ViewBag.ActionMenuOperation = "Write";
            ViewBag.Action = "Create";
            return View(new WorkFlowTypeEventVM());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(WorkFlowTypeEventVM model)
        {
            try
            {
                if (_CreWorkFlowTypeEventRepository.CodeExists(model.Code, null, CurrentCompanyId))
                    ModelState.AddModelError("Code", Resource.CodeExists);

                if (model.WorkFlowTypeId == null || model.WorkFlowTypeId == 0)
                    ModelState.AddModelError(nameof(model.WorkFlowTypeId), Resource.SelectAnOption);

                if (ModelState.IsValid)
                {
                    Cre_WorkFlow_TypeEvent newCre_WorkFlow_TypeEvent = new Cre_WorkFlow_TypeEvent();
                    newCre_WorkFlow_TypeEvent.UpdateWorkFlowTypeEvent(model, CurrentUserId, CurrentCompanyId, true);
                    _CreWorkFlowTypeEventRepository.Add(newCre_WorkFlow_TypeEvent);

                    _unitOfWork.Commit();

                    return RedirectToAction("Index");
                }
            }
            catch { ModelState.AddModelError("", Resource.AnUnexpectedError); }

            ViewBag.WorkFlowType = _ComboBoxExtensiones.GetWorkFlowType(CurrentCompanyId, true);
            ViewBag.Title = string.Format("{0}: {1} {2} {3}", Resource.New, Resource.Type, Resource.Event, Resource.WorkFlow);
            ViewBag.Action = "Create";
            ViewBag.ActionView = "/Catalog/WorkFlowTypeEvent/Index";
            ViewBag.ActionMenuOperation = "Write";

            return View("Create", model);
        }

        public ActionResult Edit(int Id)
        {
            ViewBag.WorkFlowType = _ComboBoxExtensiones.GetWorkFlowType(CurrentCompanyId, true);

            WorkFlowTypeEventVM vm = new WorkFlowTypeEventVM();
            try
            {
                var Data = _CreWorkFlowTypeEventRepository.GetSingle(a => a.Id == Id && a.Cat_CompanyId_FK == CurrentCompanyId);

                if (Data == null)
                    return RedirectToAction("Index");
                vm = new WorkFlowTypeEventVM(Data);
            }
            catch
            {
            }
            ViewBag.Title = string.Format("{0}: {1} {2} {3}", Resource.Edit, Resource.Type, Resource.Event, Resource.WorkFlow);
            ViewBag.Action = "Edit";
            ViewBag.Convenio = _ComboBoxExtensiones.GetConvenios(CurrentCompanyId, true);
            ViewBag.ActionView = "/Catalog/WorkFlowTypeEvent/Index";
            ViewBag.ActionMenuOperation = "Write";
            return View("Create", vm);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(WorkFlowTypeEventVM vm)
        {

            try
            {
                var Data = _CreWorkFlowTypeEventRepository.GetSingle(a => a.Id == vm.Id && a.Cat_CompanyId_FK == CurrentCompanyId);
                if (Data == null)
                    ModelState.AddModelError("", Resource.NoDataFound);

                if (ModelState.IsValid)
                    if (_CreWorkFlowTypeEventRepository.CodeExists(vm.Code, vm.Id, CurrentCompanyId))
                        ModelState.AddModelError("Code", Resource.CodeExists);

                if (vm.WorkFlowTypeId == null || vm.WorkFlowTypeId == 0)
                    ModelState.AddModelError(nameof(vm.WorkFlowTypeId), Resource.SelectAnOption);


                if (ModelState.IsValid)
                {

                    Data.UpdateWorkFlowTypeEvent(vm, CurrentUserId, CurrentCompanyId, false);
                    _CreWorkFlowTypeEventRepository.Edit(Data);


                    _unitOfWork.Commit();
                    return RedirectToAction("Index");
                }
            }
            catch (Exception)
            {
                ModelState.AddModelError("", Resource.AnUnexpectedError);
            }


            ViewBag.Title = string.Format("{0}: {1} {2} {3}", Resource.Edit, Resource.Type, Resource.Event, Resource.WorkFlow);
            ViewBag.Action = "Edit";
            ViewBag.WorkFlowType = _ComboBoxExtensiones.GetWorkFlowType(CurrentCompanyId, true);
            ViewBag.ActionView = "/Catalog/WorkFlowTypeEvent/Index";
            ViewBag.ActionMenuOperation = "Write";
            return View("Create", vm);
        }
    }
}