namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class JHE_CreCredito_Convenio_Socio : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_Cre_Credito", "ConvenioId", c => c.Int());
            AddColumn("dbo.Tb_Cre_Credito", "ConvenioNombre", c => c.String(maxLength: 255));
            AddColumn("dbo.Tb_Cre_Credito", "SocioId", c => c.Int());
            AddColumn("dbo.Tb_Cre_Credito", "SocioNombre", c => c.String(maxLength: 255));
        }
        
        public override void Down()
        {
            DropColumn("dbo.Tb_Cre_Credito", "SocioNombre");
            DropColumn("dbo.Tb_Cre_Credito", "SocioId");
            DropColumn("dbo.Tb_Cre_Credito", "ConvenioNombre");
            DropColumn("dbo.Tb_Cre_Credito", "ConvenioId");
        }
    }
}
