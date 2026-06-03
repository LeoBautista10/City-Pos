namespace ITNS.ERP.Model
{
    public class SampleApplicationFile : CommonTableTrackingWithId
    {
        public SampleApplicationFile() { }

        public int SampleApplicationId_FK { get; set; }
        public int Department { get; set; }
        public string Name { get; set; }


        public virtual SampleApplication SampleApplication { get; set; }
    }
}
