namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class AssetFile : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Tb_AssetsFile",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        AssetsId_FK = c.Int(nullable: false),
                        Name = c.String(nullable: false),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                        Modified_User = c.Int(),
                        Modified_Date = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Tb_Assets", t => t.AssetsId_FK)
                .Index(t => t.AssetsId_FK);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_AssetsFile", "AssetsId_FK", "dbo.Tb_Assets");
            DropIndex("dbo.Tb_AssetsFile", new[] { "AssetsId_FK" });
            DropTable("dbo.Tb_AssetsFile");
        }
    }
}
