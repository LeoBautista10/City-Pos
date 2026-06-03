namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class JSM_Tb_Sys_FileExtensions : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Tb_Sys_FileExtensions",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Name = c.String(nullable: false, maxLength: 120),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                        Modified_User = c.Int(),
                        Modified_Date = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Tb_Admin_User", t => t.Created_User)
                .Index(t => t.Created_User);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_Sys_FileExtensions", "Created_User", "dbo.Tb_Admin_User");
            DropIndex("dbo.Tb_Sys_FileExtensions", new[] { "Created_User" });
            DropTable("dbo.Tb_Sys_FileExtensions");
        }
    }
}
