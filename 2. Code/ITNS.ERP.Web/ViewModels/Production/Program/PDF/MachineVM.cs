using ITNS.ERP.Model;
using System.Linq;

namespace ITNS.ERP.Web.ViewModels.Production.Program.PDF
{
    public class MachineVM
    {
        public int Order { get; set; }
        public string Process { get; set; }
        public string description { get; set; }
        public string Machine { get; set; }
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

            this.Process = string.Format("{0} | {1}"
                ,pm.Machine.Process.Code
                ,pm.Machine.Process.Name
                );

          this.description = pm.Machine.Process.Description;
            

            this.Machine = string.Format("{0} | {1}"
                ,pm.Machine.Code
                ,pm.Machine.Name
                );
            this.Hours = pm.Hours;
        }

        public MachineVM() { }
    }
}