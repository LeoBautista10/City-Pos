namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class New_Table_PPTax : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Tb_PP_Taxs",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        PP_InvoiceId_FK = c.Int(nullable: false),
                        Retention = c.Boolean(),
                        IVA = c.Boolean(),
                        Tasa = c.Decimal(nullable: false, precision: 18, scale: 6),
                        Total = c.Decimal(nullable: false, precision: 18, scale: 6),
                        TaxCodeSAT = c.String(),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                        Modified_User = c.Int(),
                        Modified_Date = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Tb_PP_Invoice", t => t.PP_InvoiceId_FK)
                .Index(t => t.PP_InvoiceId_FK);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_PP_Taxs", "PP_InvoiceId_FK", "dbo.Tb_PP_Invoice");
            DropIndex("dbo.Tb_PP_Taxs", new[] { "PP_InvoiceId_FK" });
            DropTable("dbo.Tb_PP_Taxs");
        }
    }
}
