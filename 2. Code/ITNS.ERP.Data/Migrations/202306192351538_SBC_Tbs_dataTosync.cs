namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class SBC_Tbs_dataTosync : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Tb_Data_to_sync",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        ModelToSync = c.Int(nullable: false),
                        OperatioId = c.Int(nullable: false),
                        Syncronized = c.Boolean(nullable: false),
                        Cat_CompanyId_FK = c.Int(nullable: false),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                        Modified_User = c.Int(),
                        Modified_Date = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Tb_Cat_Company", t => t.Cat_CompanyId_FK)
                .Index(t => t.Cat_CompanyId_FK);
            
            CreateTable(
                "dbo.Tb_Data_to_Sync_Log",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        ModelToSync = c.Int(nullable: false),
                        OperatioId = c.Int(nullable: false),
                        Success = c.Boolean(nullable: false),
                        Comments = c.String(),
                        Cat_CompanyId_FK = c.Int(nullable: false),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                        Modified_User = c.Int(),
                        Modified_Date = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Tb_Cat_Company", t => t.Cat_CompanyId_FK)
                .Index(t => t.Cat_CompanyId_FK);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_Data_to_Sync_Log", "Cat_CompanyId_FK", "dbo.Tb_Cat_Company");
            DropForeignKey("dbo.Tb_Data_to_sync", "Cat_CompanyId_FK", "dbo.Tb_Cat_Company");
            DropIndex("dbo.Tb_Data_to_Sync_Log", new[] { "Cat_CompanyId_FK" });
            DropIndex("dbo.Tb_Data_to_sync", new[] { "Cat_CompanyId_FK" });
            DropTable("dbo.Tb_Data_to_Sync_Log");
            DropTable("dbo.Tb_Data_to_sync");
        }
    }
}
