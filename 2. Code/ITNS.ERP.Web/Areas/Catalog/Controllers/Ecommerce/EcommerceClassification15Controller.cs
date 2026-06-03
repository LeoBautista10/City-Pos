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

namespace ITNS.ERP.Web.Areas.Catalog.Controllers.Ecommerce
{
    public class EcommerceClassification15Controller : BaseController
    {
        // GET: Catalog/EcommerceClassification15
        #region propiedades
        private readonly IEntityBaseRepository<Model.Ecommerce_Classification_15> _ClassRepository;
        private readonly IComboBox _ComboBoxExtensions;
        #endregion

        #region constructores
        public EcommerceClassification15Controller(IEntityBaseRepository<Model.Ecommerce_Classification_15> ClassRepository,
            IComboBox ComboBoxExtensions, IUnitOfWork _unitOfWork) : base(_unitOfWork)
        {
            _ClassRepository = ClassRepository;
            _ComboBoxExtensions = ComboBoxExtensions;
        }
        #endregion


        #region actions
        public ActionResult Index()
        {
            ICollection<EcommerceClassficationVM> lista = new List<EcommerceClassficationVM>();
            try
            {
                var dato = _ClassRepository.FindBy(a => a.Cat_CompanyId_FK == CurrentCompanyId);
                foreach (var item in dato)
                    lista.Add(new EcommerceClassficationVM(item));

                string Log = ViewBag.CompanyRFC + " ; " + ViewBag.FullUserName + " ; " + CurrentUserId + " ; " + DateTime.Now
                    + "; Busqueda ; Catalogo Articulo;";
                Utilities.SaveLogger(Log, CurrentPathFiles + "/" + CurrentCompanyId + "/Bitacora/");

            }
            catch { }

            //ViewBag.ActionMenuUrl = "/Catalog/Classification1/Index";
            ViewBag.ActionMenuOperation = "Detail";
            return View("Index", lista);
        }

        public ActionResult Edit(int Id)
        {
            var updateClassRepository = _ClassRepository.GetAll().FirstOrDefault(a => a.Id == Id && a.Cat_CompanyId_FK == CurrentCompanyId);
            if (updateClassRepository == null)
                return RedirectToAction("Index");

            EcommerceClassficationVM Model = new EcommerceClassficationVM(updateClassRepository);

            ViewBag.Title = Resource.Edit + " " + ViewBag.Classification15 + ": " + Model.Name;
            ViewBag.Action = "Edit";
            //ViewBag.ActionMenuUrl = "/Catalog/Classification1/Index";
            ViewBag.ActionMenuOperation = "Edit";

            return View("Create", Model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]

        public ActionResult Edit(EcommerceClassficationVM Model)
        {
            ViewBag.Title = Resource.Edit + " " + ViewBag.Classification15 + ": " + Model.Name;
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
                    UpdateClassRepositry.UpdateEcommerceClassification15(Model, CurrentUserId, CurrentCompanyId, false);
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