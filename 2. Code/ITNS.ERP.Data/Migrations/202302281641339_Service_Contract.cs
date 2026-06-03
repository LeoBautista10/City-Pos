namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class Service_Contract : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Tb_Sv_Contract",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        NoContract = c.String(nullable: false, maxLength: 200),
                        StartDate = c.DateTime(nullable: false),
                        EndDate = c.DateTime(),
                        PreventiveVisits = c.Int(nullable: false),
                        CorrectVisits = c.Int(nullable: false),
                        TypeContractId_FK = c.Int(nullable: false),
                        CustomerId_FK = c.Int(nullable: false),
                        WarehouseLotItemId_FK = c.Int(nullable: false),
                        Companyd_FK = c.Int(nullable: false),
                        ContractStatusId_FK = c.Int(nullable: false),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                        Modified_User = c.Int(),
                        Modified_Date = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Tb_Cat_Company", t => t.Companyd_FK)
                .ForeignKey("dbo.Tb_Sys_ContractStatus", t => t.ContractStatusId_FK)
                .ForeignKey("dbo.Tb_Cat_Customer", t => t.CustomerId_FK)
                .ForeignKey("dbo.Tb_Cat_TypeContract", t => t.TypeContractId_FK)
                .ForeignKey("dbo.Tb_WHS_Warehouse_LotItem", t => t.WarehouseLotItemId_FK)
                .Index(t => t.TypeContractId_FK)
                .Index(t => t.CustomerId_FK)
                .Index(t => t.WarehouseLotItemId_FK)
                .Index(t => t.Companyd_FK)
                .Index(t => t.ContractStatusId_FK);
            
            CreateTable(
                "dbo.Tb_Sv_Contract_Contact",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        ContractId_FK = c.Int(nullable: false),
                        Phone = c.String(nullable: false),
                        Name = c.String(nullable: false),
                        Emails = c.String(nullable: false),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                        Modified_User = c.Int(),
                        Modified_Date = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Tb_Sv_Contract", t => t.ContractId_FK)
                .Index(t => t.ContractId_FK);
            
            CreateTable(
                "dbo.Tb_Sv_Contract_File",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        ContractId_FK = c.Int(nullable: false),
                        Name = c.String(nullable: false),
                        Comment = c.String(nullable: false),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                        Modified_User = c.Int(),
                        Modified_Date = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Tb_Sv_Contract", t => t.ContractId_FK)
                .Index(t => t.ContractId_FK);
            
            CreateTable(
                "dbo.Tb_Sv_Contract_Notification",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        ContractId_FK = c.Int(nullable: false),
                        Subject = c.String(nullable: false),
                        Body = c.String(nullable: false),
                        Emails = c.String(nullable: false),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                        Modified_User = c.Int(),
                        Modified_Date = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Tb_Sv_Contract", t => t.ContractId_FK)
                .Index(t => t.ContractId_FK);
            
            CreateTable(
                "dbo.Tb_Sys_ContractStatus",
                c => new
                    {
                        Id = c.Int(nullable: false),
                        Name = c.String(nullable: false, maxLength: 120),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                    })
                .PrimaryKey(t => t.Id);
            
            CreateTable(
                "dbo.Tb_Cat_TypeContract",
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
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_Sv_Contract", "WarehouseLotItemId_FK", "dbo.Tb_WHS_Warehouse_LotItem");
            DropForeignKey("dbo.Tb_Sv_Contract", "TypeContractId_FK", "dbo.Tb_Cat_TypeContract");
            DropForeignKey("dbo.Tb_Cat_TypeContract", "Cat_CompanyId_FK", "dbo.Tb_Cat_Company");
            DropForeignKey("dbo.Tb_Sv_Contract", "CustomerId_FK", "dbo.Tb_Cat_Customer");
            DropForeignKey("dbo.Tb_Sv_Contract", "ContractStatusId_FK", "dbo.Tb_Sys_ContractStatus");
            DropForeignKey("dbo.Tb_Sv_Contract_Notification", "ContractId_FK", "dbo.Tb_Sv_Contract");
            DropForeignKey("dbo.Tb_Sv_Contract_File", "ContractId_FK", "dbo.Tb_Sv_Contract");
            DropForeignKey("dbo.Tb_Sv_Contract_Contact", "ContractId_FK", "dbo.Tb_Sv_Contract");
            DropForeignKey("dbo.Tb_Sv_Contract", "Companyd_FK", "dbo.Tb_Cat_Company");
            DropIndex("dbo.Tb_Cat_TypeContract", new[] { "Cat_CompanyId_FK", "Code" });
            DropIndex("dbo.Tb_Sv_Contract_Notification", new[] { "ContractId_FK" });
            DropIndex("dbo.Tb_Sv_Contract_File", new[] { "ContractId_FK" });
            DropIndex("dbo.Tb_Sv_Contract_Contact", new[] { "ContractId_FK" });
            DropIndex("dbo.Tb_Sv_Contract", new[] { "ContractStatusId_FK" });
            DropIndex("dbo.Tb_Sv_Contract", new[] { "Companyd_FK" });
            DropIndex("dbo.Tb_Sv_Contract", new[] { "WarehouseLotItemId_FK" });
            DropIndex("dbo.Tb_Sv_Contract", new[] { "CustomerId_FK" });
            DropIndex("dbo.Tb_Sv_Contract", new[] { "TypeContractId_FK" });
            DropTable("dbo.Tb_Cat_TypeContract");
            DropTable("dbo.Tb_Sys_ContractStatus");
            DropTable("dbo.Tb_Sv_Contract_Notification");
            DropTable("dbo.Tb_Sv_Contract_File");
            DropTable("dbo.Tb_Sv_Contract_Contact");
            DropTable("dbo.Tb_Sv_Contract");
        }
    }
}
