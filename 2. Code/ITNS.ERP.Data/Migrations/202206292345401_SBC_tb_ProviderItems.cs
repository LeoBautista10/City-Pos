namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class SBC_tb_ProviderItems : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Tb_Cat_ProviderItems",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Cat_ProviderId_FK = c.Int(nullable: false),
                        Cat_ItemId_FK = c.Int(nullable: false),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                        Modified_User = c.Int(),
                        Modified_Date = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Tb_Cat_Article", t => t.Cat_ItemId_FK)
                .ForeignKey("dbo.Tb_Cat_Provider", t => t.Cat_ProviderId_FK)
                .Index(t => new { t.Cat_ItemId_FK, t.Cat_ProviderId_FK }, unique: true);
            
            AddColumn("dbo.Tb_Cat_Provider", "RelationToSpecificItems", c => c.Boolean(nullable: false));
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_Cat_ProviderItems", "Cat_ProviderId_FK", "dbo.Tb_Cat_Provider");
            DropForeignKey("dbo.Tb_Cat_ProviderItems", "Cat_ItemId_FK", "dbo.Tb_Cat_Article");
            DropIndex("dbo.Tb_Cat_ProviderItems", new[] { "Cat_ItemId_FK", "Cat_ProviderId_FK" });
            DropColumn("dbo.Tb_Cat_Provider", "RelationToSpecificItems");
            DropTable("dbo.Tb_Cat_ProviderItems");
        }
    }
}
