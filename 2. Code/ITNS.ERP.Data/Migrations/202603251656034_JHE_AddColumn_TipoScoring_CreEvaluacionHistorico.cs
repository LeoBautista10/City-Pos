namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class JHE_AddColumn_TipoScoring_CreEvaluacionHistorico : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_Cre_EvaluacionHistorico", "TipoScoring", c => c.Int());
        }
        
        public override void Down()
        {
            DropColumn("dbo.Tb_Cre_EvaluacionHistorico", "TipoScoring");
        }
    }
}
