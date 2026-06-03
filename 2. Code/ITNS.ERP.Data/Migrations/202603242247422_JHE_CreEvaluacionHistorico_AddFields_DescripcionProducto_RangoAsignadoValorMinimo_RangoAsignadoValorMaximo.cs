namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class JHE_CreEvaluacionHistorico_AddFields_DescripcionProducto_RangoAsignadoValorMinimo_RangoAsignadoValorMaximo : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_Cre_EvaluacionHistorico", "DescripcionProducto", c => c.String());
            AddColumn("dbo.Tb_Cre_EvaluacionHistorico", "RangoAsignadoValorMinimo", c => c.Double());
            AddColumn("dbo.Tb_Cre_EvaluacionHistorico", "RangoAsignadoValorMaximo", c => c.Double());
        }
        
        public override void Down()
        {
            DropColumn("dbo.Tb_Cre_EvaluacionHistorico", "RangoAsignadoValorMaximo");
            DropColumn("dbo.Tb_Cre_EvaluacionHistorico", "RangoAsignadoValorMinimo");
            DropColumn("dbo.Tb_Cre_EvaluacionHistorico", "DescripcionProducto");
        }
    }
}
