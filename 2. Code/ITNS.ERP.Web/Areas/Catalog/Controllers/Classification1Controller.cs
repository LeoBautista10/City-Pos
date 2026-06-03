using ITNS.ERP.Controllers;
using ITNS.ERP.Data.Infrastructure;
using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Localization;
using ITNS.ERP.Web.ViewModels.Catalog;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;
using ITNS.ERP.Data.Extensions;
using ITNS.ERP.Web.Helpers.MappingEntitiesToVM;
using ITNS.ERP.Web.Helpers;
using ITNS.ERP.Data.Extensions.Catalog;

namespace ITNS.ERP.Web.Areas.Catalog.Controllers
{
    public class Classification1Controller : BaseController
    {
        // GET: Catalog/Classification1
        #region propiedades
        private readonly IEntityBaseRepository<Model.Classification_1> _ClassRepository;
        private readonly IComboBox _ComboBoxExtensions;
        #endregion

        #region constructores
        public Classification1Controller(IEntityBaseRepository<Model.Classification_1> ClassRepository,
            IComboBox ComboBoxExtensions, IUnitOfWork _unitOfWork) : base(_unitOfWork)
        {
            _ClassRepository = ClassRepository;
            _ComboBoxExtensions = ComboBoxExtensions;
        }
        #endregion

        #region actions
        public ActionResult MenuClass()
        { 
            try
            { 

            }
            catch { }
             
            return View();
        }

        public ActionResult Index()
        {
            ICollection<GenericCatalogVM> lista = new List<GenericCatalogVM>();
            try
            {
                var dato = _ClassRepository.FindBy(a => a.Cat_CompanyId_FK == CurrentCompanyId);
                foreach (var item in dato)
                    lista.Add(new GenericCatalogVM(item));

                string Log = ViewBag.CompanyRFC + " ; " + ViewBag.FullUserName + " ; " + CurrentUserId + " ; " + DateTime.Now
                    + "; Busqueda ; Catalogo Articulo;";
                Utilities.SaveLogger(Log, CurrentPathFiles + "/" + CurrentCompanyId + "/Bitacora/");

            }
            catch { }

            //ViewBag.ActionMenuUrl = "/Catalog/Classification1/Index";
            ViewBag.ActionMenuOperation = "Detail";
            return View("Index", lista);
        }

        public ActionResult Create()
        {
            
            ViewBag.Title = Resource.Catalog + ":" + Resource.Add + " " + ViewBag.Classification1;
            ViewBag.Action = "Create";
            //ViewBag.ActionMenuUrl = "/Catalog/Classification1/Index";
            ViewBag.ActionMenuOperation = "Write";
            return View("Create");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]

        public ActionResult Create(GenericCatalogVM Model)
        {
            try
            {
                if (_ClassRepository.CodeExists(Model.Code, null, CurrentCompanyId))
                    ModelState.AddModelError("Code", Resource.CodeExists);

                if (ModelState.IsValid)
                {
                    Model.Classification_1 newClassification1 = new Model.Classification_1();
                    newClassification1.UpdateClassification1(Model, CurrentUserId, CurrentCompanyId, true);
                    _ClassRepository.Add(newClassification1);
                    _unitOfWork.Commit();
                    return RedirectToAction("Index");
                }
            }
            catch (Exception)
            {
                ModelState.AddModelError("", Resource.AnUnexpectedError);
                throw;
            }
            ViewBag.Title = Resource.Catalog + ";" + Resource.Add + " " + ViewBag.Classification1;
            ViewBag.Action = "Create";
            //ViewBag.ActionMenuUrl = "/Catalog/Classification1/Index";
            ViewBag.ActionMenuOperation = "Write";
            return View("Create", Model);
        }

        public ActionResult Edit(int Id)
        {
            var updateClassRepository = _ClassRepository.GetAll().FirstOrDefault(a => a.Id == Id && a.Cat_CompanyId_FK == CurrentCompanyId);
            if (updateClassRepository == null)
                return RedirectToAction("Index");

            GenericCatalogVM Model = new GenericCatalogVM(updateClassRepository);

            ViewBag.Title = Resource.Edit + " " + ViewBag.Classification1 + ": " + Model.Name;
            ViewBag.Action = "Edit";
            //ViewBag.ActionMenuUrl = "/Catalog/Classification1/Index";
            ViewBag.ActionMenuOperation = "Edit";

            return View("Create", Model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]

        public ActionResult Edit(GenericCatalogVM Model)
        {
            ViewBag.Title = Resource.Edit + " " + ViewBag.Classification1 + ": " + Model.Name;
            ViewBag.Action = "Edit";

            try
            {
                var UpdateClassRepositry = _ClassRepository.GetSingle(a => a.Id == Model.Id && a.Cat_CompanyId_FK == CurrentCompanyId);
                if (UpdateClassRepositry == null)
                    return RedirectToAction("Index");

                if (_ClassRepository.CodeExists(Model.Code, Model.Id, CurrentCompanyId))
                    ModelState.AddModelError("Code", Resource.CodeExists);

                if (ModelState.IsValid)
                {
                    UpdateClassRepositry.UpdateClassification1(Model, CurrentUserId, CurrentCompanyId, false);
                    _ClassRepository.Edit(UpdateClassRepositry);
                    _unitOfWork.Commit();
                    return RedirectToAction("Index");
                }
            }
            catch
            {
                ModelState.AddModelError("", Resource.AnUnexpectedError);
            }
            //ViewBag.ActionMenuUrl = "/Catalog/Classification1/Index";
            ViewBag.ActionMenuOperation = "Edit";

            return View("Create", Model);
        }

        #endregion
    }
}