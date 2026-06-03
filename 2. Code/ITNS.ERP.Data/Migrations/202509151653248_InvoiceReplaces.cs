namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class InvoiceReplaces : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Tb_CFDI_InvoiceReplaces",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        InvoiceId_OR = c.Int(),
                        InvoiceId_AP = c.Int(),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                        Modified_User = c.Int(),
                        Modified_Date = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Tb_CFDI_Invoice", t => t.InvoiceId_AP)
                .ForeignKey("dbo.Tb_CFDI_Invoice", t => t.InvoiceId_OR)
                .Index(t => t.Id, unique: true)
                .Index(t => t.InvoiceId_OR)
                .Index(t => t.InvoiceId_AP);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_CFDI_InvoiceReplaces", "InvoiceId_OR", "dbo.Tb_CFDI_Invoice");
            DropForeignKey("dbo.Tb_CFDI_InvoiceReplaces", "InvoiceId_AP", "dbo.Tb_CFDI_Invoice");
            DropIndex("dbo.Tb_CFDI_InvoiceReplaces", new[] { "InvoiceId_AP" });
            DropIndex("dbo.Tb_CFDI_InvoiceReplaces", new[] { "InvoiceId_OR" });
            DropIndex("dbo.Tb_CFDI_InvoiceReplaces", new[] { "Id" });
            DropTable("dbo.Tb_CFDI_InvoiceReplaces");
        }
    }
}
