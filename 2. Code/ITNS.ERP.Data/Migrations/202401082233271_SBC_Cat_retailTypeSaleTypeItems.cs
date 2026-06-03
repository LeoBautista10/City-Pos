namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class SBC_Cat_retailTypeSaleTypeItems : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Tb_Cat_RetailTypeSaleTypeItems",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        RetailTypeSaleId_FK = c.Int(nullable: false),
                        RetailTypeItems = c.Int(nullable: false),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                        Modified_User = c.Int(),
                        Modified_Date = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Tb_Cat_RetailTypeSale", t => t.RetailTypeSaleId_FK)
                .Index(t => new { t.RetailTypeSaleId_FK, t.RetailTypeItems }, unique: true);
            
            DropColumn("dbo.Tb_Cat_RetailTypeSale", "TypeItems");
        }
        
        public override void Down()
        {
            AddColumn("dbo.Tb_Cat_RetailTypeSale", "TypeItems", c => c.Int(nullable: false));
            DropForeignKey("dbo.Tb_Cat_RetailTypeSaleTypeItems", "RetailTypeSaleId_FK", "dbo.Tb_Cat_RetailTypeSale");
            DropIndex("dbo.Tb_Cat_RetailTypeSaleTypeItems", new[] { "RetailTypeSaleId_FK", "RetailTypeItems" });
            DropTable("dbo.Tb_Cat_RetailTypeSaleTypeItems");
        }
    }
}
