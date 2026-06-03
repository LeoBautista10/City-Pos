using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace ITNS.ERP.Model
{
    public class ArticleImage : CommonTableTrackingWithId
    {
        public ArticleImage()
        {
            
        }
        public int ArticleId_FK { get; set; }
        public string NameFile { get; set; }
        public bool Active { get; set; }
        

        
        public virtual Article Article { get; set; }

    }
}
