namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class Vales : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Tb_Val_Vales",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Folio = c.Int(nullable: false),
                        Cat_ProviderId_FK = c.Int(),
                        PO_PurchaseOrderId_FK = c.Int(),
                        PIC_PickingListId_FK = c.Int(),
                        Comments = c.String(),
                        Ammount = c.Decimal(precision: 18, scale: 6),
                        Status = c.Int(nullable: false),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                        Modified_User = c.Int(),
                        Modified_Date = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Tb_PiL_PickingList", t => t.PIC_PickingListId_FK)
                .ForeignKey("dbo.Tb_Cat_Provider", t => t.Cat_ProviderId_FK)
                .ForeignKey("dbo.Tb_PO_PurchaseOrder", t => t.PO_PurchaseOrderId_FK)
                .Index(t => t.Cat_ProviderId_FK)
                .Index(t => t.PO_PurchaseOrderId_FK)
                .Index(t => t.PIC_PickingListId_FK);
            
            AddColumn("dbo.Tb_Bk_Transaction", "Val_ValeId_FK", c => c.Int());
            CreateIndex("dbo.Tb_Bk_Transaction", "Val_ValeId_FK");
            AddForeignKey("dbo.Tb_Bk_Transaction", "Val_ValeId_FK", "dbo.Tb_Val_Vales", "Id");
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_Bk_Transaction", "Val_ValeId_FK", "dbo.Tb_Val_Vales");
            DropForeignKey("dbo.Tb_Val_Vales", "PO_PurchaseOrderId_FK", "dbo.Tb_PO_PurchaseOrder");
            DropForeignKey("dbo.Tb_Val_Vales", "Cat_ProviderId_FK", "dbo.Tb_Cat_Provider");
            DropForeignKey("dbo.Tb_Val_Vales", "PIC_PickingListId_FK", "dbo.Tb_PiL_PickingList");
            DropIndex("dbo.Tb_Val_Vales", new[] { "PIC_PickingListId_FK" });
            DropIndex("dbo.Tb_Val_Vales", new[] { "PO_PurchaseOrderId_FK" });
            DropIndex("dbo.Tb_Val_Vales", new[] { "Cat_ProviderId_FK" });
            DropIndex("dbo.Tb_Bk_Transaction", new[] { "Val_ValeId_FK" });
            DropColumn("dbo.Tb_Bk_Transaction", "Val_ValeId_FK");
            DropTable("dbo.Tb_Val_Vales");
        }
    }
}
