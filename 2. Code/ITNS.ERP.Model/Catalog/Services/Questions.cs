using ITNS.ERP.Model.System.enums.Services;
using System.Collections.Generic;


namespace ITNS.ERP.Model
{
    public class Questions : CommonCat
    {
        public Questions() 
        {
            this.Folio_Questions_Answer = new HashSet<Folios_Questions_Answer>();
        }
        public TypeAnswer TypeAnswer { get; set; }//from enum type
        public virtual Company Company { get; set; }
        public virtual ICollection<Folios_Questions_Answer> Folio_Questions_Answer { get; set; }
    }
}
