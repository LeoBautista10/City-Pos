using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Model
{
   public class Label_Info : CommonTableTrackingWithId
    {
        public Label_Info() { }
        public int ArticleId_FK { get; set; } 
        public int Label_DesingId_FK { get; set; }

        public string Den_Distin { get; set; }
        public string Den_General { get; set; } 
        public string Conteint { get; set; }
        public string DirecctionProv { get; set; }
        public string DirecctionAc { get; set; }
        public string Register { get; set; }
        public bool Import { get; set; }
        public string Import_String { get; set; }
        public bool Leyend { get; set; }
        public string Leyend_String { get; set; }
        public bool Quantity { get; set; }
        public string QuantityBox { get; set; }

        public virtual Article Article { get; set; } 
        public virtual Label_Desing Label_Desing { get; set; }
         
    }
}
