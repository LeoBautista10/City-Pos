namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class JSM_Remove_Comopanny : DbMigration
    {
        public override void Up()
        {
            DropForeignKey("dbo.Tb_Cat_TypeOfAssetDisposal", "Cat_CompanyId_FK", "dbo.Tb_Cat_Company");
            DropIndex("dbo.Tb_Cat_TypeOfAssetDisposal", new[] { "Cat_CompanyId_FK", "Code" });
            DropColumn("dbo.Tb_Cat_TypeOfAssetDisposal", "Cat_CompanyId_FK");
        }
        
        public override void Down()
        {
            AddColumn("dbo.Tb_Cat_TypeOfAssetDisposal", "Cat_CompanyId_FK", c => c.Int(nullable: false));
            CreateIndex("dbo.Tb_Cat_TypeOfAssetDisposal", new[] { "Cat_CompanyId_FK", "Code" }, unique: true);
            AddForeignKey("dbo.Tb_Cat_TypeOfAssetDisposal", "Cat_CompanyId_FK", "dbo.Tb_Cat_Company", "Id");
        }
    }
}
