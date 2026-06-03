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
using ITNS.ERP.Web.ViewModels.Catalog.Services;

namespace ITNS.ERP.Web.Areas.Catalog
{
    public class QuestionsController : BaseController
    {
        // GET: Catalog/Questions

        #region propiedades
        private readonly IEntityBaseRepository<Model.Questions> _QuestionsRepository;
        private readonly IComboBox _ComboBoxExtensions;
        #endregion

        #region constructores
        public QuestionsController(IEntityBaseRepository<Model.Questions> QuestionsRepository,
            IComboBox ComboBoxExtensions, IUnitOfWork _unitOfWork) : base(_unitOfWork)
        {
            _QuestionsRepository = QuestionsRepository;
            _ComboBoxExtensions = ComboBoxExtensions;
        }
        #endregion


        #region actions
        public ActionResult Index()
        {
            ICollection<QuestionsVM> lista = new List<QuestionsVM>();
            try
            {
                var dato = _QuestionsRepository.FindBy(a => a.Cat_CompanyId_FK == CurrentCompanyId);
                foreach (var item in dato)
                    lista.Add(new QuestionsVM(item));

                string Log = ViewBag.CompanyRFC + " ; " + ViewBag.FullUserName + " ; " + CurrentUserId + " ; " + DateTime.Now
                    + "; Busqueda ; Catalogo Questions;";
                Utilities.SaveLogger(Log, CurrentPathFiles + "/" + CurrentCompanyId + "/Bitacora/");

            }
            catch { }

            //ViewBag.ActionMenuUrl = "/Catalog/TypeContract/Index";
            ViewBag.ActionMenuOperation = "Detail";
            return View("Index", lista);
        }
        public ActionResult Create()
        {
            ViewBag.Title = string.Format("{0}: {1} {2}", Resource.Catalog, Resource.Add, Resource.Questions);
            ViewBag.Action = "Create";
            // ViewBag.ActionMenuUrl = "/Catalog/TypeContract/Index";
            ViewBag.ActionMenuOperation = "Write";
            ViewBag.TypeAnswers = GetTypeAnswers;
            return View("Create");
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(QuestionsVM Model)
        {
            try
            {
                if (_QuestionsRepository.CodeExists(Model.Code, null, CurrentCompanyId))
                    ModelState.AddModelError("Code", Resource.CodeExists);

                if (ModelState.IsValid)
                {
                    Model.Questions newQuestions = new Model.Questions();
                    newQuestions.UpdateQuestions(Model, CurrentUserId, CurrentCompanyId, true);
                    _QuestionsRepository.Add(newQuestions);
                    _unitOfWork.Commit();
                    return RedirectToAction("Index");
                }
            }
            catch (Exception)
            {
                ModelState.AddModelError("", Resource.AnUnexpectedError);
                
            }
            ViewBag.Title =string.Format("{0}: {1} {2}",Resource.Catalog, Resource.Add,Resource.Questions);
            ViewBag.Action = "Create";
            //ViewBag.ActionMenuUrl = "/Catalog/TypeContract/Index";
            ViewBag.ActionMenuOperation = "Write";
            ViewBag.TypeAnswers = GetTypeAnswers;
            return View("Create", Model);
        }
        public ActionResult Edit(int Id)
        {
            var updateQuestionsRepository = _QuestionsRepository.GetAll().FirstOrDefault(a => a.Id == Id && a.Cat_CompanyId_FK == CurrentCompanyId);
            if (updateQuestionsRepository == null)
                return RedirectToAction("Index");

            QuestionsVM Model = new QuestionsVM(updateQuestionsRepository);

            ViewBag.Title = Resource.Edit + " " + Resource.Questions + ": " + Model.Name;
            ViewBag.Action = "Edit";
            // ViewBag.ActionMenuUrl = "/Catalog/TypeContract/Index";
            ViewBag.ActionMenuOperation = "Edit";
            ViewBag.TypeAnswers = GetTypeAnswers;
            return View("Create", Model);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(QuestionsVM Model)
        {
            ViewBag.Title = Resource.Edit + " " + Resource.Questions + ": " + Model.Name;
            ViewBag.Action = "Edit";

            try
            {
                var updateQuestionsRepository = _QuestionsRepository.GetSingle(a => a.Id == Model.Id && a.Cat_CompanyId_FK == CurrentCompanyId);
                if (updateQuestionsRepository == null)
                    return RedirectToAction("Index");

                if (_QuestionsRepository.CodeExists(Model.Code, Model.Id, CurrentCompanyId))
                    ModelState.AddModelError("Code", Resource.CodeExists);

                if (ModelState.IsValid)
                {
                    updateQuestionsRepository.UpdateQuestions(Model, CurrentUserId, CurrentCompanyId, false);
                    _QuestionsRepository.Edit(updateQuestionsRepository);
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
            ViewBag.TypeAnswers = GetTypeAnswers;
            return View("Create", Model);
        }
        #endregion

        #region Private

        private IEnumerable<SelectListItem> GetTypeAnswers
        {
            get
            {
                yield return new SelectListItem { Text = Resource.Closed, Value = "1" };
                yield return new SelectListItem { Text = Resource.Open3, Value = "2" };
                yield return new SelectListItem { Text = Resource.Score, Value = "3" };

            }
        }
        #endregion
    }
}