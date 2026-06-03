namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class SBC_TB_Cat_Group_SuggestPriceOnRequest : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_Cat_Group", "SuggestPriceOnRequest", c => c.Boolean(nullable: false,defaultValue:false));
        }
        
        public override void Down()
        {
            DropColumn("dbo.Tb_Cat_Group", "SuggestPriceOnRequest");
        }
    }
}
