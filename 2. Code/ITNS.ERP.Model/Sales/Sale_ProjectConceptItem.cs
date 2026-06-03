using System.Collections.Generic;

namespace ITNS.ERP.Model
{
    public class Sale_ProjectConceptItem : CommonTableTrackingWithId
    {
        public Sale_ProjectConceptItem()
        {
            this.PickingListItem_ProjectGroupItem = new HashSet<PickingListItem_ProjectGroupItem>();
        }

        public int SA_ProjectConcepId_FK { get; set; }
        public int Index { get; set; }
        public bool ArticlefromCatalog { get; set; }
        public int? Cat_ArticleId_FK { get; set; }
        public string Name { get; set; }
        public int Cat_UnitOfMeasureId_FK { get; set; }
        public decimal Quantity { get; set; }
        public decimal CurrentQuantity { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal SubTotal { get; set; }


        public virtual Sale_ProjectConcept Sale_ProjectGroup { get; set; }
        public virtual UnitOfMeasure UnitOfMeasure { get; set; }
        public virtual ICollection<PickingListItem_ProjectGroupItem> PickingListItem_ProjectGroupItem { get; set; }
        public virtual Article Article { get; set; }
    }
}