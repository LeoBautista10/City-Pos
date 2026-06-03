using ITNS.ERP.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.ViewModels.Production.Machines
{
    public class MachinesListVM
    {
        public int ID { get; set; }
        public string Code { get; set; }
        public string Name { get; set; }
        public string NameCompany { get; set; }
        public int hours { get; set; }

        public MachinesListVM()
        { }

        public MachinesListVM(Machine m)
        {
            this.ID = m.Id;
            this.Code = m.Code;
            this.Name = m.Name;
            this.NameCompany = m.Location.Name;
            this.hours = m.HourDefault;
        }
    }
}
