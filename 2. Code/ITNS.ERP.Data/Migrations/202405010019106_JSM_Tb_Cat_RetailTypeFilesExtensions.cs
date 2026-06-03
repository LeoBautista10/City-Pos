namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class JSM_Tb_Cat_RetailTypeFilesExtensions : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Tb_Cat_RetailTypeFilesExtensions",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        RetailTypeFilesId_FK = c.Int(nullable: false),
                        FileExtensionsId_FK = c.Int(nullable: false),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                        Modified_User = c.Int(),
                        Modified_Date = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Tb_Cat_FileExtensions", t => t.FileExtensionsId_FK)
                .ForeignKey("dbo.Tb_Cat_RetailTypeFiles", t => t.RetailTypeFilesId_FK)
                .Index(t => new { t.RetailTypeFilesId_FK, t.FileExtensionsId_FK }, unique: true);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_Cat_RetailTypeFilesExtensions", "RetailTypeFilesId_FK", "dbo.Tb_Cat_RetailTypeFiles");
            DropForeignKey("dbo.Tb_Cat_RetailTypeFilesExtensions", "FileExtensionsId_FK", "dbo.Tb_Cat_FileExtensions");
            DropIndex("dbo.Tb_Cat_RetailTypeFilesExtensions", new[] { "RetailTypeFilesId_FK", "FileExtensionsId_FK" });
            DropTable("dbo.Tb_Cat_RetailTypeFilesExtensions");
        }
    }
}
