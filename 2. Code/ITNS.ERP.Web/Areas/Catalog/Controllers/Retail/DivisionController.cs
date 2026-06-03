using ITNS.ERP.Controllers;
using ITNS.ERP.Data.Extensions.Catalog;
using ITNS.ERP.Data.Infrastructure;
using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Localization;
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
    public class DivisionController : BaseController
    {
        // GET: Catalog/Division
        #region Propierties
        private readonly IEntityBaseRepository<Model.Division> _DivisionRepository;
        private readonly IComboBox _ComboBoxExtensions;
        #endregion

        #region Constructor
        public DivisionController(IEntityBaseRepository<Model.Division> DivisionRepository,
            IComboBox ComboBoxExtensions, IUnitOfWork _unitOfWork) : base(_unitOfWork)
        {
            _DivisionRepository = DivisionRepository;
            _ComboBoxExtensions = ComboBoxExtensions;
        }
        #endregion

        #region Actions
        public ActionResult Index()
        {
            ICollection<DivisionVM> list = new List<DivisionVM>();
            try
            {
                var Data = _DivisionRepository.GetAll().Where(a => a.Cat_CompanyId_FK == CurrentCompanyId);

                foreach (var item in Data)
                    list.Add(new DivisionVM(item));

                string Log = ViewBag.CompanyRFC + " ; " + ViewBag.FullUserName + " ; " + CurrentUserId + " ; " + DateTime.Now
                  + "; Busqueda ; Catalogo  Marca ;";
                Utilities.SaveLogger(Log, CurrentPathFiles + "/" + CurrentCompanyId + "/Bitacora/");
            }
            catch { }

            //ViewBag.ActionMenuUrl = "/Catalog/Division/Index";
            //ViewBag.ActionMenuOperation = "Detail";


            return View("Index", list);

        }

        public ActionResult Create()
        {
            ViewBag.Title = Resource.Catalog + ": " + Resource.Add + " " + Resource.Division;
            ViewBag.Action = "Create";
            //ViewBag.ActionMenuUrl = "/Catalog/Division/Index";
            //ViewBag.ActionMenuOperation = "Write"; 

            return View("Create");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(DivisionVM vm)
        {
            ViewBag.Title = Resource.Catalog + ": " + Resource.Add + " " + Resource.Division;
            try

            {
                if (_DivisionRepository.CodeExists(vm.Name, null, CurrentCompanyId))
                    ModelState.AddModelError("Name", Resource.CodeExists);


                if (ModelState.IsValid)
                {
                    Model.Division newDivision = new Model.Division();
                    newDivision.UpdateDivision(vm, CurrentUserId, CurrentCompanyId, true);
                    _DivisionRepository.Add(newDivision);
                    _unitOfWork.Commit();
                    return RedirectToAction("Index");
                }
            }
            catch { ModelState.AddModelError("", Resource.AnUnexpectedError); }
            ViewBag.Action = "Create";
            //ViewBag.ActionMenuUrl = "/Catalog/Division/Index";
            //ViewBag.ActionMenuOperation = "Write";
             

            return View("Create", vm);
        }

        public ActionResult Edit(int Id)
        {


            DivisionVM Model = new DivisionVM();

            try
            {
                var updateDivisionRepository = _DivisionRepository.GetSingle(a => a.Id == Id && a.Cat_CompanyId_FK == CurrentCompanyId);
                if (updateDivisionRepository == null)
                    return RedirectToAction("Index");

                Model = new DivisionVM(updateDivisionRepository);
            }
            catch
            {

                return RedirectToAction("Index");
            }


            ViewBag.Title = Resource.Edit + " " + Resource.Division + ": " + Model.Name;
            ViewBag.Action = "Edit";

            //ViewBag.ActionMenuUrl = "/Catalog/Division/Index";
            //ViewBag.ActionMenuOperation = "Edit"; 
            return View("Create", Model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(DivisionVM vm)
        {
            ViewBag.Title = Resource.Edit + " " + Resource.Division + ": " + vm.Name;
            ViewBag.Action = "Edit";

            try
            {
                var updateDivisionRepository = _DivisionRepository.GetSingle(a => a.Id == vm.Id && a.Cat_CompanyId_FK == CurrentCompanyId);
                if (updateDivisionRepository == null)
                    return RedirectToAction("Index");

                if (_DivisionRepository.CodeExists(vm.Name, vm.Id, CurrentCompanyId))
                    ModelState.AddModelError("Code", Resource.CodeExists);



                if (ModelState.IsValid)
                {
                    updateDivisionRepository.UpdateDivision(vm, CurrentUserId, CurrentCompanyId, false);
                    _DivisionRepository.Edit(updateDivisionRepository);
                    _unitOfWork.Commit();
                    return RedirectToAction("Index");
                }
            }
            catch { ModelState.AddModelError("", Resource.AnUnexpectedError); }
            //ViewBag.ActionMenuUrl = "/Catalog/Division/Index";
            //ViewBag.ActionMenuOperation = "Edit"; 
            return View("Create", vm);
        }
        #endregion
    }
}