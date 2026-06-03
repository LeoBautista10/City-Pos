namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class ArqueoItem : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Tb_POS_ArqueoItem",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        POS_ArqueosId_FK = c.Int(nullable: false),
                        Cat_RetailPaymentMethodId_FK = c.Int(nullable: false),
                        Total = c.Decimal(nullable: false, precision: 18, scale: 6),
                        TotalSystem = c.Decimal(nullable: false, precision: 18, scale: 6),
                        ExchangeRate = c.Decimal(nullable: false, precision: 18, scale: 6),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                        Modified_User = c.Int(),
                        Modified_Date = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Tb_POS_Arqueos", t => t.POS_ArqueosId_FK)
                .ForeignKey("dbo.Tb_Cat_RetailPaymentMethod", t => t.Cat_RetailPaymentMethodId_FK)
                .Index(t => t.POS_ArqueosId_FK)
                .Index(t => t.Cat_RetailPaymentMethodId_FK);
            
            DropColumn("dbo.Tb_POS_Arqueos", "Cash");
            DropColumn("dbo.Tb_POS_Arqueos", "Voucher");
            DropColumn("dbo.Tb_POS_Arqueos", "Credit");
            DropColumn("dbo.Tb_POS_Arqueos", "Dolar");
            DropColumn("dbo.Tb_POS_Arqueos", "ExchangeRate");
        }
        
        public override void Down()
        {
            AddColumn("dbo.Tb_POS_Arqueos", "ExchangeRate", c => c.Decimal(nullable: false, precision: 18, scale: 6));
            AddColumn("dbo.Tb_POS_Arqueos", "Dolar", c => c.Decimal(nullable: false, precision: 18, scale: 6));
            AddColumn("dbo.Tb_POS_Arqueos", "Credit", c => c.Decimal(nullable: false, precision: 18, scale: 6));
            AddColumn("dbo.Tb_POS_Arqueos", "Voucher", c => c.Decimal(nullable: false, precision: 18, scale: 6));
            AddColumn("dbo.Tb_POS_Arqueos", "Cash", c => c.Decimal(nullable: false, precision: 18, scale: 6));
            DropForeignKey("dbo.Tb_POS_ArqueoItem", "Cat_RetailPaymentMethodId_FK", "dbo.Tb_Cat_RetailPaymentMethod");
            DropForeignKey("dbo.Tb_POS_ArqueoItem", "POS_ArqueosId_FK", "dbo.Tb_POS_Arqueos");
            DropIndex("dbo.Tb_POS_ArqueoItem", new[] { "Cat_RetailPaymentMethodId_FK" });
            DropIndex("dbo.Tb_POS_ArqueoItem", new[] { "POS_ArqueosId_FK" });
            DropTable("dbo.Tb_POS_ArqueoItem");
        }
    }
}
