using System.Collections.Generic;

namespace ITNS.ERP.Model
{
    public class WarehouseItem : CommonTableTrackingWithId
    {
        public WarehouseItem()
        {
            this.Warehouse_Lot = new HashSet<Warehouse_Lot>();
            this.WarehouseItem_Historical = new HashSet<WarehouseItem_Historical>();
            this.Warehouse_Historical = new HashSet<Warehouse_Historical>();
            this.InventoryWHS_Item = new HashSet<InventoryWHS_Item>();
            this.InventoryCount = new HashSet<InventoryCount>();
        }


      


        public int WHS_WarehouseId_FK { get; set; }
        public int Cat_ArticleId_FK { get; set; }
        public decimal Quantity { get; set; }
        public decimal MaxArticle { get; set; }
        public bool Active { get; set; }


        public string ArticleFullName
        {
            get
            {
                return string.Format("{0}-{1}-{2}-{3}-{4}-{5}",
                                                                    this.Article.Code,
                                                                    this.Article.Name,
                                                                    this.Article.Classification_1?.Name,
                                                                    this.Article.Classification_2?.Name,
                                                                    this.Article.Description,
                                                                    this.Article.Cat_Brand?.Name
                                                                    );
            }
        }
        public virtual Warehouse Warehouse { get; set; }
        public virtual Article Article { get; set; }
        public virtual ICollection<Warehouse_Lot> Warehouse_Lot { get; set; }
        public virtual ICollection<Warehouse_Historical> Warehouse_Historical { get; set; }
        public virtual ICollection<WarehouseItem_Historical> WarehouseItem_Historical { get; set; }
        public virtual ICollection<InventoryWHS_Item> InventoryWHS_Item { get; set; }
        public virtual ICollection<InventoryItem> InventoryItem { get; set; }
        public virtual ICollection<InventoryCount> InventoryCount { get; set; }
    }
}
