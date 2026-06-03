using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Model
{
   public class ExtraField : CommonTableTrackingWithId
    {
        public ExtraField()
        {
            this.ArticleExtraField = new HashSet<ArticleExtraField>();
        }
        public string Code { get; set; }
        public string Name_MX { get; set; }
        public string Name_US { get; set; }
        public string Catalog_Code { get; set; }
        public bool Requerid { get; set; }
        public bool Filter { get; set; }
        public bool Active { get; set; }
        public string DefaultValue { get; set; }

        public int Sys_TypeFieldId_FK { get; set; }
        public int Cat_CompanyId_FK { get; set; } 
        public virtual Company Company { get; set; }
        public virtual TypeField TypeField { get; set; }
        public virtual ICollection<ArticleExtraField> ArticleExtraField { get; set; }
    }
}
