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

namespace ITNS.ERP.Web.Areas.Catalog.Controllers.Vale
{
    public class ClassificationValeController : BaseController
    {

        #region propiedades
        private readonly IEntityBaseRepository<Model.ClassificationVale> _ClassificationValeRepository;
        private readonly IComboBox _ComboBoxExtensions;
        #endregion

        #region constructores
        public ClassificationValeController(IEntityBaseRepository<Model.ClassificationVale> ClassificationValeRepository,
            IComboBox ComboBoxExtensions, IUnitOfWork _unitOfWork) : base(_unitOfWork)
        {
            _ClassificationValeRepository = ClassificationValeRepository;
            _ComboBoxExtensions = ComboBoxExtensions;
        }
        #endregion

        // GET: Catalog/ClassificationVale
        public ActionResult Index()
        {
            ICollection<ClassificationValeVM> lista = new List<ClassificationValeVM>();
            try
            {
                var dato = _ClassificationValeRepository.FindBy(a => a.Cat_CompanyId_FK == CurrentCompanyId);
                foreach (var item in dato)
                    lista.Add(new ClassificationValeVM(item));

                string Log = ViewBag.CompanyRFC + " ; " + ViewBag.FullUserName + " ; " + CurrentUserId + " ; " + DateTime.Now
                    + "; Busqueda ; Catalogo Canales;";
                Utilities.SaveLogger(Log, CurrentPathFiles + "/" + CurrentCompanyId + "/Bitacora/");

            }
            catch { }

            ViewBag.ActionMenuUrl = "/Catalog/ClassificationVale/Index";
            ViewBag.Title = Resource.Classification + " " + Resource.Vouchers;
                
            ViewBag.ActionMenuOperation = "Detail";
            return View("Index", lista);
        }


        public ActionResult Create()
        {
            ViewBag.Title = Resource.Catalog + ":" + Resource.Add + " " + Resource.Classification;
            ViewBag.Action = "Create";
            ViewBag.ActionMenuUrl = "/Catalog/ClassificationVale/Index";
            ViewBag.ActionMenuOperation = "Write";
            ViewBag.GroupVale = _ComboBoxExtensions.GetGroupVale(CurrentCompanyId, true);
            return View("Create");
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(ClassificationValeVM Model)
        {
            try
            {
                if (_ClassificationValeRepository.CodeExists(Model.Code, null, CurrentCompanyId))
                    ModelState.AddModelError("Code", Resource.CodeExists);

                if (ModelState.IsValid)
                {
                    Model.ClassificationVale newClassificationVale = new Model.ClassificationVale();
                    newClassificationVale.UpdateClassificationVale(Model, CurrentUserId, CurrentCompanyId, true);
                    _ClassificationValeRepository.Add(newClassificationVale);
                    _unitOfWork.Commit();
                    return RedirectToAction("Index");
                }
            }
            catch (Exception)
            {
                ModelState.AddModelError("", Resource.AnUnexpectedError);
                throw;
            }
            ViewBag.Title = Resource.Catalog + ";" + Resource.Add + " " + Resource.Classification;
            ViewBag.Action = "Create";
            ViewBag.ActionMenuUrl = "/Catalog/ClassificationVale/Index";
            ViewBag.ActionMenuOperation = "Write";
            ViewBag.GroupVale = _ComboBoxExtensions.GetGroupVale(CurrentCompanyId, true);
            return View("Create", Model);
        }

        public ActionResult Edit(int Id)
        {
            var Data = _ClassificationValeRepository.GetSingle(a => a.Id == Id && a.Cat_CompanyId_FK == CurrentCompanyId);
            if (Data == null)
                return RedirectToAction("Index");

            ClassificationValeVM Model = new ClassificationValeVM(Data);

            ViewBag.Title = Resource.Edit + " " + Resource.Classification + ": " + Model.Name;
            ViewBag.Action = "Edit";
            ViewBag.ActionMenuUrl = "/Catalog/ClassificationVale/Index";
            ViewBag.ActionMenuOperation = "Edit";
            ViewBag.GroupVale = _ComboBoxExtensions.GetGroupVale(CurrentCompanyId, true);
            return View("Create", Model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]

        public ActionResult Edit(ClassificationValeVM Model)
        {
            ViewBag.Title = Resource.Edit + " " + Resource.Classification + ": " + Model.Name;
            ViewBag.Action = "Edit";

            try
            {
                var Data = _ClassificationValeRepository.GetSingle(a => a.Id == Model.Id && a.Cat_CompanyId_FK == CurrentCompanyId);
                if (Data == null)
                    return RedirectToAction("Index");

                if (_ClassificationValeRepository.CodeExists(Model.Code, Model.Id, CurrentCompanyId))
                    ModelState.AddModelError("Code", Resource.CodeExists);

                if (ModelState.IsValid)
                {
                    Data.UpdateClassificationVale(Model, CurrentUserId, CurrentCompanyId, false);
                    _ClassificationValeRepository.Edit(Data);
                    _unitOfWork.Commit();
                    return RedirectToAction("Index");
                }
            }
            catch
            {
                ModelState.AddModelError("", Resource.AnUnexpectedError);
            }
            ViewBag.ActionMenuUrl = "/Catalog/ClassificationVale/Index";
            ViewBag.ActionMenuOperation = "Edit";
            ViewBag.GroupVale = _ComboBoxExtensions.GetGroupVale(CurrentCompanyId, true);
            return View("Create", Model);
        }

    }
}