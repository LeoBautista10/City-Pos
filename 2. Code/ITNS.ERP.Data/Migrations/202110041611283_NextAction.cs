namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class NextAction : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Tb_NA_NextAction",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Description = c.String(),
                        Completed = c.Boolean(nullable: false),
                        RequeridDate = c.DateTime(nullable: false),
                        CompletedDate = c.DateTime(),
                        Assigned_UserID = c.Int(nullable: false),
                        PurchaseOrderId = c.Int(),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                        Modified_User = c.Int(),
                        Modified_Date = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Tb_PO_PurchaseOrder", t => t.PurchaseOrderId)
                .ForeignKey("dbo.Tb_Admin_User", t => t.Assigned_UserID)
                .Index(t => t.Assigned_UserID)
                .Index(t => t.PurchaseOrderId);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_NA_NextAction", "Assigned_UserID", "dbo.Tb_Admin_User");
            DropForeignKey("dbo.Tb_NA_NextAction", "PurchaseOrderId", "dbo.Tb_PO_PurchaseOrder");
            DropIndex("dbo.Tb_NA_NextAction", new[] { "PurchaseOrderId" });
            DropIndex("dbo.Tb_NA_NextAction", new[] { "Assigned_UserID" });
            DropTable("dbo.Tb_NA_NextAction");
        }
    }
}
