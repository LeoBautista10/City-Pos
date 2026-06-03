namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class JSM_ReCeptions : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Tb_RE_ReceptionFFile",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        RE_ReceptionId_FK = c.Int(nullable: false),
                        Name = c.String(nullable: false),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                        Modified_User = c.Int(),
                        Modified_Date = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Tb_RE_Reception", t => t.RE_ReceptionId_FK)
                .Index(t => t.RE_ReceptionId_FK);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_RE_ReceptionFFile", "RE_ReceptionId_FK", "dbo.Tb_RE_Reception");
            DropIndex("dbo.Tb_RE_ReceptionFFile", new[] { "RE_ReceptionId_FK" });
            DropTable("dbo.Tb_RE_ReceptionFFile");
        }
    }
}
