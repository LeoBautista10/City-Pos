using ITNS.ERP.Model;

namespace ITNS.ERP.Web.ViewModels.RequestQuotations
{
    public class RQ_ProductionProcessVM
    {
        public int Id { get; set; }
        public int ProcessId { get; set; }
        public string Process { get; set; }
        public int MachineId { get; set; }
        public string Machine { get; set; }
        public int? OptionalMachineId { get; set; }
        public string OptionalMachine { get; set; }
        public int? Hours { get; set; }
        public int Order { get; set; }

        public RQ_ProductionProcessVM(RequestQuotationProcessItem rqpi)
        {
            this.Id = rqpi.Id;
            this.ProcessId = rqpi.Machine.Cat_ProcessId_FK;
            this.Process = string.Format("{0} | {1}", rqpi.Machine.Process.Code, rqpi.Machine.Process.Name);
            this.MachineId = rqpi.Cat_MachineId_FK;
            this.Machine = string.Format("{0} | {1}", rqpi.Machine.Code, rqpi.Machine.Name);

            if (rqpi.Cat_OptionalMachineId_FK != null)
            {
                this.OptionalMachineId = rqpi.Cat_OptionalMachineId_FK.Value;
                this.OptionalMachine = string.Format("{0} | {1}", rqpi.OptionalMachine.Code, rqpi.OptionalMachine.Name);
            }
            else
                this.OptionalMachine = "N/A";

            this.Hours = rqpi.Hours;
            this.Order = rqpi.Order;
        }

        public RQ_ProductionProcessVM() { }
    }
}