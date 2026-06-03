namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class CreBuroInternoCelularComentarios : DbMigration
    {
        public override void Up()
        {
            AlterColumn("dbo.Tb_Cre_BuroInternoCelular", "ComentarioIngreso", c => c.String(nullable: false, maxLength: 100));
            AlterColumn("dbo.Tb_Cre_BuroInternoCelular", "ComentarioLiberacion", c => c.String(maxLength: 100));
        }
        
        public override void Down()
        {
            AlterColumn("dbo.Tb_Cre_BuroInternoCelular", "ComentarioLiberacion", c => c.String(maxLength: 50));
            AlterColumn("dbo.Tb_Cre_BuroInternoCelular", "ComentarioIngreso", c => c.String(nullable: false, maxLength: 50));
        }
    }
}
