using ITNS.ERP.Data.Infrastructure;
using ITNS.ERP.Web.Api.Identity;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;

namespace ITNS.ERP.Web.Api.Controllers
{
    [Authorize]
    public class BaseAPIController : ApiController
    {
        protected readonly IUnitOfWork _unitOfWork;

        public BaseAPIController(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }


        public int CurrentUserId
        {
            get
            {
                if (User != null)
                    return int.Parse(User.Identity.GetUserId());
                return -1;
            }
        }

        public string CurrentUserFullName
        {
            get
            {
                if (User != null)
                    return this.User.Identity.GetFullName();
                return string.Empty;
            }
        }
        public int CurrentUserWarehouseId
        {
            get
            {
                if (User != null)
                    return int.Parse(User.Identity.GetUserWareHouseId());
                return -1;
            }
        }
        public int CurrentCompanyId
        {
            get
            {
                if (User != null)
                    return int.Parse(User.Identity.GetCompanyId());
                return -1;
            }
        }

        //public string CurrentPathFiles
        //{
        //    get
        //    {
        //        if (User != null)
        //            return User.Identity.GetPathFiles();
        //        return "";
        //    }
        //}

      

       
    }
}