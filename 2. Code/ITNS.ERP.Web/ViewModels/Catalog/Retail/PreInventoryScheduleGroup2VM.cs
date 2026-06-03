using ITNS.ERP.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.ViewModels.Catalog.POS
{
    public class PreInventoryScheduleGroup2VM
    {
        public string Group2Name { get; set; }
        public PreInventoryScheduleGroup2VM() { }
        public PreInventoryScheduleGroup2VM(PreInventoryScheduleGroup2 PISG2)
        {
            this.Group2Name = PISG2.Group2.Name;
        }
    }
}