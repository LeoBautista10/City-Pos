using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.ViewModels.Credit
{
    public class CreTemplateCreditoArticuloVM
    {
        public int Id { get; set; }
        public int CreTemplateCreditoId_FK { get; set; }
        public int CreArticuloId_FK { get; set; }
    }
}