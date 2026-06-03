using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Model.System.enums
{
   public enum Languages
    {
        [Display(Name = "es-mx")]
        esp_mx =1,
        [Display(Name = "en-us")]
        en_us =2
    }
}
