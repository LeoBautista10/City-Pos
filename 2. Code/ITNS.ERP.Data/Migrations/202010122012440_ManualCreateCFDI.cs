namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class ManualCreateCFDI : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Tb_CFDI_Manual",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Folio = c.Int(nullable: false),
                        UUID = c.String(maxLength: 120),
                        Sys_TypeDocumentId_FK = c.Int(nullable: false),
                        Total = c.Decimal(precision: 18, scale: 6),
                        Subtotal = c.Decimal(precision: 18, scale: 6),
                        TotalVAT = c.Decimal(precision: 18, scale: 6),
                        VAT_Percentaje = c.Decimal(precision: 18, scale: 2),
                        CompanyId_FK = c.Int(nullable: false),
                        RFC_Customer = c.String(nullable: false, maxLength: 15),
                        Customer = c.String(nullable: false, maxLength: 120),
                        Currency = c.String(nullable: false, maxLength: 10),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                        Modified_User = c.Int(),
                        Modified_Date = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Tb_Cat_Company", t => t.CompanyId_FK)
                .ForeignKey("dbo.Tb_Admin_User", t => t.Created_User)
                .ForeignKey("dbo.Tb_Sys_SAT_TypeDocument", t => t.Sys_TypeDocumentId_FK)
                .Index(t => t.Sys_TypeDocumentId_FK)
                .Index(t => t.CompanyId_FK)
                .Index(t => t.Created_User);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_CFDI_Manual", "Sys_TypeDocumentId_FK", "dbo.Tb_Sys_SAT_TypeDocument");
            DropForeignKey("dbo.Tb_CFDI_Manual", "Created_User", "dbo.Tb_Admin_User");
            DropForeignKey("dbo.Tb_CFDI_Manual", "CompanyId_FK", "dbo.Tb_Cat_Company");
            DropIndex("dbo.Tb_CFDI_Manual", new[] { "Created_User" });
            DropIndex("dbo.Tb_CFDI_Manual", new[] { "CompanyId_FK" });
            DropIndex("dbo.Tb_CFDI_Manual", new[] { "Sys_TypeDocumentId_FK" });
            DropTable("dbo.Tb_CFDI_Manual");
        }
    }
}
