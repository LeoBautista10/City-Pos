namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class SBC_Autotransporte_numPermiso_optional : DbMigration
    {
        public override void Up()
        {
            AlterColumn("dbo.Tb_Cat_AutoTransporte", "NumPermiso", c => c.String(maxLength: 250));
        }
        
        public override void Down()
        {
            AlterColumn("dbo.Tb_Cat_AutoTransporte", "NumPermiso", c => c.String(nullable: false, maxLength: 250));
        }
    }
}
