namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class SBC_PettyCashRequest_MgrExpenseReport : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Tb_PettyCash_MgrExpenseReportItems",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        PettyCash_MgrExpenseReportId_FK = c.Int(nullable: false),
                        PettyCashRequestId_FK = c.Int(nullable: false),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                        Modified_User = c.Int(),
                        Modified_Date = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Tb_PettyCash_MgrExpenseReport", t => t.PettyCash_MgrExpenseReportId_FK)
                .ForeignKey("dbo.Tb_PettyCashRequests", t => t.PettyCashRequestId_FK)
                .Index(t => t.PettyCash_MgrExpenseReportId_FK)
                .Index(t => t.PettyCashRequestId_FK);
            
            CreateTable(
                "dbo.Tb_PettyCash_MgrExpenseReport",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        CompanyId_FK = c.Int(nullable: false),
                        Folio = c.Int(nullable: false),
                        PettyCashId_FK = c.Int(nullable: false),
                        ReplenishmentMoney = c.Boolean(nullable: false),
                        Comments = c.String(maxLength: 600),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                        Modified_User = c.Int(),
                        Modified_Date = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Tb_Bk_Bank", t => t.PettyCashId_FK)
                .ForeignKey("dbo.Tb_Cat_Company", t => t.CompanyId_FK)
                .Index(t => t.CompanyId_FK)
                .Index(t => t.PettyCashId_FK)
                .Index(t => t.Created_User);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_PettyCash_MgrExpenseReportItems", "PettyCashRequestId_FK", "dbo.Tb_PettyCashRequests");
            DropForeignKey("dbo.Tb_PettyCash_MgrExpenseReportItems", "PettyCash_MgrExpenseReportId_FK", "dbo.Tb_PettyCash_MgrExpenseReport");
            DropForeignKey("dbo.Tb_PettyCash_MgrExpenseReport", "CompanyId_FK", "dbo.Tb_Cat_Company");
            DropForeignKey("dbo.Tb_PettyCash_MgrExpenseReport", "PettyCashId_FK", "dbo.Tb_Bk_Bank");
            DropIndex("dbo.Tb_PettyCash_MgrExpenseReport", new[] { "Created_User" });
            DropIndex("dbo.Tb_PettyCash_MgrExpenseReport", new[] { "PettyCashId_FK" });
            DropIndex("dbo.Tb_PettyCash_MgrExpenseReport", new[] { "CompanyId_FK" });
            DropIndex("dbo.Tb_PettyCash_MgrExpenseReportItems", new[] { "PettyCashRequestId_FK" });
            DropIndex("dbo.Tb_PettyCash_MgrExpenseReportItems", new[] { "PettyCash_MgrExpenseReportId_FK" });
            DropTable("dbo.Tb_PettyCash_MgrExpenseReport");
            DropTable("dbo.Tb_PettyCash_MgrExpenseReportItems");
        }
    }
}
