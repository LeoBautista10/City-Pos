namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class JSM_Tb_PO_PurchaseOrder_Cat_Region_DestinationIdOPTIONAL : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_PO_PurchaseOrder", "Cat_Region_DestinationId", c => c.Int());
            CreateIndex("dbo.Tb_PO_PurchaseOrder", "Cat_Region_DestinationId");
            AddForeignKey("dbo.Tb_PO_PurchaseOrder", "Cat_Region_DestinationId", "dbo.Tb_Cat_Region_Destination", "Id");
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_PO_PurchaseOrder", "Cat_Region_DestinationId", "dbo.Tb_Cat_Region_Destination");
            DropIndex("dbo.Tb_PO_PurchaseOrder", new[] { "Cat_Region_DestinationId" });
            DropColumn("dbo.Tb_PO_PurchaseOrder", "Cat_Region_DestinationId");
        }
    }
}
