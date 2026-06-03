namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class JSM_Add_bitCia_Credit : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_Cat_CompanySystemAlteration", "Credit", c => c.Boolean(nullable: false, defaultValue:false));
            AlterColumn("dbo.Tb_Cre_Socio", "Name", c => c.String(nullable: false, maxLength: 300));
            AlterColumn("dbo.Tb_Cre_Inversionista", "Name", c => c.String(nullable: false, maxLength: 300));
        }
        
        public override void Down()
        {
            AlterColumn("dbo.Tb_Cre_Inversionista", "Name", c => c.String(nullable: false, maxLength: 120));
            AlterColumn("dbo.Tb_Cre_Socio", "Name", c => c.String(nullable: false, maxLength: 120));
            DropColumn("dbo.Tb_Cat_CompanySystemAlteration", "Credit");
        }
    }
}
