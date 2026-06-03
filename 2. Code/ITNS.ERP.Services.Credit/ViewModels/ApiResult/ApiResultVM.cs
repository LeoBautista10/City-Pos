using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Services.Credit.ViewModels.ApiResult
{
    public class ApiResultVM
    {
        public string Content { get; set; }
        public bool Estatus { get; set; }
    }
    public class HeyApiResultVM
    {
        public string Content { get; set; }
        public HttpStatusCode Estatus { get; set; }
        public string Location { get; set; }
    }
}
