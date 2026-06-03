using ITNS.ERP.Controllers;
using ITNS.ERP.Data.Infrastructure;
using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Localization;
using ITNS.ERP.Model;
using ITNS.ERP.Web.Helpers;
using ITNS.ERP.Web.Helpers.MappingEntitiesToVM;
using ITNS.ERP.Web.ViewModels.Catalog.CartaPorte;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace ITNS.ERP.Web.Areas.Catalog.Controllers.CartaPorte
{

    // GET: Catalog/Remolques
    public class RemolquesController : BaseController
    {
        #region Properties
        private readonly IEntityBaseRepository<Remolques> _RemolquesRepository;
        private readonly IComboBox _ComboBoxExtensions;
        #endregion

        #region Constructor
        public RemolquesController(IEntityBaseRepository<Remolques> RemolquesVMRepository,
        IComboBox ComboBoxExtensions,
        IUnitOfWork _UnitofWork) : base(_UnitofWork)
        {
            _RemolquesRepository = RemolquesVMRepository;
            _ComboBoxExtensions = ComboBoxExtensions;
        }

        #endregion

        #region Actions
        public ActionResult Index()
        {
            List<RemolquesVM> vm_lst = new List<RemolquesVM>();
            try
            {
                var Data_Remolques = _RemolquesRepository.FindBy(a=>a.Cat_CompanyId_FK==CurrentCompanyId).Include(a => a.SAT_CPorte_SubTipoRemolque);


                foreach (Remolques item in Data_Remolques)
                    vm_lst.Add(new RemolquesVM(item));

                string Log = ViewBag.CompanyRFC + " ; " + ViewBag.FullUserName + " ; " + CurrentUserId + " ; " + DateTime.Now
                 + "; Busqueda ; Catalogo Remolques;";
                Utilities.SaveLogger(Log, CurrentPathFiles + "/" + CurrentCompanyId + "/Bitacora/");
            }
            catch
            {


            }

            return View(vm_lst);
        }

        public ActionResult Create()
        {

            ViewBag.Title = string.Format("{0} {1}", Resource.Add, Resource.Trailer);
            ViewBag.Action = "Create";
            ViewBag.SubtypeRemolque = _ComboBoxExtensions.GetTypeTrailer(true);
            return View();
        }
        [ValidateAntiForgeryToken]
        [HttpPost]
        public ActionResult Create(RemolquesVM vm)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    Remolques newRemolques = new Remolques();
                    newRemolques.UpdateRemolques(vm, CurrentUserId, CurrentCompanyId, true);
                    _RemolquesRepository.Add(newRemolques);
                    _unitOfWork.Commit();

                    return RedirectToAction("Index");
                }
            }
            catch (Exception e)
            {
                ModelState.AddModelError("", Resource.AnUnexpectedError);

            }
            ViewBag.SubtypeRemolque = _ComboBoxExtensions.GetTypeTrailer(true);
            ViewBag.Title = string.Format("{0} {1}", Resource.Add, Resource.Trailer);
            ViewBag.Action = "Create";
            return View(vm);
        }

        public ActionResult Edit(int Id)
        {
            var data = _RemolquesRepository.FindBy(a => a.Id == Id).Include(a => a.SAT_CPorte_SubTipoRemolque).FirstOrDefault();

            if (data == null)
                return RedirectToAction("Index");

            ViewBag.SubtypeRemolque = _ComboBoxExtensions.GetTypeTrailer(true);
            ViewBag.Title = string.Format("{0} {1}", Resource.Edit, Resource.Trailer);
            ViewBag.Action = "Edit";
            return View("Create", new RemolquesVM(data));

        }

        [ValidateAntiForgeryToken]
        [HttpPost]
        public ActionResult Edit(RemolquesVM vm)
        {
            try
            {
                var dataEdit = _RemolquesRepository.GetSingle(a => a.Id == vm.Id);

                if (dataEdit == null)
                    return RedirectToAction("Index");

                if (ModelState.IsValid)
                {
                    dataEdit.UpdateRemolques(vm, CurrentUserId, CurrentCompanyId, false);
                    _RemolquesRepository.Edit(dataEdit);
                    _unitOfWork.Commit();
                    return RedirectToAction("Index");
                }
            }
            catch
            {

                ModelState.AddModelError("", Resource.AnUnexpectedError);
            }
            ViewBag.SubtypeRemolque = _ComboBoxExtensions.GetTypeTrailer(true);
            ViewBag.Title = string.Format("{0} {1}", Resource.Edit, Resource.Trailer);
            ViewBag.Action = "Edit";
            return View("Create", vm);
        }


        #endregion

    }

}