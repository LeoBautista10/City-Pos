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
using System.Web.Mvc;

namespace ITNS.ERP.Web.Areas.Catalog.Controllers.Credit
{
    public class InversionistaCreditController : BaseController
    {
        #region Properties
        private readonly IEntityBaseRepository<Cre_Inversionista> _Cre_InversionistaRepository;
        #endregion
        #region Constructor
        public InversionistaCreditController(
            IEntityBaseRepository<Cre_Inversionista> Cre_InversionistaRepository
            , IUnitOfWork _unitOfWork
            )
            : base(_unitOfWork)
        {
            _Cre_InversionistaRepository = Cre_InversionistaRepository;
        }
        #endregion


        #region Actions


        public ActionResult Index()
        {
            ViewBag.ActionView = "/Catalog/InversionistaCredit/Index";
            ViewBag.ActionMenuOperation = "Detail";
            ICollection<GenericCatalogVM> lst_ExpeneType = new List<GenericCatalogVM>();

            _Cre_InversionistaRepository.FindBy(a => a.Cat_CompanyId_FK == CurrentCompanyId)
                                  .ToList()
                                  .ForEach(_Cre_InversionistaRepository => lst_ExpeneType.Add(new GenericCatalogVM(_Cre_InversionistaRepository)));

            ViewBag.Title = string.Format("{0}: {1}", Resource.Catalog, Resource.Investor);


            return View("Index", lst_ExpeneType);
        }

        public ActionResult Create()
        {
            ViewBag.Title = string.Format("{0}: {1}", Resource.New, Resource.Investor);
            ViewBag.Action = "Create";
            ViewBag.ActionView = "/Catalog/InversionistaCredit/Index";
            ViewBag.ActionMenuOperation = "Write";
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(GenericCatalogVM vm)
        {
            try
            {
                if (ModelState.IsValid)
                    if (_Cre_InversionistaRepository.CodeExists(vm.Code, null, CurrentCompanyId))
                        ModelState.AddModelError("Code", Resource.CodeExists);

                if (ModelState.IsValid)
                {
                    Cre_Inversionista NewCre_Inversionista = new Cre_Inversionista();
                    NewCre_Inversionista.UpdateCre_Inversionista(vm, CurrentUserId, CurrentCompanyId, true);
                    _Cre_InversionistaRepository.Add(NewCre_Inversionista);
                    _unitOfWork.Commit();
                    return RedirectToAction("Index");
                }
            }
            catch
            {

                ModelState.AddModelError("", Resource.AnUnexpectedError);
            }
            ViewBag.Title = string.Format("{0}: {1}", Resource.New, Resource.Investor);
            ViewBag.ActionView = "/Catalog/InversionistaCredit/Index";
            ViewBag.ActionMenuOperation = "Write";
            ViewBag.Action = "Create";
            return View(vm);
        }

        public ActionResult Edit(int Id)
        {
            GenericCatalogVM vm = new GenericCatalogVM();
            try
            {
                var DataCre_Inversionista = _Cre_InversionistaRepository.GetSingle(a => a.Id == Id && a.Cat_CompanyId_FK == CurrentCompanyId);

                if (DataCre_Inversionista == null)
                    return RedirectToAction("Index");
                vm = new GenericCatalogVM(DataCre_Inversionista);
            }
            catch
            {
            }
            ViewBag.Title = string.Format("{0}: {1}", Resource.Edit, Resource.Investor);
            ViewBag.ActionView = "/Catalog/InversionistaCredit/Index";
            ViewBag.ActionMenuOperation = "Write";
            ViewBag.Action = "Edit";

            return View("Create", vm);
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(GenericCatalogVM vm)
        {
            try
            {
                var DataCre_Inversionista = _Cre_InversionistaRepository.GetSingle(a => a.Id == vm.Id && a.Cat_CompanyId_FK == CurrentCompanyId);
                if (DataCre_Inversionista == null)
                    ModelState.AddModelError("", Resource.NoDataFound);

                if (ModelState.IsValid)
                    if (_Cre_InversionistaRepository.CodeExists(vm.Code, vm.Id, CurrentCompanyId))
                        ModelState.AddModelError("Code", Resource.CodeExists);

                if (ModelState.IsValid)
                {
                    DataCre_Inversionista.UpdateCre_Inversionista(vm, CurrentUserId, CurrentCompanyId, false);
                    _Cre_InversionistaRepository.Edit(DataCre_Inversionista);
                    _unitOfWork.Commit();
                    return RedirectToAction("Index");
                }
            }
            catch (Exception)
            {
                ModelState.AddModelError("", Resource.AnUnexpectedError);
            }
            ViewBag.Title = string.Format("{0}: {1}", Resource.Edit, Resource.Investor);
            ViewBag.ActionView = "/Catalog/InversionistaCredit/Index";
            ViewBag.ActionMenuOperation = "Write";
            ViewBag.Action = "Edit";

            return View("Create", vm);
        }

        #endregion

    }
}