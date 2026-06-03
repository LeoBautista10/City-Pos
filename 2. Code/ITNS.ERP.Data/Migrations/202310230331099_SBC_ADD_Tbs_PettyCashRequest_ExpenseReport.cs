namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class SBC_ADD_Tbs_PettyCashRequest_ExpenseReport : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Tb_PettyCashRequestsExpenseReport",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Folio = c.Int(nullable: false),
                        Description = c.String(maxLength: 256),
                        PettyCashRequestId_FK = c.Int(nullable: false),
                        Status = c.Int(nullable: false),
                        TotalExpenseReport = c.Decimal(nullable: false, precision: 18, scale: 4),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                        Modified_User = c.Int(),
                        Modified_Date = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Tb_PettyCashRequests", t => t.PettyCashRequestId_FK)
                .Index(t => t.PettyCashRequestId_FK);
            
            CreateTable(
                "dbo.Tb_PettyCashRequestsExpenseReportItems",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        PettyCashRequest_ExpenseReportId_FK = c.Int(nullable: false),
                        VoucherDate = c.DateTime(nullable: false),
                        VoucherFile = c.String(nullable: false),
                        Cat_ExpenseTypeId_FK = c.Int(nullable: false),
                        Description = c.String(maxLength: 256),
                        Amount = c.Decimal(nullable: false, precision: 18, scale: 4),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                        Modified_User = c.Int(),
                        Modified_Date = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Tb_Cat_ExpenseType", t => t.Cat_ExpenseTypeId_FK)
                .ForeignKey("dbo.Tb_PettyCashRequestsExpenseReport", t => t.PettyCashRequest_ExpenseReportId_FK)
                .Index(t => t.PettyCashRequest_ExpenseReportId_FK)
                .Index(t => t.Cat_ExpenseTypeId_FK);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_PettyCashRequestsExpenseReport", "PettyCashRequestId_FK", "dbo.Tb_PettyCashRequests");
            DropForeignKey("dbo.Tb_PettyCashRequestsExpenseReportItems", "PettyCashRequest_ExpenseReportId_FK", "dbo.Tb_PettyCashRequestsExpenseReport");
            DropForeignKey("dbo.Tb_PettyCashRequestsExpenseReportItems", "Cat_ExpenseTypeId_FK", "dbo.Tb_Cat_ExpenseType");
            DropIndex("dbo.Tb_PettyCashRequestsExpenseReportItems", new[] { "Cat_ExpenseTypeId_FK" });
            DropIndex("dbo.Tb_PettyCashRequestsExpenseReportItems", new[] { "PettyCashRequest_ExpenseReportId_FK" });
            DropIndex("dbo.Tb_PettyCashRequestsExpenseReport", new[] { "PettyCashRequestId_FK" });
            DropTable("dbo.Tb_PettyCashRequestsExpenseReportItems");
            DropTable("dbo.Tb_PettyCashRequestsExpenseReport");
        }
    }
}
