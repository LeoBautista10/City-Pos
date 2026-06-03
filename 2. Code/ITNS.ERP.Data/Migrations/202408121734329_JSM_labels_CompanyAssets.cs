namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class JSM_labels_CompanyAssets : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_Cat_CompanyLabel", "ArticleLabel18ES", c => c.String(maxLength: 300));
            AddColumn("dbo.Tb_Cat_CompanyLabel", "ArticleLabel19ES", c => c.String(maxLength: 300));
            AddColumn("dbo.Tb_Cat_CompanyLabel", "ArticleLabel20ES", c => c.String(maxLength: 300));
            AddColumn("dbo.Tb_Cat_CompanyLabel", "ArticleLabel21ES", c => c.String(maxLength: 300));
            AddColumn("dbo.Tb_Cat_CompanyLabel", "ArticleLabel18EN", c => c.String(maxLength: 300));
            AddColumn("dbo.Tb_Cat_CompanyLabel", "ArticleLabel19EN", c => c.String(maxLength: 300));
            AddColumn("dbo.Tb_Cat_CompanyLabel", "ArticleLabel20EN", c => c.String(maxLength: 300));
            AddColumn("dbo.Tb_Cat_CompanyLabel", "ArticleLabel21EN", c => c.String(maxLength: 300));
        }
        
        public override void Down()
        {
            DropColumn("dbo.Tb_Cat_CompanyLabel", "ArticleLabel21EN");
            DropColumn("dbo.Tb_Cat_CompanyLabel", "ArticleLabel20EN");
            DropColumn("dbo.Tb_Cat_CompanyLabel", "ArticleLabel19EN");
            DropColumn("dbo.Tb_Cat_CompanyLabel", "ArticleLabel18EN");
            DropColumn("dbo.Tb_Cat_CompanyLabel", "ArticleLabel21ES");
            DropColumn("dbo.Tb_Cat_CompanyLabel", "ArticleLabel20ES");
            DropColumn("dbo.Tb_Cat_CompanyLabel", "ArticleLabel19ES");
            DropColumn("dbo.Tb_Cat_CompanyLabel", "ArticleLabel18ES");
        }
    }
}
