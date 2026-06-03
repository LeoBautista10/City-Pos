namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class SBC_Add_Tb_Re_ReceptionItem_ValueLabel : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Tb_RE_ReceptionItem_DataLabel",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        RE_ReceptioItemId_FK = c.Int(nullable: false),
                        Weight = c.Decimal(nullable: false, precision: 18, scale: 2),
                        ValueLabel = c.String(nullable: false, maxLength: 60),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                        Modified_User = c.Int(),
                        Modified_Date = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Tb_RE_ReceptionItem", t => t.RE_ReceptioItemId_FK)
                .Index(t => t.RE_ReceptioItemId_FK);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_RE_ReceptionItem_DataLabel", "RE_ReceptioItemId_FK", "dbo.Tb_RE_ReceptionItem");
            DropIndex("dbo.Tb_RE_ReceptionItem_DataLabel", new[] { "RE_ReceptioItemId_FK" });
            DropTable("dbo.Tb_RE_ReceptionItem_DataLabel");
        }
    }
}
