namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class JSM_add_bits_warehouses : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_WHS_Warehouse", "QualityCertificate", c => c.Boolean(nullable: false, defaultValue:false));
            AddColumn("dbo.Tb_WHS_Warehouse", "OriginCertificate", c => c.Boolean(nullable: false, defaultValue: false));
            AddColumn("dbo.Tb_RE_ReceptionFile", "Type", c => c.Int(nullable: false));
        }
        
        public override void Down()
        {
            DropColumn("dbo.Tb_RE_ReceptionFile", "Type");
            DropColumn("dbo.Tb_WHS_Warehouse", "OriginCertificate");
            DropColumn("dbo.Tb_WHS_Warehouse", "QualityCertificate");
        }
    }
}
