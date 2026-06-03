namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class GMFM_Calificacion_Tb_Cre_Credito : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_Cre_Credito", "Calificacion", c => c.Int());
        }
        
        public override void Down()
        {
            DropColumn("dbo.Tb_Cre_Credito", "Calificacion");
        }
    }
}
