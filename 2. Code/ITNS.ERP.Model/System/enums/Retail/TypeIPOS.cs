using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Model.System.enums.Retail
{
    public enum TypePOS
    {
        [Display(Name = "City Cell")]
        Cty =1,
        [Display(Name = "Celular Kits")]
        CKT =2,
    }
}
