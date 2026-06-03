using ITNS.ERP.Controllers;
using ITNS.ERP.Data.Infrastructure;
using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Localization;
using ITNS.ERP.Model;
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;
using ITNS.ERP.Data.Extensions;
using ITNS.ERP.Web.Helpers.MappingEntitiesToVM;
using ITNS.ERP.Web.Helpers;
using ITNS.ERP.Data.Extensions.Catalog;
using ITNS.ERP.Model.Catalog;
using ITNS.ERP.Web.ViewModels.Catalog;

namespace ITNS.ERP.Web.Areas.Catalog.Controllers
{
    public class TypeRequestController : BaseController
    {
        #region Properties
        private readonly IEntityBaseRepository<TypeRequest> _TypeRequestRepository;
        protected readonly IComboBox _IComboBox;
        #endregion

        #region Constructor
        public TypeRequestController(IEntityBaseRepository<TypeRequest> TypeRequestRepository,
            IComboBox IComboBox,
            IUnitOfWork unitOfWork) : base (unitOfWork)
        {
            _TypeRequestRepository = TypeRequestRepository;
            _IComboBox = IComboBox;
        }
        #endregion

        #region Actions
        // GET: Catalog/TypeRequest
        public ActionResult Index()
        {
            ICollection<TypeRequestVM> TR_List = new List<TypeRequestVM>();

            try
            {
                var Data = _TypeRequestRepository.GetAll();

                foreach (var item in Data)
                {
                    TR_List.Add(new TypeRequestVM(item));
                }
            }
            catch { }
            ViewBag.ActionMenuUrl = "Catalog/TypeRequest/Index";
            ViewBag.ActionMenuOperation = "Detail";

            return View(TR_List);
        }

        public ActionResult Create()
        {
            ViewBag.Title = string.Format("{0} {1}: {2}", Resource.Catalog, Resource.Add, Resource.TypeRequest);
            ViewBag.Action = "Create";
            ViewBag.ActionMenuUrl = "Catalog/TypeRequest/Index";
            return View("Create");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(TypeRequestVM vm)
        {
            ViewBag.Title = string.Format("{0} {1}: {2}", Resource.Catalog, Resource.Add, Resource.TypeRequest);

            try
            {
                if (_TypeRequestRepository.CodeExists(vm.Code, null))
                    ModelState.AddModelError("Code", Resource.CodeExists);

                if (ModelState.IsValid)
                {
                    TypeRequest newType = new TypeRequest();
                    newType.UpdateTypeRequest(vm, CurrentUserId, true);
                    _TypeRequestRepository.Add(newType);

                    _unitOfWork.Commit();
                    return RedirectToAction("Index");
                }
            }
            catch { ModelState.AddModelError("", Resource.AnUnexpectedError); }
            ViewBag.Action = "Create";
            ViewBag.ActionMenuUrl = "Catalog/TypeRequest/Index";

            return View();
        }

        public ActionResult Edit(int Id)
        {
            var TypeRequest = _TypeRequestRepository.GetSingle(a => a.Id == Id);
            if (TypeRequest == null)
                return RedirectToAction("Index");

            TypeRequestVM vm = new TypeRequestVM(TypeRequest);
            ViewBag.Title = Resource.Edit + " " + Resource.TypeRequest + ": " + vm.Name;
            ViewBag.Action = "Edit";
            ViewBag.ActionView = "/Catalog/TypeRequest/Index";

            return View("Create", vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(TypeRequestVM vm)
        {
            try
            {
                var EditTypeReq = _TypeRequestRepository.GetAll().FirstOrDefault(a => a.Id == vm.Id);

                if (EditTypeReq == null)
                    return RedirectToAction("Index");

                if (_TypeRequestRepository.CodeExists(vm.Code, vm.Id))
                    ModelState.AddModelError("Code", Resource.CodeExists);

                if (ModelState.IsValid)
                {
                    EditTypeReq.UpdateTypeRequest(vm, CurrentUserId, false);
                    _TypeRequestRepository.Edit(EditTypeReq);
                    _unitOfWork.Commit();
                    return RedirectToAction("Index");
                }
            }
            catch { ModelState.AddModelError("", Resource.AnUnexpectedError); }
            ViewBag.Title = Resource.Edit + " " + Resource.TypeRequest + ": " + vm.Name;
            ViewBag.Action = "Edit";
            ViewBag.ActionView = "/Catalog/TypeRequest/Index";

            return View("Create", vm);
        }
        #endregion

    }
}