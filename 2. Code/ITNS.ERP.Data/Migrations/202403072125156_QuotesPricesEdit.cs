namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class QuotesPricesEdit : DbMigration
    {
        public override void Up()
        {
            DropForeignKey("dbo.Tb_Cat_Tariff", "CityId_FK", "dbo.Tb_Cat_City");
            DropIndex("dbo.Tb_Cat_Tariff", new[] { "CityId_FK" });
            AddColumn("dbo.Tb_Cat_Tariff", "ClassId_FK", c => c.Int(nullable: false));
            AddColumn("dbo.Tb_Cat_Freight", "Outbound", c => c.Boolean(nullable: false));
            AddColumn("dbo.Tb_Cat_Class", "DayPayment", c => c.Int(nullable: false));
            CreateIndex("dbo.Tb_Cat_Tariff", "ClassId_FK");
            AddForeignKey("dbo.Tb_Cat_Tariff", "ClassId_FK", "dbo.Tb_Cat_Class", "Id");
            DropColumn("dbo.Tb_Cat_Tariff", "CityId_FK");
        }
        
        public override void Down()
        {
            AddColumn("dbo.Tb_Cat_Tariff", "CityId_FK", c => c.Int(nullable: false));
            DropForeignKey("dbo.Tb_Cat_Tariff", "ClassId_FK", "dbo.Tb_Cat_Class");
            DropIndex("dbo.Tb_Cat_Tariff", new[] { "ClassId_FK" });
            DropColumn("dbo.Tb_Cat_Class", "DayPayment");
            DropColumn("dbo.Tb_Cat_Freight", "Outbound");
            DropColumn("dbo.Tb_Cat_Tariff", "ClassId_FK");
            CreateIndex("dbo.Tb_Cat_Tariff", "CityId_FK");
            AddForeignKey("dbo.Tb_Cat_Tariff", "CityId_FK", "dbo.Tb_Cat_City", "Id");
        }
    }
}
