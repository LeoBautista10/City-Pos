namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class JHE_Configuracion_Colores_Empresa : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_Cat_Company", "HeaderBackGroundColor", c => c.String(maxLength: 10, defaultValue: "#757574"));
            AddColumn("dbo.Tb_Cat_Company", "OptionsBackGroundColor", c => c.String(maxLength: 10, defaultValue: "#012a73"));
            AddColumn("dbo.Tb_Cat_Company", "HomeIconSectionBackGroundColor", c => c.String(maxLength: 10, defaultValue: "#ecf0f5"));
            AddColumn("dbo.Tb_Cat_Company", "HomeIconForeColor", c => c.String(maxLength: 10, defaultValue: "#012a73"));
        }
        
        public override void Down()
        {
            DropColumn("dbo.Tb_Cat_Company", "HomeIconForeColor");
            DropColumn("dbo.Tb_Cat_Company", "HomeIconSectionBackGroundColor");
            DropColumn("dbo.Tb_Cat_Company", "OptionsBackGroundColor");
            DropColumn("dbo.Tb_Cat_Company", "HeaderBackGroundColor");
        }
    }
}
