using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Services.Stamped
{
   public  class ResponseStamped
    {
        public  string Msj { get; set; }
        public bool Error { get; set; }

        public ResponseStamped(string Msj, bool Error) {
            this.Msj = Msj;
            this.Error = Error;
        }
        public ResponseStamped() { }
        
    }
}
