using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Services.POSServices.Dtos.ClubPago
{
    public class GenerateReferenceVM
    {
  
        public string Description { get; set; }
        public int Amount { get; set; }
        public string Account { get; set; }
        public string CustomerEmail { get; set; }
        public string CustomerName { get; set; }
        public DateTime ExpirationDate { get; set; }

        public GenerateReferenceVM() { }
    }
}
