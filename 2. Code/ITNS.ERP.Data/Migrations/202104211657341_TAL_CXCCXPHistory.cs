namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class TAL_CXCCXPHistory : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Tb_CXCCXP_History",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        ToPaid = c.Decimal(nullable: false, precision: 18, scale: 6),
                        ExchangeRate = c.Decimal(nullable: false, precision: 18, scale: 6),
                        CurrencyId_FK = c.Int(nullable: false),
                        CFDI_InvoiceId_FK = c.Int(),
                        PP_InvoceId_FK = c.Int(),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                        Modified_User = c.Int(),
                        Modified_Date = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Tb_CFDI_Invoice", t => t.CFDI_InvoiceId_FK)
                .ForeignKey("dbo.Tb_Cat_Currency", t => t.CurrencyId_FK)
                .ForeignKey("dbo.Tb_PP_Invoice", t => t.PP_InvoceId_FK)
                .Index(t => t.CurrencyId_FK)
                .Index(t => t.CFDI_InvoiceId_FK)
                .Index(t => t.PP_InvoceId_FK);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_CXCCXP_History", "PP_InvoceId_FK", "dbo.Tb_PP_Invoice");
            DropForeignKey("dbo.Tb_CXCCXP_History", "CurrencyId_FK", "dbo.Tb_Cat_Currency");
            DropForeignKey("dbo.Tb_CXCCXP_History", "CFDI_InvoiceId_FK", "dbo.Tb_CFDI_Invoice");
            DropIndex("dbo.Tb_CXCCXP_History", new[] { "PP_InvoceId_FK" });
            DropIndex("dbo.Tb_CXCCXP_History", new[] { "CFDI_InvoiceId_FK" });
            DropIndex("dbo.Tb_CXCCXP_History", new[] { "CurrencyId_FK" });
            DropTable("dbo.Tb_CXCCXP_History");
        }
    }
}
