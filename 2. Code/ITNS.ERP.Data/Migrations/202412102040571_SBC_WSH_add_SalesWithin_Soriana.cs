namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class SBC_WSH_add_SalesWithin_Soriana : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_WHS_Warehouse", "SalesWithin_Soriana", c => c.Boolean(nullable: false, defaultValue:false));
        }
        
        public override void Down()
        {
            DropColumn("dbo.Tb_WHS_Warehouse", "SalesWithin_Soriana");
        }
    }
}
