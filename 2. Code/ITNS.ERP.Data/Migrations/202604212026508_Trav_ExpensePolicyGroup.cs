namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class Trav_ExpensePolicyGroup : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Tb_Trav_PolItem",
                c => new
                    {
                        Trav_ItemId_FK = c.Int(nullable: false),
                        Trav_PolGroupId_FK = c.Int(nullable: false),
                    })
                .PrimaryKey(t => new { t.Trav_ItemId_FK, t.Trav_PolGroupId_FK })
                .ForeignKey("dbo.Tb_Trav_Item", t => t.Trav_ItemId_FK)
                .ForeignKey("dbo.Tb_Trav_PolGroup", t => t.Trav_PolGroupId_FK)
                .Index(t => t.Trav_ItemId_FK)
                .Index(t => t.Trav_PolGroupId_FK);
            
            CreateTable(
                "dbo.Tb_Trav_PolGroup",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        DatePolicy = c.DateTime(nullable: false),
                        Trav_CardId_FK = c.Int(nullable: false),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                        Modified_User = c.Int(),
                        Modified_Date = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Tb_Trav_Card", t => t.Trav_CardId_FK)
                .Index(t => t.Trav_CardId_FK);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_Trav_PolItem", "Trav_PolGroupId_FK", "dbo.Tb_Trav_PolGroup");
            DropForeignKey("dbo.Tb_Trav_PolGroup", "Trav_CardId_FK", "dbo.Tb_Trav_Card");
            DropForeignKey("dbo.Tb_Trav_PolItem", "Trav_ItemId_FK", "dbo.Tb_Trav_Item");
            DropIndex("dbo.Tb_Trav_PolGroup", new[] { "Trav_CardId_FK" });
            DropIndex("dbo.Tb_Trav_PolItem", new[] { "Trav_PolGroupId_FK" });
            DropIndex("dbo.Tb_Trav_PolItem", new[] { "Trav_ItemId_FK" });
            DropTable("dbo.Tb_Trav_PolGroup");
            DropTable("dbo.Tb_Trav_PolItem");
        }
    }
}
