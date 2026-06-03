using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.Api.ViewModels.Production.Record
{
    public class DailyEntryVM
    {
        
        public int Folio_Planning { get; set; }

        public List<MachineVM> Machines { get; set; }
    }
}