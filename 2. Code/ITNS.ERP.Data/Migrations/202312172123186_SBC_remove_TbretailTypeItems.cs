namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class SBC_remove_TbretailTypeItems : DbMigration
    {
        public override void Up()
        {
            DropForeignKey("dbo.Tb_Cat_RetailTypeSaleTypeItems", "RetailTypeSaleId_FK", "dbo.Tb_Cat_RetailTypeSale");
            DropIndex("dbo.Tb_Cat_RetailTypeSaleTypeItems", new[] { "RetailTypeSaleId_FK", "RetailTypeItems" });
            AddColumn("dbo.Tb_Cat_RetailTypeSale", "TypeItems", c => c.Int(nullable: false));
            DropTable("dbo.Tb_Cat_RetailTypeSaleTypeItems");
        }
        
        public override void Down()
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
                .PrimaryKey(t => t.Id);
            
            DropColumn("dbo.Tb_Cat_RetailTypeSale", "TypeItems");
            CreateIndex("dbo.Tb_Cat_RetailTypeSaleTypeItems", new[] { "RetailTypeSaleId_FK", "RetailTypeItems" }, unique: true);
            AddForeignKey("dbo.Tb_Cat_RetailTypeSaleTypeItems", "RetailTypeSaleId_FK", "dbo.Tb_Cat_RetailTypeSale", "Id");
        }
    }
}
