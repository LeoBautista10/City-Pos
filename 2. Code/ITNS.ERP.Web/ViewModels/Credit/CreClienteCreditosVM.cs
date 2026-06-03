using ITNS.ERP.Model;
using ITNS.ERP.Web.Validations.Credit;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;
namespace ITNS.ERP.Web.ViewModels.Credit
{
    public class CreClienteCreditosVM
    {
        public string CURP { get; set; }
        public string Error { get; set; }
        public CreClienteVM  Cliente {get; set;}
        public List<CreCreditoVM> Creditos { get; set; }

        public CreClienteCreditosVM() {
            Creditos = new List<CreCreditoVM>();
        }

    }
}
