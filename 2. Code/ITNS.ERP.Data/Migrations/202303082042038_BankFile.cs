namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class BankFile : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Tb_BK_BankFile",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        BK_BankTransactionId_FK = c.Int(nullable: false),
                        Name = c.String(nullable: false),
                        Comment = c.String(nullable: false),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                        Modified_User = c.Int(),
                        Modified_Date = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Tb_Bk_Transaction", t => t.BK_BankTransactionId_FK)
                .Index(t => t.BK_BankTransactionId_FK);
            
            AddColumn("dbo.Tb_Bk_Transaction", "Cat_ProviderId_FK", c => c.Int());
            CreateIndex("dbo.Tb_Bk_Transaction", "Cat_ProviderId_FK");
            AddForeignKey("dbo.Tb_Bk_Transaction", "Cat_ProviderId_FK", "dbo.Tb_Cat_Provider", "Id");
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_Bk_Transaction", "Cat_ProviderId_FK", "dbo.Tb_Cat_Provider");
            DropForeignKey("dbo.Tb_BK_BankFile", "BK_BankTransactionId_FK", "dbo.Tb_Bk_Transaction");
            DropIndex("dbo.Tb_BK_BankFile", new[] { "BK_BankTransactionId_FK" });
            DropIndex("dbo.Tb_Bk_Transaction", new[] { "Cat_ProviderId_FK" });
            DropColumn("dbo.Tb_Bk_Transaction", "Cat_ProviderId_FK");
            DropTable("dbo.Tb_BK_BankFile");
        }
    }
}
