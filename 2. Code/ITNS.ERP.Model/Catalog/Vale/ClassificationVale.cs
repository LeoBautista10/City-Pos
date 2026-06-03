using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Model
{
    public class ClassificationVale: CommonCat
    {
        public ClassificationVale() {
            this.Vales = new HashSet<Vales>();
        }
        public int? Cat_GroupValeId_FK { get; set; }
        public virtual Company Company { get; set; }
        public virtual GroupVale GroupVale { get; set; }
        public virtual ICollection<Vales> Vales { get; set; }

        
    }
}
