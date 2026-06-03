namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class JSM_ClassificationVale : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Tb_Cat_ClassificationVale",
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
            
            AddColumn("dbo.Tb_Val_Vales", "Cat_ClassificationValeId_Fk", c => c.Int());
            CreateIndex("dbo.Tb_Val_Vales", "Cat_ClassificationValeId_Fk");
            AddForeignKey("dbo.Tb_Val_Vales", "Cat_ClassificationValeId_Fk", "dbo.Tb_Cat_ClassificationVale", "Id");
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_Val_Vales", "Cat_ClassificationValeId_Fk", "dbo.Tb_Cat_ClassificationVale");
            DropForeignKey("dbo.Tb_Cat_ClassificationVale", "Cat_CompanyId_FK", "dbo.Tb_Cat_Company");
            DropIndex("dbo.Tb_Cat_ClassificationVale", new[] { "Cat_CompanyId_FK", "Code" });
            DropIndex("dbo.Tb_Val_Vales", new[] { "Cat_ClassificationValeId_Fk" });
            DropColumn("dbo.Tb_Val_Vales", "Cat_ClassificationValeId_Fk");
            DropTable("dbo.Tb_Cat_ClassificationVale");
        }
    }
}
