using ITNS.ERP.Controllers;
using ITNS.ERP.Data.Extensions.Catalog;
using ITNS.ERP.Data.Infrastructure;
using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Localization;
using ITNS.ERP.Web.Helpers;
using ITNS.ERP.Model;
using ITNS.ERP.Web.Helpers.MappingEntitiesToVM;
using ITNS.ERP.Web.ViewModels.Catalog;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace ITNS.ERP.Web.Areas.Catalog.Controllers
{
    public class TypeFileController : BaseController
    {

        #region Properties
        private readonly IEntityBaseRepository<TypeFile> _TypeFileRepository;        
        #endregion

        #region Constructor
        public TypeFileController(
            IEntityBaseRepository<TypeFile> TypeFileRepository
            ,IUnitOfWork _iunitOfWork
            ) : base(_iunitOfWork)
        {
            _TypeFileRepository = TypeFileRepository;
        }
        #endregion

        #region Actions
        public ActionResult Index()
        {
            List<TypeFileVM> lst_data = new List<TypeFileVM>();

            var data = _TypeFileRepository.GetAll();

            foreach (var item in data)
                lst_data.Add(new TypeFileVM(item));

            ViewBag.ActionMenuUrl = "/Catalog/TypeFile/Index";
            ViewBag.ActionMenuOperation = "Detail";
            return View(lst_data);
        }

        public ActionResult Create()
        {
            ViewBag.Title = Resource.Catalog + ": " + Resource.Add + " " + Resource.TypeOf2 + " " + Resource.File;
            ViewBag.Action = "Create";
            ViewBag.ActionMenuUrl = "/Catalog/TypeFile/Index";
            ViewBag.ActionMenuOperation = "Write";
            return View("Create");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(TypeFileVM vm)
        {
            try
            {
                if (_TypeFileRepository.CodeExists(CurrentCompanyId, vm.Code, null))
                    ModelState.AddModelError("Code", Resource.CodeExists);

                if (ModelState.IsValid)
                {
                    TypeFile newTypeFile = new TypeFile();
                    newTypeFile.UpdateTypeFile(vm, CurrentUserId, true);
                    newTypeFile.Cat_CompanyId_FK = CurrentCompanyId;
                    _TypeFileRepository.Add(newTypeFile);
                    _unitOfWork.Commit();
                    return RedirectToAction("Index");
                }

                string Log = ViewBag.CompanyRFC + " ; " + ViewBag.FullUserName + " ; " + CurrentUserId + " ; " + DateTime.Now
               + "; Busqueda ; Catalogo Tipo de archivo;";
                Utilities.SaveLogger(Log, CurrentPathFiles + "/" + CurrentCompanyId + "/Bitacora/");


            }
            catch (Exception e)
            {
                ModelState.AddModelError("", Resource.AnUnexpectedError);
            }
            ViewBag.ActionMenuUrl = "/Catalog/TypeFile/Index";
            ViewBag.ActionMenuOperation = "Write";
            return View("Create", vm);
        }

        public ActionResult Edit(int Id)
        {
            TypeFileVM Model = new TypeFileVM();

            try
            {
                var updateBuyersRepository = _TypeFileRepository.GetSingle(a => a.Id == Id && a.Cat_CompanyId_FK == CurrentCompanyId);
                if (updateBuyersRepository == null)
                    return RedirectToAction("Index");

                Model = new TypeFileVM(updateBuyersRepository);
            }
            catch
            {

                return RedirectToAction("Index");
            }


            ViewBag.Title = Resource.Edit + " " + Resource.Type + " "+ Resource.File + ": " + Model.Name;
            ViewBag.Action = "Edit";

            ViewBag.ActionMenuUrl = "/Catalog/TypeFile/Index";
            ViewBag.ActionMenuOperation = "Edit";
            return View("Create", Model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(TypeFileVM vm)
        {
            ViewBag.Title = Resource.Edit + " " + Resource.TypeOf + Resource.File + ": " + vm.Name;
            ViewBag.Action = "Edit";

            try
            {
                var updateTypeFileRepository = _TypeFileRepository.GetSingle(a => a.Id == vm.Id && a.Cat_CompanyId_FK == CurrentCompanyId);
                if (updateTypeFileRepository == null)
                    return RedirectToAction("Index"); 

                if (ModelState.IsValid)
                {
                    updateTypeFileRepository.UpdateTypeFile(vm, CurrentUserId, true);
                    updateTypeFileRepository.Cat_CompanyId_FK = CurrentCompanyId;
                    _TypeFileRepository.Edit(updateTypeFileRepository);
                    _unitOfWork.Commit();
                    return RedirectToAction("Index");
                }
            }
            catch
            {
                ModelState.AddModelError("", Resource.AnUnexpectedError);
            }

            ViewBag.ActionMenuUrl = "/Catalog/TypeFile/Index";
            ViewBag.ActionMenuOperation = "Edit";
            return View("Create", vm);
        }
        #endregion


    }
}