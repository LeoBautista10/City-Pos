namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class SBC_Add_Tb_PettyCahsRequests : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Tb_PettyCashRequestsFolios",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        PettyCashRequestId_FK = c.Int(nullable: false),
                        SVC_FolioId_FK = c.Int(nullable: false),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                        Modified_User = c.Int(),
                        Modified_Date = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Tb_Sv_Folios", t => t.SVC_FolioId_FK)
                .ForeignKey("dbo.Tb_PettyCashRequests", t => t.PettyCashRequestId_FK)
                .Index(t => t.PettyCashRequestId_FK)
                .Index(t => t.SVC_FolioId_FK);
            
            CreateTable(
                "dbo.Tb_PettyCashRequests",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        CompanyId_FK = c.Int(nullable: false),
                        Folio = c.Int(nullable: false),
                        PettyCashId_FK = c.Int(nullable: false),
                        RequestDescription = c.String(maxLength: 600),
                        AmountRequest = c.Decimal(nullable: false, precision: 18, scale: 6),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                        Modified_User = c.Int(),
                        Modified_Date = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Tb_Cat_Company", t => t.CompanyId_FK)
                .ForeignKey("dbo.Tb_Bk_Bank", t => t.PettyCashId_FK)
                .Index(t => t.CompanyId_FK)
                .Index(t => t.PettyCashId_FK);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_PettyCashRequestsFolios", "PettyCashRequestId_FK", "dbo.Tb_PettyCashRequests");
            DropForeignKey("dbo.Tb_PettyCashRequests", "PettyCashId_FK", "dbo.Tb_Bk_Bank");
            DropForeignKey("dbo.Tb_PettyCashRequests", "CompanyId_FK", "dbo.Tb_Cat_Company");
            DropForeignKey("dbo.Tb_PettyCashRequestsFolios", "SVC_FolioId_FK", "dbo.Tb_Sv_Folios");
            DropIndex("dbo.Tb_PettyCashRequests", new[] { "PettyCashId_FK" });
            DropIndex("dbo.Tb_PettyCashRequests", new[] { "CompanyId_FK" });
            DropIndex("dbo.Tb_PettyCashRequestsFolios", new[] { "SVC_FolioId_FK" });
            DropIndex("dbo.Tb_PettyCashRequestsFolios", new[] { "PettyCashRequestId_FK" });
            DropTable("dbo.Tb_PettyCashRequests");
            DropTable("dbo.Tb_PettyCashRequestsFolios");
        }
    }
}
