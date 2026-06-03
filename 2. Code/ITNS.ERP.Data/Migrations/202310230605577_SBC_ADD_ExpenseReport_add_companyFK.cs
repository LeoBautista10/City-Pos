namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class SBC_ADD_ExpenseReport_add_companyFK : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_PettyCashRequestsExpenseReport", "CompanyId_FK", c => c.Int(nullable: false));
            CreateIndex("dbo.Tb_PettyCashRequestsExpenseReport", "CompanyId_FK");
            AddForeignKey("dbo.Tb_PettyCashRequestsExpenseReport", "CompanyId_FK", "dbo.Tb_Cat_Company", "Id");
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_PettyCashRequestsExpenseReport", "CompanyId_FK", "dbo.Tb_Cat_Company");
            DropIndex("dbo.Tb_PettyCashRequestsExpenseReport", new[] { "CompanyId_FK" });
            DropColumn("dbo.Tb_PettyCashRequestsExpenseReport", "CompanyId_FK");
        }
    }
}
