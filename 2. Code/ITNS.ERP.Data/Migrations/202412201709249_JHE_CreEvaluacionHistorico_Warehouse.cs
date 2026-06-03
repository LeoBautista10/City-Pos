namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class JHE_CreEvaluacionHistorico_Warehouse : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_Cre_EvaluacionHistorico", "WarehouseId_FK", c => c.Int());
            CreateIndex("dbo.Tb_Cre_EvaluacionHistorico", "WarehouseId_FK");
            AddForeignKey("dbo.Tb_Cre_EvaluacionHistorico", "WarehouseId_FK", "dbo.Tb_WHS_Warehouse", "Id");
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_Cre_EvaluacionHistorico", "WarehouseId_FK", "dbo.Tb_WHS_Warehouse");
            DropIndex("dbo.Tb_Cre_EvaluacionHistorico", new[] { "WarehouseId_FK" });
            DropColumn("dbo.Tb_Cre_EvaluacionHistorico", "WarehouseId_FK");
        }
    }
}
