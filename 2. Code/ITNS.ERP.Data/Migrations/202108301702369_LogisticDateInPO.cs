namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class LogisticDateInPO : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_LO_Logistic", "ETAWeek", c => c.Boolean(nullable: false));
            AddColumn("dbo.Tb_LO_Logistic", "ETA_WS", c => c.DateTime());
            AddColumn("dbo.Tb_PO_PurchaseOrder", "ETD_W", c => c.Boolean(nullable: false));
            AddColumn("dbo.Tb_PO_PurchaseOrder", "ETD_S", c => c.DateTime());
            AddColumn("dbo.Tb_PO_PurchaseOrder", "ETD_E", c => c.DateTime());
            AddColumn("dbo.Tb_PO_PurchaseOrder", "ETA_W", c => c.Boolean(nullable: false));
            AddColumn("dbo.Tb_PO_PurchaseOrder", "ETA_S", c => c.DateTime());
            AddColumn("dbo.Tb_PO_PurchaseOrder", "ETA_E", c => c.DateTime());
        }
        
        public override void Down()
        {
            DropColumn("dbo.Tb_PO_PurchaseOrder", "ETA_E");
            DropColumn("dbo.Tb_PO_PurchaseOrder", "ETA_S");
            DropColumn("dbo.Tb_PO_PurchaseOrder", "ETA_W");
            DropColumn("dbo.Tb_PO_PurchaseOrder", "ETD_E");
            DropColumn("dbo.Tb_PO_PurchaseOrder", "ETD_S");
            DropColumn("dbo.Tb_PO_PurchaseOrder", "ETD_W");
            DropColumn("dbo.Tb_LO_Logistic", "ETA_WS");
            DropColumn("dbo.Tb_LO_Logistic", "ETAWeek");
        }
    }
}
