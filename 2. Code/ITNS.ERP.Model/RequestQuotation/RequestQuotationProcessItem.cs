namespace ITNS.ERP.Model
{
    public class RequestQuotationProcessItem : CommonTableTrackingWithId
    {
        public RequestQuotationProcessItem() { }

        public int RQ_RequestQuotationId_FK { get; set; }
        public int Cat_MachineId_FK { get; set; }
        public int? Cat_OptionalMachineId_FK { get; set; }
        public int? Hours { get; set; }
        public int Order { get; set; } 

        public virtual RequestQuotation RequestQuotation { get; set; } 
        public virtual Machine Machine { get; set; }
        public virtual Machine OptionalMachine { get; set; }
    }
}
