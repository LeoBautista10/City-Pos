namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class JSM_NoSerie_InventoryItem : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_Inv_InventoryItem", "NoSerie", c => c.String());
        }
        
        public override void Down()
        {
            DropColumn("dbo.Tb_Inv_InventoryItem", "NoSerie");
        }
    }
}
