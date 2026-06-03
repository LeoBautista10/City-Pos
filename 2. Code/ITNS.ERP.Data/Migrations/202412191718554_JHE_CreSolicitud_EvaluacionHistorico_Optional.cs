namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class JHE_CreSolicitud_EvaluacionHistorico_Optional : DbMigration
    {
        public override void Up()
        {
            DropIndex("dbo.Tb_Cre_Solicitud", new[] { "EvaluacionHistoricoId_FK" });
            AlterColumn("dbo.Tb_Cre_Solicitud", "EvaluacionHistoricoId_FK", c => c.Int());
            CreateIndex("dbo.Tb_Cre_Solicitud", "EvaluacionHistoricoId_FK");
        }
        
        public override void Down()
        {
            DropIndex("dbo.Tb_Cre_Solicitud", new[] { "EvaluacionHistoricoId_FK" });
            AlterColumn("dbo.Tb_Cre_Solicitud", "EvaluacionHistoricoId_FK", c => c.Int(nullable: false));
            CreateIndex("dbo.Tb_Cre_Solicitud", "EvaluacionHistoricoId_FK");
        }
    }
}
