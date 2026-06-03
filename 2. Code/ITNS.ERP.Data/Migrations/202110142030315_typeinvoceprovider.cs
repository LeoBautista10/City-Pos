namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class typeinvoceprovider : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Tb_Sys_TypeInvoiceProvider",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Code = c.String(nullable: false, maxLength: 20),
                        Name = c.String(nullable: false, maxLength: 120),
                        Active = c.Boolean(nullable: false),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                        Modified_User = c.Int(),
                        Modified_Date = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id)
                .Index(t => t.Code, unique: true);
            
            AddColumn("dbo.Tb_Cat_Provider", "EmailNotification", c => c.String(maxLength: 120));
            AddColumn("dbo.Tb_PP_Invoice", "Cat_TypeInvoiceId_FK", c => c.Int());
            CreateIndex("dbo.Tb_PP_Invoice", "Cat_TypeInvoiceId_FK");
            AddForeignKey("dbo.Tb_PP_Invoice", "Cat_TypeInvoiceId_FK", "dbo.Tb_Sys_TypeInvoiceProvider", "Id");
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_PP_Invoice", "Cat_TypeInvoiceId_FK", "dbo.Tb_Sys_TypeInvoiceProvider");
            DropIndex("dbo.Tb_Sys_TypeInvoiceProvider", new[] { "Code" });
            DropIndex("dbo.Tb_PP_Invoice", new[] { "Cat_TypeInvoiceId_FK" });
            DropColumn("dbo.Tb_PP_Invoice", "Cat_TypeInvoiceId_FK");
            DropColumn("dbo.Tb_Cat_Provider", "EmailNotification");
            DropTable("dbo.Tb_Sys_TypeInvoiceProvider");
        }
    }
}
