using ITNS.ERP.Controllers;
using ITNS.ERP.Data.Extensions;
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
using System.Web.Mvc;

namespace ITNS.ERP.Web.Areas.Catalog.Controllers
{

    public class ProcessController : BaseController
    {
        #region Properties
        private readonly IEntityBaseRepository<Process> _ProcessRepository;
        private readonly IComboBox _ComboBoxExtensions;
        #endregion

        #region Constructor
        public ProcessController(
            IEntityBaseRepository<Process> ProcessRepository
            , IComboBox ComboBoxExtensions
            , IUnitOfWork _unitOfWork)
            : base(_unitOfWork)
        {
            _ProcessRepository = ProcessRepository;
            _ComboBoxExtensions = ComboBoxExtensions;
        }
        #endregion

        #region Action        
        public ActionResult Index()
        {
            ViewBag.ActionMenuUrl = "/Catalog/Process/Index";
            
            ICollection<ProcessVM> Result = new List<ProcessVM>();            
            try
            {
                foreach (var item in _ProcessRepository.GetItems(CurrentCompanyId, 0))
                    Result.Add(new ProcessVM(item));

                string Log = ViewBag.CompanyRFC + " ; " + ViewBag.FullUserName + " ; " + CurrentUserId + " ; " + DateTime.Now
              + "; Busqueda ; Proceso ;";
                Utilities.SaveLogger(Log, CurrentPathFiles + "/" + CurrentCompanyId + "/Bitacora/");

            }
            catch { }

            return View(Result);
        }

        public ActionResult Create()
        {
            ViewBag.ActionMenuUrl = "/Catalog/Process/Index";
            ViewBag.ActionMenuOperation = "Write";

            ViewBag.Title = Resource.Catalog + ": " + Resource.Add + " " + Resource.Process;
            ViewBag.Action = "Create";

            return View("Process");

        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(ProcessVM Model)
        {
            ViewBag.ActionMenuUrl = "/Catalog/Process/Index";
            ViewBag.ActionMenuOperation = "Write";

            ViewBag.Title = Resource.Catalog + ": " + Resource.Add + " " + Resource.Process;

            try
            {
                if (_ProcessRepository.CodeExists(Model.Code, null, CurrentCompanyId))
                    ModelState.AddModelError("Code", Resource.CodeExists);

                if (ModelState.IsValid)
                {
                    Process NewItem = new Process();
                    NewItem.SetData(Model, CurrentCompanyId, CurrentUserId, true);

                    _ProcessRepository.Add(NewItem);
                    _unitOfWork.Commit();

                    return RedirectToAction("Index");
                }
            }
            catch
            {
                ModelState.AddModelError("", Resource.AnUnexpectedError);
            }
            
            ViewBag.Action = "Create";

            return View("Process", Model);
        }

        public ActionResult Edit(int Id)
        {
            ViewBag.ActionMenuUrl = "/Catalog/Process/Index";
            ViewBag.ActionMenuOperation = "Edit";

            var ThisItem = _ProcessRepository.GetAll().FirstOrDefault(a => a.Id == Id);
            if (ThisItem == null)
                return RedirectToAction("Index");

            ProcessVM Model = new ProcessVM(ThisItem);

            ViewBag.Title = Resource.Edit + " " + Resource.Process + ": " + Model.Name;

            return View("Process", Model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(ProcessVM vm)
        {
            ViewBag.ActionMenuUrl = "/Catalog/Process/Index";
            ViewBag.ActionMenuOperation = "Edit";

            try
            {
                var ThisItem = _ProcessRepository.GetAll().FirstOrDefault(a => a.Id == vm.Id);

                if (ThisItem == null)
                    ModelState.AddModelError("", Resource.AnUnexpectedError);

                if (_ProcessRepository.CodeExists(vm.Code,vm.Id, CurrentCompanyId))
                    ModelState.AddModelError("Code", Resource.CodeExists);

                if (ModelState.IsValid)
                {
                    ThisItem.SetData(vm, CurrentCompanyId, CurrentUserId, false);
                    _ProcessRepository.Edit(ThisItem);

                    _unitOfWork.Commit();

                    return RedirectToAction("Index");
                }
            }
            catch
            {
                ModelState.AddModelError("", Resource.AnUnexpectedError);
            }

            ViewBag.Title = Resource.Edit + " " + Resource.Process + ": " + vm.Name;

            return View("Process", vm);
        }

        #endregion
    }
}