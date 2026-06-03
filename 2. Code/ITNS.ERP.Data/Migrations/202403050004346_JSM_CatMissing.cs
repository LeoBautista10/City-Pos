namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class JSM_CatMissing : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Tb_Cat_Missing",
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
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Tb_Cat_Company", t => t.Cat_CompanyId_FK)
                .Index(t => new { t.Cat_CompanyId_FK, t.Code }, unique: true);
            
            AddColumn("dbo.Tb_Inv_InventoryDifference", "Cat_MissingId_FK", c => c.Int());
            CreateIndex("dbo.Tb_Inv_InventoryDifference", "Cat_MissingId_FK");
            AddForeignKey("dbo.Tb_Inv_InventoryDifference", "Cat_MissingId_FK", "dbo.Tb_Cat_Missing", "Id");
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_Inv_InventoryDifference", "Cat_MissingId_FK", "dbo.Tb_Cat_Missing");
            DropForeignKey("dbo.Tb_Cat_Missing", "Cat_CompanyId_FK", "dbo.Tb_Cat_Company");
            DropIndex("dbo.Tb_Cat_Missing", new[] { "Cat_CompanyId_FK", "Code" });
            DropIndex("dbo.Tb_Inv_InventoryDifference", new[] { "Cat_MissingId_FK" });
            DropColumn("dbo.Tb_Inv_InventoryDifference", "Cat_MissingId_FK");
            DropTable("dbo.Tb_Cat_Missing");
        }
    }
}
