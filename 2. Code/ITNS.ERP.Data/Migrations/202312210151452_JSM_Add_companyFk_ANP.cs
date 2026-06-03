namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class JSM_Add_companyFk_ANP : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_ANP_ApprovalNewProducts", "Cat_CompanyId_FK", c => c.Int(nullable: false));
            CreateIndex("dbo.Tb_ANP_ApprovalNewProducts", "Cat_CompanyId_FK");
            AddForeignKey("dbo.Tb_ANP_ApprovalNewProducts", "Cat_CompanyId_FK", "dbo.Tb_Cat_Company", "Id");
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_ANP_ApprovalNewProducts", "Cat_CompanyId_FK", "dbo.Tb_Cat_Company");
            DropIndex("dbo.Tb_ANP_ApprovalNewProducts", new[] { "Cat_CompanyId_FK" });
            DropColumn("dbo.Tb_ANP_ApprovalNewProducts", "Cat_CompanyId_FK");
        }
    }
}
