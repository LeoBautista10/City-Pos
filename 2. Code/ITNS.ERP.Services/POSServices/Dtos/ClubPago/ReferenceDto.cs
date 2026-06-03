using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Services.POSServices.Dtos.ClubPago
{
  public  class ReferenceDto
    {
        public string Reference { get; set; }
        public string BarCode { get; set; }
        public string PayFormat { get; set; }
        public string Message { get; set; }
        public string Error { get; set; }
        public int? Folio { get; set; }
        public DateTime Date { get; set; }
        public string Clabe { get; set; }
        public string PaymentTD { get; set; }

        public ReferenceDto() { }
    }
}
