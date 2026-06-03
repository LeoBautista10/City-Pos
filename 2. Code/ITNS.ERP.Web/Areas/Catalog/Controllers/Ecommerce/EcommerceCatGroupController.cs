using ITNS.ERP.Controllers;
using ITNS.ERP.Data.Extensions.Catalog;
using ITNS.ERP.Data.Infrastructure;
using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Localization;
using ITNS.ERP.Model;
using ITNS.ERP.Web.Helpers;
using ITNS.ERP.Web.Helpers.MappingEntitiesToVM;
using ITNS.ERP.Web.ViewModels.Catalog;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using ITNS.ERP.Web.Helpers;
using ITNS.ERP.Model.System.enums.Ecommerce;

namespace ITNS.ERP.Web.Areas.Catalog.Controllers.Ecommerce
{
    public class EcommerceCatGroupController : BaseController
    {
        // GET: Catalog/Ecommerce_Cat_Group

        #region propiedades
        private readonly IEntityBaseRepository<Ecommerce_Cat_Group> _Ecommerce_Cat_GroupRepository;
        private readonly IEntityBaseRepository<Ecommerce_Cat_SubGroup> _Ecommerce_Cat_SubGroupRepository;
        private readonly IComboBox _ComboBoxExtensiones;
        #endregion

        #region Constructores
        public EcommerceCatGroupController(
            IEntityBaseRepository<Ecommerce_Cat_Group> Ecommerce_Cat_GroupRepository,
            IEntityBaseRepository<Ecommerce_Cat_SubGroup> Ecommerce_Cat_SubGroupRepository,
            IComboBox ComboBoxExtensiones,
            IUnitOfWork _unitofWork) : base(_unitofWork)
        {
            _Ecommerce_Cat_GroupRepository = Ecommerce_Cat_GroupRepository;
            _Ecommerce_Cat_SubGroupRepository = Ecommerce_Cat_SubGroupRepository;
            _ComboBoxExtensiones = ComboBoxExtensiones;
        }
        #endregion

        #region acciones
        public ActionResult Index()
        {
            ICollection<EcommerceCatGroupVM> list = new List<EcommerceCatGroupVM>();
            try
            {
                var datos = _Ecommerce_Cat_GroupRepository.FindBy(a => a.Cat_CompanyId_FK == CurrentCompanyId);
                foreach (var items in datos)
                {
                    list.Add(new EcommerceCatGroupVM(items));

                }

                string Log = ViewBag.CompanyRFC + " ; " + ViewBag.FullUserName + " ; " + CurrentUserId + " ; " + DateTime.Now
                   + "; Busqueda ; Catalogo Articulo;";
                Utilities.SaveLogger(Log, CurrentPathFiles + "/" + CurrentCompanyId + "/Bitacora/");

            }
            catch { }
            //ViewBag.ActionMenuUrl = "/Catalog/Ecommerce_Cat_Group/Index";
            ViewBag.ActionMenuOperation = "Detail";
            return View("Index", list);
        }


        public ActionResult Edit(int Id)
        {
            var updateGroupRepository = _Ecommerce_Cat_GroupRepository.GetAll().FirstOrDefault(a => a.Id == Id && a.Cat_CompanyId_FK == CurrentCompanyId);
            if (updateGroupRepository == null)
                return RedirectToAction("Index");

            EcommerceCatGroupVM Model = new EcommerceCatGroupVM(updateGroupRepository);

            ViewBag.Title = Resource.Edit + " " + Resource.Group + ": " + Model.Name;
            ViewBag.Action = "Edit";
            //ViewBag.ActionMenuUrl = "/Catalog/Ecommerce_Cat_Group/Index";
            ViewBag.GroupDays = _ComboBoxExtensiones.GetGroupDays();
            ViewBag.ActionMenuOperation = "Edit";



            return View("Create", Model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]

        public ActionResult Edit(EcommerceCatGroupVM Model)
        {

            ViewBag.Title = Resource.Edit + " " + Resource.Group + ": " + Model.Name;
            ViewBag.Action = "Edit";

            try
            {
                var UpdateGroupRepository = _Ecommerce_Cat_GroupRepository.GetSingle(a => a.Id == Model.Id && a.Cat_CompanyId_FK == CurrentCompanyId);
                if (UpdateGroupRepository == null)
                    return RedirectToAction("Index");

                if (_Ecommerce_Cat_GroupRepository.CodeExists(Model.Code, Model.Id, CurrentCompanyId))
                    ModelState.AddModelError("Code", Resource.CodeExists);

                if (ModelState.IsValid)
                {
                    Utilities.GroupsLog(CurrentCompanyId, UpdateGroupRepository.Id, UpdateGroupRepository.Code, UpdateGroupRepository.Name, Model.Code, Model.Name, CurrentUserId, TypeGroup.Group);

                    UpdateGroupRepository.UpdateArticleGroupEcommerce(Model, CurrentUserId, CurrentCompanyId, true);
                    _Ecommerce_Cat_GroupRepository.Edit(UpdateGroupRepository);
                    _unitOfWork.Commit();

                    return RedirectToAction("Index");
                }
            }
            catch
            {
                ModelState.AddModelError("Code", Resource.CodeExists);
            }


            //ViewBag.ActionMenuUrl = "/Catalog/Ecommerce_Cat_Group/Index";
            ViewBag.ActionMenuOperation = "Edit";
            ViewBag.GroupDays = _ComboBoxExtensiones.GetGroupDays();
            return View("Create", Model);
        }



        #endregion
    }
}