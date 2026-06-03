namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class SBC_Tb_TravelExpensesExpenseAccount_AdjustTotal : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_TravelExpensesExpenseAccount", "AdjustTotal", c => c.Boolean(nullable: false));
            AddColumn("dbo.Tb_TravelExpensesExpenseAccount", "FileNameVoucher", c => c.String());
        }
        
        public override void Down()
        {
            DropColumn("dbo.Tb_TravelExpensesExpenseAccount", "FileNameVoucher");
            DropColumn("dbo.Tb_TravelExpensesExpenseAccount", "AdjustTotal");
        }
    }
}
