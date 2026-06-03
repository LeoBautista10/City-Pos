namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class JSM_add_CompanyLabel_fields : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_Cat_CompanyLabel", "ArticleLabel8ES", c => c.String(maxLength: 300));
            AddColumn("dbo.Tb_Cat_CompanyLabel", "ArticleLabel9ES", c => c.String(maxLength: 300));
            AddColumn("dbo.Tb_Cat_CompanyLabel", "ArticleLabel10ES", c => c.String(maxLength: 300));
            AddColumn("dbo.Tb_Cat_CompanyLabel", "ArticleLabel11ES", c => c.String(maxLength: 300));
            AddColumn("dbo.Tb_Cat_CompanyLabel", "ArticleLabel12ES", c => c.String(maxLength: 300));
            AddColumn("dbo.Tb_Cat_CompanyLabel", "ArticleLabel13ES", c => c.String(maxLength: 300));
            AddColumn("dbo.Tb_Cat_CompanyLabel", "ArticleLabel14ES", c => c.String(maxLength: 300));
            AddColumn("dbo.Tb_Cat_CompanyLabel", "ArticleLabel15ES", c => c.String(maxLength: 300));
            AddColumn("dbo.Tb_Cat_CompanyLabel", "ArticleLabel16ES", c => c.String(maxLength: 300));
            AddColumn("dbo.Tb_Cat_CompanyLabel", "ArticleLabel17ES", c => c.String(maxLength: 300));
            AddColumn("dbo.Tb_Cat_CompanyLabel", "ArticleLabel8EN", c => c.String(maxLength: 300));
            AddColumn("dbo.Tb_Cat_CompanyLabel", "ArticleLabel9EN", c => c.String(maxLength: 300));
            AddColumn("dbo.Tb_Cat_CompanyLabel", "ArticleLabel10EN", c => c.String(maxLength: 300));
            AddColumn("dbo.Tb_Cat_CompanyLabel", "ArticleLabel11EN", c => c.String(maxLength: 300));
            AddColumn("dbo.Tb_Cat_CompanyLabel", "ArticleLabel12EN", c => c.String(maxLength: 300));
            AddColumn("dbo.Tb_Cat_CompanyLabel", "ArticleLabel13EN", c => c.String(maxLength: 300));
            AddColumn("dbo.Tb_Cat_CompanyLabel", "ArticleLabel14EN", c => c.String(maxLength: 300));
            AddColumn("dbo.Tb_Cat_CompanyLabel", "ArticleLabel15EN", c => c.String(maxLength: 300));
            AddColumn("dbo.Tb_Cat_CompanyLabel", "ArticleLabel16EN", c => c.String(maxLength: 300));
            AddColumn("dbo.Tb_Cat_CompanyLabel", "ArticleLabel17EN", c => c.String(maxLength: 300));
        }
        
        public override void Down()
        {
            DropColumn("dbo.Tb_Cat_CompanyLabel", "ArticleLabel17EN");
            DropColumn("dbo.Tb_Cat_CompanyLabel", "ArticleLabel16EN");
            DropColumn("dbo.Tb_Cat_CompanyLabel", "ArticleLabel15EN");
            DropColumn("dbo.Tb_Cat_CompanyLabel", "ArticleLabel14EN");
            DropColumn("dbo.Tb_Cat_CompanyLabel", "ArticleLabel13EN");
            DropColumn("dbo.Tb_Cat_CompanyLabel", "ArticleLabel12EN");
            DropColumn("dbo.Tb_Cat_CompanyLabel", "ArticleLabel11EN");
            DropColumn("dbo.Tb_Cat_CompanyLabel", "ArticleLabel10EN");
            DropColumn("dbo.Tb_Cat_CompanyLabel", "ArticleLabel9EN");
            DropColumn("dbo.Tb_Cat_CompanyLabel", "ArticleLabel8EN");
            DropColumn("dbo.Tb_Cat_CompanyLabel", "ArticleLabel17ES");
            DropColumn("dbo.Tb_Cat_CompanyLabel", "ArticleLabel16ES");
            DropColumn("dbo.Tb_Cat_CompanyLabel", "ArticleLabel15ES");
            DropColumn("dbo.Tb_Cat_CompanyLabel", "ArticleLabel14ES");
            DropColumn("dbo.Tb_Cat_CompanyLabel", "ArticleLabel13ES");
            DropColumn("dbo.Tb_Cat_CompanyLabel", "ArticleLabel12ES");
            DropColumn("dbo.Tb_Cat_CompanyLabel", "ArticleLabel11ES");
            DropColumn("dbo.Tb_Cat_CompanyLabel", "ArticleLabel10ES");
            DropColumn("dbo.Tb_Cat_CompanyLabel", "ArticleLabel9ES");
            DropColumn("dbo.Tb_Cat_CompanyLabel", "ArticleLabel8ES");
        }
    }
}
