namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class JSM_Comment_Preinventario : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_Inv_PreInventoryPorgram_Inventory", "Comment", c => c.String());
        }
        
        public override void Down()
        {
            DropColumn("dbo.Tb_Inv_PreInventoryPorgram_Inventory", "Comment");
        }
    }
}
