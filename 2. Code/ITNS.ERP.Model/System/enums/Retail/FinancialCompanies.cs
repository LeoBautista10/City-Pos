using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;

namespace ITNS.ERP.Model.System.enums.Retail
{
    public enum FinancialCompanies
    {
        [Display(Name="PayJoy")]
        PayJoy = 1,
        [Display(Name = "Credito Total")]
        CreditoTotal = 2,
        [Display(Name = "Amigo Paguito")]
        AmigoPaguito = 3,
        [Display(Name = "Less Pago")]
        LessPago = 5,
        [Display(Name = "Otros")]
        Otros =4
            
    }

    
}
