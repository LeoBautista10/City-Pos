namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class JHE_CreCatMotivoVentaCanceladaId_FK : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_Cre_VentaCancelada", "CreCatMotivoVentaCanceladaId_FK", c => c.Int());
            CreateIndex("dbo.Tb_Cre_VentaCancelada", "CreCatMotivoVentaCanceladaId_FK");
            AddForeignKey("dbo.Tb_Cre_VentaCancelada", "CreCatMotivoVentaCanceladaId_FK", "dbo.Tb_Cre_CatMotivoVentaCancelada", "Id");
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_Cre_VentaCancelada", "CreCatMotivoVentaCanceladaId_FK", "dbo.Tb_Cre_CatMotivoVentaCancelada");
            DropIndex("dbo.Tb_Cre_VentaCancelada", new[] { "CreCatMotivoVentaCanceladaId_FK" });
            DropColumn("dbo.Tb_Cre_VentaCancelada", "CreCatMotivoVentaCanceladaId_FK");
        }
    }
}
