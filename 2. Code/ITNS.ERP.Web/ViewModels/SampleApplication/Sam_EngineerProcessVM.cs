
using ITNS.ERP.Model;

namespace ITNS.ERP.Web.ViewModels.SampleApplication
{
    public class Sam_EngineerProcessVM
    {
        public int ProcessId { get; set; }
        public string Process { get; set; }
        public int MachineId { get; set; }
        public string Machine { get; set; }
        public int? OptionalMachineId { get; set; }
        public string OptionalMachine { get; set; }
        public int Order { get; set; }

        public Sam_EngineerProcessVM(SampleApplicationProcess sap)
        {
            this.ProcessId = sap.Machine.Cat_ProcessId_FK;
            this.Process = string.Format("{0}|{1}", sap.Machine.Process.Code, sap.Machine.Process.Name);
            this.MachineId = sap.MachineId_FK;
            this.Machine = string.Format("{0}|{1}", sap.Machine.Code, sap.Machine.Name);
            this.Order = sap.Order;

            if (sap.OptionalMachineId_FK != null)
            {
                this.OptionalMachineId = sap.OptionalMachineId_FK;
                this.OptionalMachine = string.Format("{0}|{1}", sap.OptionalMachine.Code, sap.OptionalMachine.Name);
            }
            else
                this.OptionalMachine = "N/A";
        }

        public Sam_EngineerProcessVM(RequestQuotationProcessItem rqpi)
        {
            this.ProcessId = rqpi.Machine.Cat_ProcessId_FK;
            this.Process = string.Format("{0}|{1}", rqpi.Machine.Process.Code, rqpi.Machine.Process.Name);
            this.MachineId = rqpi.Cat_MachineId_FK;
            this.Machine = string.Format("{0}|{1}", rqpi.Machine.Code, rqpi.Machine.Name);       
            this.Order = rqpi.Order;

            if (rqpi.Cat_OptionalMachineId_FK != null)
            {
                this.OptionalMachineId = rqpi.Cat_OptionalMachineId_FK;
                this.OptionalMachine = string.Format("{0}|{1}", rqpi.OptionalMachine.Code, rqpi.OptionalMachine.Name);
            }
            else
                this.OptionalMachine = "N/A";
        }

        public Sam_EngineerProcessVM() { }
    }
}