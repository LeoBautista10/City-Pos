namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class SBC_PagoServicios : DbMigration
    {
        public override void Up()
        {
            RenameTable(name: "dbo.Tb_Cat_SellerCenters", newName: "Tb_Cat_ExternalConnections");
            AddColumn("dbo.Tb_Cat_RetailTypeSale", "Cat_ExternalConnection_Id_FK", c => c.Int());
            AddColumn("dbo.Tb_Cat_RetailTypeSale", "TransaccionFee", c => c.Boolean(nullable: false));
            AddColumn("dbo.Tb_Cat_RetailTypeSale", "AmountTransaccionFee", c => c.Decimal(precision: 18, scale: 2));
            AddColumn("dbo.Tb_Cat_RetailTypeSale", "Cat_ArticleFeeId_FK", c => c.Int());
            AddColumn("dbo.Tb_SA_POSItems", "External_SKU", c => c.String(maxLength: 60));
            AddColumn("dbo.Tb_Cat_RetailCellPhoneMinutes", "TAE", c => c.Boolean(nullable: false));
            AddColumn("dbo.Tb_Cat_RetailCellPhoneMinutes", "Sku", c => c.String(maxLength: 20));
            AlterColumn("dbo.Tb_SA_POSItems", "PhoneNumber", c => c.String(maxLength: 120));
            CreateIndex("dbo.Tb_Cat_RetailTypeSale", "Cat_ExternalConnection_Id_FK");
            CreateIndex("dbo.Tb_Cat_RetailTypeSale", "Cat_ArticleFeeId_FK");
            AddForeignKey("dbo.Tb_Cat_RetailTypeSale", "Cat_ArticleFeeId_FK", "dbo.Tb_Cat_Article", "Id");
            AddForeignKey("dbo.Tb_Cat_RetailTypeSale", "Cat_ExternalConnection_Id_FK", "dbo.Tb_Cat_ExternalConnections", "Id");
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_Cat_RetailTypeSale", "Cat_ExternalConnection_Id_FK", "dbo.Tb_Cat_ExternalConnections");
            DropForeignKey("dbo.Tb_Cat_RetailTypeSale", "Cat_ArticleFeeId_FK", "dbo.Tb_Cat_Article");
            DropIndex("dbo.Tb_Cat_RetailTypeSale", new[] { "Cat_ArticleFeeId_FK" });
            DropIndex("dbo.Tb_Cat_RetailTypeSale", new[] { "Cat_ExternalConnection_Id_FK" });
            AlterColumn("dbo.Tb_SA_POSItems", "PhoneNumber", c => c.String(maxLength: 10));
            DropColumn("dbo.Tb_Cat_RetailCellPhoneMinutes", "Sku");
            DropColumn("dbo.Tb_Cat_RetailCellPhoneMinutes", "TAE");
            DropColumn("dbo.Tb_SA_POSItems", "External_SKU");
            DropColumn("dbo.Tb_Cat_RetailTypeSale", "Cat_ArticleFeeId_FK");
            DropColumn("dbo.Tb_Cat_RetailTypeSale", "AmountTransaccionFee");
            DropColumn("dbo.Tb_Cat_RetailTypeSale", "TransaccionFee");
            DropColumn("dbo.Tb_Cat_RetailTypeSale", "Cat_ExternalConnection_Id_FK");
            RenameTable(name: "dbo.Tb_Cat_ExternalConnections", newName: "Tb_Cat_SellerCenters");
        }
    }
}
