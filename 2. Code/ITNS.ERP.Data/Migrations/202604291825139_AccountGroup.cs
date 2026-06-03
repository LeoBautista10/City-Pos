namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class AccountGroup : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Tb_Cat_AccountGroup",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Cat_CompanyId_FK = c.Int(nullable: false),
                        Code = c.String(nullable: false, maxLength: 10),
                        Name = c.String(nullable: false, maxLength: 120),
                        Description = c.String(maxLength: 300),
                        Active = c.Boolean(nullable: false),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                        Modified_User = c.Int(),
                        Modified_Date = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Tb_Cat_Company", t => t.Cat_CompanyId_FK)
                .Index(t => new { t.Cat_CompanyId_FK, t.Code }, unique: true);
            
            AddColumn("dbo.Tb_Cat_Account", "Cat_AccountGroupId_FK", c => c.Int());
            CreateIndex("dbo.Tb_Cat_Account", "Cat_AccountGroupId_FK");
            AddForeignKey("dbo.Tb_Cat_Account", "Cat_AccountGroupId_FK", "dbo.Tb_Cat_AccountGroup", "Id");
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_Cat_Account", "Cat_AccountGroupId_FK", "dbo.Tb_Cat_AccountGroup");
            DropForeignKey("dbo.Tb_Cat_AccountGroup", "Cat_CompanyId_FK", "dbo.Tb_Cat_Company");
            DropIndex("dbo.Tb_Cat_AccountGroup", new[] { "Cat_CompanyId_FK", "Code" });
            DropIndex("dbo.Tb_Cat_Account", new[] { "Cat_AccountGroupId_FK" });
            DropColumn("dbo.Tb_Cat_Account", "Cat_AccountGroupId_FK");
            DropTable("dbo.Tb_Cat_AccountGroup");
        }
    }
}
