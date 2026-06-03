using ITNS.ERP.Controllers;
using ITNS.ERP.Data.Extensions.Catalog;
using ITNS.ERP.Data.Infrastructure;
using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Localization;
using ITNS.ERP.Model;
using ITNS.ERP.Model.System.enums.Ecommerce;
using ITNS.ERP.Web.Helpers;
using ITNS.ERP.Web.Helpers.MappingEntitiesToVM;
using ITNS.ERP.Web.ViewModels.Catalog;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace ITNS.ERP.Web.Areas.Catalog.Controllers
{
    public class EcommerceCatThirdGroupController : BaseController
    {
        #region Propiedades
        private readonly IEntityBaseRepository<Model.Ecommerce_Cat_ThirdGroup> _ThirdGroupRepository;
        private readonly IComboBox _ComboBoxExtensions;
        #endregion

        #region Constructor
        public EcommerceCatThirdGroupController(IEntityBaseRepository<Model.Ecommerce_Cat_ThirdGroup> ThirdGroupRepository,
            IComboBox ComboBoxExtensions, IUnitOfWork _unitOfWork) : base(_unitOfWork)
        {
            _ThirdGroupRepository = ThirdGroupRepository;
            _ComboBoxExtensions = ComboBoxExtensions;
        }
        #endregion
        // GET: Catalog/EcommerceCatThirdGroup
        #region Actions
        public ActionResult Index()
        {
            ICollection<Ecommerce_Cat_ThirdGroupVM> lista = new List<Ecommerce_Cat_ThirdGroupVM>();
            try
            {
                var data = _ThirdGroupRepository.FindBy(a => a.Cat_CompanyId_FK == CurrentCompanyId);
                foreach (var item in data)
                {
                    lista.Add(new Ecommerce_Cat_ThirdGroupVM(item));
                }

                string Log = ViewBag.CompanyRFC + " ; " + ViewBag.FullUserName + " ; " + CurrentUserId + " ; " + DateTime.Now
                  + "; Busqueda ; Catalogo Articulo Grupo nivel 3;";
                Utilities.SaveLogger(Log, CurrentPathFiles + "/" + CurrentCompanyId + "/Bitacora/");
            }
            catch
            {
            }
            ViewBag.Title = Resource.Catalog + ": " + Resource.ThirdGroup;
            //ViewBag.ActionMenuUrl = "/Catalog/ArticleThirdGroup/Index";
            ViewBag.ActionMenuOperation = "Detail";
            return View("Index", lista);
        }

      
        public ActionResult Edit(int Id)
        {
            //ViewBag.ActionMenuUrl = "/Catalog/ArticleThirdGroup/Index";
            ViewBag.ActionMenuOperation = "Edit";

            Ecommerce_Cat_ThirdGroupVM Model = new Ecommerce_Cat_ThirdGroupVM();

            try
            {
                var updateSubGrouRepository = _ThirdGroupRepository.GetAll().FirstOrDefault(a => a.Id == Id && a.Cat_CompanyId_FK == CurrentCompanyId);
                if (updateSubGrouRepository == null)
                    return RedirectToAction("Index");

                Model = new Ecommerce_Cat_ThirdGroupVM(updateSubGrouRepository);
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

        public ActionResult Edit(Ecommerce_Cat_ThirdGroupVM Model)
        {
            ViewBag.Title = Resource.Edit + " " + Resource.Group + " N3 " + ": " + Model.Name;
            ViewBag.Action = "Edit";
            var UpdateThirdGroupRepository = _ThirdGroupRepository.GetSingle(a => a.Id == Model.Id && a.Cat_CompanyId_FK == CurrentCompanyId);
            try
            {
                
                if (UpdateThirdGroupRepository == null)
                    return RedirectToAction("Index");




                

                if (_ThirdGroupRepository.CodeExists(Model.Code, Model.Id, CurrentCompanyId, UpdateThirdGroupRepository.Ecommerce_Cat_SubGroup.Ecommerce_Cat_GroupId_FK, UpdateThirdGroupRepository.Ecommerce_Cat_SubGroupId_FK))
                    ModelState.AddModelError("Code", Resource.CodeExists);

                if (ModelState.IsValid)
                {
                    Utilities.GroupsLog(CurrentCompanyId, UpdateThirdGroupRepository.Id, UpdateThirdGroupRepository.Code, UpdateThirdGroupRepository.Name, Model.Code, Model.Name, CurrentUserId, TypeGroup.Group3);
                    UpdateThirdGroupRepository.UpdateArticleGroup3Ecommerce(Model, CurrentUserId, CurrentCompanyId, true);
                   
                    _ThirdGroupRepository.Edit(UpdateThirdGroupRepository);
                    _unitOfWork.Commit();

                    return RedirectToAction("Index");
                }
            }
            catch
            {
                ModelState.AddModelError("", Resource.AnUnexpectedError);
            }
            //ViewBag.ActionMenuUrl = "/Catalog/ArticleThirdGroup/Index";
            ViewBag.ActionMenuOperation = "Edit";

            ViewBag.SubGroup = _ComboBoxExtensions.GetSubGroup(null, true);
            ViewBag.Group = _ComboBoxExtensions.GetGroup(CurrentCompanyId, true);
            ViewBag.Account = _ComboBoxExtensions.GetAccount(CurrentCompanyId, true);
            ViewBag.GroupDays = _ComboBoxExtensions.GetGroupDays();
            Model.SubGroupId = UpdateThirdGroupRepository.Ecommerce_Cat_SubGroupId_FK;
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