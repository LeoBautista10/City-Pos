using ITNS.ERP.Controllers;
using ITNS.ERP.Data.Infrastructure;
using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Localization;
using ITNS.ERP.Model;
using ITNS.ERP.Web.ViewModels.Catalog;
using ITNS.ERP.Web.Helpers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using ITNS.ERP.Data.Extensions;
using ITNS.ERP.Web.Helpers.MappingEntitiesToVM;

namespace ITNS.ERP.Web.Areas.Catalog.Controllers
{
    public class PaymentTermController : BaseController
    {
        // GET: Catalog/PaymentTerm
        #region Properties
        private readonly IEntityBaseRepository<PaymentTerms> _paymentTermRepository;

        #endregion

        #region Constructor
        public PaymentTermController(
             IEntityBaseRepository<PaymentTerms> paymentTermController
            , IUnitOfWork _unitOfWork
            ) : base(_unitOfWork)
        {


            _paymentTermRepository = paymentTermController;
        }
        #endregion

        #region Action        

        public ActionResult Index()
        {
            ICollection<PaymentTermsVM> result = new List<PaymentTermsVM>();
            try
            {
                foreach (var item in _paymentTermRepository.GetAll().Where(a=>a.Cat_CompanyId_FK==CurrentCompanyId))
                {
                    result.Add(new PaymentTermsVM(item));
                }

                string Log = ViewBag.CompanyRFC + " ; " + ViewBag.FullUserName + " ; " + CurrentUserId + " ; " + DateTime.Now
                + "; Busqueda ; Catalogo Pagos ;";
                Utilities.SaveLogger(Log, CurrentPathFiles + "/" + CurrentCompanyId + "/Bitacora/");

            }
            catch { }
            ViewBag.ActionView = "/Catalog/PaymentTerm/Index";
            return View(result);

            
        }

        public ActionResult Create()
        {
            ViewBag.Title = Resource.Catalog + ": " + Resource.Add + " " + Resource.CreditDays;
            ViewBag.Action = "Create";
            ViewBag.ActionView = "/Catalog/PaymentTerm/Index";

            return View("PaymentTerm");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(PaymentTermsVM Model)
        {
            try
            {
                if (_paymentTermRepository.CodeExists(Model.Code,null,CurrentCompanyId))
                    ModelState.AddModelError("Code", Resource.CodeExists);

                if (ModelState.IsValid)
                {
                    PaymentTerms NewPaymentTerm = new PaymentTerms();
                    Model.Cat_CompanyId_FK = CurrentCompanyId;
                    NewPaymentTerm.UpdatePaymentTerm(Model, CurrentUserId, true);
                    _paymentTermRepository.Add(NewPaymentTerm);

                    _unitOfWork.Commit();

                    return RedirectToAction("Index");
                }
            }
            catch
            {
                ModelState.AddModelError("", Resource.AnUnexpectedError);
            }

            ViewBag.ActionView = "/Catalog/PaymentTerm/Index";

            ViewBag.Title = Resource.Catalog + ": " + Resource.Add + " " + Resource.CreditDays;
            ViewBag.Action = "Create";

            return View("PaymentTerm", Model);
        }

        public ActionResult Edit(int ID)
        {
            var UpdatePaymentTerm = _paymentTermRepository.GetAll().FirstOrDefault(a => a.Id == ID && a.Cat_CompanyId_FK==CurrentCompanyId);
            if (UpdatePaymentTerm == null)
                return RedirectToAction("Index");


            PaymentTermsVM Model = new PaymentTermsVM(UpdatePaymentTerm);

            ViewBag.Title = Resource.Edit + " " + Resource.CreditDays + ": " + Model.Name;
            ViewBag.Icon = "fa fa-pencil";
            ViewBag.Action = "Edit";
            ViewBag.ActionView = "/Catalog/PaymentTerm/Index";

            return View("PaymentTerm", Model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(PaymentTermsVM vm)
        {
            try
            {
                var UpdatePaymenTerm = _paymentTermRepository.GetAll().FirstOrDefault(a => a.Id == vm.Id && a.Cat_CompanyId_FK==CurrentCompanyId);
                if (UpdatePaymenTerm == null)
                    return RedirectToAction("Index");

                if (_paymentTermRepository.CodeExists(vm.Code, vm.Id,CurrentCompanyId))
                    ModelState.AddModelError("Code", Resource.CodeExists);

                if (ModelState.IsValid)
                {
                    UpdatePaymenTerm.UpdatePaymentTerm(vm, CurrentUserId, false);
                    _paymentTermRepository.Edit(UpdatePaymenTerm);
                    _unitOfWork.Commit();

                    return RedirectToAction("Index");
                }
            }
            catch
            {
                ModelState.AddModelError("", Resource.AnUnexpectedError);
            }

            ViewBag.Title = Resource.Edit + " " + Resource.CreditDays + ": " + vm.Name;
            ViewBag.Icon = "fa fa-pencil";
            ViewBag.Action = "Edit";
            ViewBag.ActionView = "/Catalog/PaymentTerm/Index";

            return View("PaymentTerm", vm);
        }

        #endregion
    }
}