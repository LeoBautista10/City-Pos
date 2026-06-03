namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class SBC_changeTypeData_tb_trasnformationMaterials : DbMigration
    {
        public override void Up()
        {
            DropForeignKey("dbo.Tb_TransformationMaterialItem", "UnitOfMeasurementId_FK", "dbo.Tb_Cat_UnitOfMeasure");
            AddForeignKey("dbo.Tb_TransformationMaterialItem", "UnitOfMeasurementId_FK", "dbo.Tb_Cat_UnitOfMeasureConversion", "Id");
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_TransformationMaterialItem", "UnitOfMeasurementId_FK", "dbo.Tb_Cat_UnitOfMeasureConversion");
            AddForeignKey("dbo.Tb_TransformationMaterialItem", "UnitOfMeasurementId_FK", "dbo.Tb_Cat_UnitOfMeasure", "Id");
        }
    }
}
