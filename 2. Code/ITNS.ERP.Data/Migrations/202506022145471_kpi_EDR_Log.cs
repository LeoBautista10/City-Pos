namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class kpi_EDR_Log : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Tb_Kpi_EDR_Log",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Date_MY = c.DateTime(nullable: false),
                        CompanyId_FK = c.Int(nullable: false),
                        War_WarehouseId_FK = c.Int(nullable: false),
                        TypeEDR = c.Int(nullable: false),
                        Sys_RetailTypeSaleId_FK = c.Int(),
                        Cat_SubGroupId_FK = c.Int(),
                        Cat_ThirdGroupId_FK = c.Int(),
                        Cat_TypeInvoiceProviderId_FK = c.Int(),
                        Total = c.Decimal(nullable: false, precision: 18, scale: 6),
                        TotalAV = c.Decimal(nullable: false, precision: 18, scale: 6),
                        TotalOC = c.Decimal(nullable: false, precision: 18, scale: 6),
                        Quantity = c.Decimal(precision: 18, scale: 6),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                        Modified_User = c.Int(),
                        Modified_Date = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Tb_WHS_Warehouse", t => t.War_WarehouseId_FK)
                .ForeignKey("dbo.Tb_Cat_Company", t => t.CompanyId_FK)
                .ForeignKey("dbo.Tb_Cat_RetailTypeSale", t => t.Sys_RetailTypeSaleId_FK)
                .ForeignKey("dbo.Tb_Cat_SubGroup", t => t.Cat_SubGroupId_FK)
                .ForeignKey("dbo.Tb_Cat_ThirdGroup", t => t.Cat_ThirdGroupId_FK)
                .ForeignKey("dbo.Tb_Sys_TypeInvoiceProvider", t => t.Cat_TypeInvoiceProviderId_FK)
                .Index(t => t.CompanyId_FK)
                .Index(t => t.War_WarehouseId_FK)
                .Index(t => t.Sys_RetailTypeSaleId_FK)
                .Index(t => t.Cat_SubGroupId_FK)
                .Index(t => t.Cat_ThirdGroupId_FK)
                .Index(t => t.Cat_TypeInvoiceProviderId_FK);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_Kpi_EDR_Log", "Cat_TypeInvoiceProviderId_FK", "dbo.Tb_Sys_TypeInvoiceProvider");
            DropForeignKey("dbo.Tb_Kpi_EDR_Log", "Cat_ThirdGroupId_FK", "dbo.Tb_Cat_ThirdGroup");
            DropForeignKey("dbo.Tb_Kpi_EDR_Log", "Cat_SubGroupId_FK", "dbo.Tb_Cat_SubGroup");
            DropForeignKey("dbo.Tb_Kpi_EDR_Log", "Sys_RetailTypeSaleId_FK", "dbo.Tb_Cat_RetailTypeSale");
            DropForeignKey("dbo.Tb_Kpi_EDR_Log", "CompanyId_FK", "dbo.Tb_Cat_Company");
            DropForeignKey("dbo.Tb_Kpi_EDR_Log", "War_WarehouseId_FK", "dbo.Tb_WHS_Warehouse");
            DropIndex("dbo.Tb_Kpi_EDR_Log", new[] { "Cat_TypeInvoiceProviderId_FK" });
            DropIndex("dbo.Tb_Kpi_EDR_Log", new[] { "Cat_ThirdGroupId_FK" });
            DropIndex("dbo.Tb_Kpi_EDR_Log", new[] { "Cat_SubGroupId_FK" });
            DropIndex("dbo.Tb_Kpi_EDR_Log", new[] { "Sys_RetailTypeSaleId_FK" });
            DropIndex("dbo.Tb_Kpi_EDR_Log", new[] { "War_WarehouseId_FK" });
            DropIndex("dbo.Tb_Kpi_EDR_Log", new[] { "CompanyId_FK" });
            DropTable("dbo.Tb_Kpi_EDR_Log");
        }
    }
}
