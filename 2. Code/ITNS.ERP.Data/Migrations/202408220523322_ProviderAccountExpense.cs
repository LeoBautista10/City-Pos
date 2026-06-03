namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class ProviderAccountExpense : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Tb_Cat_ProviderAccountExpense",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Cat_ProviderId_FK = c.Int(nullable: false),
                        Cat_AccountId_FK = c.Int(nullable: false),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                        Modified_User = c.Int(),
                        Modified_Date = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Tb_Cat_Account", t => t.Cat_AccountId_FK)
                .ForeignKey("dbo.Tb_Cat_Provider", t => t.Cat_ProviderId_FK)
                .Index(t => new { t.Cat_AccountId_FK, t.Cat_ProviderId_FK }, unique: true);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_Cat_ProviderAccountExpense", "Cat_ProviderId_FK", "dbo.Tb_Cat_Provider");
            DropForeignKey("dbo.Tb_Cat_ProviderAccountExpense", "Cat_AccountId_FK", "dbo.Tb_Cat_Account");
            DropIndex("dbo.Tb_Cat_ProviderAccountExpense", new[] { "Cat_AccountId_FK", "Cat_ProviderId_FK" });
            DropTable("dbo.Tb_Cat_ProviderAccountExpense");
        }
    }
}
