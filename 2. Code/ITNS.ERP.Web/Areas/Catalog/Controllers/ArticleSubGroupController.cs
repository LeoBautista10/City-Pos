using ITNS.ERP.Controllers;
using ITNS.ERP.Data.Infrastructure;
using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Localization;
using ITNS.ERP.Model;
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
    public class ArticleSubGroupController : BaseController
    {
        // GET: Catalog/ArticleSubGroup
        #region Propiedades
        private readonly IEntityBaseRepository<SubGroup> _SubGroupRepository;
        private readonly IComboBox _ComboBoxExtensions;
        #endregion

        #region Constructor
        public ArticleSubGroupController(IEntityBaseRepository<SubGroup> SubGroupRepository,
            IComboBox ComboBoxExtensions, IUnitOfWork _unitOfWork): base(_unitOfWork)
        {
            _SubGroupRepository = SubGroupRepository;
            _ComboBoxExtensions = ComboBoxExtensions;
        }
        #endregion

        #region Actions
        public ActionResult Index()
        {
            ICollection<SubGroupVM> lista = new List<SubGroupVM>();
            try
            {
                var data = _SubGroupRepository.FindBy(a => a.Cat_CompanyId_FK == CurrentCompanyId);
                foreach (var item in data)
                {
                    lista.Add(new SubGroupVM(item));
                }

                string Log = ViewBag.CompanyRFC + " ; " + ViewBag.FullUserName + " ; " + CurrentUserId + " ; " + DateTime.Now
                  + "; Busqueda ; Catalogo Articulo Subgrupo;";
                Utilities.SaveLogger(Log, CurrentPathFiles + "/" + CurrentCompanyId + "/Bitacora/");
            }
            catch
            {
            }
            ViewBag.ActionMenuUrl = "/Catalog/ArticleSubGroup/Index";
            ViewBag.ActionMenuOperation = "Detail";
            return View("Index", lista);
        }

        public ActionResult Create()
        {
            ViewBag.Title = Resource.Catalog + ":" + Resource.Add + " " + Resource.Subgroup;
            ViewBag.Action = "Create";
         
            ViewBag.ActionMenuUrl = "/Catalog/ArticleSubGroup/Index";
            ViewBag.ActionMenuOperation = "Write";

            ViewBag.Group = _ComboBoxExtensions.GetGroup(CurrentCompanyId, true);
            ViewBag.Account = _ComboBoxExtensions.GetAccount(CurrentCompanyId, true);
            ViewBag.GroupDays = _ComboBoxExtensions.GetGroupDays();
            return View("Create");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(SubGroupVM Model)
        {
            ViewBag.Title = Resource.Catalog + ":" + Resource.Add + " " + Resource.Subgroup;
            ViewBag.Action = "Create";
            try
            {
                

                if (Model.GroupId == null || Model.GroupId == 0)
                    ModelState.AddModelError("GroupId", Resource.Required);

                if (_SubGroupRepository.CodeExists(Model.Code, null, CurrentCompanyId, Model.GroupId))
                    ModelState.AddModelError("Code", Resource.CodeExists);

                if (ModelState.IsValid)
                {
                    SubGroup newArticleSubGroup = new SubGroup();
                    newArticleSubGroup.UpdateArticleSubGroup(Model, CurrentUserId, CurrentCompanyId, true);
                    _SubGroupRepository.Add(newArticleSubGroup);
                    _unitOfWork.Commit();

                    return RedirectToAction("Index");
                }
            }
            catch 
            {
                ModelState.AddModelError("", Resource.AnUnexpectedError);
            }

            ViewBag.ActionView = "/Catalog/ArticleSubGroup/Index";
            ViewBag.ActionMenuOperation = "Write";
            ViewBag.Group = _ComboBoxExtensions.GetGroup(CurrentCompanyId, true);
            ViewBag.Account = _ComboBoxExtensions.GetAccount(CurrentCompanyId, true);
            ViewBag.GroupDays = _ComboBoxExtensions.GetGroupDays();
            return View("Create", Model);
        }

        public ActionResult Edit(int Id)
        {
            ViewBag.ActionMenuUrl = "/Catalog/ArticleSubGroup/Index";
            ViewBag.ActionMenuOperation = "Edit"; 

            SubGroupVM Model = new SubGroupVM();

            try
            {
                var updateSubGrouRepository = _SubGroupRepository.GetAll().FirstOrDefault(a => a.Id == Id && a.Cat_CompanyId_FK == CurrentCompanyId);
                if (updateSubGrouRepository == null)
                    return RedirectToAction("Index");

                 Model = new SubGroupVM(updateSubGrouRepository);
            }
            catch
            {

                return RedirectToAction("Index");
            }


            ViewBag.Title = Resource.Edit + " " + Resource.Subgroup + ": " + Model.Name;
            ViewBag.Action = "Edit";
            ViewBag.Group = _ComboBoxExtensions.GetGroup(CurrentCompanyId, true);
            ViewBag.Account = _ComboBoxExtensions.GetAccount(CurrentCompanyId, true);
            ViewBag.GroupDays = _ComboBoxExtensions.GetGroupDays();

            return View("Create", Model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]

        public ActionResult Edit(SubGroupVM Model)
        {
            ViewBag.Title = Resource.Edit + " " + Resource.Subgroup + ": " + Model.Name;
            ViewBag.Action = "Edit";

            try
            {
                var UpdateSubGroupRepository = _SubGroupRepository.GetSingle(a => a.Id == Model.Id && a.Cat_CompanyId_FK == CurrentCompanyId);
                if (UpdateSubGroupRepository == null)
                    return RedirectToAction("Index");

               


                if (Model.GroupId == null || Model.GroupId == 0)
                    ModelState.AddModelError("GroupId", Resource.Required);

                if (_SubGroupRepository.CodeExists(Model.Code, Model.Id, CurrentCompanyId, Model.GroupId))
                    ModelState.AddModelError("Code", Resource.CodeExists);

                if (ModelState.IsValid)
                {
                    UpdateSubGroupRepository.UpdateArticleSubGroup(Model, CurrentUserId, CurrentCompanyId, true);
                    _SubGroupRepository.Edit(UpdateSubGroupRepository);
                    _unitOfWork.Commit();

                    return RedirectToAction("Index");
                }
            }
            catch 
            {
                ModelState.AddModelError("", Resource.AnUnexpectedError);
            }
            ViewBag.ActionMenuUrl = "/Catalog/ArticleSubGroup/Index";
            ViewBag.ActionMenuOperation = "Edit"; 

            ViewBag.Group = _ComboBoxExtensions.GetGroup(CurrentCompanyId, true);
            ViewBag.Account = _ComboBoxExtensions.GetAccount(CurrentCompanyId, true);
            ViewBag.GroupDays = _ComboBoxExtensions.GetGroupDays();
            return View("Create", Model);
        }
        #endregion



        public ActionResult GetSubGroups(int GroupId)
        {
            return Json(_ComboBoxExtensions.GetSubGroup(GroupId, true));
        }

    }
}