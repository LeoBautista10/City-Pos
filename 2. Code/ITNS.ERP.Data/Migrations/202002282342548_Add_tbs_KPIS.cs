namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class Add_tbs_KPIS : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Tb_Cat_Indicators",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        UnitMeasurement = c.String(),
                        GreenValue = c.Decimal(nullable: false, precision: 18, scale: 2),
                        YellowValue = c.Decimal(nullable: false, precision: 18, scale: 2),
                        RedValue = c.Decimal(nullable: false, precision: 18, scale: 2),
                        Cat_CompanyId_FK = c.Int(nullable: false),
                        Code = c.String(nullable: false, maxLength: 20),
                        Name = c.String(nullable: false, maxLength: 120),
                        Description = c.String(maxLength: 300),
                        Active = c.Boolean(nullable: false),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                        Modified_User = c.Int(),
                        Modified_Date = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Tb_Cat_Company", t => t.Cat_CompanyId_FK)
                .Index(t => t.Cat_CompanyId_FK);
            
            CreateTable(
                "dbo.Tb_KPIS_Parameters",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Cat_CompanyId_FK = c.Int(nullable: false),
                        Year = c.Int(nullable: false),
                        Cat_IndicatorId_FK = c.Int(nullable: false),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                        Modified_User = c.Int(),
                        Modified_Date = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Tb_Cat_Company", t => t.Cat_CompanyId_FK)
                .ForeignKey("dbo.Tb_Cat_Indicators", t => t.Cat_IndicatorId_FK)
                .Index(t => t.Cat_CompanyId_FK)
                .Index(t => new { t.Year, t.Cat_IndicatorId_FK });
            
            CreateTable(
                "dbo.Tb_KPIS_ParametersItems",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        KPIS_ParametersId_FK = c.Int(nullable: false),
                        Month = c.Int(nullable: false),
                        Value = c.Decimal(precision: 18, scale: 2),
                        ParameterOrValue = c.Boolean(nullable: false),
                        Color = c.Int(),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                        Modified_User = c.Int(),
                        Modified_Date = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Tb_KPIS_Parameters", t => t.KPIS_ParametersId_FK)
                .Index(t => t.KPIS_ParametersId_FK);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_KPIS_ParametersItems", "KPIS_ParametersId_FK", "dbo.Tb_KPIS_Parameters");
            DropForeignKey("dbo.Tb_KPIS_Parameters", "Cat_IndicatorId_FK", "dbo.Tb_Cat_Indicators");
            DropForeignKey("dbo.Tb_KPIS_Parameters", "Cat_CompanyId_FK", "dbo.Tb_Cat_Company");
            DropForeignKey("dbo.Tb_Cat_Indicators", "Cat_CompanyId_FK", "dbo.Tb_Cat_Company");
            DropIndex("dbo.Tb_KPIS_ParametersItems", new[] { "KPIS_ParametersId_FK" });
            DropIndex("dbo.Tb_KPIS_Parameters", new[] { "Year", "Cat_IndicatorId_FK" });
            DropIndex("dbo.Tb_KPIS_Parameters", new[] { "Cat_CompanyId_FK" });
            DropIndex("dbo.Tb_Cat_Indicators", new[] { "Cat_CompanyId_FK" });
            DropTable("dbo.Tb_KPIS_ParametersItems");
            DropTable("dbo.Tb_KPIS_Parameters");
            DropTable("dbo.Tb_Cat_Indicators");
        }
    }
}
