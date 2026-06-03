namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class JSM_cat_sys_statusfolio : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Tb_Sys_FoliosStatus",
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
            
            CreateTable(
                "dbo.Tb_Sys_FoliosSubStatus",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Name = c.String(nullable: false, maxLength: 120),
                        FoliosEstatusId_FK = c.Int(nullable: false),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                        Modified_User = c.Int(),
                        Modified_Date = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Tb_Sys_FoliosStatus", t => t.FoliosEstatusId_FK)
                .Index(t => t.FoliosEstatusId_FK);
            
            AddColumn("dbo.Tb_Sv_Folios", "EstatusId_Fk", c => c.Int(nullable: false));
            AddColumn("dbo.Tb_Sv_Folios", "Estatus_Id", c => c.Int());
            CreateIndex("dbo.Tb_Sv_Folios", "Estatus_Id");
            AddForeignKey("dbo.Tb_Sv_Folios", "Estatus_Id", "dbo.Tb_Sys_FoliosStatus", "Id");
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_Sys_FoliosSubStatus", "FoliosEstatusId_FK", "dbo.Tb_Sys_FoliosStatus");
            DropForeignKey("dbo.Tb_Sv_Folios", "Estatus_Id", "dbo.Tb_Sys_FoliosStatus");
            DropIndex("dbo.Tb_Sys_FoliosSubStatus", new[] { "FoliosEstatusId_FK" });
            DropIndex("dbo.Tb_Sv_Folios", new[] { "Estatus_Id" });
            DropColumn("dbo.Tb_Sv_Folios", "Estatus_Id");
            DropColumn("dbo.Tb_Sv_Folios", "EstatusId_Fk");
            DropTable("dbo.Tb_Sys_FoliosSubStatus");
            DropTable("dbo.Tb_Sys_FoliosStatus");
        }
    }
}
