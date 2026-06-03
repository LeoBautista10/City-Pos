namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class JHE_CreEvaluacionHistorico_add_ModeliasId : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_Cre_EvaluacionHistorico", "ModeliasId", c => c.String());
        }
        
        public override void Down()
        {
            DropColumn("dbo.Tb_Cre_EvaluacionHistorico", "ModeliasId");
        }
    }
}
