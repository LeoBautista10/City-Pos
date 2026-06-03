using ITNS.ERP.Data.Infrastructure;
using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Model;
using ITNS.ERP.Services.Credit.Services;
using ITNS.ERP.Services.Credit.ViewModels.ReportsCredits;
using ITNS.ERP.Web.Api.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using static ITNS.ERP.Services.Credit.Services.ReportsCreditsService;

namespace ITNS.ERP.Web.Api.Controllers.Creditos
{
    [RoutePrefix("api/Creditos/ReportCredits")]

    public class ReportCRController : BaseAPIController
    {
        #region Properties

        private readonly IReportsCreditsService _ReportsCreditsService;
        #endregion

        public ReportCRController(IReportsCreditsService ReportsCreditsService
            , IUnitOfWork unitOfWork) : base(unitOfWork)
        {
            _ReportsCreditsService = ReportsCreditsService;
        }

        [HttpPost]
        [Route("PaymentReceived")]
        public HttpResponseMessage ReportPaymentReceived(DateTime Fecha, int PageNumber = 1)
        {
            var ReportCredit = _ReportsCreditsService.ReportPaymentReceived(CurrentUserWarehouseId, Fecha, PageNumber);
            return Request.CreateResponse(HttpStatusCode.OK, ReportCredit);

        }

        [HttpPost]
        [Route("CreditsWareHouse")]
        public HttpResponseMessage ReportCreditsWareHouse(int PageNumber = 1)
        {
            var ReportCredit = _ReportsCreditsService.ReportCreditsWareHouse(CurrentUserWarehouseId, CurrentCompanyId, PageNumber);
            return Request.CreateResponse(HttpStatusCode.OK, ReportCredit);

        }

        [HttpPost]
        [Route("CreditsWareHouseByDate")]
        public HttpResponseMessage ReportCreditsWareHouseByDate(DateTime Fecha, int PageNumber = 1)
        {
            var ReportCredit = _ReportsCreditsService.ReportCreditsWareHouse(CurrentUserWarehouseId, Fecha, CurrentCompanyId, PageNumber);
            return Request.CreateResponse(HttpStatusCode.OK, ReportCredit);

        }

        [HttpPost]
        [Route("PaymentReceivedAdminByPeriod")]
        public HttpResponseMessage ReportPaymentReceivedAdminByPeriod(DateTime FechaInicial, DateTime FechaFin, int PageNumber = 1)
        {
            var ReportCredit = _ReportsCreditsService.ReportPaymentReceivedAdminByPeriod(FechaInicial, FechaFin, PageNumber);
            return Request.CreateResponse(HttpStatusCode.OK, ReportCredit);

        }
        [HttpPost]
        [Route("AmortizationStatementByPeriod")]
        public HttpResponseMessage ReportAmortizationStatementByPeriod(DateTime FechaInicial, DateTime FechaFin, int PageNumber = 1)
        {
            var ReportCredit = _ReportsCreditsService.ReportAmortizationStatementByPeriod(FechaInicial, FechaFin, PageNumber);
            return Request.CreateResponse(HttpStatusCode.OK, ReportCredit);

        }
        [HttpGet]
        [Route("ReportCirculoCreditoClients")]
        public HttpResponseMessage ReportCirculoCreditoClients()
        {
            var ReportCredit = _ReportsCreditsService.ReportCirculoCreditoClients();
            return Request.CreateResponse(HttpStatusCode.OK, ReportCredit);

        }
        [HttpPost]
        [Route("PortafolioDetailsPaginate")]
        public HttpResponseMessage ReportPortafolioDetailsPaginate(DateTime FechaInicial,
            DateTime FechaFin,
            int CompanyId,
            int? DivisionId = null,
            int? ZoneId = null,
            int? StateId = null,
            int? CityId = null,
            int? PlazaId = null,
            int? WarehouseId = null,
            int? VendedorId = null,
            List<EstatusCredito> EstatusCredito = null,
            int PageNumber = 1)
        {
            var ReportCredit = _ReportsCreditsService.
                ReportPortafolioDetailsPaginate
                (FechaInicial, FechaFin,CurrentCompanyId, DivisionId, ZoneId, StateId, CityId, PlazaId, WarehouseId, VendedorId, EstatusCredito, PageNumber);

            return Request.CreateResponse(HttpStatusCode.OK, ReportCredit);

        }
        [HttpPost]
        [Route("Morosidad")]
        public HttpResponseMessage ReportMorosidad(TipoMorosidad? Tipo,int PageNumber = 1)
        {
            var ReportCredit = _ReportsCreditsService.ReportMorosidad(Tipo, PageNumber);
            return Request.CreateResponse(HttpStatusCode.OK, ReportCredit);

        }
    }
}