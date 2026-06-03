namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class JHE_CreCliente_Genero : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_Cre_Cliente", "Genero", c => c.String(maxLength: 5));
        }
        
        public override void Down()
        {
            DropColumn("dbo.Tb_Cre_Cliente", "Genero");
        }
    }
}
