using ITNS.ERP.Model;

namespace ITNS.ERP.Web.ViewModels.RequestQuotations
{
    public class RQ_ProcessItemVM
    {
        public int? ProcessId { get; set; }
        public int? MachineId { get; set; }
        public int? OptionalMachineId { get; set; }
        public string Process { get; set; }
        public string Machine { get; set; }
        public string OptionalMachine { get; set; }
        public int? Order { get; set; }

        public string Location { get; set; }
        public string LocationOptional { get; set; }

        public RQ_ProcessItemVM(RequestQuotationProcessItem rq)
        {
            this.ProcessId = rq.Machine.Cat_ProcessId_FK;
            this.Process = string.Format("{0} | {1}", rq.Machine.Process.Code, rq.Machine.Process.Name);
            this.MachineId = rq.Cat_MachineId_FK;
            this.Machine = string.Format("{0} | {1}", rq.Machine.Code, rq.Machine.Name);
            this.OptionalMachineId = rq.Cat_OptionalMachineId_FK;
            this.OptionalMachine = rq.OptionalMachine == null ? "N/A" : string.Format("{0} | {1}", rq.OptionalMachine.Code, rq.OptionalMachine.Name);

            this.Order = rq.Order;


            //anp
            this.Location = rq.Machine.Location.Name;
            this.LocationOptional = rq.OptionalMachine?.Location.Name;
        }

        public RQ_ProcessItemVM() { }
    }
}