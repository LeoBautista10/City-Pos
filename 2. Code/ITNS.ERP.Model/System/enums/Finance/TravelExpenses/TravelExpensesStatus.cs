using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Model.System.enums.Finance
{

    public enum TravelExpensesStatus
    {
        Created=1,
        Requested=2,
        AdminTechnicians_Authorized=3,
        AdminTechnicians_Reject = 4,
        Administration_Authorized = 5,
        Administration_Reject = 6,
        Reservations_Authorized = 7,
        TravelAllowance_Authorized = 8,
        WorkingTravelExpenses=9,
        SentTravelExpenses=10,
        TravelExpensesAuthorized=11,
        TravelExpensesReject=12,
        


    }

    
}
