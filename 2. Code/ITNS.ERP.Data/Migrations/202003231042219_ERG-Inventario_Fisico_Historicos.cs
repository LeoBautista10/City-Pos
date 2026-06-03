namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class ERGInventario_Fisico_Historicos : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_Inv_InventoryCount", "AverageCost", c => c.Decimal(precision: 18, scale: 2));
            AddColumn("dbo.Tb_Inv_InventoryCount", "CurrentQuantity", c => c.Decimal(precision: 18, scale: 2));
        }
        
        public override void Down()
        {
            DropColumn("dbo.Tb_Inv_InventoryCount", "CurrentQuantity");
            DropColumn("dbo.Tb_Inv_InventoryCount", "AverageCost");
        }
    }
}
