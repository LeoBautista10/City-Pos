using ITNS.ERP.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Services.Production.Dtos
{
    public class MachineVM
    {
        public int Order { get; set; }
        public string Code_Process { get; set; }
        public string Code_Machine { get; set; }
        public string Name_Machine { get; set; }
        public decimal Hours { get; set; }

        public MachineVM(PlanningMachine pm)
        {
            var ProductionDataMachine = pm.PlanningHead.SaleItem.Article.ProductionData.FirstOrDefault().ProductionDataMachine.FirstOrDefault(a => a.Cat_MachineId_FK == pm.Cat_MachineId_FK);
            if (ProductionDataMachine == null)
            {
                ProductionDataMachine = pm.PlanningHead.SaleItem.Article.ProductionData.FirstOrDefault().ProductionDataMachine.FirstOrDefault(a => a.Cat_OptionalMachineId_FK == pm.Cat_MachineId_FK);
                this.Order = ProductionDataMachine.Order;
            }
            else
                this.Order = ProductionDataMachine.Order;

            this.Code_Process = pm.Machine.Process.Code;
            this.Code_Machine = pm.Machine.Code;
            this.Name_Machine = pm.Machine.Name;
            this.Hours = Math.Round(pm.Hours, 6, MidpointRounding.AwayFromZero);
        }

        public MachineVM() { }
    }
}
