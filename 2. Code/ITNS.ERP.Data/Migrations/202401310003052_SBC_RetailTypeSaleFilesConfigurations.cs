namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class SBC_RetailTypeSaleFilesConfigurations : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Tb_Cat_RetailTypeSaleFiles",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        RetailTypeSaleId_FK = c.Int(nullable: false),
                        RetailTypeFilesId_Fk = c.Int(nullable: false),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                        Modified_User = c.Int(),
                        Modified_Date = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Tb_Cat_RetailTypeFiles", t => t.RetailTypeFilesId_Fk)
                .ForeignKey("dbo.Tb_Cat_RetailTypeSale", t => t.RetailTypeSaleId_FK)
                .Index(t => t.RetailTypeSaleId_FK)
                .Index(t => t.RetailTypeFilesId_Fk);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_Cat_RetailTypeSaleFiles", "RetailTypeSaleId_FK", "dbo.Tb_Cat_RetailTypeSale");
            DropForeignKey("dbo.Tb_Cat_RetailTypeSaleFiles", "RetailTypeFilesId_Fk", "dbo.Tb_Cat_RetailTypeFiles");
            DropIndex("dbo.Tb_Cat_RetailTypeSaleFiles", new[] { "RetailTypeFilesId_Fk" });
            DropIndex("dbo.Tb_Cat_RetailTypeSaleFiles", new[] { "RetailTypeSaleId_FK" });
            DropTable("dbo.Tb_Cat_RetailTypeSaleFiles");
        }
    }
}
