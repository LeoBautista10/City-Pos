namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class SBC_PayuJoyBalance_FK_payJoyDta : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_SA_POSPayJoyBalanceItems", "SA_POSCreditPayJoyId_FK", c => c.Int());
            CreateIndex("dbo.Tb_SA_POSPayJoyBalanceItems", "SA_POSCreditPayJoyId_FK");
            AddForeignKey("dbo.Tb_SA_POSPayJoyBalanceItems", "SA_POSCreditPayJoyId_FK", "dbo.Tb_SA_POSCreditPayJoy", "SA_POSId_FK");
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_SA_POSPayJoyBalanceItems", "SA_POSCreditPayJoyId_FK", "dbo.Tb_SA_POSCreditPayJoy");
            DropIndex("dbo.Tb_SA_POSPayJoyBalanceItems", new[] { "SA_POSCreditPayJoyId_FK" });
            DropColumn("dbo.Tb_SA_POSPayJoyBalanceItems", "SA_POSCreditPayJoyId_FK");
        }
    }
}
