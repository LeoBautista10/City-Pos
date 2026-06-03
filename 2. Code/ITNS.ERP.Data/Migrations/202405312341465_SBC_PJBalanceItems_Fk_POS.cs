namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class SBC_PJBalanceItems_Fk_POS : DbMigration
    {
        public override void Up()
        {
            DropForeignKey("dbo.Tb_SA_POSPayJoyBalanceItems", "SA_POSCreditPayJoyId_FK", "dbo.Tb_SA_POSCreditPayJoy");
            DropIndex("dbo.Tb_SA_POSPayJoyBalanceItems", new[] { "SA_POSCreditPayJoyId_FK" });
            AddColumn("dbo.Tb_SA_POSPayJoyBalanceItems", "SA_POSId_FK", c => c.Int());
            CreateIndex("dbo.Tb_SA_POSPayJoyBalanceItems", "SA_POSId_FK");
            AddForeignKey("dbo.Tb_SA_POSPayJoyBalanceItems", "SA_POSId_FK", "dbo.Tb_SA_POS", "Id");
            DropColumn("dbo.Tb_SA_POSPayJoyBalanceItems", "SA_POSCreditPayJoyId_FK");
        }
        
        public override void Down()
        {
            AddColumn("dbo.Tb_SA_POSPayJoyBalanceItems", "SA_POSCreditPayJoyId_FK", c => c.Int());
            DropForeignKey("dbo.Tb_SA_POSPayJoyBalanceItems", "SA_POSId_FK", "dbo.Tb_SA_POS");
            DropIndex("dbo.Tb_SA_POSPayJoyBalanceItems", new[] { "SA_POSId_FK" });
            DropColumn("dbo.Tb_SA_POSPayJoyBalanceItems", "SA_POSId_FK");
            CreateIndex("dbo.Tb_SA_POSPayJoyBalanceItems", "SA_POSCreditPayJoyId_FK");
            AddForeignKey("dbo.Tb_SA_POSPayJoyBalanceItems", "SA_POSCreditPayJoyId_FK", "dbo.Tb_SA_POSCreditPayJoy", "SA_POSId_FK");
        }
    }
}
