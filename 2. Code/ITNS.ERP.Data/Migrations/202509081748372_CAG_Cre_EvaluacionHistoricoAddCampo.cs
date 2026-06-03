namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class CAG_Cre_EvaluacionHistoricoAddCampo : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_Cre_EvaluacionHistorico", "CreditoId_FK", c => c.Int());
            CreateIndex("dbo.Tb_Cre_EvaluacionHistorico", "CreditoId_FK");
            AddForeignKey("dbo.Tb_Cre_EvaluacionHistorico", "CreditoId_FK", "dbo.Tb_Cre_Credito", "Id");
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_Cre_EvaluacionHistorico", "CreditoId_FK", "dbo.Tb_Cre_Credito");
            DropIndex("dbo.Tb_Cre_EvaluacionHistorico", new[] { "CreditoId_FK" });
            DropColumn("dbo.Tb_Cre_EvaluacionHistorico", "CreditoId_FK");
        }
    }
}
