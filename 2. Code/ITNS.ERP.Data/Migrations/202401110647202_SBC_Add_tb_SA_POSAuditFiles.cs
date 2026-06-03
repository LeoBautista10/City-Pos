namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class SBC_Add_tb_SA_POSAuditFiles : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Tb_SA_POSAuditFiles",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        SA_POSId_FK = c.Int(nullable: false),
                        FileName = c.String(nullable: false, maxLength: 120),
                        TypeFile = c.Int(nullable: false),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                        Modified_User = c.Int(),
                        Modified_Date = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Tb_SA_POS", t => t.SA_POSId_FK)
                .Index(t => t.SA_POSId_FK);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_SA_POSAuditFiles", "SA_POSId_FK", "dbo.Tb_SA_POS");
            DropIndex("dbo.Tb_SA_POSAuditFiles", new[] { "SA_POSId_FK" });
            DropTable("dbo.Tb_SA_POSAuditFiles");
        }
    }
}
