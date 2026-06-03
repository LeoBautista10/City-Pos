namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class SBC_TE_AdjustTotal : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_TravelExpensesExpenseAccount", "UserAdjustedId_FK", c => c.Int());
            AddColumn("dbo.Tb_TravelExpensesExpenseAccount", "DateAdjusted", c => c.DateTime());
            AlterColumn("dbo.Tb_TravelExpensesExpenseAccount", "AdjustTotal", c => c.Decimal(precision: 18, scale: 4));
            CreateIndex("dbo.Tb_TravelExpensesExpenseAccount", "UserAdjustedId_FK");
            AddForeignKey("dbo.Tb_TravelExpensesExpenseAccount", "UserAdjustedId_FK", "dbo.Tb_Admin_User", "Id");
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_TravelExpensesExpenseAccount", "UserAdjustedId_FK", "dbo.Tb_Admin_User");
            DropIndex("dbo.Tb_TravelExpensesExpenseAccount", new[] { "UserAdjustedId_FK" });
            AlterColumn("dbo.Tb_TravelExpensesExpenseAccount", "AdjustTotal", c => c.Boolean(nullable: false));
            DropColumn("dbo.Tb_TravelExpensesExpenseAccount", "DateAdjusted");
            DropColumn("dbo.Tb_TravelExpensesExpenseAccount", "UserAdjustedId_FK");
        }
    }
}
