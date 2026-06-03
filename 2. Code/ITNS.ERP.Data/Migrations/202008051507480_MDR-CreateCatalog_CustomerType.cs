namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class MDRCreateCatalog_CustomerType : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Tb_Cat_CustomerType",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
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
            
            AddColumn("dbo.Tb_Cat_Customer", "Cat_CustomerTypeId_FK", c => c.Int());
            CreateIndex("dbo.Tb_Cat_Customer", "Cat_CustomerTypeId_FK");
            AddForeignKey("dbo.Tb_Cat_Customer", "Cat_CustomerTypeId_FK", "dbo.Tb_Cat_CustomerType", "Id");
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_Cat_Customer", "Cat_CustomerTypeId_FK", "dbo.Tb_Cat_CustomerType");
            DropIndex("dbo.Tb_Cat_Customer", new[] { "Cat_CustomerTypeId_FK" });
            DropColumn("dbo.Tb_Cat_Customer", "Cat_CustomerTypeId_FK");
            DropTable("dbo.Tb_Cat_CustomerType");
        }
    }
}
