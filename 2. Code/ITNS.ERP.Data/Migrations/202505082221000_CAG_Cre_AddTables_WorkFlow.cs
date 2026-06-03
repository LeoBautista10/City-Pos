namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class CAG_Cre_AddTables_WorkFlow : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Tb_Cre_WorkFlow_Type",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Cat_CompanyId_FK = c.Int(nullable: false),
                        Code = c.String(nullable: false, maxLength: 20),
                        Name = c.String(nullable: false, maxLength: 300),
                        Description = c.String(maxLength: 300),
                        Active = c.Boolean(nullable: false),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                        Modified_User = c.Int(),
                        Modified_Date = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Tb_Cat_Company", t => t.Cat_CompanyId_FK)
                .Index(t => new { t.Cat_CompanyId_FK, t.Code }, unique: true);
            
            CreateTable(
                "dbo.Tb_Cre_WorkFlow_Measurement",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Cre_CreWorkFlowTypeId_FK = c.Int(nullable: false),
                        FechaInicio = c.DateTime(nullable: false),
                        FechaFin = c.DateTime(),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                        Modified_User = c.Int(),
                        Modified_Date = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Tb_Cre_WorkFlow_Type", t => t.Cre_CreWorkFlowTypeId_FK)
                .Index(t => t.Cre_CreWorkFlowTypeId_FK);
            
            CreateTable(
                "dbo.Tb_Cre_WorkFlow_Event_Measurement",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Cre_CreWorkFlowTypeEventId_FK = c.Int(nullable: false),
                        Cre_WorkFlowMeasurementId_FK = c.Int(nullable: false),
                        FechaInicio = c.DateTime(nullable: false),
                        FechaFin = c.DateTime(),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                        Modified_User = c.Int(),
                        Modified_Date = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Tb_Cre_WorkFlow_Measurement", t => t.Cre_WorkFlowMeasurementId_FK)
                .ForeignKey("dbo.Tb_Cre_WorkFlow_TypeEvent", t => t.Cre_CreWorkFlowTypeEventId_FK)
                .Index(t => t.Cre_CreWorkFlowTypeEventId_FK)
                .Index(t => t.Cre_WorkFlowMeasurementId_FK);
            
            CreateTable(
                "dbo.Tb_Cre_WorkFlow_TypeEvent",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Cre_CreWorkFlowTypeId_FK = c.Int(nullable: false),
                        Cat_CompanyId_FK = c.Int(nullable: false),
                        Code = c.String(nullable: false, maxLength: 20),
                        Name = c.String(nullable: false, maxLength: 300),
                        Description = c.String(maxLength: 300),
                        Active = c.Boolean(nullable: false),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                        Modified_User = c.Int(),
                        Modified_Date = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Tb_Cat_Company", t => t.Cat_CompanyId_FK)
                .ForeignKey("dbo.Tb_Cre_WorkFlow_Type", t => t.Cre_CreWorkFlowTypeId_FK)
                .Index(t => t.Cre_CreWorkFlowTypeId_FK)
                .Index(t => new { t.Cat_CompanyId_FK, t.Code }, unique: true);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_Cre_WorkFlow_Measurement", "Cre_CreWorkFlowTypeId_FK", "dbo.Tb_Cre_WorkFlow_Type");
            DropForeignKey("dbo.Tb_Cre_WorkFlow_Event_Measurement", "Cre_CreWorkFlowTypeEventId_FK", "dbo.Tb_Cre_WorkFlow_TypeEvent");
            DropForeignKey("dbo.Tb_Cre_WorkFlow_TypeEvent", "Cre_CreWorkFlowTypeId_FK", "dbo.Tb_Cre_WorkFlow_Type");
            DropForeignKey("dbo.Tb_Cre_WorkFlow_TypeEvent", "Cat_CompanyId_FK", "dbo.Tb_Cat_Company");
            DropForeignKey("dbo.Tb_Cre_WorkFlow_Event_Measurement", "Cre_WorkFlowMeasurementId_FK", "dbo.Tb_Cre_WorkFlow_Measurement");
            DropForeignKey("dbo.Tb_Cre_WorkFlow_Type", "Cat_CompanyId_FK", "dbo.Tb_Cat_Company");
            DropIndex("dbo.Tb_Cre_WorkFlow_TypeEvent", new[] { "Cat_CompanyId_FK", "Code" });
            DropIndex("dbo.Tb_Cre_WorkFlow_TypeEvent", new[] { "Cre_CreWorkFlowTypeId_FK" });
            DropIndex("dbo.Tb_Cre_WorkFlow_Event_Measurement", new[] { "Cre_WorkFlowMeasurementId_FK" });
            DropIndex("dbo.Tb_Cre_WorkFlow_Event_Measurement", new[] { "Cre_CreWorkFlowTypeEventId_FK" });
            DropIndex("dbo.Tb_Cre_WorkFlow_Measurement", new[] { "Cre_CreWorkFlowTypeId_FK" });
            DropIndex("dbo.Tb_Cre_WorkFlow_Type", new[] { "Cat_CompanyId_FK", "Code" });
            DropTable("dbo.Tb_Cre_WorkFlow_TypeEvent");
            DropTable("dbo.Tb_Cre_WorkFlow_Event_Measurement");
            DropTable("dbo.Tb_Cre_WorkFlow_Measurement");
            DropTable("dbo.Tb_Cre_WorkFlow_Type");
        }
    }
}
