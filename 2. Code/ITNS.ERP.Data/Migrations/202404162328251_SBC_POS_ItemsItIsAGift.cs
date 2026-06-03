namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class SBC_POS_ItemsItIsAGift : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_SA_POSItems", "ItIsAGift", c => c.Boolean(nullable: false,defaultValue:false));
        }
        
        public override void Down()
        {
            DropColumn("dbo.Tb_SA_POSItems", "ItIsAGift");
        }
    }
}
