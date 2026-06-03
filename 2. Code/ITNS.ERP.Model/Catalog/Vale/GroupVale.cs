using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Model
{
    public class GroupVale : CommonCat
    {
        public GroupVale()
        {
            this.ClassificationVale = new HashSet<ClassificationVale>();
        }
        public virtual Company Company { get; set; }
        public virtual ICollection<ClassificationVale> ClassificationVale { get; set; }
    }
}