using ITNS.ERP.Controllers;
using ITNS.ERP.Data.Extensions.Catalog;
using ITNS.ERP.Data.Infrastructure;
using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Localization;
using ITNS.ERP.Model;
using ITNS.ERP.Web.Helpers.MappingEntitiesToVM;
using ITNS.ERP.Web.ViewModels.Catalog;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using ITNS.ERP.Web.Helpers;
using System.Web.Mvc;

namespace ITNS.ERP.Web.Areas.Catalog.Controllers
{
    public class ReasonController : BaseController
    {
        // GET: Catalog/Reason

        #region Properties
        private readonly IEntityBaseRepository<Reason> _ReasonRepository;
        #endregion

        #region Constructor
        public ReasonController(IEntityBaseRepository<Reason> ReasonrRepository
            , IUnitOfWork _iunitOfWork) : base(_iunitOfWork)
        {
            _ReasonRepository = ReasonrRepository;
        }
        #endregion

        #region Actions

        public ActionResult Index()
        {
            ICollection<ReasonVM> result = new List<ReasonVM>();
            try
            {
                foreach (var item in _ReasonRepository.FindBy(a => a.Cat_CompanyId_FK == CurrentCompanyId))
                    result.Add(new ReasonVM(item));

                string Log = ViewBag.CompanyRFC + " ; " + ViewBag.FullUserName + " ; " + CurrentUserId + " ; " + DateTime.Now
                + "; Busqueda ; Catalogo Motivo de Rechazo;";
                Utilities.SaveLogger(Log, CurrentPathFiles + "/" + CurrentCompanyId + "/Bitacora/");


            }
            catch { }

            ViewBag.ActionView = "/Catalog/Reason/Index";
            return View(result);
        }


        public ActionResult Create()
        {
            ViewBag.Title = Resource.Catalog + ": " + Resource.Add + " " + Resource.CausesRejection;
            ViewBag.Action = "Create";
            ViewBag.Return = null;
            ViewBag.ActionView = "/Catalog/Reason/Index";
            ViewBag.Group = GetGroups;
            return View("Create", new ReasonVM());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(ReasonVM vm)
        {
            try
            {
                if (vm.Group != null && vm.Group != 0)
                {
                    if (_ReasonRepository.CodeExists(vm.Code, null, CurrentCompanyId, vm.Group.Value))
                    ModelState.AddModelError("Code", Resource.CodeExists);
            }
                if (ModelState.IsValid)
                {
                    Reason newIncoterm = new Reason();
                    newIncoterm.UpdateReason(vm, CurrentUserId, CurrentCompanyId,true);
                    _ReasonRepository.Add(newIncoterm);

                    _unitOfWork.Commit();
                    return RedirectToAction("Index");
                }
            }
            catch
            {
                ModelState.AddModelError("", Resource.AnUnexpectedError);
            }
            ViewBag.Title = Resource.Catalog + ": " + Resource.Add + " " + Resource.CausesRejection;
            ViewBag.Action = "Create";
            ViewBag.Return = null;
            ViewBag.ActionView = "/Catalog/Reason/Index";
            ViewBag.Group = GetGroups;
            return View("Create", vm);
        }

        public ActionResult Edit(int Id)
        {
            var _Incoterm = _ReasonRepository.GetSingle(a => a.Id == Id && a.Cat_CompanyId_FK == CurrentCompanyId);
            if (_Incoterm == null)
                return RedirectToAction("Index");

            ReasonVM vm = new ReasonVM(_Incoterm);
            ViewBag.Title = Resource.Edit + " " + Resource.CauseRejection + ": " + vm.Name;
            ViewBag.Action = "Edit";
            ViewBag.ActionView = "/Catalog/Reason/Index";
            ViewBag.Group = GetGroups;
            return View("Create", vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(ReasonVM vm)
        {
            try
            {
                var Data = _ReasonRepository.GetAll().FirstOrDefault(a => a.Id == vm.Id && a.Cat_CompanyId_FK == CurrentCompanyId);

                if (Data == null)
                    return RedirectToAction("Index");
                if (vm.Group != null && vm.Group != 0)
                {
                    if (_ReasonRepository.CodeExists(vm.Code, vm.Id, CurrentCompanyId, vm.Group.Value))
                        ModelState.AddModelError("Code", Resource.CodeExists);
                }

                if (ModelState.IsValid)
                {
                    Data.UpdateReason(vm, CurrentUserId, CurrentCompanyId,false);
                    _ReasonRepository.Edit(Data);
                    _unitOfWork.Commit();
                    return RedirectToAction("Index");
                }
            }
            catch
            {
                ModelState.AddModelError("", Resource.AnUnexpectedError);
            }

            ViewBag.Title = Resource.Edit + " " + Resource.CauseRejection + ": " + vm.Name;
            ViewBag.Action = "Edit";
            ViewBag.ActionView = "/Catalog/Reason/Index";
            ViewBag.Group = GetGroups;
            return View("Create", vm);
        }

        #endregion

        #region Private

        private IEnumerable<SelectListItem> GetGroups
        {
            get
            {
                yield return new SelectListItem { Text = Resource.MachinePlanning, Value = "1" };
                yield return new SelectListItem { Text = Resource.MassTransfer, Value = "2" };
                yield return new SelectListItem { Text = Resource.RequestForQuotation + " | " + Resource.Samples, Value = "3" };
            }
        }
        #endregion

    }
}