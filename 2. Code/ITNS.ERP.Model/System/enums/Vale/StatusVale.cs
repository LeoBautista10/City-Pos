using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Model.System.enums.Vale
{
    public enum StatusVale 
    {
        Created = 1,
        Authorized = 2,
        Rejected = 3,
        Deposit = 4,
        Canceled = 5,
        Unassigned=6
    }

    public enum ValeApplyTo
    {
        PurchaseOrder =1,
        SaleOrder=2,
        None=3
    }
}
