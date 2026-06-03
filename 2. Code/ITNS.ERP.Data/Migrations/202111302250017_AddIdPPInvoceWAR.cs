namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class AddIdPPInvoceWAR : DbMigration
    {
        public override void Up()
        {
            DropPrimaryKey("dbo.Tb_PP_InvoiceWAR");
            AddColumn("dbo.Tb_PP_InvoiceWAR", "Id", c => c.Int(nullable: false, identity: true));
            AddColumn("dbo.Tb_PP_InvoiceWAR", "Created_User", c => c.Int(nullable: false));
            AddColumn("dbo.Tb_PP_InvoiceWAR", "Created_Date", c => c.DateTime(nullable: false));
            AddColumn("dbo.Tb_PP_InvoiceWAR", "Modified_User", c => c.Int());
            AddColumn("dbo.Tb_PP_InvoiceWAR", "Modified_Date", c => c.DateTime());
            AddPrimaryKey("dbo.Tb_PP_InvoiceWAR", "Id");
        }
        
        public override void Down()
        {
            DropPrimaryKey("dbo.Tb_PP_InvoiceWAR");
            DropColumn("dbo.Tb_PP_InvoiceWAR", "Modified_Date");
            DropColumn("dbo.Tb_PP_InvoiceWAR", "Modified_User");
            DropColumn("dbo.Tb_PP_InvoiceWAR", "Created_Date");
            DropColumn("dbo.Tb_PP_InvoiceWAR", "Created_User");
            DropColumn("dbo.Tb_PP_InvoiceWAR", "Id");
            AddPrimaryKey("dbo.Tb_PP_InvoiceWAR", new[] { "PP_CN_InvoiceId_FK", "PO_PurchaseOrderId_FK" });
        }
    }
}
