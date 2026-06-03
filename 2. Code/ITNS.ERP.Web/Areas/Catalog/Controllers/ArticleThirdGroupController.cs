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
    public class ArticleThirdGroupController : BaseController
    {
        // GET: Catalog/ArticleThirdGroup
        #region Propiedades
        private readonly IEntityBaseRepository<ThirdGroup> _ThirdGroupRepository;
        private readonly IComboBox _ComboBoxExtensions;
        #endregion

        #region Constructor
        public ArticleThirdGroupController(IEntityBaseRepository<ThirdGroup> ThirdGroupRepository,
            IComboBox ComboBoxExtensions, IUnitOfWork _unitOfWork) : base(_unitOfWork)
        {
            _ThirdGroupRepository = ThirdGroupRepository;
            _ComboBoxExtensions = ComboBoxExtensions;
        }
        #endregion

        #region Actions
        public ActionResult Index()
        {
            ICollection<ThirdGroupVM> lista = new List<ThirdGroupVM>();
            try
            {
                var data = _ThirdGroupRepository.FindBy(a => a.Cat_CompanyId_FK == CurrentCompanyId);
                foreach (var item in data)
                {
                    lista.Add(new ThirdGroupVM(item));
                }

                string Log = ViewBag.CompanyRFC + " ; " + ViewBag.FullUserName + " ; " + CurrentUserId + " ; " + DateTime.Now
                  + "; Busqueda ; Catalogo Articulo Grupo nivel 3;";
                Utilities.SaveLogger(Log, CurrentPathFiles + "/" + CurrentCompanyId + "/Bitacora/");
            }
            catch
            {
            }
            ViewBag.Title = Resource.Catalog + ": " + Resource.ThirdGroup;
            ViewBag.ActionMenuUrl = "/Catalog/ArticleThirdGroup/Index";
            ViewBag.ActionMenuOperation = "Detail";
            return View("Index", lista);
        }

        public ActionResult Create()
        {
            ViewBag.Title = Resource.Catalog + ":" + Resource.Add + " " + Resource.Group+" N3";
            ViewBag.Action = "Create";

            ViewBag.ActionMenuUrl = "/Catalog/ArticleThirdGroup/Index";
            ViewBag.ActionMenuOperation = "Write";

            ViewBag.SubGroup = _ComboBoxExtensions.GetSubGroup(null, true);
            ViewBag.Group = _ComboBoxExtensions.GetGroup(CurrentCompanyId, true);
            ViewBag.Account = _ComboBoxExtensions.GetAccount(CurrentCompanyId, true);
            ViewBag.GroupDays = _ComboBoxExtensions.GetGroupDays();
            return View("Create");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(ThirdGroupVM Model)
        {
            ViewBag.Title = Resource.Catalog + ":" + Resource.Add + " " + Resource.Group + " N3";
            ViewBag.Action = "Create";
            try
            {


                if (Model.SubGroupId == null || Model.SubGroupId == 0)
                    ModelState.AddModelError("GroupId", Resource.Required);

                if (_ThirdGroupRepository.CodeExists(Model.Code, null, CurrentCompanyId, Model.SubGroupId))
                    ModelState.AddModelError("Code", Resource.CodeExists);

                if (ModelState.IsValid)
                {
                    ThirdGroup newArticleThirdGroup = new ThirdGroup();
                    newArticleThirdGroup.UpdateArticleThirdGroup(Model, CurrentUserId, CurrentCompanyId, true);
                    _ThirdGroupRepository.Add(newArticleThirdGroup);
                    _unitOfWork.Commit();

                    return RedirectToAction("Index");
                }
            }
            catch
            {
                ModelState.AddModelError("", Resource.AnUnexpectedError);
            }

            ViewBag.ActionView = "/Catalog/ArticleThirdGroup/Index";
            ViewBag.ActionMenuOperation = "Write";
            ViewBag.SubGroup = _ComboBoxExtensions.GetSubGroup(null, true);
            ViewBag.Group = _ComboBoxExtensions.GetGroup(CurrentCompanyId, true);
            ViewBag.Account = _ComboBoxExtensions.GetAccount(CurrentCompanyId, true);
            ViewBag.GroupDays = _ComboBoxExtensions.GetGroupDays();
            return View("Create", Model);
        }

        public ActionResult Edit(int Id)
        {
            ViewBag.ActionMenuUrl = "/Catalog/ArticleThirdGroup/Index";
            ViewBag.ActionMenuOperation = "Edit";

            ThirdGroupVM Model = new ThirdGroupVM();

            try
            {
                var updateSubGrouRepository = _ThirdGroupRepository.GetAll().FirstOrDefault(a => a.Id == Id && a.Cat_CompanyId_FK == CurrentCompanyId);
                if (updateSubGrouRepository == null)
                    return RedirectToAction("Index");

                Model = new ThirdGroupVM(updateSubGrouRepository);
            }
            catch
            {

                return RedirectToAction("Index");
            }


            ViewBag.Title = Resource.Edit + " " + Resource.Group + " N3" + ": " + Model.Name;
            ViewBag.Action = "Edit";
            ViewBag.SubGroup = _ComboBoxExtensions.GetSubGroup(null, true);
            ViewBag.Group = _ComboBoxExtensions.GetGroup(CurrentCompanyId, true);
            ViewBag.Account = _ComboBoxExtensions.GetAccount(CurrentCompanyId, true);
            ViewBag.GroupDays = _ComboBoxExtensions.GetGroupDays();


            return View("Create", Model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]

        public ActionResult Edit(ThirdGroupVM Model)
        {
            ViewBag.Title = Resource.Edit + " " + Resource.Group + " N3 "+ ": " + Model.Name;
            ViewBag.Action = "Edit";

            try
            {
                var UpdateThirdGroupRepository = _ThirdGroupRepository.GetSingle(a => a.Id == Model.Id && a.Cat_CompanyId_FK == CurrentCompanyId);
                if (UpdateThirdGroupRepository == null)
                    return RedirectToAction("Index");




                if (Model.SubGroupId == null || Model.SubGroupId == 0)
                    ModelState.AddModelError("GroupId", Resource.Required);

                if (_ThirdGroupRepository.CodeExists(Model.Code, Model.Id, CurrentCompanyId, Model.SubGroupId))
                    ModelState.AddModelError("Code", Resource.CodeExists);

                if (ModelState.IsValid)
                {
                    UpdateThirdGroupRepository.UpdateArticleThirdGroup(Model, CurrentUserId, CurrentCompanyId, true);
                    _ThirdGroupRepository.Edit(UpdateThirdGroupRepository);
                    _unitOfWork.Commit();

                    return RedirectToAction("Index");
                }
            }
            catch
            {
                ModelState.AddModelError("", Resource.AnUnexpectedError);
            }
            ViewBag.ActionMenuUrl = "/Catalog/ArticleThirdGroup/Index";
            ViewBag.ActionMenuOperation = "Edit";

            ViewBag.SubGroup = _ComboBoxExtensions.GetSubGroup(null, true);
            ViewBag.Group = _ComboBoxExtensions.GetGroup(CurrentCompanyId, true);
            ViewBag.Account = _ComboBoxExtensions.GetAccount(CurrentCompanyId, true);
            ViewBag.GroupDays = _ComboBoxExtensions.GetGroupDays();

            return View("Create", Model);
        }
        #endregion


        public ActionResult GetSubgroupByGroup(int GroupId)
        {
            try
            {
                return Json(_ComboBoxExtensions.GetSubGroup(GroupId, true));
            }
            catch { return Json(0); }
        }

        public ActionResult GetThirdGroupbySubGroupList(List<int> SubGroupId)
        {
            return Json(_ComboBoxExtensions.GetThirdGroup(CurrentCompanyId, SubGroupId, true));
        }
    }
}