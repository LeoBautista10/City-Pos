namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class InvoiceAdv_Thi : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Tb_PP_InvoiceAdv",
                c => new
                    {
                        PP_Invoice_ADV_Id_FK = c.Int(nullable: false),
                        PP_Invoice_THI_Id_FK = c.Int(nullable: false),
                        ExchangeRate = c.Decimal(nullable: false, precision: 18, scale: 6),
                        Amount = c.Decimal(nullable: false, precision: 18, scale: 6),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                        Modified_User = c.Int(),
                        Modified_Date = c.DateTime(),
                    })
                .PrimaryKey(t => new { t.PP_Invoice_ADV_Id_FK, t.PP_Invoice_THI_Id_FK })
                .ForeignKey("dbo.Tb_PP_Invoice", t => t.PP_Invoice_ADV_Id_FK)
                .ForeignKey("dbo.Tb_PP_Invoice", t => t.PP_Invoice_THI_Id_FK)
                .Index(t => t.PP_Invoice_ADV_Id_FK)
                .Index(t => t.PP_Invoice_THI_Id_FK);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_PP_InvoiceAdv", "PP_Invoice_THI_Id_FK", "dbo.Tb_PP_Invoice");
            DropForeignKey("dbo.Tb_PP_InvoiceAdv", "PP_Invoice_ADV_Id_FK", "dbo.Tb_PP_Invoice");
            DropIndex("dbo.Tb_PP_InvoiceAdv", new[] { "PP_Invoice_THI_Id_FK" });
            DropIndex("dbo.Tb_PP_InvoiceAdv", new[] { "PP_Invoice_ADV_Id_FK" });
            DropTable("dbo.Tb_PP_InvoiceAdv");
        }
    }
}
