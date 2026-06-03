namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class JSM_RolesByTime : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Tb_Admin_RolesByTime",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        RolesId_Fk = c.Int(nullable: false),
                        Description = c.String(),
                        Active = c.Boolean(nullable: false),
                        StartTime = c.DateTime(nullable: false),
                        EndTime = c.DateTime(nullable: false),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                        Modified_User = c.Int(),
                        Modified_Date = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Tb_Admin_Role", t => t.RolesId_Fk)
                .Index(t => t.RolesId_Fk);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_Admin_RolesByTime", "RolesId_Fk", "dbo.Tb_Admin_Role");
            DropIndex("dbo.Tb_Admin_RolesByTime", new[] { "RolesId_Fk" });
            DropTable("dbo.Tb_Admin_RolesByTime");
        }
    }
}
