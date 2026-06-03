using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Http.ModelBinding;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace ITNS.ERP.Web.Api.ViewModels
{
    public class ServiceError
    {

        public string Target { get; set; }
        public string Message { get; set; }
        public ServiceError[] Errors { get; set; }

       
        public ServiceError() { }
    }
}