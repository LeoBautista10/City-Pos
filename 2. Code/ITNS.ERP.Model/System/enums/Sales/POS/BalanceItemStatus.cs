using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Model.System.enums.Sales.POS
{
    public enum  BalanceItemStatus
    {
        ErrorLot = -1,
        Created = 1,
        Reconciled = 2,
        PriceDifference = 3,
        WithoutTicket = 4,
        ToAdjust = 5,
        NoFound = 6,
        InOtherWarehouse = 7,
        DeviceWithOutInvoice = 8,
        BranchWithoutCredentials = 9,
        Invoiced = 10,
        InTransit = 11,//cuando se hace tma Y SE ESTA EN RESERVADO
    }
}
