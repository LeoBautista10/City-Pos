using System.Collections.Generic;

namespace ITNS.ERP.Model
{
    public class Sale_ProjectConcept : CommonTableTrackingWithId
    {
        public Sale_ProjectConcept()
        {
            this.Sale_ProjectConceptItem = new HashSet<Sale_ProjectConceptItem>();
        }

        public int SA_SaleId_FK { get; set; }
        public int Index { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }


        public virtual Sale Sale { get; set; }
        public virtual ICollection<Sale_ProjectConceptItem> Sale_ProjectConceptItem { get; set; }
    }
}