namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class JSM_Asset_TypeDeregister : DbMigration
    {
        public override void Up()
        {
            CreateIndex("dbo.Tb_Assets", "TypeDeregister");
            AddForeignKey("dbo.Tb_Assets", "TypeDeregister", "dbo.Tb_Cat_TypeOfAssetDisposal", "Id");
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_Assets", "TypeDeregister", "dbo.Tb_Cat_TypeOfAssetDisposal");
            DropIndex("dbo.Tb_Assets", new[] { "TypeDeregister" });
        }
    }
}
