namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class ERGEstructura_Adicional_Pedidos : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Tb_SA_Sale_ProjectGroupItem",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        SA_ProjectGroupId_FK = c.Int(nullable: false),
                        Name = c.String(nullable: false, maxLength: 600),
                        Cat_UnitOfMeasureId_FK = c.Int(nullable: false),
                        Quantity = c.Decimal(nullable: false, precision: 18, scale: 6),
                        CurrentQuantity = c.Decimal(nullable: false, precision: 18, scale: 6),
                        UnitPrice = c.Decimal(nullable: false, precision: 18, scale: 6),
                        SubTotal = c.Decimal(nullable: false, precision: 18, scale: 6),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                        Modified_User = c.Int(),
                        Modified_Date = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Tb_SA_Sale_ProjectGroup", t => t.SA_ProjectGroupId_FK)
                .ForeignKey("dbo.Tb_Cat_UnitOfMeasure", t => t.Cat_UnitOfMeasureId_FK)
                .Index(t => t.SA_ProjectGroupId_FK)
                .Index(t => t.Cat_UnitOfMeasureId_FK);
            
            CreateTable(
                "dbo.Tb_PiL_PickingListItem_ProjectGroupItem",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Pil_PickingListId_FK = c.Int(nullable: false),
                        SA_ProjectGroupItemId_FK = c.Int(nullable: false),
                        Quantity = c.Decimal(nullable: false, precision: 18, scale: 6),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                        Modified_User = c.Int(),
                        Modified_Date = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Tb_PiL_PickingList", t => t.Pil_PickingListId_FK)
                .ForeignKey("dbo.Tb_SA_Sale_ProjectGroupItem", t => t.SA_ProjectGroupItemId_FK)
                .Index(t => t.Pil_PickingListId_FK)
                .Index(t => t.SA_ProjectGroupItemId_FK);
            
            CreateTable(
                "dbo.Tb_SA_Sale_ProjectGroup",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        SA_SaleId_FK = c.Int(nullable: false),
                        Group = c.String(nullable: false, maxLength: 120),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                        Modified_User = c.Int(),
                        Modified_Date = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Tb_SA_Sale", t => t.SA_SaleId_FK)
                .Index(t => t.SA_SaleId_FK);
            
            CreateTable(
                "dbo.Tb_Sys_TypeSale",
                c => new
                    {
                        Id = c.Int(nullable: false),
                        Name = c.String(nullable: false, maxLength: 120),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                    })
                .PrimaryKey(t => t.Id);
            
            AddColumn("dbo.Tb_SA_Sale", "Sys_TypeSAleId_FK", c => c.Int());
            AddColumn("dbo.Tb_PiL_PickingListItem", "AlternateInvoiceText", c => c.Boolean(nullable: false));
            AddColumn("dbo.Tb_PiL_PickingListItem", "InvoiceText", c => c.String(nullable: false, maxLength: 300));
            AlterColumn("dbo.Tb_Cat_Article", "Name", c => c.String(nullable: false, maxLength: 300));
            CreateIndex("dbo.Tb_SA_Sale", "Sys_TypeSAleId_FK");
            AddForeignKey("dbo.Tb_SA_Sale", "Sys_TypeSAleId_FK", "dbo.Tb_Sys_TypeSale", "Id");
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_SA_Sale", "Sys_TypeSAleId_FK", "dbo.Tb_Sys_TypeSale");
            DropForeignKey("dbo.Tb_SA_Sale_ProjectGroupItem", "Cat_UnitOfMeasureId_FK", "dbo.Tb_Cat_UnitOfMeasure");
            DropForeignKey("dbo.Tb_SA_Sale_ProjectGroupItem", "SA_ProjectGroupId_FK", "dbo.Tb_SA_Sale_ProjectGroup");
            DropForeignKey("dbo.Tb_SA_Sale_ProjectGroup", "SA_SaleId_FK", "dbo.Tb_SA_Sale");
            DropForeignKey("dbo.Tb_PiL_PickingListItem_ProjectGroupItem", "SA_ProjectGroupItemId_FK", "dbo.Tb_SA_Sale_ProjectGroupItem");
            DropForeignKey("dbo.Tb_PiL_PickingListItem_ProjectGroupItem", "Pil_PickingListId_FK", "dbo.Tb_PiL_PickingList");
            DropIndex("dbo.Tb_SA_Sale_ProjectGroup", new[] { "SA_SaleId_FK" });
            DropIndex("dbo.Tb_PiL_PickingListItem_ProjectGroupItem", new[] { "SA_ProjectGroupItemId_FK" });
            DropIndex("dbo.Tb_PiL_PickingListItem_ProjectGroupItem", new[] { "Pil_PickingListId_FK" });
            DropIndex("dbo.Tb_SA_Sale_ProjectGroupItem", new[] { "Cat_UnitOfMeasureId_FK" });
            DropIndex("dbo.Tb_SA_Sale_ProjectGroupItem", new[] { "SA_ProjectGroupId_FK" });
            DropIndex("dbo.Tb_SA_Sale", new[] { "Sys_TypeSAleId_FK" });
            AlterColumn("dbo.Tb_Cat_Article", "Name", c => c.String(nullable: false, maxLength: 200));
            DropColumn("dbo.Tb_PiL_PickingListItem", "InvoiceText");
            DropColumn("dbo.Tb_PiL_PickingListItem", "AlternateInvoiceText");
            DropColumn("dbo.Tb_SA_Sale", "Sys_TypeSAleId_FK");
            DropTable("dbo.Tb_Sys_TypeSale");
            DropTable("dbo.Tb_SA_Sale_ProjectGroup");
            DropTable("dbo.Tb_PiL_PickingListItem_ProjectGroupItem");
            DropTable("dbo.Tb_SA_Sale_ProjectGroupItem");
        }
    }
}
