using System;
using System.Collections.Generic;

namespace ITNS.ERP.Model
{
    public class GroupDays : CommonTableTrackingWithId
    {
        public GroupDays()
        {
            this.Group = new HashSet<Group>();
            this.SubGroup = new HashSet<SubGroup>();
            this.ThirdGroup = new HashSet<ThirdGroup>();
        }
        public string Name { get; set; }
        public virtual ICollection<Group> Group { get; set; }
        public virtual ICollection<SubGroup> SubGroup { get; set; }
        public virtual ICollection<ThirdGroup> ThirdGroup { get; set; }
    }
}
