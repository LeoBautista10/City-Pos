namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class SBC_PriceList_offer : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_Cat_PriceList", "IsThisAPriceList", c => c.Boolean(nullable: false,defaultValue:true));
        }
        
        public override void Down()
        {
            DropColumn("dbo.Tb_Cat_PriceList", "IsThisAPriceList");
        }
    }
}
