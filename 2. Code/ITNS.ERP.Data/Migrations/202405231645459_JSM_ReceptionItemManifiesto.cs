namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class JSM_ReceptionItemManifiesto : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Tb_RE_ReceptionItemManifiesto",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        RE_ReceptionItemId_FK = c.Int(nullable: false),
                        NumberPallet = c.Int(nullable: false),
                        NumberBox = c.Int(nullable: false),
                        GrossWeight = c.Decimal(nullable: false, precision: 18, scale: 6),
                        NetWeight = c.Decimal(nullable: false, precision: 18, scale: 6),
                        PalletWeight = c.Decimal(nullable: false, precision: 18, scale: 6),
                        BoxAverangeWeight = c.Decimal(nullable: false, precision: 18, scale: 6),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                        Modified_User = c.Int(),
                        Modified_Date = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Tb_RE_ReceptionItem", t => t.RE_ReceptionItemId_FK)
                .Index(t => t.RE_ReceptionItemId_FK);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_RE_ReceptionItemManifiesto", "RE_ReceptionItemId_FK", "dbo.Tb_RE_ReceptionItem");
            DropIndex("dbo.Tb_RE_ReceptionItemManifiesto", new[] { "RE_ReceptionItemId_FK" });
            DropTable("dbo.Tb_RE_ReceptionItemManifiesto");
        }
    }
}
