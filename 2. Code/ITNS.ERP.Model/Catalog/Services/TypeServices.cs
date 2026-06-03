using System.Collections.Generic;

namespace ITNS.ERP.Model
{
    public class TypeServices : CommonCat
    {
        public TypeServices()
        {
            this.Folios = new HashSet<Folios>();
        }
        public virtual Company Company { get; set; }
        public virtual ICollection<Folios> Folios { get; set; }
    }
}
