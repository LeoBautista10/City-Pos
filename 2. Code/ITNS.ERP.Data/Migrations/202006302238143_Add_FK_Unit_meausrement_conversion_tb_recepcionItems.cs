namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class Add_FK_Unit_meausrement_conversion_tb_recepcionItems : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_RE_ReceptionItem", "UnitOfMeasureConversionId_FK", c => c.Int());
            AddColumn("dbo.Tb_RE_ReceptionItem", "ReceivedInCurrentUnitOfMeasure", c => c.Decimal(precision: 18, scale: 6));
            CreateIndex("dbo.Tb_RE_ReceptionItem", "UnitOfMeasureConversionId_FK");
            AddForeignKey("dbo.Tb_RE_ReceptionItem", "UnitOfMeasureConversionId_FK", "dbo.Tb_Cat_UnitOfMeasureConversion", "Id");
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_RE_ReceptionItem", "UnitOfMeasureConversionId_FK", "dbo.Tb_Cat_UnitOfMeasureConversion");
            DropIndex("dbo.Tb_RE_ReceptionItem", new[] { "UnitOfMeasureConversionId_FK" });
            DropColumn("dbo.Tb_RE_ReceptionItem", "ReceivedInCurrentUnitOfMeasure");
            DropColumn("dbo.Tb_RE_ReceptionItem", "UnitOfMeasureConversionId_FK");
        }
    }
}
