namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class JHE_TemplateCredito_add_fields_Enganche_Interes : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_Cre_TemplateCredito", "Enganche", c => c.Int());
            AddColumn("dbo.Tb_Cre_TemplateCredito", "Interes", c => c.Int());
        }
        
        public override void Down()
        {
            DropColumn("dbo.Tb_Cre_TemplateCredito", "Interes");
            DropColumn("dbo.Tb_Cre_TemplateCredito", "Enganche");
        }
    }
}
