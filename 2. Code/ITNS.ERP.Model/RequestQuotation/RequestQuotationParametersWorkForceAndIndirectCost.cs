namespace ITNS.ERP.Model
{
    public class RequestQuotationParametersWorkForceAndIndirectCost:CommonTableTracking
    {
        public int MachineId_FK { get; set; }
        public decimal MachineHourCost { get; set; }
        public decimal ManHourCost { get; set; }
        

        public virtual Machines Machines { get; set; }
    }
}
