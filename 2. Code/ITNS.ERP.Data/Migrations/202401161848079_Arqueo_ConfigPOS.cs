namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class Arqueo_ConfigPOS : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Tb_POS_Arqueos",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        WHS_WarehouseId_FK = c.Int(nullable: false),
                        Folio = c.Int(nullable: false),
                        Postponed = c.Int(nullable: false),
                        Cash = c.Decimal(nullable: false, precision: 18, scale: 6),
                        Voucher = c.Decimal(nullable: false, precision: 18, scale: 6),
                        Credit = c.Decimal(nullable: false, precision: 18, scale: 6),
                        Withdrawal = c.Decimal(nullable: false, precision: 18, scale: 6),
                        Total = c.Decimal(nullable: false, precision: 18, scale: 6),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                        Modified_User = c.Int(),
                        Modified_Date = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Tb_WHS_Warehouse", t => t.WHS_WarehouseId_FK)
                .Index(t => t.WHS_WarehouseId_FK);
            
            CreateTable(
                "dbo.Tb_POS_Withdrawal",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        WHS_WarehouseId_FK = c.Int(nullable: false),
                        Folio = c.Int(nullable: false),
                        Total = c.Decimal(nullable: false, precision: 18, scale: 6),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                        Modified_User = c.Int(),
                        Modified_Date = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Tb_WHS_Warehouse", t => t.WHS_WarehouseId_FK)
                .Index(t => t.WHS_WarehouseId_FK);
            
            CreateTable(
                "dbo.Tb_Cat_CompanyConfigPOS",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Cat_CompanyId_FK = c.Int(nullable: false),
                        Arq_Postponed = c.Int(nullable: false),
                        Arq_Time1 = c.String(nullable: false),
                        Arq_Time2 = c.String(nullable: false),
                        Arq_Time3 = c.String(nullable: false),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                        Modified_User = c.Int(),
                        Modified_Date = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Tb_Cat_Company", t => t.Cat_CompanyId_FK)
                .Index(t => t.Cat_CompanyId_FK);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_Cat_CompanyConfigPOS", "Cat_CompanyId_FK", "dbo.Tb_Cat_Company");
            DropForeignKey("dbo.Tb_POS_Withdrawal", "WHS_WarehouseId_FK", "dbo.Tb_WHS_Warehouse");
            DropForeignKey("dbo.Tb_POS_Arqueos", "WHS_WarehouseId_FK", "dbo.Tb_WHS_Warehouse");
            DropIndex("dbo.Tb_Cat_CompanyConfigPOS", new[] { "Cat_CompanyId_FK" });
            DropIndex("dbo.Tb_POS_Withdrawal", new[] { "WHS_WarehouseId_FK" });
            DropIndex("dbo.Tb_POS_Arqueos", new[] { "WHS_WarehouseId_FK" });
            DropTable("dbo.Tb_Cat_CompanyConfigPOS");
            DropTable("dbo.Tb_POS_Withdrawal");
            DropTable("dbo.Tb_POS_Arqueos");
        }
    }
}
