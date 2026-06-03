namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class SBC_ExpenseReportItems_optional : DbMigration
    {
        public override void Up()
        {
            AlterColumn("dbo.Tb_PettyCashRequestsExpenseReportItems", "VoucherDate", c => c.DateTime());
            AlterColumn("dbo.Tb_PettyCashRequestsExpenseReportItems", "VoucherFile", c => c.String());
        }
        
        public override void Down()
        {
            AlterColumn("dbo.Tb_PettyCashRequestsExpenseReportItems", "VoucherFile", c => c.String(nullable: false));
            AlterColumn("dbo.Tb_PettyCashRequestsExpenseReportItems", "VoucherDate", c => c.DateTime(nullable: false));
        }
    }
}
