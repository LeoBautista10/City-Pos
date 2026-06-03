namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class SBC_add_tb_Bk_PettyCash : DbMigration
    {
        public override void Up()
        {
            DropForeignKey("dbo.Tb_Bk_Bank", "PettyCashManagerId_FK", "dbo.Tb_Admin_User");
            DropIndex("dbo.Tb_Bk_Bank", new[] { "PettyCashManagerId_FK" });
            CreateTable(
                "dbo.Tb_Bk_PettyCash",
                c => new
                    {
                        Id = c.Int(nullable: false),
                        PettyCashManagerId_FK = c.Int(nullable: false),
                        CreditLimit = c.Decimal(nullable: false, precision: 18, scale: 6),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                        Modified_User = c.Int(),
                        Modified_Date = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Tb_Admin_User", t => t.PettyCashManagerId_FK)
                .ForeignKey("dbo.Tb_Bk_Bank", t => t.Id)
                .Index(t => t.Id)
                .Index(t => t.PettyCashManagerId_FK);
            
            DropColumn("dbo.Tb_Bk_Bank", "PettyCashManagerId_FK");
        }
        
        public override void Down()
        {
            AddColumn("dbo.Tb_Bk_Bank", "PettyCashManagerId_FK", c => c.Int());
            DropForeignKey("dbo.Tb_Bk_PettyCash", "Id", "dbo.Tb_Bk_Bank");
            DropForeignKey("dbo.Tb_Bk_PettyCash", "PettyCashManagerId_FK", "dbo.Tb_Admin_User");
            DropIndex("dbo.Tb_Bk_PettyCash", new[] { "PettyCashManagerId_FK" });
            DropIndex("dbo.Tb_Bk_PettyCash", new[] { "Id" });
            DropTable("dbo.Tb_Bk_PettyCash");
            CreateIndex("dbo.Tb_Bk_Bank", "PettyCashManagerId_FK");
            AddForeignKey("dbo.Tb_Bk_Bank", "PettyCashManagerId_FK", "dbo.Tb_Admin_User", "Id");
        }
    }
}
