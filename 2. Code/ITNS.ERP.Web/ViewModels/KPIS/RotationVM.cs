using ITNS.ERP.Model;

namespace ITNS.ERP.Web.ViewModels.KPIS
{
    public class RotationVM
    {
        public string Warehouse { get; set; }
        public int ArticleId { get; set; }
        public string Article_Code { get; set; }
        public string Article_Name { get; set; }
        public string UM { get; set; }
        public string Customers { get; set; }
        public string Providers { get; set; }
        public decimal InitialInventory { get; set; }
        public decimal InventoryOutflows { get; set; }
        public decimal FinalInventory { get; set; }
        public decimal AverageInventory { get; set; }
        public decimal Rotation { get; set; }
        public decimal InventoryDays { get; set; }
        public decimal AverageCost { get; set; }
        public decimal Total { get; set; }

        public decimal Cost { get; set; }
        public decimal CostOutInventory { get; set; }
        public decimal CostInventoryFInal { get; set; }
        public decimal CostAverageInventory { get; set; }
        public decimal CostRotation { get; set; }
        public decimal CostInventoryDays { get; set; }
        public string Customer { get; set; }


        public RotationVM(WarehouseItem_Historical wih, decimal InventoryOutflows, decimal FinalInventory, decimal LastDay, string Customer)
        {
            this.Warehouse = string.Format("{0} | {1}"
                    ,wih.WarehouseItem.Warehouse.Code
                    ,wih.WarehouseItem.Warehouse.Name
                );
            this.ArticleId = wih.WarehouseItem.Cat_ArticleId_FK;
            this.Article_Code = wih.WarehouseItem.Article.Code;
            this.Article_Name = wih.WarehouseItem.Article.Name;
            this.UM = wih.WarehouseItem.Article.UnitOfMeasure.Code;
            this.InitialInventory = wih.Quantity + wih.Reserved;
            this.InventoryOutflows = InventoryOutflows;
            this.FinalInventory = FinalInventory;
            this.AverageCost = wih.WarehouseItem.Article.AverageCost;
            this.Total = this.AverageCost * this.FinalInventory;

            this.AverageInventory = (this.InitialInventory + FinalInventory) / 2;
            if (InventoryOutflows != 0 && this.AverageInventory != 0 && InventoryOutflows > 0.1m)
            {
                this.Rotation = this.AverageInventory / InventoryOutflows;
                if (this.Rotation != 0)
                    this.InventoryDays = LastDay * this.Rotation;
            }

            this.Cost = this.InitialInventory * this.AverageCost;
            this.CostOutInventory = this.InventoryOutflows * this.AverageCost;
            this.CostInventoryFInal = this.FinalInventory * this.AverageCost;
            this.CostAverageInventory = (this.Cost + this.CostInventoryFInal) / 2;
            this.CostRotation = (this.CostOutInventory <= 0 ? 0 : this.CostAverageInventory / this.CostOutInventory);

            this.CostInventoryDays = this.CostRotation * LastDay;
            this.Customer = Customer;
        }

        public RotationVM(WarehouseItem_Historical wih, decimal InventoryOutflows, decimal LastDay, string Customer)
        {
            this.Warehouse = string.Format("{0} | {1}"
                    ,wih.WarehouseItem.Warehouse.Code
                    ,wih.WarehouseItem.Warehouse.Name
                );
            this.ArticleId = wih.WarehouseItem.Cat_ArticleId_FK;
            this.Article_Code = wih.WarehouseItem.Article.Code;
            this.Article_Name = wih.WarehouseItem.Article.Name;
            this.UM = wih.WarehouseItem.Article.UnitOfMeasure.Code;
            this.InitialInventory = 0;
            this.InventoryOutflows = InventoryOutflows;
            this.FinalInventory = wih.Quantity + wih.Reserved;
            this.AverageCost = wih.WarehouseItem.Article.AverageCost;
            this.Total = this.AverageCost * this.FinalInventory;

            this.AverageInventory = (this.InitialInventory + FinalInventory) / 2;
            if (InventoryOutflows != 0 && this.AverageInventory != 0 && InventoryOutflows > 0.1m)
            {
                this.Rotation = this.AverageInventory / InventoryOutflows;
                if (this.Rotation != 0)
                    this.InventoryDays = LastDay * this.Rotation;
            }

            this.Cost = this.InitialInventory * this.AverageCost;
            this.CostOutInventory = this.InventoryOutflows * this.AverageCost;
            this.CostInventoryFInal = this.FinalInventory * this.AverageCost;
            this.CostAverageInventory = (this.Cost + this.CostInventoryFInal) / 2;
            this.CostRotation =  (this.CostOutInventory <= 0 ? 0 : this.CostAverageInventory / this.CostOutInventory);

            this.CostInventoryDays = this.CostRotation * LastDay;
            this.Customer = Customer;
        }

        public RotationVM() { }
    }
}