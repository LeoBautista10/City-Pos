namespace ITNS.ERP.Model
{
    public class SampleApplicationAdhesive : CommonTableTrackingWithId
    {
        public SampleApplicationAdhesive() { }

        public int SampleApplicationId_FK { get; set; }
        public int AdhesiveTypesId_FK { get; set; }
        public string BatchOfAdhesive { get; set; }
        public decimal? ConsumedAmount { get; set; }


        public virtual SampleApplication SampleApplication { get; set; }
        public virtual RQ_AdhesiveType AdhesiveType { get; set; }
    }
}
