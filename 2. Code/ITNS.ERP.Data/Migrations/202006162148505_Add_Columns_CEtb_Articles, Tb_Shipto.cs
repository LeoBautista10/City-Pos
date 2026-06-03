namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class Add_Columns_CEtb_ArticlesTb_Shipto : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_Cat_Article", "TariffFraction", c => c.String(maxLength: 60));
            AddColumn("dbo.Tb_Cat_Article", "Brand", c => c.String(maxLength: 35));
            AddColumn("dbo.Tb_Cat_CustomerShipTo", "NumRegIdTrib", c => c.String(maxLength: 40));
            AddColumn("dbo.Tb_Cat_UnitOfMeasure", "SAT_CustomsUnitMeasurementId_FK", c => c.Int());
            CreateIndex("dbo.Tb_Cat_UnitOfMeasure", "SAT_CustomsUnitMeasurementId_FK");
            AddForeignKey("dbo.Tb_Cat_UnitOfMeasure", "SAT_CustomsUnitMeasurementId_FK", "dbo.Tb_Sys_SAT_CustomsUnitMeasurement", "Id");
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_Cat_UnitOfMeasure", "SAT_CustomsUnitMeasurementId_FK", "dbo.Tb_Sys_SAT_CustomsUnitMeasurement");
            DropIndex("dbo.Tb_Cat_UnitOfMeasure", new[] { "SAT_CustomsUnitMeasurementId_FK" });
            DropColumn("dbo.Tb_Cat_UnitOfMeasure", "SAT_CustomsUnitMeasurementId_FK");
            DropColumn("dbo.Tb_Cat_CustomerShipTo", "NumRegIdTrib");
            DropColumn("dbo.Tb_Cat_Article", "Brand");
            DropColumn("dbo.Tb_Cat_Article", "TariffFraction");
        }
    }
}
