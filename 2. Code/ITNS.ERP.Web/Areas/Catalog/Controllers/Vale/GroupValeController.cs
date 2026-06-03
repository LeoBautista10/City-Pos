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
    public class GroupValeController : BaseController
    {



        #region propiedades
        private readonly IEntityBaseRepository<Model.GroupVale> _GroupValeRepository;
        private readonly IComboBox _ComboBoxExtensions;
        #endregion

        #region constructores
        public GroupValeController(IEntityBaseRepository<Model.GroupVale> GroupValeRepository,
            IComboBox ComboBoxExtensions, IUnitOfWork _unitOfWork) : base(_unitOfWork)
        {
            _GroupValeRepository = GroupValeRepository;
            _ComboBoxExtensions = ComboBoxExtensions;
        }
        #endregion

        // GET: Catalog/GroupVale

        public ActionResult Index()
        {
            ICollection<GenericCatalogVM> lista = new List<GenericCatalogVM>();
            try
            {
                var dato = _GroupValeRepository.FindBy(a => a.Cat_CompanyId_FK == CurrentCompanyId);
                foreach (var item in dato)
                    lista.Add(new GenericCatalogVM(item));

                string Log = ViewBag.CompanyRFC + " ; " + ViewBag.FullUserName + " ; " + CurrentUserId + " ; " + DateTime.Now
                    + "; Busqueda ; Catalogo Canales;";
                Utilities.SaveLogger(Log, CurrentPathFiles + "/" + CurrentCompanyId + "/Bitacora/");

            }
            catch { }

           // ViewBag.ActionMenuUrl = "/Catalog/ClassificationVale/Index";
            ViewBag.Title = Resource.Grouper + " " + Resource.Vouchers;

            ViewBag.ActionMenuOperation = "Detail";
            return View("Index", lista);
        }



        public ActionResult Create()
        {
            ViewBag.Title = Resource.Catalog + ":" + Resource.Add + " " + Resource.Grouper + " " + Resource.Vouchers;
            ViewBag.Action = "Create";
            //ViewBag.ActionMenuUrl = "/Catalog/ClassificationVale/Index";
            ViewBag.ActionMenuOperation = "Write";
            return View("Create");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(GenericCatalogVM Model)
        {
            try
            {
                if (_GroupValeRepository.CodeExists(Model.Code, null, CurrentCompanyId))
                    ModelState.AddModelError("Code", Resource.CodeExists);

                if (ModelState.IsValid)
                {
                    Model.GroupVale newGroupVale = new Model.GroupVale();
                    newGroupVale.UpdateGroupVale(Model, CurrentUserId, CurrentCompanyId, true);
                    _GroupValeRepository.Add(newGroupVale);
                    _unitOfWork.Commit();
                    return RedirectToAction("Index");
                }
            }
            catch (Exception)
            {
                ModelState.AddModelError("", Resource.AnUnexpectedError);
                throw;
            }
            ViewBag.Title = Resource.Catalog + ":" + Resource.Add + " " + Resource.Grouper + " " + Resource.Vouchers;
            ViewBag.Action = "Create";
            //ViewBag.ActionMenuUrl = "/Catalog/ClassificationVale/Index";
            ViewBag.ActionMenuOperation = "Write";
            return View("Create", Model);
        }


        public ActionResult Edit(int Id)
        {
            var Data = _GroupValeRepository.GetSingle(a => a.Id == Id && a.Cat_CompanyId_FK == CurrentCompanyId);
            if (Data == null)
                return RedirectToAction("Index");

            GenericCatalogVM Model = new GenericCatalogVM(Data);

            ViewBag.Title = Resource.Edit + " " + Resource.Grouper + " " + Resource.Vouchers;
            ViewBag.Action = "Edit";
           // ViewBag.ActionMenuUrl = "/Catalog/ClassificationVale/Index";
            ViewBag.ActionMenuOperation = "Edit";

            return View("Create", Model);
        }


        [HttpPost]
        [ValidateAntiForgeryToken]

        public ActionResult Edit(GenericCatalogVM Model)
        {
            ViewBag.Title = Resource.Edit + " " + Resource.Grouper + " " + Resource.Vouchers;
            ViewBag.Action = "Edit";

            try
            {
                var Data = _GroupValeRepository.GetSingle(a => a.Id == Model.Id && a.Cat_CompanyId_FK == CurrentCompanyId);
                if (Data == null)
                    return RedirectToAction("Index");

                if (_GroupValeRepository.CodeExists(Model.Code, Model.Id, CurrentCompanyId))
                    ModelState.AddModelError("Code", Resource.CodeExists);

                if (ModelState.IsValid)
                {
                    Data.UpdateGroupVale(Model, CurrentUserId, CurrentCompanyId, false);
                    _GroupValeRepository.Edit(Data);
                    _unitOfWork.Commit();
                    return RedirectToAction("Index");
                }
            }
            catch
            {
                ModelState.AddModelError("", Resource.AnUnexpectedError);
            }
            //ViewBag.ActionMenuUrl = "/Catalog/ClassificationVale/Index";
            ViewBag.ActionMenuOperation = "Edit";

            return View("Create", Model);
        }


    }
}