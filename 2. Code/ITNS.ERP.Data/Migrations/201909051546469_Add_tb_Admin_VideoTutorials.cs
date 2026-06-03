namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class Add_tb_Admin_VideoTutorials : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Tb_Admin_VideoTutorials",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Code = c.Int(nullable: false),
                        Name = c.String(nullable: false, maxLength: 120),
                        Description = c.String(maxLength: 300),
                        NameFile = c.String(maxLength: 300),
                        Active = c.Boolean(nullable: false),
                        ParentId = c.Int(),
                        Order = c.Int(nullable: false),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                        Modified_User = c.Int(),
                        Modified_Date = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Tb_Admin_VideoTutorials", t => t.ParentId)
                .Index(t => t.ParentId);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_Admin_VideoTutorials", "ParentId", "dbo.Tb_Admin_VideoTutorials");
            DropIndex("dbo.Tb_Admin_VideoTutorials", new[] { "ParentId" });
            DropTable("dbo.Tb_Admin_VideoTutorials");
        }
    }
}
