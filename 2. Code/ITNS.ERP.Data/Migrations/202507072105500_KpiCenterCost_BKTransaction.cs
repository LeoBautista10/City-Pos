namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class KpiCenterCost_BKTransaction : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_Kpi_CenterCostExp", "BK_BankTransactionId_FK", c => c.Int());
            AddColumn("dbo.Tb_Kpi_CenterCostExp", "Comment", c => c.String());
            AddColumn("dbo.Tb_Kpi_CenterCostExp", "PolicyFolio", c => c.String());
            CreateIndex("dbo.Tb_Kpi_CenterCostExp", "BK_BankTransactionId_FK");
            AddForeignKey("dbo.Tb_Kpi_CenterCostExp", "BK_BankTransactionId_FK", "dbo.Tb_Bk_Transaction", "Id");
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_Kpi_CenterCostExp", "BK_BankTransactionId_FK", "dbo.Tb_Bk_Transaction");
            DropIndex("dbo.Tb_Kpi_CenterCostExp", new[] { "BK_BankTransactionId_FK" });
            DropColumn("dbo.Tb_Kpi_CenterCostExp", "PolicyFolio");
            DropColumn("dbo.Tb_Kpi_CenterCostExp", "Comment");
            DropColumn("dbo.Tb_Kpi_CenterCostExp", "BK_BankTransactionId_FK");
        }
    }
}
