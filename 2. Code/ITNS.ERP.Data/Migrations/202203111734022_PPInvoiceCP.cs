namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class PPInvoiceCP : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Tb_PP_InvoiceCP",
                c => new
                    {
                        PP_CP_InvoiceId_FK = c.Int(nullable: false),
                        PP_InvoiceId_FK = c.Int(nullable: false),
                    })
                .PrimaryKey(t => new { t.PP_CP_InvoiceId_FK, t.PP_InvoiceId_FK })
                .ForeignKey("dbo.Tb_PP_Invoice", t => t.PP_CP_InvoiceId_FK)
                .ForeignKey("dbo.Tb_PP_Invoice", t => t.PP_InvoiceId_FK)
                .Index(t => t.PP_CP_InvoiceId_FK)
                .Index(t => t.PP_InvoiceId_FK);
            
            AddColumn("dbo.Tb_PP_Invoice", "InvoiceCP", c => c.Boolean(nullable: false));
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_PP_InvoiceCP", "PP_InvoiceId_FK", "dbo.Tb_PP_Invoice");
            DropForeignKey("dbo.Tb_PP_InvoiceCP", "PP_CP_InvoiceId_FK", "dbo.Tb_PP_Invoice");
            DropIndex("dbo.Tb_PP_InvoiceCP", new[] { "PP_InvoiceId_FK" });
            DropIndex("dbo.Tb_PP_InvoiceCP", new[] { "PP_CP_InvoiceId_FK" });
            DropColumn("dbo.Tb_PP_Invoice", "InvoiceCP");
            DropTable("dbo.Tb_PP_InvoiceCP");
        }
    }
}
