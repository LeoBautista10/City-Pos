using System.Collections.Generic;

namespace ITNS.ERP.Model
{
    public class Type : CommonCat
    {
        public Type()
        {
            this.Article = new HashSet<Article>();
        }


        public virtual Company Company { get; set; }
        public virtual ICollection<Article> Article { get; set; }
    }
}
