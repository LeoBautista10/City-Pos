namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class JSM_add_group_and_subgroups_chips : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Tb_Cat_RetailTypeSaleGroupOneDown",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        RetailTypeSaleId_FK = c.Int(nullable: false),
                        Cat_GroupId_FK = c.Int(nullable: false),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                        Modified_User = c.Int(),
                        Modified_Date = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Tb_Cat_Group", t => t.Cat_GroupId_FK)
                .ForeignKey("dbo.Tb_Cat_RetailTypeSale", t => t.RetailTypeSaleId_FK)
                .Index(t => new { t.RetailTypeSaleId_FK, t.Cat_GroupId_FK }, unique: true);
            
            CreateTable(
                "dbo.Tb_Cat_RetailTypeSaleSubGroupDown",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        RetailTypeSaleId_FK = c.Int(nullable: false),
                        Cat_SubGroupId_FK = c.Int(nullable: false),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                        Modified_User = c.Int(),
                        Modified_Date = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Tb_Cat_RetailTypeSale", t => t.RetailTypeSaleId_FK)
                .ForeignKey("dbo.Tb_Cat_SubGroup", t => t.Cat_SubGroupId_FK)
                .Index(t => new { t.RetailTypeSaleId_FK, t.Cat_SubGroupId_FK }, unique: true);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_Cat_RetailTypeSaleSubGroupDown", "Cat_SubGroupId_FK", "dbo.Tb_Cat_SubGroup");
            DropForeignKey("dbo.Tb_Cat_RetailTypeSaleSubGroupDown", "RetailTypeSaleId_FK", "dbo.Tb_Cat_RetailTypeSale");
            DropForeignKey("dbo.Tb_Cat_RetailTypeSaleGroupOneDown", "RetailTypeSaleId_FK", "dbo.Tb_Cat_RetailTypeSale");
            DropForeignKey("dbo.Tb_Cat_RetailTypeSaleGroupOneDown", "Cat_GroupId_FK", "dbo.Tb_Cat_Group");
            DropIndex("dbo.Tb_Cat_RetailTypeSaleSubGroupDown", new[] { "RetailTypeSaleId_FK", "Cat_SubGroupId_FK" });
            DropIndex("dbo.Tb_Cat_RetailTypeSaleGroupOneDown", new[] { "RetailTypeSaleId_FK", "Cat_GroupId_FK" });
            DropTable("dbo.Tb_Cat_RetailTypeSaleSubGroupDown");
            DropTable("dbo.Tb_Cat_RetailTypeSaleGroupOneDown");
        }
    }
}
