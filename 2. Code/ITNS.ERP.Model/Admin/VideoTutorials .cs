using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Model
{   
    public class VideoTutorials : CommonTableTrackingWithId
    {
        public int Code { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public string NameFile { get; set; }
        public bool Active { get; set; }
        public int? ParentId { get; set; }
        public int Order { get; set; }

        public virtual ICollection<VideoTutorials> ChildrenVideoTutorials { get; set; }
        public virtual VideoTutorials ParentVideoTutorials { get; set; }

    }
}
