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
    public class TypeServicesController : BaseController
    {
        // GET: Catalog/TypeServices

        #region propiedades
        private readonly IEntityBaseRepository<Model.TypeServices> _TypeServicesRepository;
        private readonly IComboBox _ComboBoxExtensions;
        #endregion

        #region constructores
        public TypeServicesController(IEntityBaseRepository<Model.TypeServices> TypeServicesRepository,
            IComboBox ComboBoxExtensions, IUnitOfWork _unitOfWork) : base(_unitOfWork)
        {
            _TypeServicesRepository = TypeServicesRepository;
            _ComboBoxExtensions = ComboBoxExtensions;
        }
        #endregion

        #region actions
        public ActionResult Index()
        {
            ICollection<GenericCatalogVM> lista = new List<GenericCatalogVM>();
            try
            {
                var dato = _TypeServicesRepository.FindBy(a => a.Cat_CompanyId_FK == CurrentCompanyId);
                foreach (var item in dato)
                    lista.Add(new GenericCatalogVM(item));

                string Log = ViewBag.CompanyRFC + " ; " + ViewBag.FullUserName + " ; " + CurrentUserId + " ; " + DateTime.Now
                    + "; Busqueda ; Catalogo Tipo de Servicio;";
                Utilities.SaveLogger(Log, CurrentPathFiles + "/" + CurrentCompanyId + "/Bitacora/");

            }
            catch { }

            //ViewBag.ActionMenuUrl = "/Catalog/TypeContract/Index";
            ViewBag.ActionMenuOperation = "Detail";
            return View("Index", lista);
        }
        public ActionResult Create()
        {
            ViewBag.Title = Resource.Catalog + ":" + Resource.Add + " " + Resource.TypeService;
            ViewBag.Action = "Create";
            // ViewBag.ActionMenuUrl = "/Catalog/TypeContract/Index";
            ViewBag.ActionMenuOperation = "Write";
            return View("Create");
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(GenericCatalogVM Model)
        {
            try
            {
                if (_TypeServicesRepository.CodeExists(Model.Code, null, CurrentCompanyId))
                    ModelState.AddModelError("Code", Resource.CodeExists);

                if (ModelState.IsValid)
                {
                    Model.TypeServices newTypeServices = new Model.TypeServices();
                    newTypeServices.UpdateTypeServices(Model, CurrentUserId, CurrentCompanyId, true);
                    _TypeServicesRepository.Add(newTypeServices);
                    _unitOfWork.Commit();
                    return RedirectToAction("Index");
                }
            }
            catch (Exception)
            {
                ModelState.AddModelError("", Resource.AnUnexpectedError);
                throw;
            }
            ViewBag.Title = Resource.Catalog + ";" + Resource.Add + " " + Resource.TypeService;
            ViewBag.Action = "Create";
            //ViewBag.ActionMenuUrl = "/Catalog/TypeContract/Index";
            ViewBag.ActionMenuOperation = "Write";
            return View("Create", Model);
        }

        public ActionResult Edit(int Id)
        {
            var updateTypeServicesRepository = _TypeServicesRepository.GetAll().FirstOrDefault(a => a.Id == Id && a.Cat_CompanyId_FK == CurrentCompanyId);
            if (updateTypeServicesRepository == null)
                return RedirectToAction("Index");

            GenericCatalogVM Model = new GenericCatalogVM(updateTypeServicesRepository);

            ViewBag.Title = Resource.Edit + " " + Resource.TypeService + ": " + Model.Name;
            ViewBag.Action = "Edit";
            // ViewBag.ActionMenuUrl = "/Catalog/TypeContract/Index";
            ViewBag.ActionMenuOperation = "Edit";

            return View("Create", Model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]

        public ActionResult Edit(GenericCatalogVM Model)
        {
            ViewBag.Title = Resource.Edit + " " + Resource.TypeService + ": " + Model.Name;
            ViewBag.Action = "Edit";

            try
            {
                var updateTypeServicesRepository = _TypeServicesRepository.GetSingle(a => a.Id == Model.Id && a.Cat_CompanyId_FK == CurrentCompanyId);
                if (updateTypeServicesRepository == null)
                    return RedirectToAction("Index");

                if (_TypeServicesRepository.CodeExists(Model.Code, Model.Id, CurrentCompanyId))
                    ModelState.AddModelError("Code", Resource.CodeExists);

                if (ModelState.IsValid)
                {
                    updateTypeServicesRepository.UpdateTypeServices(Model, CurrentUserId, CurrentCompanyId, false);
                    _TypeServicesRepository.Edit(updateTypeServicesRepository);
                    _unitOfWork.Commit();
                    return RedirectToAction("Index");
                }
            }
            catch
            {
                ModelState.AddModelError("", Resource.AnUnexpectedError);
            }
            //ViewBag.ActionMenuUrl = "/Catalog/TypeContract/Index";
            ViewBag.ActionMenuOperation = "Edit";

            return View("Create", Model);
        }
        #endregion

    }
}