using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Services.Credit.ViewModels.KnoxGuard
{

    public class KgBaseResultApiVM
    {
        public KgBaseResultApiVM() { }
        public KgBaseResultApiVM(DateTime requestDate,DateTime responseDate)
        {
            this.RequestDate = requestDate;
            this.ResponseDate = responseDate;
        }
        public string RequestJsonApi { get; set; }
        public DateTime RequestDate { get; set; }
        public string ResponseJsonApi { get; set; }
        public DateTime ResponseDate { get; set; }
        public HttpStatusCode ResponseStatusCode { get; set; }
        public bool Successful { get; set; }
        public string Message { get; set; }
        public HttpResponseMessage httpResponseMessage { get; set; }
    }

    #region API
    public class KgBaseResponseApiVM
    {
        public string result { get; set; }
        public string objectId { get; set; }
        public string requestedId { get; set; }
        public string transactionId { get; set; }
        public int code { get; set; }
        public string message { get; set; }
    }
    #endregion

}
