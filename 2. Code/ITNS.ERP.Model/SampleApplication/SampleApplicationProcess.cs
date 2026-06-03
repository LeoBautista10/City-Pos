namespace ITNS.ERP.Model
{
    public class SampleApplicationProcess : CommonTableTrackingWithId
    {
        public SampleApplicationProcess() { }

        public int SampleApplicationId_FK { get; set; }
        public int MachineId_FK { get; set; }
        public int? OptionalMachineId_FK { get; set; }
        public decimal? TimeConsumed { get; set; }
        public string Observation { get; set; }
        public int Order { get; set; }

        public virtual SampleApplication SampleApplication { get; set; }
        public virtual Machine Machine { get; set; }
        public virtual Machine OptionalMachine { get; set; }
    }
}
