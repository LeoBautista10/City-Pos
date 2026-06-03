using ITNS.ERP.Data.Infrastructure;
using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Localization;
using ITNS.ERP.Services.ReportsServices;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;

namespace ITNS.ERP.Web.Api.Controllers.ReportsSync
{
    [Authorize]
    [RoutePrefix("api/ReportSync")]
    public class ReportsSyncController : BaseAPIController
    {
        #region Propierties
        
        private readonly IReportService _ReportService;
        #endregion
        #region Constructor
        public ReportsSyncController(
            
            IReportService ReportService,
            IUnitOfWork unitOfWork) : base(unitOfWork)
        {
            
            _ReportService = ReportService;
        }

        #endregion


        [HttpGet]
        [Route("Customers")]
        public HttpResponseMessage GetCustomers()
        {

            try
            {
         

                var CustomerSData = _ReportService.GetCustomers(CurrentCompanyId);

                return Request.CreateResponse(HttpStatusCode.OK, CustomerSData);
            }
            catch (Exception e)
            {

                return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, Resource.AnUnexpectedError);
            }

        }

        [HttpGet]
        [Route("HistoricInvoices")]
        public HttpResponseMessage GetHistoricInvoices(DateTime DateStart, DateTime DateEnd)
        {

            try
            {
                var CustomerSData = _ReportService.GetHistoricInvoices(CurrentCompanyId, DateStart,  DateEnd);
                return Request.CreateResponse(HttpStatusCode.OK, CustomerSData);
            }
            catch (Exception e)
            {

                return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, Resource.AnUnexpectedError);
            }

        }

        [HttpGet]
        [Route("HistoricInvoices/CurrentYear")]
        public HttpResponseMessage GetHistoricInvoicesCurrentYear(int trimestre)
        {

            try
            {
                if (trimestre > 4)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, "trimestre invalido, maximo 4 por año");

                int startMonth = 0, endMont=0;

                switch(trimestre)
                {
                    case 1:
                        startMonth = 1;
                        endMont = 3;
                        break;
                    case 2:
                        startMonth = 4;
                        endMont = 6;
                        break;
                    case 3:
                        startMonth = 7;
                        endMont = 9;
                        break;
                    case 4:
                        startMonth = 10;
                        endMont = 12;
                        break;
                }
                int CYear= DateTime.Now.Year;
               
                int EndDays= DateTime.DaysInMonth(CYear, endMont);

                DateTime DateStart = new DateTime(CYear, startMonth, 1);
                DateTime DateEnd = new DateTime(CYear, endMont, EndDays);

                var CustomerSData = _ReportService.GetHistoricInvoices(CurrentCompanyId, DateStart, DateEnd);
                if (CustomerSData==null|| CustomerSData.Count == 0 )
                {
                    CustomerSData = new List<Services.ReportsServices.Entities.Invoices.InvoiceVM>();
                    CustomerSData.Add(new Services.ReportsServices.Entities.Invoices.InvoiceVM());
                }

                return Request.CreateResponse(HttpStatusCode.OK, CustomerSData);
            }
            catch (Exception e)
            {

                return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, Resource.AnUnexpectedError);
            }

        }

        [HttpGet]
        [Route("HistoricInvoices/LastYear")]
        public HttpResponseMessage GetHistoricInvoicesLastYear(int trimestre)
        {

            try
            {
                if (trimestre > 4)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, "trimestre invalido, maximo 4 por año");

                int startMonth = 0, endMont = 0;

                switch (trimestre)
                {
                    case 1:
                        startMonth = 1;
                        endMont = 3;
                        break;
                    case 2:
                        startMonth = 4;
                        endMont = 6;
                        break;
                    case 3:
                        startMonth = 7;
                        endMont = 9;
                        break;
                    case 4:
                        startMonth = 10;
                        endMont = 12;
                        break;
                }
                int CYear = DateTime.Now.Year-1;
            
                int EndDays = DateTime.DaysInMonth(CYear, endMont);

                DateTime DateStart = new DateTime(CYear, startMonth, 1);
                DateTime DateEnd = new DateTime(CYear, endMont, EndDays);

                var CustomerSData = _ReportService.GetHistoricInvoices(CurrentCompanyId, DateStart, DateEnd);
                if (CustomerSData == null || CustomerSData.Count == 0)
                {
                    CustomerSData = new List<Services.ReportsServices.Entities.Invoices.InvoiceVM>();
                    CustomerSData.Add(new Services.ReportsServices.Entities.Invoices.InvoiceVM());
                }

                return Request.CreateResponse(HttpStatusCode.OK, CustomerSData);
            }
            catch 
            {

                return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, Resource.AnUnexpectedError);
            }

        }



        [HttpGet]
        [Route("InvoiceiItemSpecificCost")]
        public HttpResponseMessage GetInvoiceiItemSpecificCost(DateTime DateStart, DateTime DateEnd)
        {
            try
            {
                var CustomerSData = _ReportService.GetInvoiceiItemSpecificCostLot(CurrentCompanyId,DateStart,DateEnd);
                return Request.CreateResponse(HttpStatusCode.OK, CustomerSData);
            }
            catch (Exception e)
            {
                return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, Resource.AnUnexpectedError);
            }
        }

        [HttpGet]
        [Route("InvoiceiItemSpecificCost/CurrentYear")]
        public HttpResponseMessage GetInvoiceiItemSpecificCostCurrentYear(int trimestre)
        {
            try
            {
                if (trimestre > 4)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, "trimestre invalido, maximo 4 por año");

                int startMonth = 0, endMont = 0;

                switch (trimestre)
                {
                    case 1:
                        startMonth = 1;
                        endMont = 3;
                        break;
                    case 2:
                        startMonth = 4;
                        endMont = 6;
                        break;
                    case 3:
                        startMonth = 7;
                        endMont = 9;
                        break;
                    case 4:
                        startMonth = 10;
                        endMont = 12;
                        break;
                }
                int CYear = DateTime.Now.Year;

                int EndDays = DateTime.DaysInMonth(CYear, endMont);

                DateTime DateStart = new DateTime(CYear, startMonth, 1);
                DateTime DateEnd = new DateTime(CYear, endMont, EndDays);

                var CustomerSData = _ReportService.GetInvoiceiItemSpecificCostLot(CurrentCompanyId, DateStart, DateEnd);
                if (CustomerSData == null || CustomerSData.Count == 0)
                {
                    CustomerSData = new List<Services.ReportsServices.Entities.Invoices._InvoiceReportVM>();
                    CustomerSData.Add(new Services.ReportsServices.Entities.Invoices._InvoiceReportVM());
                }


                return Request.CreateResponse(HttpStatusCode.OK, CustomerSData);
            }
            catch (Exception e)
            {
                return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, Resource.AnUnexpectedError);
            }
        }

        [HttpGet]
        [Route("InvoiceiItemSpecificCost/LastYear")]
        public HttpResponseMessage GetInvoiceiItemSpecificCostLastYear(int trimestre)
        {
            try
            {
                if (trimestre > 4)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, "trimestre invalido, maximo 4 por año");

                int startMonth = 0, endMont = 0;

                switch (trimestre)
                {
                    case 1:
                        startMonth = 1;
                        endMont = 3;
                        break;
                    case 2:
                        startMonth = 4;
                        endMont = 6;
                        break;
                    case 3:
                        startMonth = 7;
                        endMont = 9;
                        break;
                    case 4:
                        startMonth = 10;
                        endMont = 12;
                        break;
                }
                int CYear = DateTime.Now.Year-1;

                int EndDays = DateTime.DaysInMonth(CYear, endMont);

                DateTime DateStart = new DateTime(CYear, startMonth, 1);
                DateTime DateEnd = new DateTime(CYear, endMont, EndDays);

                var CustomerSData = _ReportService.GetInvoiceiItemSpecificCostLot(CurrentCompanyId, DateStart, DateEnd);
                if (CustomerSData == null || CustomerSData.Count == 0)
                {
                    CustomerSData = new List<Services.ReportsServices.Entities.Invoices._InvoiceReportVM>();
                    CustomerSData.Add(new Services.ReportsServices.Entities.Invoices._InvoiceReportVM());
                }


                return Request.CreateResponse(HttpStatusCode.OK, CustomerSData);
            }
            catch (Exception e)
            {
                return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, Resource.AnUnexpectedError);
            }
        }


        [HttpGet]
        [Route("AccountStatement")]
         public HttpResponseMessage GetAccountStatement()
        {
            try
            {
                var CustomerSData = _ReportService.GetCxC(CurrentCompanyId);
                return Request.CreateResponse(HttpStatusCode.OK, CustomerSData);
            }
            catch (Exception e)
            {
                return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, Resource.AnUnexpectedError);
            }
        }


        [HttpGet]
        [Route("Logistic")]
        public HttpResponseMessage GetLogistic()
        {
            try
            {
                DateTime DateStart = new DateTime(2020, 08, 01);
                DateTime DateEnd = DateTime.Now.AddMonths(2);

                var CustomerSData = _ReportService.GetLogist(CurrentCompanyId,DateStart,DateEnd);
                return Request.CreateResponse(HttpStatusCode.OK, CustomerSData);
            }
            catch (Exception e)
            {
                return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, Resource.AnUnexpectedError);
            }
        }

    }
}
