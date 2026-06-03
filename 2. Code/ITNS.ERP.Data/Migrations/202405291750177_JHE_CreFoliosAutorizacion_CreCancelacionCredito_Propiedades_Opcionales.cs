namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class JHE_CreFoliosAutorizacion_CreCancelacionCredito_Propiedades_Opcionales : DbMigration
    {
        public override void Up()
        {
            DropIndex("dbo.Tb_Cre_FoliosAutorizacion", new[] { "AproboId_FK" });
            AlterColumn("dbo.Tb_Cre_FoliosAutorizacion", "AproboId_FK", c => c.Int());
            AlterColumn("dbo.Tb_Cre_CancelacionCredito", "ComentariosAprobador", c => c.String(maxLength: 500));
            CreateIndex("dbo.Tb_Cre_FoliosAutorizacion", "AproboId_FK");
        }
        
        public override void Down()
        {
            DropIndex("dbo.Tb_Cre_FoliosAutorizacion", new[] { "AproboId_FK" });
            AlterColumn("dbo.Tb_Cre_CancelacionCredito", "ComentariosAprobador", c => c.String(nullable: false, maxLength: 500));
            AlterColumn("dbo.Tb_Cre_FoliosAutorizacion", "AproboId_FK", c => c.Int(nullable: false));
            CreateIndex("dbo.Tb_Cre_FoliosAutorizacion", "AproboId_FK");
        }
    }
}
