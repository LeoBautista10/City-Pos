namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class SBC_Folios_Breathalyser : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Tb_Sv_Folios_Breathalyser",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        FolioId_FK = c.Int(nullable: false),
                        Status = c.Int(nullable: false),
                        NoSerie = c.String(nullable: false, maxLength: 120),
                        Model = c.String(nullable: false, maxLength: 120),
                        DischargeDate = c.DateTime(nullable: false),
                        ReleaseDate = c.DateTime(nullable: false),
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
            DropForeignKey("dbo.Tb_Sv_Folios_Breathalyser", "FolioId_FK", "dbo.Tb_Sv_Folios");
            DropIndex("dbo.Tb_Sv_Folios_Breathalyser", new[] { "FolioId_FK" });
            DropTable("dbo.Tb_Sv_Folios_Breathalyser");
        }
    }
}
