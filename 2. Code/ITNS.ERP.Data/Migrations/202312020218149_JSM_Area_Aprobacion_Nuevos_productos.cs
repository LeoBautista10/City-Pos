namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class JSM_Area_Aprobacion_Nuevos_productos : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Tb_ANP_ApprovalNewProducts_Materials",
                c => new
                    {
                        ANP_ApprovalNewProductsId_FK = c.Int(nullable: false),
                        ArticleId_FK = c.Int(nullable: false),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                        Modified_User = c.Int(),
                        Modified_Date = c.DateTime(),
                    })
                .PrimaryKey(t => new { t.ANP_ApprovalNewProductsId_FK, t.ArticleId_FK })
                .ForeignKey("dbo.Tb_ANP_ApprovalNewProducts", t => t.ANP_ApprovalNewProductsId_FK)
                .ForeignKey("dbo.Tb_Cat_Article", t => t.ArticleId_FK)
                .Index(t => t.ANP_ApprovalNewProductsId_FK)
                .Index(t => t.ArticleId_FK);
            
            CreateTable(
                "dbo.Tb_ANP_ApprovalNewProducts",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Folio = c.Int(nullable: false),
                        SampleId_FK = c.Int(nullable: false),
                        Cat_CustomerId_FK = c.Int(nullable: false),
                        PartNumber = c.String(maxLength: 300),
                        Sys_ANPStausId_FK = c.Int(nullable: false),
                        Cat_TypeDocuemntApprovalId_FK = c.Int(nullable: false),
                        DateApproval = c.DateTime(nullable: false),
                        ProjectManager = c.String(nullable: false),
                        Observation = c.String(maxLength: 300),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                        Modified_User = c.Int(),
                        Modified_Date = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Tb_Sys_ANPStatus", t => t.Sys_ANPStausId_FK)
                .ForeignKey("dbo.Tb_Cat_Customer", t => t.Cat_CustomerId_FK)
                .ForeignKey("dbo.Tb_Sam_SampleApplication", t => t.SampleId_FK)
                .ForeignKey("dbo.Tb_Cat_TypeDocumentApproval", t => t.Cat_TypeDocuemntApprovalId_FK)
                .ForeignKey("dbo.Tb_Admin_User", t => t.Created_User)
                .Index(t => t.SampleId_FK)
                .Index(t => t.Cat_CustomerId_FK)
                .Index(t => t.Sys_ANPStausId_FK)
                .Index(t => t.Cat_TypeDocuemntApprovalId_FK)
                .Index(t => t.Created_User);
            
            CreateTable(
                "dbo.Tb_ANP_ApprovalNewProducts_Engineering",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        ANP_ApprovalNewProductsId_FK = c.Int(nullable: false),
                        FolioTooling = c.String(nullable: false),
                        Observation = c.String(maxLength: 300),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                        Modified_User = c.Int(),
                        Modified_Date = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Tb_ANP_ApprovalNewProducts", t => t.ANP_ApprovalNewProductsId_FK)
                .Index(t => t.ANP_ApprovalNewProductsId_FK);
            
            CreateTable(
                "dbo.Tb_ANP_ApprovalNewProducts_File",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        ANP_ApprovalNewProductsId_FK = c.Int(nullable: false),
                        Department = c.Int(nullable: false),
                        Name = c.String(nullable: false, maxLength: 120),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                        Modified_User = c.Int(),
                        Modified_Date = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Tb_ANP_ApprovalNewProducts", t => t.ANP_ApprovalNewProductsId_FK)
                .Index(t => t.ANP_ApprovalNewProductsId_FK);
            
            CreateTable(
                "dbo.Tb_ANP_ApprovalNewProducts_Log",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        ANP_ApprovalNewProductsId_FK = c.Int(nullable: false),
                        Sys_ANPStausId_FK = c.Int(nullable: false),
                        Hours = c.Int(nullable: false),
                        CauseRejectionId_FK = c.Int(),
                        DepartmentReject = c.String(maxLength: 30),
                        Observation = c.String(maxLength: 250),
                        DepartmentReturn = c.String(maxLength: 30),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Tb_ANP_ApprovalNewProducts", t => t.ANP_ApprovalNewProductsId_FK)
                .ForeignKey("dbo.Tb_Sys_ANPStatus", t => t.Sys_ANPStausId_FK)
                .ForeignKey("dbo.Tb_Cat_Reason", t => t.CauseRejectionId_FK)
                .ForeignKey("dbo.Tb_Admin_User", t => t.Created_User)
                .Index(t => t.ANP_ApprovalNewProductsId_FK)
                .Index(t => t.Sys_ANPStausId_FK)
                .Index(t => t.CauseRejectionId_FK)
                .Index(t => t.Created_User);
            
            CreateTable(
                "dbo.Tb_Sys_ANPStatus",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Name = c.String(nullable: false, maxLength: 120),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                        Modified_User = c.Int(),
                        Modified_Date = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id);
            
            CreateTable(
                "dbo.Tb_ANP_ApprovalNewProducts_Planning_Machines",
                c => new
                    {
                        ANP_PlanningId_FK = c.Int(nullable: false),
                        MachineId_FK = c.Int(nullable: false),
                        Location = c.String(),
                        Order = c.Int(),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                        Modified_User = c.Int(),
                        Modified_Date = c.DateTime(),
                    })
                .PrimaryKey(t => new { t.ANP_PlanningId_FK, t.MachineId_FK })
                .ForeignKey("dbo.Tb_ANP_ApprovalNewProducts_Planning", t => t.ANP_PlanningId_FK)
                .ForeignKey("dbo.Tb_Cat_Machine", t => t.MachineId_FK)
                .Index(t => t.ANP_PlanningId_FK)
                .Index(t => t.MachineId_FK);
            
            CreateTable(
                "dbo.Tb_ANP_ApprovalNewProducts_Planning",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        ANP_ApprovalNewProductsId_FK = c.Int(nullable: false),
                        DateScheduled = c.DateTime(nullable: false),
                        Observation = c.String(maxLength: 300),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                        Modified_User = c.Int(),
                        Modified_Date = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Tb_ANP_ApprovalNewProducts", t => t.ANP_ApprovalNewProductsId_FK)
                .Index(t => t.ANP_ApprovalNewProductsId_FK);
            
            CreateTable(
                "dbo.Tb_Cat_TypeDocumentApproval",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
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
                .Index(t => new { t.Cat_CompanyId_FK, t.Code }, unique: true);
            
            CreateTable(
                "dbo.Tb_ANP_ApprovalNewProducts_Production",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        ANP_ApprovalNewProductsId_FK = c.Int(nullable: false),
                        Production_Drawing = c.Boolean(nullable: false),
                        Produiction_Suaje = c.Boolean(nullable: false),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                        Modified_User = c.Int(),
                        Modified_Date = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Tb_ANP_ApprovalNewProducts", t => t.ANP_ApprovalNewProductsId_FK)
                .Index(t => t.ANP_ApprovalNewProductsId_FK);
            
            CreateTable(
                "dbo.Tb_ANP_ApprovalNewProducts_Quality",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        ANP_ApprovalNewProductsId_FK = c.Int(nullable: false),
                        FolioRelease = c.String(nullable: false),
                        SpecialInidication = c.Boolean(nullable: false),
                        PPAP = c.Boolean(nullable: false),
                        Observation = c.String(maxLength: 300),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                        Modified_User = c.Int(),
                        Modified_Date = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Tb_ANP_ApprovalNewProducts", t => t.ANP_ApprovalNewProductsId_FK)
                .Index(t => t.ANP_ApprovalNewProductsId_FK);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_ANP_ApprovalNewProducts_Materials", "ArticleId_FK", "dbo.Tb_Cat_Article");
            DropForeignKey("dbo.Tb_ANP_ApprovalNewProducts_Materials", "ANP_ApprovalNewProductsId_FK", "dbo.Tb_ANP_ApprovalNewProducts");
            DropForeignKey("dbo.Tb_ANP_ApprovalNewProducts", "Created_User", "dbo.Tb_Admin_User");
            DropForeignKey("dbo.Tb_ANP_ApprovalNewProducts", "Cat_TypeDocuemntApprovalId_FK", "dbo.Tb_Cat_TypeDocumentApproval");
            DropForeignKey("dbo.Tb_ANP_ApprovalNewProducts", "SampleId_FK", "dbo.Tb_Sam_SampleApplication");
            DropForeignKey("dbo.Tb_ANP_ApprovalNewProducts", "Cat_CustomerId_FK", "dbo.Tb_Cat_Customer");
            DropForeignKey("dbo.Tb_ANP_ApprovalNewProducts", "Sys_ANPStausId_FK", "dbo.Tb_Sys_ANPStatus");
            DropForeignKey("dbo.Tb_ANP_ApprovalNewProducts_Quality", "ANP_ApprovalNewProductsId_FK", "dbo.Tb_ANP_ApprovalNewProducts");
            DropForeignKey("dbo.Tb_ANP_ApprovalNewProducts_Production", "ANP_ApprovalNewProductsId_FK", "dbo.Tb_ANP_ApprovalNewProducts");
            DropForeignKey("dbo.Tb_ANP_ApprovalNewProducts_Log", "Created_User", "dbo.Tb_Admin_User");
            DropForeignKey("dbo.Tb_ANP_ApprovalNewProducts_Log", "CauseRejectionId_FK", "dbo.Tb_Cat_Reason");
            DropForeignKey("dbo.Tb_Cat_TypeDocumentApproval", "Cat_CompanyId_FK", "dbo.Tb_Cat_Company");
            DropForeignKey("dbo.Tb_ANP_ApprovalNewProducts_Planning_Machines", "MachineId_FK", "dbo.Tb_Cat_Machine");
            DropForeignKey("dbo.Tb_ANP_ApprovalNewProducts_Planning_Machines", "ANP_PlanningId_FK", "dbo.Tb_ANP_ApprovalNewProducts_Planning");
            DropForeignKey("dbo.Tb_ANP_ApprovalNewProducts_Planning", "ANP_ApprovalNewProductsId_FK", "dbo.Tb_ANP_ApprovalNewProducts");
            DropForeignKey("dbo.Tb_ANP_ApprovalNewProducts_Log", "Sys_ANPStausId_FK", "dbo.Tb_Sys_ANPStatus");
            DropForeignKey("dbo.Tb_ANP_ApprovalNewProducts_Log", "ANP_ApprovalNewProductsId_FK", "dbo.Tb_ANP_ApprovalNewProducts");
            DropForeignKey("dbo.Tb_ANP_ApprovalNewProducts_File", "ANP_ApprovalNewProductsId_FK", "dbo.Tb_ANP_ApprovalNewProducts");
            DropForeignKey("dbo.Tb_ANP_ApprovalNewProducts_Engineering", "ANP_ApprovalNewProductsId_FK", "dbo.Tb_ANP_ApprovalNewProducts");
            DropIndex("dbo.Tb_ANP_ApprovalNewProducts_Quality", new[] { "ANP_ApprovalNewProductsId_FK" });
            DropIndex("dbo.Tb_ANP_ApprovalNewProducts_Production", new[] { "ANP_ApprovalNewProductsId_FK" });
            DropIndex("dbo.Tb_Cat_TypeDocumentApproval", new[] { "Cat_CompanyId_FK", "Code" });
            DropIndex("dbo.Tb_ANP_ApprovalNewProducts_Planning", new[] { "ANP_ApprovalNewProductsId_FK" });
            DropIndex("dbo.Tb_ANP_ApprovalNewProducts_Planning_Machines", new[] { "MachineId_FK" });
            DropIndex("dbo.Tb_ANP_ApprovalNewProducts_Planning_Machines", new[] { "ANP_PlanningId_FK" });
            DropIndex("dbo.Tb_ANP_ApprovalNewProducts_Log", new[] { "Created_User" });
            DropIndex("dbo.Tb_ANP_ApprovalNewProducts_Log", new[] { "CauseRejectionId_FK" });
            DropIndex("dbo.Tb_ANP_ApprovalNewProducts_Log", new[] { "Sys_ANPStausId_FK" });
            DropIndex("dbo.Tb_ANP_ApprovalNewProducts_Log", new[] { "ANP_ApprovalNewProductsId_FK" });
            DropIndex("dbo.Tb_ANP_ApprovalNewProducts_File", new[] { "ANP_ApprovalNewProductsId_FK" });
            DropIndex("dbo.Tb_ANP_ApprovalNewProducts_Engineering", new[] { "ANP_ApprovalNewProductsId_FK" });
            DropIndex("dbo.Tb_ANP_ApprovalNewProducts", new[] { "Created_User" });
            DropIndex("dbo.Tb_ANP_ApprovalNewProducts", new[] { "Cat_TypeDocuemntApprovalId_FK" });
            DropIndex("dbo.Tb_ANP_ApprovalNewProducts", new[] { "Sys_ANPStausId_FK" });
            DropIndex("dbo.Tb_ANP_ApprovalNewProducts", new[] { "Cat_CustomerId_FK" });
            DropIndex("dbo.Tb_ANP_ApprovalNewProducts", new[] { "SampleId_FK" });
            DropIndex("dbo.Tb_ANP_ApprovalNewProducts_Materials", new[] { "ArticleId_FK" });
            DropIndex("dbo.Tb_ANP_ApprovalNewProducts_Materials", new[] { "ANP_ApprovalNewProductsId_FK" });
            DropTable("dbo.Tb_ANP_ApprovalNewProducts_Quality");
            DropTable("dbo.Tb_ANP_ApprovalNewProducts_Production");
            DropTable("dbo.Tb_Cat_TypeDocumentApproval");
            DropTable("dbo.Tb_ANP_ApprovalNewProducts_Planning");
            DropTable("dbo.Tb_ANP_ApprovalNewProducts_Planning_Machines");
            DropTable("dbo.Tb_Sys_ANPStatus");
            DropTable("dbo.Tb_ANP_ApprovalNewProducts_Log");
            DropTable("dbo.Tb_ANP_ApprovalNewProducts_File");
            DropTable("dbo.Tb_ANP_ApprovalNewProducts_Engineering");
            DropTable("dbo.Tb_ANP_ApprovalNewProducts");
            DropTable("dbo.Tb_ANP_ApprovalNewProducts_Materials");
        }
    }
}
