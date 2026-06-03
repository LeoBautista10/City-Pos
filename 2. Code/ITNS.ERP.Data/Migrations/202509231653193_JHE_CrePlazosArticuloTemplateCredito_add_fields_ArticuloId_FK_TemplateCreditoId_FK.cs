namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class JHE_CrePlazosArticuloTemplateCredito_add_fields_ArticuloId_FK_TemplateCreditoId_FK : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_Cre_PlazosArticuloTemplateCredito", "ArticuloId_FK", c => c.Int());
            AddColumn("dbo.Tb_Cre_PlazosArticuloTemplateCredito", "TemplateCreditoId_FK", c => c.Int());
        }
        
        public override void Down()
        {
            DropColumn("dbo.Tb_Cre_PlazosArticuloTemplateCredito", "TemplateCreditoId_FK");
            DropColumn("dbo.Tb_Cre_PlazosArticuloTemplateCredito", "ArticuloId_FK");
        }
    }
}
