namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class JSM_Asset_ExtraField : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_Assets", "ExtraField6", c => c.String());
            AddColumn("dbo.Tb_Cat_CompanyLabel", "ArticleLabel23ES", c => c.String(maxLength: 300));
            AddColumn("dbo.Tb_Cat_CompanyLabel", "ArticleLabel23EN", c => c.String(maxLength: 300));
        }
        
        public override void Down()
        {
            DropColumn("dbo.Tb_Cat_CompanyLabel", "ArticleLabel23EN");
            DropColumn("dbo.Tb_Cat_CompanyLabel", "ArticleLabel23ES");
            DropColumn("dbo.Tb_Assets", "ExtraField6");
        }
    }
}
