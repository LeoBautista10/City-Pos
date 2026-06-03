namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class SBC_RetailTypeSale_orderShowPos : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_Cat_RetailTypeSale", "Order", c => c.Int(nullable: false, defaultValue:1));
            AddColumn("dbo.Tb_Cat_RetailTypeSale", "ShowPOS", c => c.Boolean(nullable: false,defaultValue:true));
        }
        
        public override void Down()
        {
            DropColumn("dbo.Tb_Cat_RetailTypeSale", "ShowPOS");
            DropColumn("dbo.Tb_Cat_RetailTypeSale", "Order");
        }
    }
}
