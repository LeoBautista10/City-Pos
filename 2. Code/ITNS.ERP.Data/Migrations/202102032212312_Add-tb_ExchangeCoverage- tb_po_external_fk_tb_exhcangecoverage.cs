namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class Addtb_ExchangeCoveragetb_po_external_fk_tb_exhcangecoverage : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Tb_ExchangeCoverage",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Folio = c.Int(nullable: false),
                        CompanyId_FK = c.Int(nullable: false),
                        CurrencyId_FK = c.Int(nullable: false),
                        ExchangeRate = c.Decimal(nullable: false, precision: 18, scale: 6),
                        Contract = c.String(maxLength: 25),
                        DateContract = c.DateTime(nullable: false),
                        DueDate = c.DateTime(nullable: false),
                        Observation = c.String(maxLength: 300),
                        Active = c.Boolean(nullable: false),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                        Modified_User = c.Int(),
                        Modified_Date = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Tb_Cat_Company", t => t.CompanyId_FK)
                .ForeignKey("dbo.Tb_Cat_Currency", t => t.CurrencyId_FK)
                .Index(t => t.CompanyId_FK)
                .Index(t => t.CurrencyId_FK);
            
            AddColumn("dbo.Tb_PO_PurchaseOrderExternal", "ExchangeCoverageId_FK", c => c.Int());
            CreateIndex("dbo.Tb_PO_PurchaseOrderExternal", "ExchangeCoverageId_FK");
            AddForeignKey("dbo.Tb_PO_PurchaseOrderExternal", "ExchangeCoverageId_FK", "dbo.Tb_ExchangeCoverage", "Id");
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_PO_PurchaseOrderExternal", "ExchangeCoverageId_FK", "dbo.Tb_ExchangeCoverage");
            DropForeignKey("dbo.Tb_ExchangeCoverage", "CurrencyId_FK", "dbo.Tb_Cat_Currency");
            DropForeignKey("dbo.Tb_ExchangeCoverage", "CompanyId_FK", "dbo.Tb_Cat_Company");
            DropIndex("dbo.Tb_ExchangeCoverage", new[] { "CurrencyId_FK" });
            DropIndex("dbo.Tb_ExchangeCoverage", new[] { "CompanyId_FK" });
            DropIndex("dbo.Tb_PO_PurchaseOrderExternal", new[] { "ExchangeCoverageId_FK" });
            DropColumn("dbo.Tb_PO_PurchaseOrderExternal", "ExchangeCoverageId_FK");
            DropTable("dbo.Tb_ExchangeCoverage");
        }
    }
}
