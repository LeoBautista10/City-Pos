using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.Api.ViewModels.Production.Record
{
    public class MachineVM
    {
        public string Code_Machine { get; set; }
        public DateTime Date_Register { get; set; }
        public int Amount { get; set; }
        public int Defective { get; set; }
        public decimal Hours { get; set; }
        public string Observations { get; set; }
    }
}