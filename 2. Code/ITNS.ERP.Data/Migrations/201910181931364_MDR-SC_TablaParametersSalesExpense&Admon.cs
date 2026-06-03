namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class MDRSC_TablaParametersSalesExpenseAdmon : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Tb_RQ_RequestQuotation_ParametersSalesExpensesAndAdmon",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        SellingExpense = c.Decimal(nullable: false, precision: 18, scale: 2),
                        AdmonExpenses = c.Decimal(nullable: false, precision: 18, scale: 2),
                        OtherExpenses = c.Decimal(nullable: false, precision: 18, scale: 2),
                        FinancialExpenses = c.Decimal(nullable: false, precision: 18, scale: 2),
                        DesiredProfit = c.Decimal(nullable: false, precision: 18, scale: 2),
                        FinancingRate = c.Decimal(nullable: false, precision: 18, scale: 2),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                        Modified_User = c.Int(nullable: false),
                        Modified_Date = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Tb_Admin_User", t => t.Created_User)
                .ForeignKey("dbo.Tb_Admin_User", t => t.Modified_User)
                .Index(t => t.Created_User)
                .Index(t => t.Modified_User);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_RQ_RequestQuotation_ParametersSalesExpensesAndAdmon", "Modified_User", "dbo.Tb_Admin_User");
            DropForeignKey("dbo.Tb_RQ_RequestQuotation_ParametersSalesExpensesAndAdmon", "Created_User", "dbo.Tb_Admin_User");
            DropIndex("dbo.Tb_RQ_RequestQuotation_ParametersSalesExpensesAndAdmon", new[] { "Modified_User" });
            DropIndex("dbo.Tb_RQ_RequestQuotation_ParametersSalesExpensesAndAdmon", new[] { "Created_User" });
            DropTable("dbo.Tb_RQ_RequestQuotation_ParametersSalesExpensesAndAdmon");
        }
    }
}
