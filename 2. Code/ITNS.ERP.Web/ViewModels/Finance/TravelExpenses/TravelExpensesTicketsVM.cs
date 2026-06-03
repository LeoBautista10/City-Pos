using ITNS.ERP.Model.System.enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.ViewModels.Finance.TravelExpenses
{
    public class TravelExpensesTicketsVM
    {
        public int? FolioId { get; set; }
        public int? PerDiemFormatId { get; set; }
        public TravelExpensesTicketsVM() { }
        public TravelExpensesTicketsVM(Model.TravelExpensesTickets pft)
        {
            this.FolioId = pft.FolioId_FK;
            this.PerDiemFormatId = pft.TravelExpensesId_FK;
        }

    }
}