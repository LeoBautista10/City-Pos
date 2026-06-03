using ITNS.ERP.Localization;
using ITNS.ERP.Web.Helpers.MappingEntitiesToVM;
using ITNS.ERP.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using ITNS.ERP.Controllers;
using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Data.Infrastructure;
using ITNS.ERP.Web.Helpers;
using ITNS.ERP.Web.ViewModels.Catalog;
using ITNS.ERP.Data.Extensions.Catalog;

namespace ITNS.ERP.Web.Areas.Catalog.Controllers
{
    public class LabelController : BaseController
    {
        #region Properties
        private readonly IEntityBaseRepository<Label_Desing> _Label_DesingRepository;
        private readonly IEntityBaseRepository<Parameter> _ParameterRepository;
        #endregion

        #region Constructor
        public LabelController(
            IEntityBaseRepository<Label_Desing> Label_DesingRepository
            , IEntityBaseRepository<Parameter> ParameterRepository
            , IUnitOfWork _unitOfWork
            )
            : base(_unitOfWork)
        {
            _Label_DesingRepository = Label_DesingRepository;
            _ParameterRepository = ParameterRepository;
        }
        #endregion

        #region Action

        public ActionResult Index()
        {
            //ViewBag.ActionMenuUrl = "/Catalog/Label/Index";
            ViewBag.ActionMenuOperation = "Detail";

            ICollection<LabelVM> result = new List<LabelVM>();
            try
            {
                foreach (var item in _Label_DesingRepository.GetAll())
                    result.Add(new LabelVM(item));

                string Log = ViewBag.CompanyRFC + " ; " + ViewBag.FullUserName + " ; " + CurrentUserId + " ; " + DateTime.Now
               + "; Busqueda ; Catalogo Label;";
                Utilities.SaveLogger(Log, CurrentPathFiles + "/" + CurrentCompanyId + "/Bitacora/");
            }
            catch { }

            return View(result);
        }

        public ActionResult Create()
        {
            //ViewBag.ActionMenuUrl = "/Catalog/Label/Index";
            ViewBag.ActionMenuOperation = "Write";
            ViewBag.Title = Resource.New + " " + Resource.Label;
            ViewBag.Action = "Create";

            return View("Label");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(LabelVM vm, HttpPostedFileBase SpanishUpload, HttpPostedFileBase EnglishUpload)
        {
            try
            {
                if (_Label_DesingRepository.LabelExists(vm.Template))
                    ModelState.AddModelError("Template", Resource.CodeExists);

                if (ModelState.IsValid)
                { 

                    Label_Desing NewLabel = new Label_Desing();
                    NewLabel.UpdateLabel(vm, CurrentUserId, true);
                     

                    _Label_DesingRepository.Add(NewLabel);
                    _unitOfWork.Commit();

                    return RedirectToAction("Index");
                }
            }
            catch { ModelState.AddModelError("", Resource.AnUnexpectedError); }

            //ViewBag.ActionMenuUrl = "/Catalog/Label/Index";
            ViewBag.ActionMenuOperation = "Write";

            ViewBag.Title = Resource.New + " " + Resource.Label;
            ViewBag.Action = "Create";

            return View("Label", vm);
        }

        public ActionResult Edit(int Id)
        {
            //ViewBag.ActionMenuUrl = "/Catalog/Label/Index";
            ViewBag.ActionMenuOperation = "Edit";

            try
            {
                var UpdateLabel = _Label_DesingRepository.GetAll().FirstOrDefault(a => a.Id == Id);
                if (UpdateLabel == null)
                    return RedirectToAction("Index");

                LabelVM Label = new LabelVM(UpdateLabel);

                ViewBag.Title = Resource.Edit + " " + Resource.Label + ": " + Label.Template;
                ViewBag.Action = "Edit";

                return View("Label", Label);
            }
            catch { return RedirectToAction("Index"); }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(LabelVM vm, HttpPostedFileBase SpanishUpload, HttpPostedFileBase EnglishUpload)
        {
            try
            {
                var UpdateLabel = _Label_DesingRepository.GetAll().FirstOrDefault(a => a.Id == vm.Id);
                if (UpdateLabel == null)
                    return RedirectToAction("Index");

                if (ModelState.IsValid)
                {
                    
                    UpdateLabel.UpdateLabel(vm, CurrentUserId, true); 
                    _Label_DesingRepository.Edit(UpdateLabel);
                    _unitOfWork.Commit();

                    return RedirectToAction("Index");
                }
            }
            catch { ModelState.AddModelError("", Resource.AnUnexpectedError); }

            //ViewBag.ActionMenuUrl = "/Catalog/Label/Index";
            ViewBag.ActionMenuOperation = "Edit";

            ViewBag.Title = Resource.Edit + " " + Resource.Label + ": " + vm.Template;
            ViewBag.Action = "Edit";

            return View("Label", vm);
        }

        public ActionResult Detail(int Id)
        {
            //ViewBag.ActionMenuUrl = "/Catalog/Label/Index";
            ViewBag.ActionMenuOperation = "Detail";

            try
            {
                var UpdateLabel = _Label_DesingRepository.GetAll().FirstOrDefault(a => a.Id == Id);
                if (UpdateLabel == null)
                    return RedirectToAction("Index");

                LabelVM Label = new LabelVM(UpdateLabel);

                ViewBag.Title = Resource.Detail + " " + Resource.Label + ": " + Label.Template;
                ViewBag.Action = "Detail";

                return View("Label", Label);
            }
            catch { return RedirectToAction("Index"); }
        }


        public ActionResult Clone(int Id)
        {
            //ViewBag.ActionMenuUrl = "/Catalog/Label/Index";
            ViewBag.ActionMenuOperation = "Edit";

            try
            {
                var UpdateLabel = _Label_DesingRepository.GetAll().FirstOrDefault(a => a.Id == Id);
                if (UpdateLabel == null)
                    return RedirectToAction("Index");

                LabelVM Label = new LabelVM(UpdateLabel);

                ViewBag.Title = Resource.Clone + " " + Resource.Label + ": " + Label.Template;
                ViewBag.Action = "Clone";

                return View("Label", Label);
            }
            catch { return RedirectToAction("Index"); }
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Clone(LabelVM vm, HttpPostedFileBase SpanishUpload, HttpPostedFileBase EnglishUpload)
        {
            try
            {
                if (_Label_DesingRepository.LabelExists(vm.Template))
                    ModelState.AddModelError("Template", Resource.CodeExists);

                if (ModelState.IsValid)
                {

                    Label_Desing NewLabel = new Label_Desing();
                    NewLabel.UpdateLabel(vm, CurrentUserId, true);


                    _Label_DesingRepository.Add(NewLabel);
                    _unitOfWork.Commit();

                    return RedirectToAction("Index");
                }
            }
            catch { ModelState.AddModelError("", Resource.AnUnexpectedError); }

            //ViewBag.ActionMenuUrl = "/Catalog/Label/Index";
            ViewBag.ActionMenuOperation = "Write";

            ViewBag.Title = Resource.Clone + " " + Resource.Label;
            ViewBag.Action = "Clone";

            return View("Label", vm);
        }
        #endregion
    }
}