using ITNS.ERP.Controllers;
using ITNS.ERP.Data.Infrastructure;
using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Localization;
using ITNS.ERP.Web.ViewModels.Catalog;
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;
using ITNS.ERP.Data.Extensions;
using ITNS.ERP.Web.Helpers.MappingEntitiesToVM;
using ITNS.ERP.Web.Helpers;
using ITNS.ERP.Data.Extensions.Catalog;
using System;

namespace ITNS.ERP.Web.Areas.Catalog.Controllers
{
    public class ArticleTypeController : BaseController
    {
        // GET: Catalog/ArticleType

        #region propiedades
        private readonly IEntityBaseRepository<Model.Type> _TypeRepository;
        private readonly IComboBox _ComboBoxExtensiones;
        #endregion

        #region constructores
        public ArticleTypeController(IEntityBaseRepository<Model.Type> TypeRepository,
            IComboBox ComboBoxExtensiones, IUnitOfWork _unitOfWork) : base(_unitOfWork)
        {
            _TypeRepository = TypeRepository;
            _ComboBoxExtensiones = ComboBoxExtensiones;
        }
        #endregion

        #region acciones
        public ActionResult Index()
        {
            ICollection<GenericCatalogVM> lista = new List<GenericCatalogVM>();
            try
            {
                var data = _TypeRepository.FindBy(a => a.Cat_CompanyId_FK == CurrentCompanyId);
                foreach (var item in data)
                {
                    lista.Add(new GenericCatalogVM(item));
                }

                string Log = ViewBag.CompanyRFC + " ; " + ViewBag.FullUserName + " ; " + CurrentUserId + " ; " + DateTime.Now
                  + "; Busqueda ; Catalogo  Tipo de Articulo ;";
                Utilities.SaveLogger(Log, CurrentPathFiles + "/" + CurrentCompanyId + "/Bitacora/");
            }
            catch
            {
            }
           // ViewBag.ActionMenuUrl = "/Catalog/ArticleType/Index";
            ViewBag.ActionMenuOperation = "Detail";

            return View("Index",lista);
        }

        public ActionResult Create()
        {
            ViewBag.Title = Resource.Catalog + ":" + Resource.Add + " " + ViewBag.Classification6;
            ViewBag.Action = "Create";
           // ViewBag.ActionMenuUrl = "/Catalog/ArticleType/Index";
            ViewBag.ActionMenuOperation = "Write";
            return View("Create");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(GenericCatalogVM Model)
        {
            try {
                if (_TypeRepository.CodeExists(Model.Code, null, CurrentCompanyId))
                    ModelState.AddModelError("Code", Resource.CodeExists);

                if (ModelState.IsValid)
                {
                    Model.Type NewArticleType = new Model.Type();
                    NewArticleType.UpdateArticleType(Model, CurrentUserId, CurrentCompanyId, true);
                    _TypeRepository.Add(NewArticleType);
                    _unitOfWork.Commit();
                    return RedirectToAction("Index");
                }
                
            }
            catch
            {
                ModelState.AddModelError("", Resource.AnUnexpectedError);
            }
            ViewBag.Title = Resource.Catalog + ":" + Resource.Add + " " + ViewBag.Classification6;
            ViewBag.Action = "Create";
           // ViewBag.ActionMenuUrl = "/Catalog/ArticleType/Index";
            ViewBag.ActionMenuOperation = "Write";

            return View("Create",Model);
        }

        public ActionResult Edit(int Id)
        {
            var UpdateTypeRepository = _TypeRepository.GetAll().FirstOrDefault(a => a.Id == Id && a.Cat_CompanyId_FK == CurrentCompanyId);
            if (UpdateTypeRepository == null)
                return RedirectToAction("Index");

            GenericCatalogVM Model = new GenericCatalogVM(UpdateTypeRepository);

            ViewBag.Title = Resource.Edit + " " + ViewBag.Classification6 + ": " + Model.Name;
            ViewBag.Action = "Edit";
           // ViewBag.ActionMenuUrl = "/Catalog/ArticleType/Index";
            ViewBag.ActionMenuOperation = "Edit";

            return View("Create", Model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(GenericCatalogVM Model)
        {
            ViewBag.Title = Resource.Edit + " " + ViewBag.Classification6 + ": " + Model.Name;
            ViewBag.Action = "Edit";
           
            try
            {
                var UpdateTypeRepository = _TypeRepository.GetSingle(a => a.Id == Model.Id && a.Cat_CompanyId_FK == CurrentCompanyId);
                if (UpdateTypeRepository == null)
                    return RedirectToAction("Index");

                if (_TypeRepository.CodeExists(Model.Code, Model.Id, CurrentCompanyId))
                    ModelState.AddModelError("Code", Resource.CodeExists);

                if (ModelState.IsValid)
                {
                    UpdateTypeRepository.UpdateArticleType(Model, CurrentUserId, CurrentCompanyId, false);
                    _TypeRepository.Edit(UpdateTypeRepository);
                    _unitOfWork.Commit();
                    return RedirectToAction("Index");
                }
            }
            catch
            {
                ModelState.AddModelError("", Resource.AnUnexpectedError);
                
            }
           // ViewBag.ActionMenuUrl = "/Catalog/ArticleType/Index";
            ViewBag.ActionMenuOperation = "Edit";

            return View("Create", Model);
        }

        #endregion
    }
}