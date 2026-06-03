using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Services.POSServices.Dtos.ClubPago
{
  public  class LoginDTO
    {
      
            public string Message { get; set; }
            public string Token { get; set; }
            public DateTime? Expiration { get; set; }
        


    }
}
