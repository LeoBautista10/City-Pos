using System.Collections.Generic;

namespace ITNS.ERP.Model
{
    public class Parameter : CommonTableTrackingWithId
    {
        public string Category { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public bool Encrypt { get; set; }
        public string Value { get; set; }


        public virtual User CreatedUser { get; set; }
        public virtual User ModifiedUser { get; set; }
    }
}
