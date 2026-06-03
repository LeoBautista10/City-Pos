namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class TAL_TABLA_RELACIONFACTORAJE_BITdeConfiguracion_enProveedor : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Tb_PP_Factoring",
                c => new
                    {
                        CFDI_InvoiceId_FK = c.Int(nullable: false),
                        PP_InvoiceId_FK = c.Int(nullable: false),
                        Amount = c.Decimal(nullable: false, precision: 18, scale: 6),
                    })
                .PrimaryKey(t => new { t.CFDI_InvoiceId_FK, t.PP_InvoiceId_FK })
                .ForeignKey("dbo.Tb_CFDI_Invoice", t => t.CFDI_InvoiceId_FK)
                .ForeignKey("dbo.Tb_PP_Invoice", t => t.PP_InvoiceId_FK)
                .Index(t => t.CFDI_InvoiceId_FK)
                .Index(t => t.PP_InvoiceId_FK);
            
            AddColumn("dbo.Tb_Cat_Provider", "Factoring", c => c.Boolean(nullable: false));
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_PP_Factoring", "PP_InvoiceId_FK", "dbo.Tb_PP_Invoice");
            DropForeignKey("dbo.Tb_PP_Factoring", "CFDI_InvoiceId_FK", "dbo.Tb_CFDI_Invoice");
            DropIndex("dbo.Tb_PP_Factoring", new[] { "PP_InvoiceId_FK" });
            DropIndex("dbo.Tb_PP_Factoring", new[] { "CFDI_InvoiceId_FK" });
            DropColumn("dbo.Tb_Cat_Provider", "Factoring");
            DropTable("dbo.Tb_PP_Factoring");
        }
    }
}
