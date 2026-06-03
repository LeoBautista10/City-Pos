namespace ITNS.ERP.Model
{
    public class ProductionData_HistoryMachine :  CommonTableTrackingWithId
    {
        public ProductionData_HistoryMachine()
        {
        }

        public int Prd_ProductionData_HistoryId_FK { get; set; }
        public int Cat_MachineId_FK { get; set; }
        public int? Cat_OptionalMachineId_FK { get; set; }
        public decimal Hours { get; set; }
        public int Order { get; set; }


        public virtual ProductionData_History ProductionData_History { get; set; }
        public virtual Machine Machine { get; set; }
        public virtual Machine OptionalMachine { get; set; }
    }
}
