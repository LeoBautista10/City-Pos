using System.Collections.Generic;

namespace ITNS.ERP.Model.Catalog
{
    public class TypeRequest : CommonTableTrackingWithId
    {
        public TypeRequest()
        {
            this.SampleApplication = new HashSet<SampleApplication>();
        }

        public string Code { get; set; }
        public string Name { get; set; }
        public int Order { get; set; }
        public bool Active { get; set; }

        public virtual ICollection<SampleApplication> SampleApplication { get; set; }
    }
}
