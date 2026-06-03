namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class JHE_PlazosTemplateCredito : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Tb_Cre_PlazosTemplateCredito",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Semanas = c.Int(nullable: false),
                        Enganche = c.Decimal(precision: 18, scale: 2),
                        Interes = c.Decimal(precision: 18, scale: 2),
                        TemplateCreditoId_FK = c.Int(nullable: false),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                        Modified_User = c.Int(),
                        Modified_Date = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Tb_Cre_TemplateCredito", t => t.TemplateCreditoId_FK)
                .Index(t => t.TemplateCreditoId_FK);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_Cre_PlazosTemplateCredito", "TemplateCreditoId_FK", "dbo.Tb_Cre_TemplateCredito");
            DropIndex("dbo.Tb_Cre_PlazosTemplateCredito", new[] { "TemplateCreditoId_FK" });
            DropTable("dbo.Tb_Cre_PlazosTemplateCredito");
        }
    }
}
