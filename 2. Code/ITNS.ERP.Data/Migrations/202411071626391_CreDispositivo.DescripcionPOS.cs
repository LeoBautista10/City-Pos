namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class CreDispositivoDescripcionPOS : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_Cre_Dispositivo", "DescripcionPOS", c => c.String());
        }
        
        public override void Down()
        {
            DropColumn("dbo.Tb_Cre_Dispositivo", "DescripcionPOS");
        }
    }
}
