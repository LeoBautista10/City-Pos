namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class SBC_Log_Sync_SellerCenters : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Tb_Log_SyncSellerCenter",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Cat_CompanyId_FK = c.Int(nullable: false),
                        Cat_SellerCenterId_FK = c.Int(nullable: false),
                        OrderFolio = c.String(maxLength: 125),
                        AddModify = c.Boolean(nullable: false),
                        OperationSuccessful = c.Boolean(nullable: false),
                        Comments = c.String(maxLength: 300),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                        Modified_User = c.Int(),
                        Modified_Date = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Tb_Cat_Company", t => t.Cat_CompanyId_FK)
                .ForeignKey("dbo.Tb_Cat_SellerCenters", t => t.Cat_SellerCenterId_FK)
                .Index(t => t.Cat_CompanyId_FK)
                .Index(t => t.Cat_SellerCenterId_FK);
            
            CreateTable(
                "dbo.Tb_Log_SyncSellerCenterItem",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        LogSellerCenterId_FK = c.Int(nullable: false),
                        OrderItemId = c.String(maxLength: 125),
                        SKU = c.String(nullable: false, maxLength: 250),
                        OperationSuccessful = c.Boolean(nullable: false),
                        Comments = c.String(maxLength: 300),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                        Modified_User = c.Int(),
                        Modified_Date = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Tb_Log_SyncSellerCenter", t => t.LogSellerCenterId_FK)
                .Index(t => t.LogSellerCenterId_FK);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_Log_SyncSellerCenter", "Cat_SellerCenterId_FK", "dbo.Tb_Cat_SellerCenters");
            DropForeignKey("dbo.Tb_Log_SyncSellerCenterItem", "LogSellerCenterId_FK", "dbo.Tb_Log_SyncSellerCenter");
            DropForeignKey("dbo.Tb_Log_SyncSellerCenter", "Cat_CompanyId_FK", "dbo.Tb_Cat_Company");
            DropIndex("dbo.Tb_Log_SyncSellerCenterItem", new[] { "LogSellerCenterId_FK" });
            DropIndex("dbo.Tb_Log_SyncSellerCenter", new[] { "Cat_SellerCenterId_FK" });
            DropIndex("dbo.Tb_Log_SyncSellerCenter", new[] { "Cat_CompanyId_FK" });
            DropTable("dbo.Tb_Log_SyncSellerCenterItem");
            DropTable("dbo.Tb_Log_SyncSellerCenter");
        }
    }
}
