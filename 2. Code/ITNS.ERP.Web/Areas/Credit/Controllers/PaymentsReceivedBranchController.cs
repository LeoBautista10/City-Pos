using ITNS.ERP.Controllers;
using ITNS.ERP.Data.Infrastructure;
using ITNS.ERP.Services.Credit.Services;
using ITNS.ERP.Services.Credit.ViewModels.ReportsCredits;
using ITNS.ERP.Web.Helpers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace ITNS.ERP.Web.Areas.Credit.Controllers
{
    public class PaymentsReceivedBranchController : BaseController
    {


        #region propiedades

        private readonly IComboBox _ComboBoxExtensions;
        private readonly IReportsCreditsService _ReportsCreditsService;

        #endregion



        #region constructores
        public PaymentsReceivedBranchController(
              IReportsCreditsService ReportsCreditsService
            , IComboBox ComboBoxExtensions, IUnitOfWork _unitOfWork) : base(_unitOfWork)
        {
            _ReportsCreditsService = ReportsCreditsService;
            _ComboBoxExtensions = ComboBoxExtensions;
        }
        #endregion


        // GET: Credit/PaymentsReceivedBranch
        public ActionResult Index()
        {

            ICollection<RPaymentReceivedVM> lista = new List<RPaymentReceivedVM>();

            var dato = _ReportsCreditsService.ReportPaymentReceived(8, DateTime.Parse("2024-07-25 13:39:29.680"));

            foreach (var item in dato)
                lista.Add(new RPaymentReceivedVM(item));


            return View();
        }

        [HttpPost]
        public ActionResult Index(DateTime DateStart)
        {

            ICollection<RPaymentReceivedVM> lista = new List<RPaymentReceivedVM>();

            try
            {
                var dato = _ReportsCreditsService.ReportPaymentReceived(CurrentUserWarehouseId, DateStart);

                foreach (var item in dato)
                    lista.Add(new RPaymentReceivedVM(item));
            }
            catch (Exception)
            {
            }

           


            return View(lista);
        }

    }
}