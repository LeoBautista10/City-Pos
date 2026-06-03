namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class JSM_ADD_cOMENTS_DIFERENCE : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_Inv_InventoryDifference", "Comments", c => c.String(maxLength: 350));
        }
        
        public override void Down()
        {
            DropColumn("dbo.Tb_Inv_InventoryDifference", "Comments");
        }
    }
}
