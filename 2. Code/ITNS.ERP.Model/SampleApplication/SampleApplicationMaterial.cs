using System;


namespace ITNS.ERP.Model
{
    public class SampleApplicationMaterial : CommonTableTracking
    {
        public SampleApplicationMaterial()
        {
        }

        public int SampleApplicationId_FK { get; set; }
        public int ArticleId_FK { get; set; }
        public bool? InStock { get; set; }
        public DateTime? DateScheduled { get; set; }
        public DateTime? DateReceived { get; set; }
        public string BatchOfMaterial { get; set; }
        public decimal? ConsumedAmount { get; set; }
        public string Observation { get; set; }


        public virtual SampleApplication SampleApplication { get; set; }
        public virtual Article Article { get; set; }
    }
}
