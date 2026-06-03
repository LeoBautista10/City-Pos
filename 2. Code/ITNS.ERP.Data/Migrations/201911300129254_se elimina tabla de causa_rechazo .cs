namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class seeliminatabladecausa_rechazo : DbMigration
    {
        public override void Up()
        {
            DropForeignKey("dbo.Tb_Cat_CauseRejection", "Cat_CompanyId_FK", "dbo.Tb_Cat_Company");
            DropForeignKey("dbo.Tb_RQ_RequestQuotationLog", "Cat_CauseRejectionId_FK", "dbo.Tb_Cat_CauseRejection");
            DropIndex("dbo.Tb_RQ_RequestQuotationLog", new[] { "Cat_CauseRejectionId_FK" });
            DropIndex("dbo.Tb_Cat_CauseRejection", new[] { "Cat_CompanyId_FK", "Code" });
            DropTable("dbo.Tb_Cat_CauseRejection");
        }
        
        public override void Down()
        {
            CreateTable(
                "dbo.Tb_Cat_CauseRejection",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Cat_CompanyId_FK = c.Int(nullable: false),
                        Code = c.String(nullable: false, maxLength: 20),
                        Name = c.String(nullable: false, maxLength: 120),
                        Description = c.String(maxLength: 300),
                        Active = c.Boolean(nullable: false),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                        Modified_User = c.Int(),
                        Modified_Date = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id);
            
            CreateIndex("dbo.Tb_Cat_CauseRejection", new[] { "Cat_CompanyId_FK", "Code" }, unique: true);
            CreateIndex("dbo.Tb_RQ_RequestQuotationLog", "Cat_CauseRejectionId_FK");
            AddForeignKey("dbo.Tb_RQ_RequestQuotationLog", "Cat_CauseRejectionId_FK", "dbo.Tb_Cat_CauseRejection", "Id");
            AddForeignKey("dbo.Tb_Cat_CauseRejection", "Cat_CompanyId_FK", "dbo.Tb_Cat_Company", "Id");
        }
    }
}
