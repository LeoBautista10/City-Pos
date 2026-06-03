namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class JHE_CrePlazosArticuloTemplateCredito : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Tb_Cre_PlazosArticuloTemplateCredito",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Semanas = c.Int(nullable: false),
                        Enganche = c.Decimal(nullable: false, precision: 18, scale: 2),
                        Interes = c.Decimal(nullable: false, precision: 18, scale: 2),
                        ArticuloTemplateCreditoId_FK = c.Int(nullable: false),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                        Modified_User = c.Int(),
                        Modified_Date = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Tb_Cre_ArticuloTemplateCredito", t => t.ArticuloTemplateCreditoId_FK)
                .Index(t => t.ArticuloTemplateCreditoId_FK);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_Cre_PlazosArticuloTemplateCredito", "ArticuloTemplateCreditoId_FK", "dbo.Tb_Cre_ArticuloTemplateCredito");
            DropIndex("dbo.Tb_Cre_PlazosArticuloTemplateCredito", new[] { "ArticuloTemplateCreditoId_FK" });
            DropTable("dbo.Tb_Cre_PlazosArticuloTemplateCredito");
        }
    }
}
