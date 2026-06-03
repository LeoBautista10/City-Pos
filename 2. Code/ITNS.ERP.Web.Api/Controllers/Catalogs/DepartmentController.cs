using ITNS.ERP.Data.Infrastructure;
using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Localization;
using ITNS.ERP.Model;
using ITNS.ERP.Web.Api.Helpers;
using Microsoft.Owin.Security.OAuth;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;
namespace ITNS.ERP.Web.Api.Controllers.Catalogs
{
    [Authorize]
    public class DepartmentController : BaseAPIController
    {
        private readonly IComboBox _IComboBox;

        public DepartmentController( IComboBox IComboBox,IUnitOfWork unitOfWork) : base(unitOfWork)
        {_IComboBox = IComboBox;
        }

        // GET: Department
      public HttpResponseMessage Get()
        {
            try
            {
                var Departments = _IComboBox.GetDepartment(CurrentCompanyId, true).ToList();
                return Request.CreateResponse(HttpStatusCode.OK, Departments);
            }
            catch 
            {

                return Request.CreateResponse(HttpStatusCode.InternalServerError, Resource.AnUnexpectedError);
            }
        }
    }
}