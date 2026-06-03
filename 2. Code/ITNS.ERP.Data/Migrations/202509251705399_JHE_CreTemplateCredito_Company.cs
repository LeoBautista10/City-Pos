namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class JHE_CreTemplateCredito_Company : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_Cre_TemplateCredito", "CompanyId_FK", c => c.Int(nullable: false));
            CreateIndex("dbo.Tb_Cre_TemplateCredito", new[] { "CompanyId_FK", "Code" }, unique: true);
            AddForeignKey("dbo.Tb_Cre_TemplateCredito", "CompanyId_FK", "dbo.Tb_Cat_Company", "Id");
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_Cre_TemplateCredito", "CompanyId_FK", "dbo.Tb_Cat_Company");
            DropIndex("dbo.Tb_Cre_TemplateCredito", new[] { "CompanyId_FK", "Code" });
            DropColumn("dbo.Tb_Cre_TemplateCredito", "CompanyId_FK");
        }
    }
}
