namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class SBC_Add_Tb_Sa_Pos_log : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Tb_SA_POS_Log",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        SA_POSId_FK = c.Int(nullable: false),
                        OldValue = c.String(nullable: false, maxLength: 60),
                        NewValue = c.String(nullable: false, maxLength: 60),
                        TypeChageLog = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                        Created_User = c.Int(nullable: false),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Tb_SA_POS", t => t.SA_POSId_FK)
                .Index(t => t.SA_POSId_FK);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_SA_POS_Log", "SA_POSId_FK", "dbo.Tb_SA_POS");
            DropIndex("dbo.Tb_SA_POS_Log", new[] { "SA_POSId_FK" });
            DropTable("dbo.Tb_SA_POS_Log");
        }
    }
}
