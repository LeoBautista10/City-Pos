namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class TALExpenseAmmount_in_InvocePO : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_PP_InvoiceOC", "Expense_Amount", c => c.Decimal(nullable: false, precision: 18, scale: 6));
        }
        
        public override void Down()
        {
            DropColumn("dbo.Tb_PP_InvoiceOC", "Expense_Amount");
        }
    }
}
