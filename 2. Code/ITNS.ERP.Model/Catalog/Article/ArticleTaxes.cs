using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Model
{
    public class ArticleTaxes : CommonTableTracking
    {
        public ArticleTaxes()
        {
        }

        public int Cat_ArticleId_FK { get; set; }
        public int Cat_ValueTaxesId_FK { get; set; }

        public virtual Article Article { get; set; }
        public virtual ValueTaxes ValueTaxes { get; set; }
    }
}
