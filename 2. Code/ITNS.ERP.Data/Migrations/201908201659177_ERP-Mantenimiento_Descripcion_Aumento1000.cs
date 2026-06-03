namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class ERPMantenimiento_Descripcion_Aumento1000 : DbMigration
    {
        public override void Up()
        {
            AlterColumn("dbo.Tb_MA_Maintenance", "Description", c => c.String(nullable: false, maxLength: 1000));
        }
        
        public override void Down()
        {
            AlterColumn("dbo.Tb_MA_Maintenance", "Description", c => c.String(nullable: false, maxLength: 300));
        }
    }
}
