namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class MassTransfer_TypeAndProduct : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Tb_Sys_TypeMassTransfer",
                c => new
                    {
                        Id = c.Int(nullable: false),
                        Name = c.String(nullable: false, maxLength: 120),
                        Active = c.Boolean(nullable: false),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                        Modified_User = c.Int(),
                        Modified_Date = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id);
            
            CreateTable(
                "dbo.Tb_Sys_TypeProductMassTransfer",
                c => new
                    {
                        Id = c.Int(nullable: false),
                        Name = c.String(nullable: false, maxLength: 120),
                        Active = c.Boolean(nullable: false),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                        Modified_User = c.Int(),
                        Modified_Date = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id);
            
            AddColumn("dbo.Tb_Tran_MassTransferItem", "Sys_TypeProductMassTransferId_FK", c => c.Int(nullable: false));
            AddColumn("dbo.Tb_Tran_MassTransfer", "Sys_TypeMassTransferId_FK", c => c.Int(nullable: false));
            AddColumn("dbo.Tb_Tran_MassTransfer", "Cat_ProviderId_FK", c => c.Int());
            AddColumn("dbo.Tb_Tran_MassTransfer", "TrackingNumber", c => c.String());
            AddColumn("dbo.Tb_Cat_CompanyConfigPOS", "MassTransferDay", c => c.Int(nullable: false));
            CreateIndex("dbo.Tb_Tran_MassTransferItem", "Sys_TypeProductMassTransferId_FK");
            CreateIndex("dbo.Tb_Tran_MassTransfer", "Sys_TypeMassTransferId_FK");
            CreateIndex("dbo.Tb_Tran_MassTransfer", "Cat_ProviderId_FK");
            AddForeignKey("dbo.Tb_Tran_MassTransfer", "Cat_ProviderId_FK", "dbo.Tb_Cat_Provider", "Id");
            AddForeignKey("dbo.Tb_Tran_MassTransfer", "Sys_TypeMassTransferId_FK", "dbo.Tb_Sys_TypeMassTransfer", "Id");
            AddForeignKey("dbo.Tb_Tran_MassTransferItem", "Sys_TypeProductMassTransferId_FK", "dbo.Tb_Sys_TypeProductMassTransfer", "Id");
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_Tran_MassTransferItem", "Sys_TypeProductMassTransferId_FK", "dbo.Tb_Sys_TypeProductMassTransfer");
            DropForeignKey("dbo.Tb_Tran_MassTransfer", "Sys_TypeMassTransferId_FK", "dbo.Tb_Sys_TypeMassTransfer");
            DropForeignKey("dbo.Tb_Tran_MassTransfer", "Cat_ProviderId_FK", "dbo.Tb_Cat_Provider");
            DropIndex("dbo.Tb_Tran_MassTransfer", new[] { "Cat_ProviderId_FK" });
            DropIndex("dbo.Tb_Tran_MassTransfer", new[] { "Sys_TypeMassTransferId_FK" });
            DropIndex("dbo.Tb_Tran_MassTransferItem", new[] { "Sys_TypeProductMassTransferId_FK" });
            DropColumn("dbo.Tb_Cat_CompanyConfigPOS", "MassTransferDay");
            DropColumn("dbo.Tb_Tran_MassTransfer", "TrackingNumber");
            DropColumn("dbo.Tb_Tran_MassTransfer", "Cat_ProviderId_FK");
            DropColumn("dbo.Tb_Tran_MassTransfer", "Sys_TypeMassTransferId_FK");
            DropColumn("dbo.Tb_Tran_MassTransferItem", "Sys_TypeProductMassTransferId_FK");
            DropTable("dbo.Tb_Sys_TypeProductMassTransfer");
            DropTable("dbo.Tb_Sys_TypeMassTransfer");
        }
    }
}
