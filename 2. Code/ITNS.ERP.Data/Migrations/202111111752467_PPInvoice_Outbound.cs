namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class PPInvoice_Outbound : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Tb_PP_InvoicePIK",
                c => new
                    {
                        PP_InvoiceId_FK = c.Int(nullable: false),
                        PIK_PickingListId_FK = c.Int(nullable: false),
                        Amount = c.Decimal(nullable: false, precision: 18, scale: 6),
                        Expense_Amount = c.Decimal(nullable: false, precision: 18, scale: 6),
                    })
                .PrimaryKey(t => new { t.PP_InvoiceId_FK, t.PIK_PickingListId_FK })
                .ForeignKey("dbo.Tb_PiL_PickingList", t => t.PIK_PickingListId_FK)
                .ForeignKey("dbo.Tb_PP_Invoice", t => t.PP_InvoiceId_FK)
                .Index(t => t.PP_InvoiceId_FK)
                .Index(t => t.PIK_PickingListId_FK);
            
            AddColumn("dbo.Tb_PP_Invoice", "Outbound", c => c.Boolean());
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_PP_InvoicePIK", "PP_InvoiceId_FK", "dbo.Tb_PP_Invoice");
            DropForeignKey("dbo.Tb_PP_InvoicePIK", "PIK_PickingListId_FK", "dbo.Tb_PiL_PickingList");
            DropIndex("dbo.Tb_PP_InvoicePIK", new[] { "PIK_PickingListId_FK" });
            DropIndex("dbo.Tb_PP_InvoicePIK", new[] { "PP_InvoiceId_FK" });
            DropColumn("dbo.Tb_PP_Invoice", "Outbound");
            DropTable("dbo.Tb_PP_InvoicePIK");
        }
    }
}
