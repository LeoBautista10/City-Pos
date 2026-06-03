namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class JSM_CREDIT_NOTIFICATION : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Tb_Cre_Notificaciones",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Cat_CompanyId_FK = c.Int(nullable: false),
                        Active = c.Boolean(nullable: false,defaultValue:true),
                        DiasVencidos = c.Decimal(nullable: false, precision: 18, scale: 2),
                        Email = c.Boolean(nullable: false, defaultValue: false),
                        Push = c.Boolean(nullable: false, defaultValue: false),
                        SMS = c.Boolean(nullable: false, defaultValue: false),
                        WhatsApp = c.Boolean(nullable: false, defaultValue: false),
                        TemplateEmail = c.String(),
                        TemplatePush = c.String(),
                        TemplateSMS = c.String(),
                        TemplateWhatsApp = c.String(),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                        Modified_User = c.Int(),
                        Modified_Date = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Tb_Cat_Company", t => t.Cat_CompanyId_FK)
                .Index(t => t.Cat_CompanyId_FK);
            
            AddColumn("dbo.Tb_Cre_MetaMapReferencia", "MetaMapVerificationVideoAgreement_Id", c => c.String(maxLength: 50));
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_Cre_Notificaciones", "Cat_CompanyId_FK", "dbo.Tb_Cat_Company");
            DropIndex("dbo.Tb_Cre_Notificaciones", new[] { "Cat_CompanyId_FK" });
            DropColumn("dbo.Tb_Cre_MetaMapReferencia", "MetaMapVerificationVideoAgreement_Id");
            DropTable("dbo.Tb_Cre_Notificaciones");
        }
    }
}
