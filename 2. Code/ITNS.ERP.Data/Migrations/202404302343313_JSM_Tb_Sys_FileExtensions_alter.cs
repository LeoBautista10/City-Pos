namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class JSM_Tb_Sys_FileExtensions_alter : DbMigration
    {
        public override void Up()
        {
            RenameTable(name: "dbo.Tb_Sys_FileExtensions", newName: "Tb_Cat_FileExtensions");
            AddColumn("dbo.Tb_Cat_FileExtensions", "Cat_CompanyId_FK", c => c.Int(nullable: false));
            AddColumn("dbo.Tb_Cat_FileExtensions", "Code", c => c.String(nullable: false, maxLength: 20));
            AddColumn("dbo.Tb_Cat_FileExtensions", "Description", c => c.String(maxLength: 300));
            AddColumn("dbo.Tb_Cat_FileExtensions", "Active", c => c.Boolean(nullable: false));
            CreateIndex("dbo.Tb_Cat_FileExtensions", new[] { "Cat_CompanyId_FK", "Code" }, unique: true);
            AddForeignKey("dbo.Tb_Cat_FileExtensions", "Cat_CompanyId_FK", "dbo.Tb_Cat_Company", "Id");
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_Cat_FileExtensions", "Cat_CompanyId_FK", "dbo.Tb_Cat_Company");
            DropIndex("dbo.Tb_Cat_FileExtensions", new[] { "Cat_CompanyId_FK", "Code" });
            DropColumn("dbo.Tb_Cat_FileExtensions", "Active");
            DropColumn("dbo.Tb_Cat_FileExtensions", "Description");
            DropColumn("dbo.Tb_Cat_FileExtensions", "Code");
            DropColumn("dbo.Tb_Cat_FileExtensions", "Cat_CompanyId_FK");
            RenameTable(name: "dbo.Tb_Cat_FileExtensions", newName: "Tb_Sys_FileExtensions");
        }
    }
}
