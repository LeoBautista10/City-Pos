namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class ThirdGroup_BoxCut_Arqueo : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Tb_POS_BoxCut",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        WHS_WarehouseId_FK = c.Int(nullable: false),
                        Folio = c.Int(nullable: false),
                        Difference = c.Decimal(nullable: false, precision: 18, scale: 6),
                        Complet = c.Boolean(nullable: false),
                        Status = c.Int(nullable: false),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                        Modified_User = c.Int(),
                        Modified_Date = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Tb_Admin_User", t => t.Created_User)
                .ForeignKey("dbo.Tb_WHS_Warehouse", t => t.WHS_WarehouseId_FK)
                .Index(t => t.WHS_WarehouseId_FK)
                .Index(t => t.Created_User);
            
            CreateTable(
                "dbo.Tb_POS_BoxCutItem",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        POS_BoxCutId_FK = c.Int(nullable: false),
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
                .ForeignKey("dbo.Tb_POS_BoxCut", t => t.POS_BoxCutId_FK)
                .ForeignKey("dbo.Tb_Cat_RetailPaymentMethod", t => t.Cat_RetailPaymentMethodId_FK)
                .Index(t => t.POS_BoxCutId_FK)
                .Index(t => t.Cat_RetailPaymentMethodId_FK);
            
            CreateTable(
                "dbo.Tb_Cat_ThirdGroup",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Cat_SubGroupId_FK = c.Int(nullable: false),
                        Auditoria = c.Boolean(nullable: false),
                        Result = c.Boolean(nullable: false),
                        Cat_CompanyId_FK = c.Int(nullable: false),
                        Code = c.String(nullable: false, maxLength: 20),
                        Name = c.String(nullable: false, maxLength: 120),
                        Description = c.String(maxLength: 300),
                        Active = c.Boolean(nullable: false),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                        Modified_User = c.Int(),
                        Modified_Date = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Tb_Cat_Company", t => t.Cat_CompanyId_FK)
                .ForeignKey("dbo.Tb_Cat_SubGroup", t => t.Cat_SubGroupId_FK)
                .Index(t => t.Cat_SubGroupId_FK)
                .Index(t => new { t.Cat_CompanyId_FK, t.Code }, unique: true);
            
            AddColumn("dbo.Tb_Cat_Article", "Cat_ThirdGroupId_FK", c => c.Int());
            AddColumn("dbo.Tb_POS_Arqueos", "Dolar", c => c.Decimal(nullable: false, precision: 18, scale: 6));
            AddColumn("dbo.Tb_POS_Arqueos", "ExchangeRate", c => c.Decimal(nullable: false, precision: 18, scale: 6));
            AddColumn("dbo.Tb_POS_Arqueos", "Complet", c => c.Boolean(nullable: false));
            AddColumn("dbo.Tb_Cat_SubGroup", "Auditoria", c => c.Boolean(nullable: false));
            AddColumn("dbo.Tb_Cat_SubGroup", "Result", c => c.Boolean(nullable: false));
            AddColumn("dbo.Tb_Cat_Group", "Auditoria", c => c.Boolean(nullable: false));
            AddColumn("dbo.Tb_Cat_Group", "Result", c => c.Boolean(nullable: false));
            CreateIndex("dbo.Tb_Cat_Article", "Cat_ThirdGroupId_FK");
            AddForeignKey("dbo.Tb_Cat_Article", "Cat_ThirdGroupId_FK", "dbo.Tb_Cat_ThirdGroup", "Id");
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_Cat_Article", "Cat_ThirdGroupId_FK", "dbo.Tb_Cat_ThirdGroup");
            DropForeignKey("dbo.Tb_POS_BoxCut", "WHS_WarehouseId_FK", "dbo.Tb_WHS_Warehouse");
            DropForeignKey("dbo.Tb_POS_BoxCut", "Created_User", "dbo.Tb_Admin_User");
            DropForeignKey("dbo.Tb_POS_BoxCutItem", "Cat_RetailPaymentMethodId_FK", "dbo.Tb_Cat_RetailPaymentMethod");
            DropForeignKey("dbo.Tb_Cat_ThirdGroup", "Cat_SubGroupId_FK", "dbo.Tb_Cat_SubGroup");
            DropForeignKey("dbo.Tb_Cat_ThirdGroup", "Cat_CompanyId_FK", "dbo.Tb_Cat_Company");
            DropForeignKey("dbo.Tb_POS_BoxCutItem", "POS_BoxCutId_FK", "dbo.Tb_POS_BoxCut");
            DropIndex("dbo.Tb_Cat_ThirdGroup", new[] { "Cat_CompanyId_FK", "Code" });
            DropIndex("dbo.Tb_Cat_ThirdGroup", new[] { "Cat_SubGroupId_FK" });
            DropIndex("dbo.Tb_POS_BoxCutItem", new[] { "Cat_RetailPaymentMethodId_FK" });
            DropIndex("dbo.Tb_POS_BoxCutItem", new[] { "POS_BoxCutId_FK" });
            DropIndex("dbo.Tb_POS_BoxCut", new[] { "Created_User" });
            DropIndex("dbo.Tb_POS_BoxCut", new[] { "WHS_WarehouseId_FK" });
            DropIndex("dbo.Tb_Cat_Article", new[] { "Cat_ThirdGroupId_FK" });
            DropColumn("dbo.Tb_Cat_Group", "Result");
            DropColumn("dbo.Tb_Cat_Group", "Auditoria");
            DropColumn("dbo.Tb_Cat_SubGroup", "Result");
            DropColumn("dbo.Tb_Cat_SubGroup", "Auditoria");
            DropColumn("dbo.Tb_POS_Arqueos", "Complet");
            DropColumn("dbo.Tb_POS_Arqueos", "ExchangeRate");
            DropColumn("dbo.Tb_POS_Arqueos", "Dolar");
            DropColumn("dbo.Tb_Cat_Article", "Cat_ThirdGroupId_FK");
            DropTable("dbo.Tb_Cat_ThirdGroup");
            DropTable("dbo.Tb_POS_BoxCutItem");
            DropTable("dbo.Tb_POS_BoxCut");
        }
    }
}
