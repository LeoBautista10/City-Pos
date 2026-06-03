using System.Collections.Generic;

namespace ITNS.ERP.Model
{
    public class Classification_7 : CommonCat
    {
        public Classification_7() 
        {
            this.Article = new HashSet<Article>();
        }
        public virtual Company Company { get; set; }
        public virtual ICollection<Article> Article { get; set; }
    }
   
}
