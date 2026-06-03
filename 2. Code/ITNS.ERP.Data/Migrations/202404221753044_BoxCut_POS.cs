namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class BoxCut_POS : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Tb_POS_BoxCutPOS",
                c => new
                    {
                        POS_BoxCutId_FK = c.Int(nullable: false),
                        SA_POSId_FK = c.Int(nullable: false),
                    })
                .PrimaryKey(t => new { t.POS_BoxCutId_FK, t.SA_POSId_FK })
                .ForeignKey("dbo.Tb_POS_BoxCut", t => t.POS_BoxCutId_FK)
                .ForeignKey("dbo.Tb_SA_POS", t => t.SA_POSId_FK)
                .Index(t => t.POS_BoxCutId_FK)
                .Index(t => t.SA_POSId_FK);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_POS_BoxCutPOS", "SA_POSId_FK", "dbo.Tb_SA_POS");
            DropForeignKey("dbo.Tb_POS_BoxCutPOS", "POS_BoxCutId_FK", "dbo.Tb_POS_BoxCut");
            DropIndex("dbo.Tb_POS_BoxCutPOS", new[] { "SA_POSId_FK" });
            DropIndex("dbo.Tb_POS_BoxCutPOS", new[] { "POS_BoxCutId_FK" });
            DropTable("dbo.Tb_POS_BoxCutPOS");
        }
    }
}
