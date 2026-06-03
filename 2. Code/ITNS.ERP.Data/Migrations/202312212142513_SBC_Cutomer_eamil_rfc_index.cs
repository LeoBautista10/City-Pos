namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class SBC_Cutomer_eamil_rfc_index : DbMigration
    {
        public override void Up()
        {
            DropIndex("dbo.Tb_Cat_Customer", new[] { "Cat_CompanyId_FK", "RFC" });
            DropIndex("dbo.Tb_Cat_Customer", "IX_Cat_CompanyId_FK_Code");
            CreateIndex("dbo.Tb_Cat_Customer", new[] { "Cat_CompanyId_FK", "Code", "IsProspect" }, unique: true);
            CreateIndex("dbo.Tb_Cat_Customer", "RFC");
            CreateIndex("dbo.Tb_Cat_Customer", "Email");
        }
        
        public override void Down()
        {
            DropIndex("dbo.Tb_Cat_Customer", new[] { "Email" });
            DropIndex("dbo.Tb_Cat_Customer", new[] { "RFC" });
            DropIndex("dbo.Tb_Cat_Customer", new[] { "Cat_CompanyId_FK", "Code", "IsProspect" });
            CreateIndex("dbo.Tb_Cat_Customer", "Code", unique: true, name: "IX_Cat_CompanyId_FK_Code");
            CreateIndex("dbo.Tb_Cat_Customer", new[] { "Cat_CompanyId_FK", "RFC" }, unique: true);
        }
    }
}
