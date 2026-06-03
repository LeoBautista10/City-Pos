namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class JSM_add_bitPOSMAYOREO_PriceList : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_Cat_PriceList", "POSMayoreo", c => c.Boolean(nullable: false,defaultValue:false));
        }
        
        public override void Down()
        {
            DropColumn("dbo.Tb_Cat_PriceList", "POSMayoreo");
        }
    }
}
