namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class JHE_CreCliente_ApMaterno_Opcional : DbMigration
    {
        public override void Up()
        {
            AlterColumn("dbo.Tb_Cre_Cliente", "ApMaterno", c => c.String(maxLength: 150));
        }
        
        public override void Down()
        {
            AlterColumn("dbo.Tb_Cre_Cliente", "ApMaterno", c => c.String(nullable: false, maxLength: 150));
        }
    }
}
