namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class JSM_add_field_company_negados : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_POSItems_Denied", "Cat_CompanyId_FK", c => c.Int(nullable: false));
            CreateIndex("dbo.Tb_POSItems_Denied", "Cat_CompanyId_FK");
            AddForeignKey("dbo.Tb_POSItems_Denied", "Cat_CompanyId_FK", "dbo.Tb_Cat_Company", "Id");
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_POSItems_Denied", "Cat_CompanyId_FK", "dbo.Tb_Cat_Company");
            DropIndex("dbo.Tb_POSItems_Denied", new[] { "Cat_CompanyId_FK" });
            DropColumn("dbo.Tb_POSItems_Denied", "Cat_CompanyId_FK");
        }
    }
}
