using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.Helpers.Credit
{
    public class JsonResultVM
    {

        public bool Estatus { get; set; }
        public object Data { get; set; }
        public string Error { get; set; }
    }
}