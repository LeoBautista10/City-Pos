namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class CreCliente_RFC : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_Cre_Cliente", "RFC", c => c.String(maxLength: 15));
            DropColumn("dbo.Tb_Cre_Credito", "DiasCancelacion");
        }
        
        public override void Down()
        {
            AddColumn("dbo.Tb_Cre_Credito", "DiasCancelacion", c => c.Int());
            DropColumn("dbo.Tb_Cre_Cliente", "RFC");
        }
    }
}
