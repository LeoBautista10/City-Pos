namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class New_Table_LogisticOS : DbMigration
    {
        public override void Up()
        {
            DropForeignKey("dbo.Tb_LO_Logistic", "DES_CityId_FK", "dbo.Tb_Cat_City");
            DropIndex("dbo.Tb_LO_Logistic", new[] { "DES_CityId_FK" });
            CreateTable(
                "dbo.Tb_LO_DesPik",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Logistic_DestinyId_FK = c.Int(nullable: false),
                        PIK_PickingListId_FK = c.Int(nullable: false),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                        Modified_User = c.Int(),
                        Modified_Date = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Tb_LO_Destiny", t => t.Logistic_DestinyId_FK)
                .ForeignKey("dbo.Tb_PiL_PickingList", t => t.PIK_PickingListId_FK)
                .Index(t => t.Logistic_DestinyId_FK)
                .Index(t => t.PIK_PickingListId_FK);
            
            CreateTable(
                "dbo.Tb_LO_Destiny",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Log_LogisticId_FK = c.Int(nullable: false),
                        WHS_WarehouseId_FK = c.Int(),
                        IsWarehouse = c.Boolean(),
                        DES_CityId_FK = c.Int(),
                        DES_Street = c.String(maxLength: 120),
                        DES_OutdoorNumber = c.String(maxLength: 10),
                        DES_InteriorNumber = c.String(maxLength: 10),
                        DES_ReferenceStreet = c.String(maxLength: 300),
                        DES_Colony = c.String(maxLength: 120),
                        DES_PostalCode = c.String(maxLength: 10),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                        Modified_User = c.Int(),
                        Modified_Date = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Tb_Cat_City", t => t.DES_CityId_FK)
                .ForeignKey("dbo.Tb_LO_Logistic", t => t.Log_LogisticId_FK)
                .ForeignKey("dbo.Tb_WHS_Warehouse", t => t.WHS_WarehouseId_FK)
                .Index(t => t.Log_LogisticId_FK)
                .Index(t => t.WHS_WarehouseId_FK)
                .Index(t => t.DES_CityId_FK);
            
            CreateTable(
                "dbo.Tb_LO_DesTrans",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Logistic_DestinyId_FK = c.Int(nullable: false),
                        TransferId_FK = c.Int(nullable: false),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                        Modified_User = c.Int(),
                        Modified_Date = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Tb_LO_Destiny", t => t.Logistic_DestinyId_FK)
                .ForeignKey("dbo.Tb_Tran_Transfer", t => t.TransferId_FK)
                .Index(t => t.Logistic_DestinyId_FK)
                .Index(t => t.TransferId_FK);
            
            AddColumn("dbo.Tb_LO_Logistic", "OR_WarehouseId_FK", c => c.Int());
            AddColumn("dbo.Tb_LO_Logistic", "Qyt_Box", c => c.Decimal(precision: 18, scale: 6));
            AddColumn("dbo.Tb_LO_Logistic", "UM_SAT", c => c.String(maxLength: 300));
            DropColumn("dbo.Tb_LO_Logistic", "DES_CityId_FK");
            DropColumn("dbo.Tb_LO_Logistic", "DES_Street");
            DropColumn("dbo.Tb_LO_Logistic", "DES_OutdoorNumber");
            DropColumn("dbo.Tb_LO_Logistic", "DES_InteriorNumber");
            DropColumn("dbo.Tb_LO_Logistic", "DES_ReferenceStreet");
            DropColumn("dbo.Tb_LO_Logistic", "DES_Colony");
            DropColumn("dbo.Tb_LO_Logistic", "DES_PostalCode");
        }
        
        public override void Down()
        {
            AddColumn("dbo.Tb_LO_Logistic", "DES_PostalCode", c => c.String(maxLength: 10));
            AddColumn("dbo.Tb_LO_Logistic", "DES_Colony", c => c.String(maxLength: 120));
            AddColumn("dbo.Tb_LO_Logistic", "DES_ReferenceStreet", c => c.String(maxLength: 300));
            AddColumn("dbo.Tb_LO_Logistic", "DES_InteriorNumber", c => c.String(maxLength: 10));
            AddColumn("dbo.Tb_LO_Logistic", "DES_OutdoorNumber", c => c.String(maxLength: 10));
            AddColumn("dbo.Tb_LO_Logistic", "DES_Street", c => c.String(maxLength: 120));
            AddColumn("dbo.Tb_LO_Logistic", "DES_CityId_FK", c => c.Int());
            DropForeignKey("dbo.Tb_LO_DesPik", "PIK_PickingListId_FK", "dbo.Tb_PiL_PickingList");
            DropForeignKey("dbo.Tb_LO_DesPik", "Logistic_DestinyId_FK", "dbo.Tb_LO_Destiny");
            DropForeignKey("dbo.Tb_LO_Destiny", "WHS_WarehouseId_FK", "dbo.Tb_WHS_Warehouse");
            DropForeignKey("dbo.Tb_LO_Destiny", "Log_LogisticId_FK", "dbo.Tb_LO_Logistic");
            DropForeignKey("dbo.Tb_LO_Destiny", "DES_CityId_FK", "dbo.Tb_Cat_City");
            DropForeignKey("dbo.Tb_LO_DesTrans", "TransferId_FK", "dbo.Tb_Tran_Transfer");
            DropForeignKey("dbo.Tb_LO_DesTrans", "Logistic_DestinyId_FK", "dbo.Tb_LO_Destiny");
            DropIndex("dbo.Tb_LO_DesTrans", new[] { "TransferId_FK" });
            DropIndex("dbo.Tb_LO_DesTrans", new[] { "Logistic_DestinyId_FK" });
            DropIndex("dbo.Tb_LO_Destiny", new[] { "DES_CityId_FK" });
            DropIndex("dbo.Tb_LO_Destiny", new[] { "WHS_WarehouseId_FK" });
            DropIndex("dbo.Tb_LO_Destiny", new[] { "Log_LogisticId_FK" });
            DropIndex("dbo.Tb_LO_DesPik", new[] { "PIK_PickingListId_FK" });
            DropIndex("dbo.Tb_LO_DesPik", new[] { "Logistic_DestinyId_FK" });
            DropColumn("dbo.Tb_LO_Logistic", "UM_SAT");
            DropColumn("dbo.Tb_LO_Logistic", "Qyt_Box");
            DropColumn("dbo.Tb_LO_Logistic", "OR_WarehouseId_FK");
            DropTable("dbo.Tb_LO_DesTrans");
            DropTable("dbo.Tb_LO_Destiny");
            DropTable("dbo.Tb_LO_DesPik");
            CreateIndex("dbo.Tb_LO_Logistic", "DES_CityId_FK");
            AddForeignKey("dbo.Tb_LO_Logistic", "DES_CityId_FK", "dbo.Tb_Cat_City", "Id");
        }
    }
}
