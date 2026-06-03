namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class JSM_Add_Tb_Sv_Folios_File_Support : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Tb_Sv_Folios_File_Support",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        FolioId_FK = c.Int(nullable: false),
                        Name = c.String(nullable: false, maxLength: 300),
                        URL = c.String(nullable: false),
                        Active = c.Boolean(nullable: false),
                        Comment = c.String(nullable: false),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                        Modified_User = c.Int(),
                        Modified_Date = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Tb_Sv_Folios", t => t.FolioId_FK)
                .Index(t => t.FolioId_FK);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_Sv_Folios_File_Support", "FolioId_FK", "dbo.Tb_Sv_Folios");
            DropIndex("dbo.Tb_Sv_Folios_File_Support", new[] { "FolioId_FK" });
            DropTable("dbo.Tb_Sv_Folios_File_Support");
        }
    }
}
