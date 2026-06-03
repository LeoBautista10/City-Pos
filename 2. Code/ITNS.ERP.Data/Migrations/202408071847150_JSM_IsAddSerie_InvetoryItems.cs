namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class JSM_IsAddSerie_InvetoryItems : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_Inv_InventoryItem", "IsAddSerie", c => c.Boolean(nullable: false,defaultValue:false));
        }
        
        public override void Down()
        {
            DropColumn("dbo.Tb_Inv_InventoryItem", "IsAddSerie");
        }
    }
}
