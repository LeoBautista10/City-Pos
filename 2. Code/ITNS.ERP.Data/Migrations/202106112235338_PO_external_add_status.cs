namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class PO_external_add_status : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_PO_PurchaseOrderExternal", "UserReject_ClosePO", c => c.Int());
            AddColumn("dbo.Tb_PO_PurchaseOrderExternal", "DateReject_ClosePO", c => c.DateTime());
            AddColumn("dbo.Tb_PO_PurchaseOrderExternal", "Sys_StatusId_FK", c => c.Int());
            CreateIndex("dbo.Tb_PO_PurchaseOrderExternal", "Sys_StatusId_FK");
            AddForeignKey("dbo.Tb_PO_PurchaseOrderExternal", "Sys_StatusId_FK", "dbo.Tb_Sys_PurchaseStatus", "Id");
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_PO_PurchaseOrderExternal", "Sys_StatusId_FK", "dbo.Tb_Sys_PurchaseStatus");
            DropIndex("dbo.Tb_PO_PurchaseOrderExternal", new[] { "Sys_StatusId_FK" });
            DropColumn("dbo.Tb_PO_PurchaseOrderExternal", "Sys_StatusId_FK");
            DropColumn("dbo.Tb_PO_PurchaseOrderExternal", "DateReject_ClosePO");
            DropColumn("dbo.Tb_PO_PurchaseOrderExternal", "UserReject_ClosePO");
        }
    }
}
