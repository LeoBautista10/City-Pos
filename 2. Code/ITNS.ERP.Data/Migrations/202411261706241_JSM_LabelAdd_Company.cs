namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class JSM_LabelAdd_Company : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_Cat_CompanyLabel", "ArticleLabel22ES", c => c.String(maxLength: 300));
            AddColumn("dbo.Tb_Cat_CompanyLabel", "ArticleLabel22EN", c => c.String(maxLength: 300));
        }
        
        public override void Down()
        {
            DropColumn("dbo.Tb_Cat_CompanyLabel", "ArticleLabel22EN");
            DropColumn("dbo.Tb_Cat_CompanyLabel", "ArticleLabel22ES");
        }
    }
}
