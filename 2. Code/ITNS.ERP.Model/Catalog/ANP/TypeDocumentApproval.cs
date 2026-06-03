using System.Collections.Generic;

namespace ITNS.ERP.Model
{
    public class TypeDocumentApproval : CommonCat
    {
        public TypeDocumentApproval()
        {
            this.ANP = new HashSet<ANP>();
        }
        public virtual Company Company { get; set; }
        public virtual ICollection<ANP> ANP { get; set; }
    }
}
