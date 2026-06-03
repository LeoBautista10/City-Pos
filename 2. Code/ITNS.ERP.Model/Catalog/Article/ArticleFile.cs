using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Model
{
    public class ArticleFile : CommonTableTrackingWithId
    {
        public ArticleFile() { }
        public int ItemId_Fk { get; set; }
        public string Name { get; set; }
        public virtual Article Item { get; set; }
    }
}
