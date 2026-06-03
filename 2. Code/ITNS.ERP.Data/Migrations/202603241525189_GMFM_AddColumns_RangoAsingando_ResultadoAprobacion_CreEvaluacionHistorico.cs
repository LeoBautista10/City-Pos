namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class GMFM_AddColumns_RangoAsingando_ResultadoAprobacion_CreEvaluacionHistorico : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_Cre_EvaluacionHistorico", "ResultadoAprobacion", c => c.Int());
            AddColumn("dbo.Tb_Cre_EvaluacionHistorico", "RangoAsignado", c => c.Int());
        }
        
        public override void Down()
        {
            DropColumn("dbo.Tb_Cre_EvaluacionHistorico", "RangoAsignado");
            DropColumn("dbo.Tb_Cre_EvaluacionHistorico", "ResultadoAprobacion");
        }
    }
}
