namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class JSM_AutoGenerateFolioArticle : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_Cat_CompanySystemAlteration", "AutogenerateFolio_Article", c => c.Boolean(nullable: false,defaultValue:false));
            AddColumn("dbo.Tb_Cat_CompanySystemAlteration", "FolioArticle", c => c.Int());
        }
        
        public override void Down()
        {
            DropColumn("dbo.Tb_Cat_CompanySystemAlteration", "FolioArticle");
            DropColumn("dbo.Tb_Cat_CompanySystemAlteration", "AutogenerateFolio_Article");
        }
    }
}
