namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class JSM_Tb_Sys_AppoimentStatus : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Tb_Sys_AppoimentStatus",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Name = c.String(nullable: false, maxLength: 120),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                        Modified_User = c.Int(),
                        Modified_Date = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id);
            
            AddColumn("dbo.Tb_Sv_Appoiment", "AppoimentStatusId_Fk", c => c.Int(nullable: false));
            CreateIndex("dbo.Tb_Sv_Appoiment", "AppoimentStatusId_Fk");
            AddForeignKey("dbo.Tb_Sv_Appoiment", "AppoimentStatusId_Fk", "dbo.Tb_Sys_AppoimentStatus", "Id");
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_Sv_Appoiment", "AppoimentStatusId_Fk", "dbo.Tb_Sys_AppoimentStatus");
            DropIndex("dbo.Tb_Sv_Appoiment", new[] { "AppoimentStatusId_Fk" });
            DropColumn("dbo.Tb_Sv_Appoiment", "AppoimentStatusId_Fk");
            DropTable("dbo.Tb_Sys_AppoimentStatus");
        }
    }
}
