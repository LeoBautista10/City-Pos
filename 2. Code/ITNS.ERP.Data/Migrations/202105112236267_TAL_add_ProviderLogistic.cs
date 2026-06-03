namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class TAL_add_ProviderLogistic : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Tb_Cat_ProviderLogistic",
                c => new
                    {
                        Cat_ProviderId_FK = c.Int(nullable: false),
                        Cat_TypeLogisticId_FK = c.Int(nullable: false),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                    })
                .PrimaryKey(t => new { t.Cat_ProviderId_FK, t.Cat_TypeLogisticId_FK })
                .ForeignKey("dbo.Tb_Cat_Provider", t => t.Cat_ProviderId_FK)
                .ForeignKey("dbo.Tb_Sys_ TypeLogistic", t => t.Cat_TypeLogisticId_FK)
                .Index(t => t.Cat_ProviderId_FK)
                .Index(t => t.Cat_TypeLogisticId_FK);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_Cat_ProviderLogistic", "Cat_TypeLogisticId_FK", "dbo.Tb_Sys_ TypeLogistic");
            DropForeignKey("dbo.Tb_Cat_ProviderLogistic", "Cat_ProviderId_FK", "dbo.Tb_Cat_Provider");
            DropIndex("dbo.Tb_Cat_ProviderLogistic", new[] { "Cat_TypeLogisticId_FK" });
            DropIndex("dbo.Tb_Cat_ProviderLogistic", new[] { "Cat_ProviderId_FK" });
            DropTable("dbo.Tb_Cat_ProviderLogistic");
        }
    }
}
