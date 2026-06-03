using System.Collections.Generic;

namespace ITNS.ERP.Model
{
    public class TypeCount : CommonTableTrackingWithId
    {
        public TypeCount()
        {
            this.Article = new HashSet<Article>(); 


        }

        public string Code { get; set; }
        public string Name { get; set; }
        public bool Active { get; set; }

        public virtual ICollection<Article> Article { get; set; } 


    }
}