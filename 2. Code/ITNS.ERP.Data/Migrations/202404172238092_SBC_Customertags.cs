namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class SBC_Customertags : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Tb_Cat_RetailCustomerTags",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Cat_CustomerId_FK = c.Int(nullable: false),
                        SA_POSId_FK = c.Int(),
                        Tag = c.String(nullable: false, maxLength: 50),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                        Modified_User = c.Int(),
                        Modified_Date = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Tb_Cat_Customer", t => t.Cat_CustomerId_FK)
                .ForeignKey("dbo.Tb_SA_POS", t => t.SA_POSId_FK)
                .Index(t => t.Cat_CustomerId_FK)
                .Index(t => t.SA_POSId_FK)
                .Index(t => t.Tag);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_Cat_RetailCustomerTags", "SA_POSId_FK", "dbo.Tb_SA_POS");
            DropForeignKey("dbo.Tb_Cat_RetailCustomerTags", "Cat_CustomerId_FK", "dbo.Tb_Cat_Customer");
            DropIndex("dbo.Tb_Cat_RetailCustomerTags", new[] { "Tag" });
            DropIndex("dbo.Tb_Cat_RetailCustomerTags", new[] { "SA_POSId_FK" });
            DropIndex("dbo.Tb_Cat_RetailCustomerTags", new[] { "Cat_CustomerId_FK" });
            DropTable("dbo.Tb_Cat_RetailCustomerTags");
        }
    }
}
