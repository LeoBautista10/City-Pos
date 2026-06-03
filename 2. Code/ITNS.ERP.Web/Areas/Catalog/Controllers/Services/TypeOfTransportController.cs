using ITNS.ERP.Controllers;
using ITNS.ERP.Data.Extensions.Catalog;
using ITNS.ERP.Data.Extensions.Catalog.PettyCash;
using ITNS.ERP.Data.Infrastructure;
using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Localization;
using ITNS.ERP.Model;
using ITNS.ERP.Web.Helpers.MappingEntitiesToVM;
using ITNS.ERP.Web.ViewModels.Catalog;
using ITNS.ERP.Web.ViewModels.Catalog.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace ITNS.ERP.Web.Areas.Catalog
{
    public class TypeOfTransportController : BaseController
    {
        #region Properties
        private readonly IEntityBaseRepository<TypeOfTransport> _TypeOfTransportRepository;
        #endregion
        #region Constructor
        public TypeOfTransportController(
            IEntityBaseRepository<TypeOfTransport> TypeOfTransportRepository,
             IUnitOfWork unitOfWork) : base(unitOfWork)
        {
            _TypeOfTransportRepository = TypeOfTransportRepository;
        }
        #endregion
        // GET: Catalog/TypeOfTransport
        public ActionResult Index()
        {
            ICollection<TypeOfTransportVM> lst_ExpeneType = new List<TypeOfTransportVM>();

            _TypeOfTransportRepository.FindBy(a => a.Cat_CompanyId_FK == CurrentCompanyId)
                                  .ToList()
                                  .ForEach(_typeOfTransport => lst_ExpeneType.Add(new TypeOfTransportVM(_typeOfTransport)));

            ViewBag.Title = string.Format("{0}: {1}", Resource.Catalog, Resource.TypeOfTransport);


            return View( lst_ExpeneType);
        }

        public ActionResult Create()
        {
            ViewBag.Title = string.Format("{0}: {1}", Resource.New, Resource.TypeOfTransport);
            ViewBag.Action = "Create";
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(TypeOfTransportVM vm)
        {
            try
            {
                if (ModelState.IsValid)
                    if (_TypeOfTransportRepository.CodeExists(vm.Code, null, CurrentCompanyId))
                        ModelState.AddModelError("Code", Resource.CodeExists);

                if (ModelState.IsValid)
                {
                    TypeOfTransport NewTypeOfTransport = new TypeOfTransport();
                    NewTypeOfTransport.UpdateExpenseType(vm, CurrentUserId, CurrentCompanyId, true);
                    _TypeOfTransportRepository.Add(NewTypeOfTransport);
                    _unitOfWork.Commit();
                    return RedirectToAction("Index");
                }
            }
            catch
            {

                ModelState.AddModelError("", Resource.AnUnexpectedError);
            }
            ViewBag.Title = string.Format("{0}: {1}", Resource.New, Resource.TypeOfTransport);
            ViewBag.Action = "Create";
            return View(vm);
        }

        public ActionResult Edit(int Id)
        {
            TypeOfTransportVM vm = new TypeOfTransportVM();
            try
            {
                var DataTypeOfTransport = _TypeOfTransportRepository.GetSingle(a => a.Id == Id && a.Cat_CompanyId_FK == CurrentCompanyId);

                if (DataTypeOfTransport == null)
                    return RedirectToAction("Index");
                vm = new TypeOfTransportVM(DataTypeOfTransport);
            }
            catch
            {
            }
            ViewBag.Title = string.Format("{0}: {1}", Resource.Edit, Resource.TypeOfTransport);
            ViewBag.Action = "Edit";

            return View("Create", vm);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(TypeOfTransportVM vm)
        {
            try
            {
                var DataTypeOfTransport = _TypeOfTransportRepository.GetSingle(a => a.Id == vm.Id && a.Cat_CompanyId_FK == CurrentCompanyId);
                if (DataTypeOfTransport == null)
                    ModelState.AddModelError("", Resource.NoDataFound);

                if (ModelState.IsValid)
                    if (_TypeOfTransportRepository.CodeExists(vm.Code, vm.Id, CurrentCompanyId))
                        ModelState.AddModelError("Code", Resource.CodeExists);

                if (ModelState.IsValid)
                {
                    DataTypeOfTransport.UpdateExpenseType(vm, CurrentUserId, CurrentCompanyId, false);
                    _TypeOfTransportRepository.Edit(DataTypeOfTransport);
                    _unitOfWork.Commit();
                    return RedirectToAction("Index");
                }
            }
            catch (Exception)
            {
                ModelState.AddModelError("", Resource.AnUnexpectedError);
            }
            ViewBag.Title = string.Format("{0}: {1}", Resource.Edit, Resource.TypeOfTransport);
            ViewBag.Action = "Edit";

            return View("Create", vm);
        }


    }
}