namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class SBC_conversion_material_fecha_caducidad_opc : DbMigration
    {
        public override void Up()
        {
            AlterColumn("dbo.Tb_TransformationMaterialItem", "ReceptionDate", c => c.DateTime());
            AlterColumn("dbo.Tb_TransformationMaterialItem", "ExpireDate", c => c.DateTime());
        }
        
        public override void Down()
        {
            AlterColumn("dbo.Tb_TransformationMaterialItem", "ExpireDate", c => c.DateTime(nullable: false));
            AlterColumn("dbo.Tb_TransformationMaterialItem", "ReceptionDate", c => c.DateTime(nullable: false));
        }
    }
}
