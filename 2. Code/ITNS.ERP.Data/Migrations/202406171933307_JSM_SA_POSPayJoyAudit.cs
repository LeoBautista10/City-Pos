namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class JSM_SA_POSPayJoyAudit : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Tb_SA_POSPayJoyAudit",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        SA_POSId_FK = c.Int(nullable: false),
                        Status = c.Int(nullable: false),
                        Comment = c.String(maxLength: 250),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                        Modified_User = c.Int(),
                        Modified_Date = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Tb_SA_POS", t => t.SA_POSId_FK)
                .ForeignKey("dbo.Tb_Admin_User", t => t.Created_User)
                .Index(t => t.SA_POSId_FK)
                .Index(t => t.Created_User);
            
            AddColumn("dbo.Tb_SA_POS", "Review", c => c.Boolean(nullable: false,defaultValue:false));
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_SA_POSPayJoyAudit", "Created_User", "dbo.Tb_Admin_User");
            DropForeignKey("dbo.Tb_SA_POSPayJoyAudit", "SA_POSId_FK", "dbo.Tb_SA_POS");
            DropIndex("dbo.Tb_SA_POSPayJoyAudit", new[] { "Created_User" });
            DropIndex("dbo.Tb_SA_POSPayJoyAudit", new[] { "SA_POSId_FK" });
            DropColumn("dbo.Tb_SA_POS", "Review");
            DropTable("dbo.Tb_SA_POSPayJoyAudit");
        }
    }
}
