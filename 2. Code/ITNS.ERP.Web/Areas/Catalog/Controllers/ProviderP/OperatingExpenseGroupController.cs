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
using System.Data.Entity;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace ITNS.ERP.Web.Areas.Catalog.Controllers.ProviderP
{
    public class OperatingExpenseGroupController : BaseController
    {
        // GET: Catalog/OperatingExpenseGroup
        #region propiedades
        private readonly IEntityBaseRepository<Model.OperatingExpenseGroup> _OperatingExpenseGroupRepository;
        private readonly IComboBox _ComboBoxExtensions;
        #endregion

        #region constructores
        public OperatingExpenseGroupController(IEntityBaseRepository<Model.OperatingExpenseGroup> OperatingExpenseGroupRepository,
            IComboBox ComboBoxExtensions, IUnitOfWork _unitOfWork) : base(_unitOfWork)
        {
            _OperatingExpenseGroupRepository = OperatingExpenseGroupRepository;
            _ComboBoxExtensions = ComboBoxExtensions;
        }
        #endregion

        #region actions
        public ActionResult Index()
        {
            IEnumerable<GenericCatalogVM> lista = new List<GenericCatalogVM>();
            try
            {
                lista = _OperatingExpenseGroupRepository.FindBy(a => a.Cat_CompanyId_FK == CurrentCompanyId)
                    .AsNoTracking()
                    .ToList()
                    .Select(a => new GenericCatalogVM(a));
                    
 

                //string Log = ViewBag.CompanyRFC + " ; " + ViewBag.FullUserName + " ; " + CurrentUserId + " ; " + DateTime.Now
                //    + "; Busqueda ; Catalogo Articulo;";
                //Utilities.SaveLogger(Log, CurrentPathFiles + "/" + CurrentCompanyId + "/Bitacora/");

            }
            catch { }
            ViewBag.Title = string.Format("{0}: {1} ", Resource.Catalog, Resource.ExpenseGroup);
            //ViewBag.ActionMenuUrl = "/Catalog/OperatingExpenseGroup/Index";
            ViewBag.ActionMenuOperation = "Detail";
            return View("Index", lista);
        }

        public ActionResult Create()
        {
            ViewBag.Title =string.Format("{0}: {1} {2}", Resource.Catalog, Resource.Add, Resource.ExpenseGroup);
            ViewBag.Action = "Create";
            // ViewBag.ActionMenuUrl = "/Catalog/OperatingExpenseGroup/Index";
            ViewBag.ActionMenuOperation = "Write";
            return View("Create");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]

        public ActionResult Create(GenericCatalogVM Model)
        {
            try
            {
                if (_OperatingExpenseGroupRepository.CodeExists(Model.Code, null, CurrentCompanyId))
                    ModelState.AddModelError("Code", Resource.CodeExists);

                if (ModelState.IsValid)
                {
                    Model.OperatingExpenseGroup newOperatingExpenseGroup = new Model.OperatingExpenseGroup();
                    newOperatingExpenseGroup.UpdateOperatingExpenseGroup(Model, CurrentUserId, CurrentCompanyId, true);
                    _OperatingExpenseGroupRepository.Add(newOperatingExpenseGroup);
                    _unitOfWork.Commit();
                    return RedirectToAction("Index");
                }
            }
            catch (Exception)
            {
                ModelState.AddModelError("", Resource.AnUnexpectedError);
                
            }
            ViewBag.Title = string.Format("{0}: {1} {2}",Resource.Catalog, Resource.Add ,Resource.ExpenseGroup);
            ViewBag.Action = "Create";
            //ViewBag.ActionMenuUrl = "/Catalog/OperatingExpenseGroup/Index";
            ViewBag.ActionMenuOperation = "Write";
            return View("Create", Model);
        }

        public ActionResult Edit(int Id)
        {
            var updateClassRepository = _OperatingExpenseGroupRepository.FindBy(a => a.Id == Id && a.Cat_CompanyId_FK == CurrentCompanyId)
                                                                        .AsNoTracking()
                                                                        .FirstOrDefault();
            if (updateClassRepository == null)
                return RedirectToAction("Index");

            GenericCatalogVM Model = new GenericCatalogVM(updateClassRepository);

            ViewBag.Title =string.Format("{0} {1}: {2}",Resource.Edit, Resource.ExpenseGroup, Model.Name);
            ViewBag.Action = "Edit";
            // ViewBag.ActionMenuUrl = "/Catalog/OperatingExpenseGroup/Index";
            ViewBag.ActionMenuOperation = "Edit";

            return View("Create", Model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]

        public ActionResult Edit(GenericCatalogVM Model)
        {
            ViewBag.Title = string.Format("{0} {1}: {2}", Resource.Edit, Resource.ExpenseGroup, Model.Name);

            ViewBag.Action = "Edit";

            try
            {
                var UpdateClassRepositry = _OperatingExpenseGroupRepository.GetSingle(a => a.Id == Model.Id && a.Cat_CompanyId_FK == CurrentCompanyId);
                if (UpdateClassRepositry == null)
                    return RedirectToAction("Index");

                if (_OperatingExpenseGroupRepository.CodeExists(Model.Code, Model.Id, CurrentCompanyId))
                    ModelState.AddModelError("Code", Resource.CodeExists);

                if (ModelState.IsValid)
                {
                    UpdateClassRepositry.UpdateOperatingExpenseGroup(Model, CurrentUserId, CurrentCompanyId, false);
                    _OperatingExpenseGroupRepository.Edit(UpdateClassRepositry);
                    _unitOfWork.Commit();
                    return RedirectToAction("Index");
                }
            }
            catch
            {
                ModelState.AddModelError("", Resource.AnUnexpectedError);
            }
            //ViewBag.ActionMenuUrl = "/Catalog/OperatingExpenseGroup/Index";
            ViewBag.ActionMenuOperation = "Edit";
            

            return View("Create", Model);
        }

        #endregion
    }
}