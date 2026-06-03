namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class CAG_Cre_AddCampos_Tb_ComisionesTransacciones : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_Cre_ConvenioComisionTransacciones", "Revisado", c => c.Boolean(nullable: false));
            AddColumn("dbo.Tb_Cre_ConvenioComisionTransacciones", "FechaRevision", c => c.DateTime());
            AddColumn("dbo.Tb_Cre_ConvenioComisionTransacciones", "UserAutorizaRevisionnId_FK", c => c.Int());
            AddColumn("dbo.Tb_Cre_ConvenioComisionTransacciones", "CreFacturacionSolicitudId_FK", c => c.Int());
            CreateIndex("dbo.Tb_Cre_ConvenioComisionTransacciones", "UserAutorizaRevisionnId_FK");
            CreateIndex("dbo.Tb_Cre_ConvenioComisionTransacciones", "CreFacturacionSolicitudId_FK");
            AddForeignKey("dbo.Tb_Cre_ConvenioComisionTransacciones", "CreFacturacionSolicitudId_FK", "dbo.Tb_Cre_FacturacionSolicitud", "Id");
            AddForeignKey("dbo.Tb_Cre_ConvenioComisionTransacciones", "UserAutorizaRevisionnId_FK", "dbo.Tb_Admin_User", "Id");
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_Cre_ConvenioComisionTransacciones", "UserAutorizaRevisionnId_FK", "dbo.Tb_Admin_User");
            DropForeignKey("dbo.Tb_Cre_ConvenioComisionTransacciones", "CreFacturacionSolicitudId_FK", "dbo.Tb_Cre_FacturacionSolicitud");
            DropIndex("dbo.Tb_Cre_ConvenioComisionTransacciones", new[] { "CreFacturacionSolicitudId_FK" });
            DropIndex("dbo.Tb_Cre_ConvenioComisionTransacciones", new[] { "UserAutorizaRevisionnId_FK" });
            DropColumn("dbo.Tb_Cre_ConvenioComisionTransacciones", "CreFacturacionSolicitudId_FK");
            DropColumn("dbo.Tb_Cre_ConvenioComisionTransacciones", "UserAutorizaRevisionnId_FK");
            DropColumn("dbo.Tb_Cre_ConvenioComisionTransacciones", "FechaRevision");
            DropColumn("dbo.Tb_Cre_ConvenioComisionTransacciones", "Revisado");
        }
    }
}
