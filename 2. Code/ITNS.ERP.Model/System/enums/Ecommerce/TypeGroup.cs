using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Model.System.enums.Ecommerce
{
    public enum TypeGroup
    {
        [Display(Name = "Grupo 1")]
        Group = 1,

        [Display(Name = "Grupo 2")]
        Group2 = 2,

        [Display(Name = "Grupo 3")]
        Group3 = 3
    }
}
