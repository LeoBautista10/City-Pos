using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Model
{
   public class ArticleExtraField : CommonTableTrackingWithId
    {
        public ArticleExtraField()
        {
        }
        public int Cat_ExtraFieldId_FK { get; set; }
        public int Cat_ArticleId_FK { get; set; }
        public string Value { get; set; }
        public virtual Article Article { get; set; }
        public virtual ExtraField ExtraField { get; set; }

    }
}
