using System.Collections.Generic;

namespace ITNS.ERP.Model
{
    public class SampleApplicationStatus : CommonTableTracking
    {
        public SampleApplicationStatus()
        {
            SampleApplication = new HashSet<SampleApplication>();
            SampleApplicationLog = new HashSet<SampleApplicationLog>();
        }

        public int StatusId { get; set; }
        public string Status { get; set; }

        public virtual ICollection<SampleApplication> SampleApplication { get; set; }
        public virtual ICollection<SampleApplicationLog> SampleApplicationLog { get; set; }
    }
}
