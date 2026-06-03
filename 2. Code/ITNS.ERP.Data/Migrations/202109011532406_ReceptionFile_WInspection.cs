namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class ReceptionFile_WInspection : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Tb_RE_ReceptionFile",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        RE_ReceptionId_FK = c.Int(nullable: false),
                        Name = c.String(nullable: false),
                        Active = c.Boolean(nullable: false),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                        Modified_User = c.Int(),
                        Modified_Date = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Tb_RE_Reception", t => t.RE_ReceptionId_FK)
                .Index(t => t.RE_ReceptionId_FK);
            
            AddColumn("dbo.Tb_WHS_Warehouse", "Inspection", c => c.Boolean(nullable: false));
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_RE_ReceptionFile", "RE_ReceptionId_FK", "dbo.Tb_RE_Reception");
            DropIndex("dbo.Tb_RE_ReceptionFile", new[] { "RE_ReceptionId_FK" });
            DropColumn("dbo.Tb_WHS_Warehouse", "Inspection");
            DropTable("dbo.Tb_RE_ReceptionFile");
        }
    }
}
