namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class SBC_remates : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Tb_WHS_ConvertProductClearance",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Folio = c.Int(nullable: false),
                        CompanyId_FK = c.Int(nullable: false),
                        ItemOriginId_FK = c.Int(nullable: false),
                        ItemDestinationId_FK = c.Int(nullable: false),
                        Comments = c.String(maxLength: 300),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                        Modified_User = c.Int(),
                        Modified_Date = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Tb_Cat_Company", t => t.CompanyId_FK)
                .ForeignKey("dbo.Tb_Cat_Article", t => t.ItemDestinationId_FK)
                .ForeignKey("dbo.Tb_Cat_Article", t => t.ItemOriginId_FK)
                .ForeignKey("dbo.Tb_Admin_User", t => t.Created_User)
                .Index(t => new { t.Folio, t.CompanyId_FK })
                .Index(t => t.ItemOriginId_FK)
                .Index(t => t.ItemDestinationId_FK)
                .Index(t => t.Created_User);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_WHS_ConvertProductClearance", "Created_User", "dbo.Tb_Admin_User");
            DropForeignKey("dbo.Tb_WHS_ConvertProductClearance", "ItemOriginId_FK", "dbo.Tb_Cat_Article");
            DropForeignKey("dbo.Tb_WHS_ConvertProductClearance", "ItemDestinationId_FK", "dbo.Tb_Cat_Article");
            DropForeignKey("dbo.Tb_WHS_ConvertProductClearance", "CompanyId_FK", "dbo.Tb_Cat_Company");
            DropIndex("dbo.Tb_WHS_ConvertProductClearance", new[] { "Created_User" });
            DropIndex("dbo.Tb_WHS_ConvertProductClearance", new[] { "ItemDestinationId_FK" });
            DropIndex("dbo.Tb_WHS_ConvertProductClearance", new[] { "ItemOriginId_FK" });
            DropIndex("dbo.Tb_WHS_ConvertProductClearance", new[] { "Folio", "CompanyId_FK" });
            DropTable("dbo.Tb_WHS_ConvertProductClearance");
        }
    }
}
