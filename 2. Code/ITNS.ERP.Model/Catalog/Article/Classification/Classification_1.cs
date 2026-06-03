using System.Collections.Generic;

namespace ITNS.ERP.Model
{
    public class Classification_1 : CommonCat
    {
        public Classification_1()
        {
            this.Article = new HashSet<Article>();
            this.POSItems_Denied = new HashSet<POSItems_Denied>();
        } 

        public virtual Company Company { get; set; }
        public virtual ICollection<Article> Article { get; set; }
        public virtual ICollection<POSItems_Denied> POSItems_Denied { get; set; }
    }
}