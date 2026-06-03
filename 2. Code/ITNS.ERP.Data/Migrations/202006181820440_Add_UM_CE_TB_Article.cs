namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class Add_UM_CE_TB_Article : DbMigration
    {
        public override void Up()
        {
            DropForeignKey("dbo.Tb_Cat_UnitOfMeasure", "SAT_CustomsUnitMeasurementId_FK", "dbo.Tb_Sys_SAT_CustomsUnitMeasurement");
            DropIndex("dbo.Tb_Cat_UnitOfMeasure", new[] { "SAT_CustomsUnitMeasurementId_FK" });
            AddColumn("dbo.Tb_Cat_Article", "SAT_CustomsUnitOfMeasureId_FK", c => c.Int());
            AddColumn("dbo.Tb_Cat_Article", "StandardMeasurement", c => c.Decimal(precision: 18, scale: 8));
            CreateIndex("dbo.Tb_Cat_Article", "SAT_CustomsUnitOfMeasureId_FK");
            AddForeignKey("dbo.Tb_Cat_Article", "SAT_CustomsUnitOfMeasureId_FK", "dbo.Tb_Sys_SAT_CustomsUnitMeasurement", "Id");
            DropColumn("dbo.Tb_Cat_UnitOfMeasure", "SAT_CustomsUnitMeasurementId_FK");
        }
        
        public override void Down()
        {
            AddColumn("dbo.Tb_Cat_UnitOfMeasure", "SAT_CustomsUnitMeasurementId_FK", c => c.Int());
            DropForeignKey("dbo.Tb_Cat_Article", "SAT_CustomsUnitOfMeasureId_FK", "dbo.Tb_Sys_SAT_CustomsUnitMeasurement");
            DropIndex("dbo.Tb_Cat_Article", new[] { "SAT_CustomsUnitOfMeasureId_FK" });
            DropColumn("dbo.Tb_Cat_Article", "StandardMeasurement");
            DropColumn("dbo.Tb_Cat_Article", "SAT_CustomsUnitOfMeasureId_FK");
            CreateIndex("dbo.Tb_Cat_UnitOfMeasure", "SAT_CustomsUnitMeasurementId_FK");
            AddForeignKey("dbo.Tb_Cat_UnitOfMeasure", "SAT_CustomsUnitMeasurementId_FK", "dbo.Tb_Sys_SAT_CustomsUnitMeasurement", "Id");
        }
    }
}
