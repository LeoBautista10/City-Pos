namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class SBC_Typebranach_needPriceList : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_Cat_BranchType", "NeedPriceList", c => c.Boolean(nullable: false));
        }
        
        public override void Down()
        {
            DropColumn("dbo.Tb_Cat_BranchType", "NeedPriceList");
        }
    }
}
