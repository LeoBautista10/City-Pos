namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class JSM_DefectiveItem_optional_InventoryCount : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_Inv_InventoryCount", "DefectiveItem", c => c.Boolean());
        }
        
        public override void Down()
        {
            DropColumn("dbo.Tb_Inv_InventoryCount", "DefectiveItem");
        }
    }
}
