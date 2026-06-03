namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class JHE_Warehouse_TemplateCredito : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Tb_Cre_TemplateCredito",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Code = c.String(nullable: false, maxLength: 20),
                        Name = c.String(nullable: false, maxLength: 300),
                        Active = c.Boolean(nullable: false),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                        Modified_User = c.Int(),
                        Modified_Date = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id);
            
            AddColumn("dbo.Tb_WHS_Warehouse", "Cre_TemplateCredito_FK", c => c.Int());
            CreateIndex("dbo.Tb_WHS_Warehouse", "Cre_TemplateCredito_FK");
            AddForeignKey("dbo.Tb_WHS_Warehouse", "Cre_TemplateCredito_FK", "dbo.Tb_Cre_TemplateCredito", "Id");
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_WHS_Warehouse", "Cre_TemplateCredito_FK", "dbo.Tb_Cre_TemplateCredito");
            DropIndex("dbo.Tb_WHS_Warehouse", new[] { "Cre_TemplateCredito_FK" });
            DropColumn("dbo.Tb_WHS_Warehouse", "Cre_TemplateCredito_FK");
            DropTable("dbo.Tb_Cre_TemplateCredito");
        }
    }
}
