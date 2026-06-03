namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class MDRModificacion_Tabla_ValueTaxes : DbMigration
    {
        public override void Up()
        {
            DropIndex("dbo.Tb_Cat_ValueTaxes", new[] { "Code" });
            DropColumn("dbo.Tb_Cat_ValueTaxes", "Code");
            DropColumn("dbo.Tb_Cat_ValueTaxes", "Name");
            DropColumn("dbo.Tb_Cat_ValueTaxes", "Description");
        }
        
        public override void Down()
        {
            AddColumn("dbo.Tb_Cat_ValueTaxes", "Description", c => c.String(maxLength: 300));
            AddColumn("dbo.Tb_Cat_ValueTaxes", "Name", c => c.String(nullable: false, maxLength: 120));
            AddColumn("dbo.Tb_Cat_ValueTaxes", "Code", c => c.String(nullable: false, maxLength: 20));
            CreateIndex("dbo.Tb_Cat_ValueTaxes", "Code", unique: true);
        }
    }
}
