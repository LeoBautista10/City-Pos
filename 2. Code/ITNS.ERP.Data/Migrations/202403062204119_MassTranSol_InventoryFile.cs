namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class MassTranSol_InventoryFile : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Tb_Inv_InventoryFile",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        InventoryId_FK = c.Int(nullable: false),
                        Name = c.String(nullable: false),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                        Modified_User = c.Int(),
                        Modified_Date = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Tb_Inv_Inventory", t => t.InventoryId_FK)
                .Index(t => t.InventoryId_FK);
            
            CreateTable(
                "dbo.Tb_Tran_MassTransferItemSol",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Tran_MassTransferId_FK = c.Int(nullable: false),
                        Cat_ArticleId_FK = c.Int(nullable: false),
                        Sys_TypeProductMassTransferId_FK = c.Int(nullable: false),
                        Quantity = c.Decimal(nullable: false, precision: 18, scale: 6),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                        Modified_User = c.Int(),
                        Modified_Date = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Tb_Cat_Article", t => t.Cat_ArticleId_FK)
                .ForeignKey("dbo.Tb_Tran_MassTransfer", t => t.Tran_MassTransferId_FK)
                .ForeignKey("dbo.Tb_Sys_TypeProductMassTransfer", t => t.Sys_TypeProductMassTransferId_FK)
                .Index(t => t.Tran_MassTransferId_FK)
                .Index(t => t.Cat_ArticleId_FK)
                .Index(t => t.Sys_TypeProductMassTransferId_FK);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_Tran_MassTransferItemSol", "Sys_TypeProductMassTransferId_FK", "dbo.Tb_Sys_TypeProductMassTransfer");
            DropForeignKey("dbo.Tb_Tran_MassTransferItemSol", "Tran_MassTransferId_FK", "dbo.Tb_Tran_MassTransfer");
            DropForeignKey("dbo.Tb_Tran_MassTransferItemSol", "Cat_ArticleId_FK", "dbo.Tb_Cat_Article");
            DropForeignKey("dbo.Tb_Inv_InventoryFile", "InventoryId_FK", "dbo.Tb_Inv_Inventory");
            DropIndex("dbo.Tb_Tran_MassTransferItemSol", new[] { "Sys_TypeProductMassTransferId_FK" });
            DropIndex("dbo.Tb_Tran_MassTransferItemSol", new[] { "Cat_ArticleId_FK" });
            DropIndex("dbo.Tb_Tran_MassTransferItemSol", new[] { "Tran_MassTransferId_FK" });
            DropIndex("dbo.Tb_Inv_InventoryFile", new[] { "InventoryId_FK" });
            DropTable("dbo.Tb_Tran_MassTransferItemSol");
            DropTable("dbo.Tb_Inv_InventoryFile");
        }
    }
}
