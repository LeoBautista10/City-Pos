namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class SBC_Tb_SA_POSItemsLot : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Tb_SA_POSItemsLot",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        SA_POSItemsId_FK = c.Int(nullable: false),
                        WHS_LotItemId_FK = c.Int(nullable: false),
                        Quantity = c.Decimal(nullable: false, precision: 18, scale: 6),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                        Modified_User = c.Int(),
                        Modified_Date = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Tb_SA_POSItems", t => t.SA_POSItemsId_FK)
                .ForeignKey("dbo.Tb_WHS_Warehouse_LotItem", t => t.WHS_LotItemId_FK)
                .Index(t => t.SA_POSItemsId_FK)
                .Index(t => t.WHS_LotItemId_FK);
            
            AddColumn("dbo.Tb_SA_POSItems", "Quantity", c => c.Decimal(nullable: false, precision: 18, scale: 6));
            DropColumn("dbo.Tb_SA_POSItems", "Amount");
        }
        
        public override void Down()
        {
            AddColumn("dbo.Tb_SA_POSItems", "Amount", c => c.Int(nullable: false));
            DropForeignKey("dbo.Tb_SA_POSItemsLot", "WHS_LotItemId_FK", "dbo.Tb_WHS_Warehouse_LotItem");
            DropForeignKey("dbo.Tb_SA_POSItemsLot", "SA_POSItemsId_FK", "dbo.Tb_SA_POSItems");
            DropIndex("dbo.Tb_SA_POSItemsLot", new[] { "WHS_LotItemId_FK" });
            DropIndex("dbo.Tb_SA_POSItemsLot", new[] { "SA_POSItemsId_FK" });
            DropColumn("dbo.Tb_SA_POSItems", "Quantity");
            DropTable("dbo.Tb_SA_POSItemsLot");
        }
    }
}
