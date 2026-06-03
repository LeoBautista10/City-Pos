namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class JSM_POS_RecargasRegion : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Tb_Sys_POS_RecargasRegion",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Code = c.String(nullable: false, maxLength: 20),
                        Value = c.String(nullable: false, maxLength: 100),
                        Active = c.Boolean(nullable: false),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                        Modified_User = c.Int(),
                        Modified_Date = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Tb_Admin_User", t => t.Created_User)
                .Index(t => new { t.Code, t.Value }, unique: true)
                .Index(t => t.Created_User);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_Sys_POS_RecargasRegion", "Created_User", "dbo.Tb_Admin_User");
            DropIndex("dbo.Tb_Sys_POS_RecargasRegion", new[] { "Created_User" });
            DropIndex("dbo.Tb_Sys_POS_RecargasRegion", new[] { "Code", "Value" });
            DropTable("dbo.Tb_Sys_POS_RecargasRegion");
        }
    }
}
