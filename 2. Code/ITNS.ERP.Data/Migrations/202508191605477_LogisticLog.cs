namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class LogisticLog : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Tb_LO_LogisticLog",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Log_LogisticId_FK = c.Int(nullable: false),
                        Log_StatusId_FK = c.Int(nullable: false),
                        Comments = c.String(nullable: false),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                        Modified_User = c.Int(),
                        Modified_Date = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Tb_LO_Logistic", t => t.Log_LogisticId_FK)
                .ForeignKey("dbo.Tb_Sys_LogisticStatus", t => t.Log_StatusId_FK)
                .ForeignKey("dbo.Tb_Admin_User", t => t.Created_User)
                .Index(t => t.Log_LogisticId_FK)
                .Index(t => t.Log_StatusId_FK)
                .Index(t => t.Created_User);
            
            AddColumn("dbo.Tb_Sys_ TypeLogistic", "Day", c => c.Int(nullable: false));
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_LO_LogisticLog", "Created_User", "dbo.Tb_Admin_User");
            DropForeignKey("dbo.Tb_LO_LogisticLog", "Log_StatusId_FK", "dbo.Tb_Sys_LogisticStatus");
            DropForeignKey("dbo.Tb_LO_LogisticLog", "Log_LogisticId_FK", "dbo.Tb_LO_Logistic");
            DropIndex("dbo.Tb_LO_LogisticLog", new[] { "Created_User" });
            DropIndex("dbo.Tb_LO_LogisticLog", new[] { "Log_StatusId_FK" });
            DropIndex("dbo.Tb_LO_LogisticLog", new[] { "Log_LogisticId_FK" });
            DropColumn("dbo.Tb_Sys_ TypeLogistic", "Day");
            DropTable("dbo.Tb_LO_LogisticLog");
        }
    }
}
