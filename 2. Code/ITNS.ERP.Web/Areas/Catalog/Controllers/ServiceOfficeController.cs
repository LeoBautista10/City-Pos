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
using ITNS.ERP.Web.ViewModels.Service;

namespace ITNS.ERP.Web.Areas.Catalog.Controllers
{
    public class ServiceOfficeController : BaseController
    {
        // GET: Catalog/ServiceOffice
        #region propiedades
        private readonly IEntityBaseRepository<Model.ServiceOffice> _ServiceOfficeRepository;
        private readonly IComboBox _ComboBoxExtensions;
        #endregion
        #region constructores
        public ServiceOfficeController(IEntityBaseRepository<Model.ServiceOffice> ServiceOfficeRepository,
            IComboBox ComboBoxExtensions, IUnitOfWork _unitOfWork) : base(_unitOfWork)
        {
            _ServiceOfficeRepository = ServiceOfficeRepository;
            _ComboBoxExtensions = ComboBoxExtensions;
        }
        #endregion
        #region actions
        public ActionResult Index()
        {
            ICollection<ServiceOfficeVM> lista = new List<ServiceOfficeVM>();
            try
            {
                var dato = _ServiceOfficeRepository.FindBy(a => a.Cat_CompanyId_FK == CurrentCompanyId);
                foreach (var item in dato)
                    lista.Add(new ServiceOfficeVM(item));

                string Log = ViewBag.CompanyRFC + " ; " + ViewBag.FullUserName + " ; " + CurrentUserId + " ; " + DateTime.Now
                    + "; Busqueda ; Catalogo Service Office;";
                Utilities.SaveLogger(Log, CurrentPathFiles + "/" + CurrentCompanyId + "/Bitacora/");

            }
            catch { }

            //ViewBag.ActionMenuUrl = "/Catalog/TypeContract/Index";
            ViewBag.ActionMenuOperation = "Detail";
            return View("Index", lista);
        }
        public ActionResult Create()
        {
            ViewBag.Title = Resource.Catalog + ":" + Resource.Add + " " + Resource.Office;
            ViewBag.Action = "Create";
            // ViewBag.ActionMenuUrl = "/Catalog/TypeContract/Index";
            ViewBag.ActionMenuOperation = "Write";
            return View("Create");
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(ServiceOfficeVM Model)
        {
            try
            {
                if (_ServiceOfficeRepository.CodeExists(Model.Code, null, CurrentCompanyId))
                    ModelState.AddModelError("Code", Resource.CodeExists);

                if (ModelState.IsValid)
                {
                    Model.ServiceOffice newServiceOffice = new Model.ServiceOffice();
                    newServiceOffice.UpdateServiceOffice(Model, CurrentUserId, CurrentCompanyId, true);
                    _ServiceOfficeRepository.Add(newServiceOffice);
                    _unitOfWork.Commit();
                    return RedirectToAction("Index");
                }
            }
            catch (Exception)
            {
                ModelState.AddModelError("", Resource.AnUnexpectedError);
                throw;
            }
            ViewBag.Title = Resource.Catalog + ";" + Resource.Add + " " + Resource.Channel;
            ViewBag.Action = "Create";
            //ViewBag.ActionMenuUrl = "/Catalog/TypeContract/Index";
            ViewBag.ActionMenuOperation = "Write";
            return View("Create", Model);
        }

        public ActionResult Edit(int Id)
        {
            var updateServiceOfficeRepository = _ServiceOfficeRepository.GetAll().FirstOrDefault(a => a.Id == Id && a.Cat_CompanyId_FK == CurrentCompanyId);
            if (updateServiceOfficeRepository == null)
                return RedirectToAction("Index");

            ServiceOfficeVM Model = new ServiceOfficeVM(updateServiceOfficeRepository);

            ViewBag.Title = Resource.Edit + " " + Resource.Office + ": " + Model.Name;
            ViewBag.Action = "Edit";
            // ViewBag.ActionMenuUrl = "/Catalog/TypeContract/Index";
            ViewBag.ActionMenuOperation = "Edit";

            return View("Create", Model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]

        public ActionResult Edit(ServiceOfficeVM Model)
        {
            ViewBag.Title = Resource.Edit + " " + Resource.TypeService + ": " + Model.Name;
            ViewBag.Action = "Edit";

            try
            {
                var updateServiceOfficeRepository = _ServiceOfficeRepository.GetSingle(a => a.Id == Model.Id && a.Cat_CompanyId_FK == CurrentCompanyId);
                if (updateServiceOfficeRepository == null)
                    return RedirectToAction("Index");

                if (_ServiceOfficeRepository.CodeExists(Model.Code, Model.Id, CurrentCompanyId))
                    ModelState.AddModelError("Code", Resource.CodeExists);

                if (ModelState.IsValid)
                {
                    updateServiceOfficeRepository.UpdateServiceOffice(Model, CurrentUserId, CurrentCompanyId, false);
                    _ServiceOfficeRepository.Edit(updateServiceOfficeRepository);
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