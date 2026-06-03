namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class JSM_Cat_Folios : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Tb_Sv_Folios",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Full_Name = c.String(nullable: false, maxLength: 300),
                        Phone = c.String(nullable: false),
                        Full_NameCustomer = c.String(nullable: false, maxLength: 300),
                        ContractId_FK = c.Int(),
                        Comment = c.String(),
                        ChannelId_FK = c.Int(nullable: false),
                        Type_ServiceId_FK = c.Int(nullable: false),
                        Initial_Diagnostic = c.String(),
                        CompanyId_FK = c.Int(nullable: false),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                        Modified_User = c.Int(),
                        Modified_Date = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Tb_Cat_Channel", t => t.ChannelId_FK)
                .ForeignKey("dbo.Tb_Cat_Company", t => t.CompanyId_FK)
                .ForeignKey("dbo.Tb_Sv_Contract", t => t.ContractId_FK)
                .ForeignKey("dbo.Tb_Cat_TypeServices", t => t.Type_ServiceId_FK)
                .Index(t => t.ContractId_FK)
                .Index(t => t.ChannelId_FK)
                .Index(t => t.Type_ServiceId_FK)
                .Index(t => t.CompanyId_FK);
            
            CreateTable(
                "dbo.Tb_Cat_Channel",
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
                "dbo.Tb_Sv_Folios_Comments",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        FolioId_FK = c.Int(nullable: false),
                        Date = c.DateTime(nullable: false),
                        UserId_Fk = c.Int(nullable: false),
                        Comment = c.String(nullable: false),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                        Modified_User = c.Int(),
                        Modified_Date = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Tb_Sv_Folios", t => t.FolioId_FK)
                .ForeignKey("dbo.Tb_Admin_User", t => t.UserId_Fk)
                .Index(t => t.FolioId_FK)
                .Index(t => t.UserId_Fk);
            
            CreateTable(
                "dbo.Tb_Sv_Folios_File",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        FolioId_FK = c.Int(nullable: false),
                        Name = c.String(nullable: false, maxLength: 300),
                        URL = c.String(nullable: false),
                        Active = c.Boolean(nullable: false),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                        Modified_User = c.Int(),
                        Modified_Date = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Tb_Sv_Folios", t => t.FolioId_FK)
                .Index(t => t.FolioId_FK);
            
            CreateTable(
                "dbo.Tb_Cat_TypeServices",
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
            DropForeignKey("dbo.Tb_Sv_Folios", "Type_ServiceId_FK", "dbo.Tb_Cat_TypeServices");
            DropForeignKey("dbo.Tb_Cat_TypeServices", "Cat_CompanyId_FK", "dbo.Tb_Cat_Company");
            DropForeignKey("dbo.Tb_Sv_Folios_File", "FolioId_FK", "dbo.Tb_Sv_Folios");
            DropForeignKey("dbo.Tb_Sv_Folios_Comments", "UserId_Fk", "dbo.Tb_Admin_User");
            DropForeignKey("dbo.Tb_Sv_Folios_Comments", "FolioId_FK", "dbo.Tb_Sv_Folios");
            DropForeignKey("dbo.Tb_Sv_Folios", "ContractId_FK", "dbo.Tb_Sv_Contract");
            DropForeignKey("dbo.Tb_Sv_Folios", "CompanyId_FK", "dbo.Tb_Cat_Company");
            DropForeignKey("dbo.Tb_Sv_Folios", "ChannelId_FK", "dbo.Tb_Cat_Channel");
            DropForeignKey("dbo.Tb_Cat_Channel", "Cat_CompanyId_FK", "dbo.Tb_Cat_Company");
            DropIndex("dbo.Tb_Cat_TypeServices", new[] { "Cat_CompanyId_FK", "Code" });
            DropIndex("dbo.Tb_Sv_Folios_File", new[] { "FolioId_FK" });
            DropIndex("dbo.Tb_Sv_Folios_Comments", new[] { "UserId_Fk" });
            DropIndex("dbo.Tb_Sv_Folios_Comments", new[] { "FolioId_FK" });
            DropIndex("dbo.Tb_Cat_Channel", new[] { "Cat_CompanyId_FK", "Code" });
            DropIndex("dbo.Tb_Sv_Folios", new[] { "CompanyId_FK" });
            DropIndex("dbo.Tb_Sv_Folios", new[] { "Type_ServiceId_FK" });
            DropIndex("dbo.Tb_Sv_Folios", new[] { "ChannelId_FK" });
            DropIndex("dbo.Tb_Sv_Folios", new[] { "ContractId_FK" });
            DropTable("dbo.Tb_Cat_TypeServices");
            DropTable("dbo.Tb_Sv_Folios_File");
            DropTable("dbo.Tb_Sv_Folios_Comments");
            DropTable("dbo.Tb_Cat_Channel");
            DropTable("dbo.Tb_Sv_Folios");
        }
    }
}
