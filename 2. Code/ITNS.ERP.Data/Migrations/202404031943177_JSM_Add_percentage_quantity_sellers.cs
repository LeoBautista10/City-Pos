namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class JSM_Add_percentage_quantity_sellers : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_Inv_InventorySellers", "Percentage", c => c.Decimal(precision: 18, scale: 2));
            AddColumn("dbo.Tb_Inv_InventorySellers", "Quantity", c => c.Decimal(precision: 18, scale: 2));
        }
        
        public override void Down()
        {
            DropColumn("dbo.Tb_Inv_InventorySellers", "Quantity");
            DropColumn("dbo.Tb_Inv_InventorySellers", "Percentage");
        }
    }
}
