namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class JSM_Add_Table_Log : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Tb_Log",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Cat_CompanyId_FK = c.Int(nullable: false),
                        Folio = c.String(maxLength: 125),
                        AddModify = c.Boolean(nullable: false),
                        OperationSuccessful = c.Boolean(nullable: false),
                        Comments = c.String(maxLength: 300),
                        LogType = c.Int(nullable: false),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                        Modified_User = c.Int(),
                        Modified_Date = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Tb_Cat_Company", t => t.Cat_CompanyId_FK)
                .Index(t => t.Cat_CompanyId_FK);
            
            CreateTable(
                "dbo.Tb_LogItem",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        LogId_FK = c.Int(nullable: false),
                        ItemId = c.String(maxLength: 125),
                        SKU = c.String(maxLength: 250),
                        Serie = c.String(maxLength: 250),
                        Extra1 = c.String(maxLength: 250),
                        Extra2 = c.String(maxLength: 250),
                        OperationSuccessful = c.Boolean(nullable: false),
                        Comments = c.String(maxLength: 300),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                        Modified_User = c.Int(),
                        Modified_Date = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Tb_Log", t => t.LogId_FK)
                .Index(t => t.LogId_FK);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_LogItem", "LogId_FK", "dbo.Tb_Log");
            DropForeignKey("dbo.Tb_Log", "Cat_CompanyId_FK", "dbo.Tb_Cat_Company");
            DropIndex("dbo.Tb_LogItem", new[] { "LogId_FK" });
            DropIndex("dbo.Tb_Log", new[] { "Cat_CompanyId_FK" });
            DropTable("dbo.Tb_LogItem");
            DropTable("dbo.Tb_Log");
        }
    }
}
