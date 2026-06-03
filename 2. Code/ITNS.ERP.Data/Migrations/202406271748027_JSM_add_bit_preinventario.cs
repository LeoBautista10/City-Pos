namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class JSM_add_bit_preinventario : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_Inv_PreInventoryPorgram_Inventory", "IsClosed", c => c.Boolean(nullable: false,defaultValue:false));
        }
        
        public override void Down()
        {
            DropColumn("dbo.Tb_Inv_PreInventoryPorgram_Inventory", "IsClosed");
        }
    }
}
