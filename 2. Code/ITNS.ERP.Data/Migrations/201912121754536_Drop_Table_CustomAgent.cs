namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class Drop_Table_CustomAgent : DbMigration
    {
        public override void Up()
        {
            DropForeignKey("dbo.Tb_Cat_CustomAgent", "Cat_CityId_FK", "dbo.Tb_Cat_City");
            DropForeignKey("dbo.Tb_Cat_CustomAgent", "Cat_CompanyId_FK", "dbo.Tb_Cat_Company");
            DropForeignKey("dbo.Tb_PO_PurchaseOrder", "Cat_CustomAgentId_FK", "dbo.Tb_Cat_CustomAgent");
            DropIndex("dbo.Tb_PO_PurchaseOrder", new[] { "Cat_CustomAgentId_FK" });
            DropIndex("dbo.Tb_Cat_CustomAgent", new[] { "Cat_CityId_FK" });
            DropIndex("dbo.Tb_Cat_CustomAgent", new[] { "Cat_CompanyId_FK", "Code" });
            DropColumn("dbo.Tb_PO_PurchaseOrder", "Cat_CustomAgentId_FK");
            DropTable("dbo.Tb_Cat_CustomAgent");
        }
        
        public override void Down()
        {
            CreateTable(
                "dbo.Tb_Cat_CustomAgent",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Cat_CityId_FK = c.Int(nullable: false),
                        Street = c.String(nullable: false, maxLength: 120),
                        OutdoorNumber = c.String(nullable: false, maxLength: 10),
                        InteriorNumber = c.String(maxLength: 10),
                        ReferenceStreet = c.String(maxLength: 300),
                        Colony = c.String(nullable: false, maxLength: 120),
                        PostalCode = c.Int(nullable: false),
                        PhoneNumber = c.String(maxLength: 300),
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
                .PrimaryKey(t => t.Id);
            
            AddColumn("dbo.Tb_PO_PurchaseOrder", "Cat_CustomAgentId_FK", c => c.Int());
            CreateIndex("dbo.Tb_Cat_CustomAgent", new[] { "Cat_CompanyId_FK", "Code" }, unique: true);
            CreateIndex("dbo.Tb_Cat_CustomAgent", "Cat_CityId_FK");
            CreateIndex("dbo.Tb_PO_PurchaseOrder", "Cat_CustomAgentId_FK");
            AddForeignKey("dbo.Tb_PO_PurchaseOrder", "Cat_CustomAgentId_FK", "dbo.Tb_Cat_CustomAgent", "Id");
            AddForeignKey("dbo.Tb_Cat_CustomAgent", "Cat_CompanyId_FK", "dbo.Tb_Cat_Company", "Id");
            AddForeignKey("dbo.Tb_Cat_CustomAgent", "Cat_CityId_FK", "dbo.Tb_Cat_City", "Id");
        }
    }
}
