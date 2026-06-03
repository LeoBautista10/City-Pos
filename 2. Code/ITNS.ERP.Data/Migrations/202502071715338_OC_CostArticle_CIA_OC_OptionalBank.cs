namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class OC_CostArticle_CIA_OC_OptionalBank : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_Cat_Article", "OCCost", c => c.Decimal(nullable: false, precision: 18, scale: 6));
            AddColumn("dbo.Tb_Cat_CompanySystemAlteration", "BK_ProviderOCAdvance", c => c.Boolean(nullable: false));
        }
        
        public override void Down()
        {
            DropColumn("dbo.Tb_Cat_CompanySystemAlteration", "BK_ProviderOCAdvance");
            DropColumn("dbo.Tb_Cat_Article", "OCCost");
        }
    }
}
