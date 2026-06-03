using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.Api.ViewModels
{
    public class CustomerVM
    {
        public int? CustomerId { get; set; }
        public string RFC { get; set; }
        public string NameCustomer { get; set; }
        public int? UsoCFDI { get; set; }
        public int? TaxRegime { get; set; }
        public string PostalCode { get; set; }
        public string Email { get; set; }
    }
}