using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.Api.ViewModels
{
    public class ValidateTicketRequestVM
    {
        public string Folio { get; set; }
        public decimal Total { get; set; }
    }
}