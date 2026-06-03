namespace ITNS.ERP.Model
{
    public class ProductionDataMachine :  CommonTableTrackingWithId
    {
        public ProductionDataMachine()
        {
        }

        public int Prd_ProductionDataId_FK { get; set; }
        public int Cat_MachineId_FK { get; set; }
        public int? Cat_OptionalMachineId_FK { get; set; }
        public decimal Hours { get; set; }
        public int Order { get; set; }


        public virtual ProductionData ProductionData { get; set; }
        public virtual Machine Machine { get; set; }
        public virtual Machine OptionalMachine { get; set; }
    }
}
