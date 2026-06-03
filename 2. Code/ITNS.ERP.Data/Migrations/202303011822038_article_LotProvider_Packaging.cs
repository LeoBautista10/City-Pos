namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class article_LotProvider_Packaging : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_Cat_Article", "LotProvider", c => c.Boolean(nullable: false));
            AddColumn("dbo.Tb_Cat_Article", "Packaging", c => c.Boolean(nullable: false));
        }
        
        public override void Down()
        {
            DropColumn("dbo.Tb_Cat_Article", "Packaging");
            DropColumn("dbo.Tb_Cat_Article", "LotProvider");
        }
    }
}
