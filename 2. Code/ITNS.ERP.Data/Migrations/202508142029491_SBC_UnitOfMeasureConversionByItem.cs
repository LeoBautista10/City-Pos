namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class SBC_UnitOfMeasureConversionByItem : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Tb_Cat_UnitOfMeasureConversionByItem",
                c => new
                    {
                        Cat_UnitOfMeasureConversionId_FK = c.Int(nullable: false),
                        Cat_ItemId_FK = c.Int(nullable: false),
                    })
                .PrimaryKey(t => t.Cat_UnitOfMeasureConversionId_FK)
                .ForeignKey("dbo.Tb_Cat_Article", t => t.Cat_ItemId_FK)
                .ForeignKey("dbo.Tb_Cat_UnitOfMeasureConversion", t => t.Cat_UnitOfMeasureConversionId_FK)
                .Index(t => t.Cat_UnitOfMeasureConversionId_FK)
                .Index(t => t.Cat_ItemId_FK);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_Cat_UnitOfMeasureConversionByItem", "Cat_UnitOfMeasureConversionId_FK", "dbo.Tb_Cat_UnitOfMeasureConversion");
            DropForeignKey("dbo.Tb_Cat_UnitOfMeasureConversionByItem", "Cat_ItemId_FK", "dbo.Tb_Cat_Article");
            DropIndex("dbo.Tb_Cat_UnitOfMeasureConversionByItem", new[] { "Cat_ItemId_FK" });
            DropIndex("dbo.Tb_Cat_UnitOfMeasureConversionByItem", new[] { "Cat_UnitOfMeasureConversionId_FK" });
            DropTable("dbo.Tb_Cat_UnitOfMeasureConversionByItem");
        }
    }
}
