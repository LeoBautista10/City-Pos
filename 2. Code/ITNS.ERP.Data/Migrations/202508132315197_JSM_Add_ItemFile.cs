namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class JSM_Add_ItemFile : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Tb_Cat_Article_File",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        ItemId_Fk = c.Int(nullable: false),
                        Name = c.String(nullable: false),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                        Modified_User = c.Int(),
                        Modified_Date = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Tb_Cat_Article", t => t.ItemId_Fk)
                .Index(t => t.ItemId_Fk);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_Cat_Article_File", "ItemId_Fk", "dbo.Tb_Cat_Article");
            DropIndex("dbo.Tb_Cat_Article_File", new[] { "ItemId_Fk" });
            DropTable("dbo.Tb_Cat_Article_File");
        }
    }
}
