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

namespace ITNS.ERP.Web.Areas.Catalog
{
    public class ArticleGroupController : BaseController
    {
        // GET: Catalog/ArticleGroup
        #region propiedades
        private readonly IEntityBaseRepository<Group> _GroupRepository;
        private readonly IEntityBaseRepository<SubGroup> _SubgroupRepository;
        private readonly IComboBox _ComboBoxExtensiones;
        #endregion

        #region Constructores
        public ArticleGroupController(
            IEntityBaseRepository<Group> GruopRepository,
            IEntityBaseRepository<SubGroup> SubgroupRepository,
            IComboBox ComboBoxExtensiones, 
            IUnitOfWork _unitofWork) : base(_unitofWork)
        {
            _GroupRepository = GruopRepository;
            _SubgroupRepository = SubgroupRepository;
            _ComboBoxExtensiones = ComboBoxExtensiones;
        }
        #endregion

        #region acciones
        public ActionResult Index()
        {
            ICollection<ArticleGroupVM> list = new List<ArticleGroupVM>();
            try
            {
                var datos = _GroupRepository.FindBy(a => a.Cat_CompanyId_FK == CurrentCompanyId);
                foreach (var items in datos)
                {
                    list.Add(new ArticleGroupVM(items));
                    
                }

                string Log = ViewBag.CompanyRFC + " ; " + ViewBag.FullUserName + " ; " + CurrentUserId + " ; " + DateTime.Now
                   + "; Busqueda ; Catalogo Articulo;";
                Utilities.SaveLogger(Log, CurrentPathFiles + "/" + CurrentCompanyId + "/Bitacora/");

            }
            catch { }
            ViewBag.ActionMenuUrl = "/Catalog/ArticleGroup/Index";
            ViewBag.ActionMenuOperation = "Detail";
            return View("Index", list);
        }

        public ActionResult Create()
        {
            ViewBag.Title = Resource.Catalog + ":" + Resource.Add + " " + Resource.Group;
            ViewBag.Action = "Create";
            ViewBag.ActionMenuUrl = "/Catalog/ArticleGroup/Index";
            ViewBag.ActionMenuOperation = "Write";
            ViewBag.GroupDays = _ComboBoxExtensiones.GetGroupDays();
            return View("Create");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(ArticleGroupVM Model)
        {
            try
            {
                if (_GroupRepository.CodeExists(Model.Code, null, CurrentCompanyId))
                    ModelState.AddModelError("Code", Resource.CodeExists);

                if (ModelState.IsValid)
                {
                    Group newArticleGroup = new Group();
                    newArticleGroup.UpdateArticleGroup(Model, CurrentUserId, CurrentCompanyId, true);
                    _GroupRepository.Add(newArticleGroup);

                    SubGroup CreateSub = new SubGroup();
                    SubGroupVM vmSubGroup = new SubGroupVM()
                    {
                        Code = newArticleGroup.Code,
                        Name = newArticleGroup.Name,
                        GroupId = newArticleGroup.Id,
                        Description = newArticleGroup.Description,                       
                        Active = newArticleGroup.Active
                        
                    };
                    CreateSub.UpdateArticleSubGroup(vmSubGroup, CurrentUserId, CurrentCompanyId, true);
                    _SubgroupRepository.Add(CreateSub);

                    _unitOfWork.Commit();

                    return RedirectToAction("Index");
                }
            }
            catch { ModelState.AddModelError("", Resource.CodeExists); }

            ViewBag.Title = Resource.Catalog + ";" + Resource.Add + " " + Resource.Group;
            ViewBag.Action = "Create";
            ViewBag.ActionView = "/Catalog/ArticleGroup/Index";
            ViewBag.GroupDays = _ComboBoxExtensiones.GetGroupDays();
            ViewBag.ActionMenuOperation = "Write";
    

            return View("Create", Model);
        }

        public ActionResult Edit(int Id)
        {
            var updateGroupRepository = _GroupRepository.GetAll().FirstOrDefault(a => a.Id == Id && a.Cat_CompanyId_FK == CurrentCompanyId);
            if (updateGroupRepository == null)
                return RedirectToAction("Index");

            ArticleGroupVM Model = new ArticleGroupVM(updateGroupRepository);

            ViewBag.Title = Resource.Edit + " " + Resource.Group + ": " + Model.Name;
            ViewBag.Action = "Edit";
            ViewBag.ActionMenuUrl = "/Catalog/ArticleGroup/Index";
            ViewBag.GroupDays = _ComboBoxExtensiones.GetGroupDays();
            ViewBag.ActionMenuOperation = "Edit";

       

            return View("Create", Model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]

        public ActionResult Edit(ArticleGroupVM Model)
        {
            
            ViewBag.Title = Resource.Edit + " " + Resource.Group + ": " + Model.Name;
            ViewBag.Action = "Edit";

            try
            {
                var UpdateGroupRepository = _GroupRepository.GetSingle(a => a.Id == Model.Id && a.Cat_CompanyId_FK == CurrentCompanyId);
                if (UpdateGroupRepository == null)
                    return RedirectToAction("Index");

                if (_GroupRepository.CodeExists(Model.Code, Model.Id, CurrentCompanyId))
                    ModelState.AddModelError("Code", Resource.CodeExists);

                if (ModelState.IsValid)
                {
                    UpdateGroupRepository.UpdateArticleGroup(Model, CurrentUserId, CurrentCompanyId, true);
                    _GroupRepository.Edit(UpdateGroupRepository);
                    _unitOfWork.Commit();

                    return RedirectToAction("Index");
                }
            }
            catch
            {
                ModelState.AddModelError("Code", Resource.CodeExists);
            }


            ViewBag.ActionMenuUrl = "/Catalog/ArticleGroup/Index";
            ViewBag.ActionMenuOperation = "Edit";
            ViewBag.GroupDays = _ComboBoxExtensiones.GetGroupDays();
            return View("Create", Model);
        }

        #endregion
    }
}