using System.Collections.Generic;

namespace ITNS.ERP.Model
{
    public class Classification_11 : CommonCat
    {
        public Classification_11()
        {
            this.Article = new HashSet<Article>();
        }
        public virtual Company Company { get; set; }
        public virtual ICollection<Article> Article { get; set; }
    }
}
