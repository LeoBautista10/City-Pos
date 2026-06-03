namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class JHE_CreCredito_TemplateCreditoId_FK : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_Cre_Credito", "TemplateCreditoId_FK", c => c.Int());
        }
        
        public override void Down()
        {
            DropColumn("dbo.Tb_Cre_Credito", "TemplateCreditoId_FK");
        }
    }
}
