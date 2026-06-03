namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class JHE_Cre_FacturacionSolicitud_Cat_CompanyId_FK : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_Cre_FacturacionSolicitud", "Cat_CompanyId_FK", c => c.Int(nullable: false));
            CreateIndex("dbo.Tb_Cre_FacturacionSolicitud", "Cat_CompanyId_FK");
            AddForeignKey("dbo.Tb_Cre_FacturacionSolicitud", "Cat_CompanyId_FK", "dbo.Tb_Cat_Company", "Id");
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_Cre_FacturacionSolicitud", "Cat_CompanyId_FK", "dbo.Tb_Cat_Company");
            DropIndex("dbo.Tb_Cre_FacturacionSolicitud", new[] { "Cat_CompanyId_FK" });
            DropColumn("dbo.Tb_Cre_FacturacionSolicitud", "Cat_CompanyId_FK");
        }
    }
}
