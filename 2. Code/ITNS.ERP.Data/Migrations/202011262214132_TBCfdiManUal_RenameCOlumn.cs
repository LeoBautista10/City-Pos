namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class TBCfdiManUal_RenameCOlumn : DbMigration
    {
        public override void Up()
        {
            RenameColumn("dbo.Tb_CFDI_Manual", "UUID", "UUID_OLD");
            //AddColumn("dbo.Tb_CFDI_Manual", "UUID_OLD", c => c.String(nullable: false, maxLength: 120));
            //DropColumn("dbo.Tb_CFDI_Manual", "UUID");
        }
        
        public override void Down()
        {
            RenameColumn("dbo.Tb_CFDI_Manual", "UUID_OLD", "UUID");
            //AddColumn("dbo.Tb_CFDI_Manual", "UUID", c => c.String(maxLength: 120));
            //DropColumn("dbo.Tb_CFDI_Manual", "UUID_OLD");
        }
    }
}
