namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class CreCliente_CreReferencias_Email_Opcional : DbMigration
    {
        public override void Up()
        {
            AlterColumn("dbo.Tb_Cre_Cliente", "Email", c => c.String(maxLength: 100));
            AlterColumn("dbo.Tb_Cre_Referencias", "Email", c => c.String(maxLength: 100));
        }
        
        public override void Down()
        {
            AlterColumn("dbo.Tb_Cre_Referencias", "Email", c => c.String(nullable: false, maxLength: 100));
            AlterColumn("dbo.Tb_Cre_Cliente", "Email", c => c.String(nullable: false, maxLength: 100));
        }
    }
}
