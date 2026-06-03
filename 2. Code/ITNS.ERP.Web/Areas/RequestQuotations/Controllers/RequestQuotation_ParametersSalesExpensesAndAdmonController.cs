using ITNS.ERP.Controllers;
using ITNS.ERP.Data.Extensions;
using ITNS.ERP.Data.Infrastructure;
using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Localization;
using ITNS.ERP.Model;
using ITNS.ERP.Services;
using ITNS.ERP.Web.Helpers.MappingEntitiesToVM;
using ITNS.ERP.Web.ViewModels.Admin;
using ITNS.ERP.Web.ViewModels.RequestQuotations;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;
using Utilities = ITNS.ERP.Web.Helpers.Utilities;
namespace ITNS.ERP.Web.Areas.RequestQuotations.Controllers
{
    public class RequestQuotation_ParametersSalesExpensesAndAdmonController : BaseController
    {

        #region Properties
        private readonly IEntityBaseRepository<RequestQuotationParametersSalesExpensesAndAdmon> _RequestQuotationParametersSalesExpensesAndAdmonRepository;
        #endregion

        #region Constructor
        public RequestQuotation_ParametersSalesExpensesAndAdmonController(
            IEntityBaseRepository<RequestQuotationParametersSalesExpensesAndAdmon> RequestQuotationParametersSalesExpensesAndAdmonRepository
            , IUnitOfWork _unitOfWork
            )
            : base(_unitOfWork)
        {
            _RequestQuotationParametersSalesExpensesAndAdmonRepository = RequestQuotationParametersSalesExpensesAndAdmonRepository;
        }
        #endregion

        // GET: RequestQuotations/RequestQuotation_ParametersSalesExpensesAndAdmon

        #region Actions

        public ActionResult Index()
        {
            ViewBag.ActionMenuUrl = "/RequestQuotations/RequestQuotation_ParametersSalesExpensesAndAdmon/Index";
            ViewBag.ActionMenuOperation = "Detail";

            ICollection<RequestQuotationParametersSalesExpensesAndAdmonVM> result = new List<RequestQuotationParametersSalesExpensesAndAdmonVM>();

            try
            {
                foreach (var item in _RequestQuotationParametersSalesExpensesAndAdmonRepository.GetAll())
                    result.Add(new RequestQuotationParametersSalesExpensesAndAdmonVM(item));

                string Log = ViewBag.CompanyRFC + " ; " + ViewBag.FullUserName + " ; " + CurrentUserId + " ; " + DateTime.Now
             + "; Busqueda ; Catalogo Parameter Financieros Solicitud Cotizador;";
                Utilities.SaveLogger(Log, CurrentPathFiles + "/" + CurrentCompanyId + "/Bitacora/");
            }
            catch { }

            return View(result);
        }


        public ActionResult Edit(int Id)
        {
            ViewBag.ActionMenuUrl = "/RequestQuotations/RequestQuotation_ParametersSalesExpensesAndAdmon/Index";
            ViewBag.ActionMenuOperation = "Edit";

            RequestQuotationParametersSalesExpensesAndAdmonVM vm = new RequestQuotationParametersSalesExpensesAndAdmonVM();
            try
            {
                var Parameter = _RequestQuotationParametersSalesExpensesAndAdmonRepository.GetSingle(a => a.Id == Id);
                if (Parameter == null)
                    return RedirectToAction("Index");

                vm = new RequestQuotationParametersSalesExpensesAndAdmonVM(Parameter);
            }
            catch { }

            ViewBag.Title = Resource.Edit + " " + Resource.Parameter ;
            ViewBag.Action = "Edit";

            return View("Parameter", vm);
        }


        [HttpPost]
        public ActionResult Edit(RequestQuotationParametersSalesExpensesAndAdmonVM vm)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    var EditParameter = _RequestQuotationParametersSalesExpensesAndAdmonRepository.GetAll().FirstOrDefault(a => a.Id == vm.Id);
                    if (EditParameter == null)
                        return RedirectToAction("Index");

                    EditParameter.SellingExpense = vm.SellingExpense;
                    EditParameter.OtherExpenses = vm.OtherExpenses;
                    EditParameter.DesiredProfit = vm.DesiredProfit;
                    EditParameter.AdmonExpenses = vm.AdmonExpenses;
                    EditParameter.FinancialExpenses = vm.FinancialExpenses;
                    EditParameter.FinancingRate = vm.FinancingRate;
                    EditParameter.Modified_User = CurrentUserId;
                    EditParameter.Modified_Date = DateTime.Now;

                    _RequestQuotationParametersSalesExpensesAndAdmonRepository.Edit(EditParameter);


                    _unitOfWork.Commit();

                    return RedirectToAction("Index");
                }
            }
            catch { ModelState.AddModelError("", Resource.AnUnexpectedError); }

            ViewBag.ActionMenuUrl = "/Admin/Parameter/Index";
            ViewBag.ActionMenuOperation = "Edit";

            ViewBag.Title = Resource.Edit + " " + Resource.Parameter;
            ViewBag.Action = "Edit";

            return View("Parameter", vm);
        }


        #endregion
    }
}