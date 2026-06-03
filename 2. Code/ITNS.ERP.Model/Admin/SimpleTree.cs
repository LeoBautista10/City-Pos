using System.Collections.Generic;

namespace ITNS.ERP.Model
{
    public class SimpleTree
    {
        public SimpleTree()
        {
            this.children = new HashSet<SimpleTree>();
        }

        public int Id { get; set; }
        public virtual ICollection<SimpleTree> children { get; set; }
    }
}
