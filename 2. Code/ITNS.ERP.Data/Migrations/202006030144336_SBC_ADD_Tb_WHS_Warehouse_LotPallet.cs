namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class SBC_ADD_Tb_WHS_Warehouse_LotPallet : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Tb_WHS_Warehouse_LotPallet",
                c => new
                    {
                        Warehouse_LotId_FK = c.Int(nullable: false),
                        Cat_UnitOfMeasureId_FK = c.Int(nullable: false),
                        Quantity = c.Decimal(nullable: false, precision: 18, scale: 6),
                        InvoiceDate = c.DateTime(nullable: false),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                        Modified_User = c.Int(),
                        Modified_Date = c.DateTime(),
                    })
                .PrimaryKey(t => t.Warehouse_LotId_FK)
                .ForeignKey("dbo.Tb_WHS_Warehouse_Lot", t => t.Warehouse_LotId_FK)
                .Index(t => t.Warehouse_LotId_FK);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_WHS_Warehouse_LotPallet", "Warehouse_LotId_FK", "dbo.Tb_WHS_Warehouse_Lot");
            DropIndex("dbo.Tb_WHS_Warehouse_LotPallet", new[] { "Warehouse_LotId_FK" });
            DropTable("dbo.Tb_WHS_Warehouse_LotPallet");
        }
    }
}
