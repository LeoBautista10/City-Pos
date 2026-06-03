namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class BoxCutFile : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Tb_POS_BoxCutFile",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        POS_BoxCutId_FK = c.Int(nullable: false),
                        Name = c.String(nullable: false),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                        Modified_User = c.Int(),
                        Modified_Date = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Tb_POS_BoxCut", t => t.POS_BoxCutId_FK)
                .Index(t => t.POS_BoxCutId_FK);
            
            AddColumn("dbo.Tb_POS_BoxCut", "Comment", c => c.String());
            AddColumn("dbo.Tb_Cat_CompanyConfigPOS", "BC_Time1", c => c.String());
            AddColumn("dbo.Tb_Cat_CompanyConfigPOS", "BC_Time2", c => c.String());
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_POS_BoxCutFile", "POS_BoxCutId_FK", "dbo.Tb_POS_BoxCut");
            DropIndex("dbo.Tb_POS_BoxCutFile", new[] { "POS_BoxCutId_FK" });
            DropColumn("dbo.Tb_Cat_CompanyConfigPOS", "BC_Time2");
            DropColumn("dbo.Tb_Cat_CompanyConfigPOS", "BC_Time1");
            DropColumn("dbo.Tb_POS_BoxCut", "Comment");
            DropTable("dbo.Tb_POS_BoxCutFile");
        }
    }
}
