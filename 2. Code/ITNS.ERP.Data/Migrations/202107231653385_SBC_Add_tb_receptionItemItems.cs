namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class SBC_Add_tb_receptionItemItems : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Tb_RE_ReceptionItemItems",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        RE_ReceptionItemId_FK = c.Int(nullable: false),
                        Index = c.Int(nullable: false),
                        NetWeight = c.Decimal(nullable: false, precision: 18, scale: 6),
                        Tara = c.Decimal(precision: 18, scale: 6),
                        TotalWeight = c.Decimal(precision: 18, scale: 6),
                        Completed = c.Boolean(nullable: false),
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
            DropForeignKey("dbo.Tb_RE_ReceptionItemItems", "RE_ReceptionItemId_FK", "dbo.Tb_RE_ReceptionItem");
            DropIndex("dbo.Tb_RE_ReceptionItemItems", new[] { "RE_ReceptionItemId_FK" });
            DropTable("dbo.Tb_RE_ReceptionItemItems");
        }
    }
}
