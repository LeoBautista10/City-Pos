using System;

namespace ITNS.ERP.Model
{
   public class SampleApplicationTooling : CommonTableTracking
    {
        public SampleApplicationTooling() { }

        public int SampleApplicationId_FK { get; set; }
        public string FolioTooling { get; set; }
        public DateTime? DateRequired { get; set; }
        public DateTime? DateReceived { get; set; }


        public virtual SampleApplication SampleApplication { get; set; }
    }
}
