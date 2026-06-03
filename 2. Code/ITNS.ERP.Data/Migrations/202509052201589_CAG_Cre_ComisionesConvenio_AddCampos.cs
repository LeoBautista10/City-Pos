namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class CAG_Cre_ComisionesConvenio_AddCampos : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_Cre_ConvenioComisionTransacciones", "FechaConciliacion", c => c.DateTime());
            AddColumn("dbo.Tb_Cre_ConvenioComisionTransacciones", "UserAutorizaConciliacionId_FK", c => c.Int());
            AddColumn("dbo.Tb_Cre_ConvenioComisionConfig", "Cre_SocioId_FK", c => c.Int());
            CreateIndex("dbo.Tb_Cre_ConvenioComisionTransacciones", "UserAutorizaConciliacionId_FK");
            CreateIndex("dbo.Tb_Cre_ConvenioComisionConfig", "Cre_SocioId_FK");
            AddForeignKey("dbo.Tb_Cre_ConvenioComisionConfig", "Cre_SocioId_FK", "dbo.Tb_Cre_Socio", "Id");
            AddForeignKey("dbo.Tb_Cre_ConvenioComisionTransacciones", "UserAutorizaConciliacionId_FK", "dbo.Tb_Admin_User", "Id");
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_Cre_ConvenioComisionTransacciones", "UserAutorizaConciliacionId_FK", "dbo.Tb_Admin_User");
            DropForeignKey("dbo.Tb_Cre_ConvenioComisionConfig", "Cre_SocioId_FK", "dbo.Tb_Cre_Socio");
            DropIndex("dbo.Tb_Cre_ConvenioComisionConfig", new[] { "Cre_SocioId_FK" });
            DropIndex("dbo.Tb_Cre_ConvenioComisionTransacciones", new[] { "UserAutorizaConciliacionId_FK" });
            DropColumn("dbo.Tb_Cre_ConvenioComisionConfig", "Cre_SocioId_FK");
            DropColumn("dbo.Tb_Cre_ConvenioComisionTransacciones", "UserAutorizaConciliacionId_FK");
            DropColumn("dbo.Tb_Cre_ConvenioComisionTransacciones", "FechaConciliacion");
        }
    }
}
