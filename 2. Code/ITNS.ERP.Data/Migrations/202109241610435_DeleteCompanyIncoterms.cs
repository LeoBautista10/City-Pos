namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class DeleteCompanyIncoterms : DbMigration
    {
        public override void Up()
        {
            DropForeignKey("dbo.Tb_Cat_Incoterm", "Cat_CompanyId_FK", "dbo.Tb_Cat_Company");
            DropIndex("dbo.Tb_Cat_Incoterm", new[] { "Cat_CompanyId_FK", "Code" });
            CreateIndex("dbo.Tb_Cat_Incoterm", "Code", unique: true);
            DropColumn("dbo.Tb_Cat_Incoterm", "Cat_CompanyId_FK");
        }
        
        public override void Down()
        {
            AddColumn("dbo.Tb_Cat_Incoterm", "Cat_CompanyId_FK", c => c.Int(nullable: false));
            DropIndex("dbo.Tb_Cat_Incoterm", new[] { "Code" });
            CreateIndex("dbo.Tb_Cat_Incoterm", new[] { "Cat_CompanyId_FK", "Code" }, unique: true);
            AddForeignKey("dbo.Tb_Cat_Incoterm", "Cat_CompanyId_FK", "dbo.Tb_Cat_Company", "Id");
        }
    }
}
