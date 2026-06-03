namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class SBC_Add_Tb_PettyCashRequest_ExpenseReportFolios : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Tb_PettyCashRequestsExpenseReportFolios",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        PettyCashRequest_ExpenseReportId_FK = c.Int(nullable: false),
                        PettyCashRequest_FolioId_FK = c.Int(nullable: false),
                        Percentage = c.Decimal(nullable: false, precision: 18, scale: 2),
                        Amount = c.Decimal(nullable: false, precision: 18, scale: 4),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                        Modified_User = c.Int(),
                        Modified_Date = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Tb_PettyCashRequestsExpenseReport", t => t.PettyCashRequest_ExpenseReportId_FK)
                .ForeignKey("dbo.Tb_PettyCashRequestsFolios", t => t.PettyCashRequest_FolioId_FK)
                .Index(t => t.PettyCashRequest_ExpenseReportId_FK)
                .Index(t => t.PettyCashRequest_FolioId_FK);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_PettyCashRequestsExpenseReportFolios", "PettyCashRequest_FolioId_FK", "dbo.Tb_PettyCashRequestsFolios");
            DropForeignKey("dbo.Tb_PettyCashRequestsExpenseReportFolios", "PettyCashRequest_ExpenseReportId_FK", "dbo.Tb_PettyCashRequestsExpenseReport");
            DropIndex("dbo.Tb_PettyCashRequestsExpenseReportFolios", new[] { "PettyCashRequest_FolioId_FK" });
            DropIndex("dbo.Tb_PettyCashRequestsExpenseReportFolios", new[] { "PettyCashRequest_ExpenseReportId_FK" });
            DropTable("dbo.Tb_PettyCashRequestsExpenseReportFolios");
        }
    }
}
