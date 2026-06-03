namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class SBC_Tb_SA_POSPaymentsMethodExtraInfo : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Tb_SA_POSPaymentsMethodExtraInfo",
                c => new
                    {
                        SA_POSPaymentsMethodId_FK = c.Int(nullable: false),
                        Referencia = c.String(maxLength: 50),
                        Folio = c.String(maxLength: 50),
                        UrlBarcode = c.String(maxLength: 120),
                        UrlPdf = c.String(maxLength: 120),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                        Modified_User = c.Int(),
                        Modified_Date = c.DateTime(),
                    })
                .PrimaryKey(t => t.SA_POSPaymentsMethodId_FK)
                .ForeignKey("dbo.Tb_SA_POSPaymentsMethod", t => t.SA_POSPaymentsMethodId_FK)
                .Index(t => t.SA_POSPaymentsMethodId_FK);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_SA_POSPaymentsMethodExtraInfo", "SA_POSPaymentsMethodId_FK", "dbo.Tb_SA_POSPaymentsMethod");
            DropIndex("dbo.Tb_SA_POSPaymentsMethodExtraInfo", new[] { "SA_POSPaymentsMethodId_FK" });
            DropTable("dbo.Tb_SA_POSPaymentsMethodExtraInfo");
        }
    }
}
