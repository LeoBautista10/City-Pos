using ITNS.ERP.Data.Infrastructure;
using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Localization;
using ITNS.ERP.Model;
using ITNS.ERP.Services.ReportsServices;
using ITNS.ERP.Web.Api.Helpers;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;

namespace ITNS.ERP.Web.Api.Controllers.Catalogs
{
    
    [Authorize]
    public class CustomerController : BaseAPIController
    {
        #region Propierties
        private readonly IEntityBaseRepository<Customer> _CustomerRepository;
        private readonly IReportService _ReportService;
        #endregion
        #region Constructor
        public CustomerController(
            IEntityBaseRepository<Customer> CustomerRepository, 
            IReportService ReportService,
            IUnitOfWork unitOfWork) : base(unitOfWork)
        {
            _CustomerRepository = CustomerRepository;
            _ReportService = ReportService;
        }

        #endregion

    
        [HttpGet]
        public HttpResponseMessage GetCustomers()
        {

            try
            {
                //var CustomerData = _CustomerRepository.FindBy(a => a.Active)
                //    .Include(a=>a.CustomerBillTo)
                //    .Include(a=>a.Currency)
                //    .Include(a=>a.User)
                //           .AsNoTracking()
                //           .ToList();

                //var CustomerDataList = CustomerData.Select(a => new { 
                //                                                        a.Code, 
                //                                                        a.RFC, 
                //    a.Name, 
                //    a.CustomerBillTo?.LegalName, 
                //    Currency = a.Currency?.Code, 
                //    Seller=    a.User?.FullName

                //});

                 var CustomerSData = _ReportService.GetCustomers(CurrentCompanyId);

                return Request.CreateResponse(HttpStatusCode.OK, CustomerSData);
            }
            catch(Exception e)
            {

                return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, Resource.AnUnexpectedError);
            }

        }
    }
}
