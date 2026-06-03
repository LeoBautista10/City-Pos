namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class ERGCompania_Parametros : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Tb_Cat_CompanySystemAlteration",
                c => new
                    {
                        Cat_CompanyId_FK = c.Int(nullable: false),
                        AutogenerateFolio_Customer = c.Boolean(nullable: false),
                        FolioCustomer = c.Int(),
                        AutogenerateFolio_Provider = c.Boolean(nullable: false),
                        FolioProvider = c.Int(),
                        SaleProject = c.Boolean(nullable: false),
                        ReceptionWithInvoice = c.Boolean(nullable: false),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                        Modified_User = c.Int(),
                        Modified_Date = c.DateTime(),
                    })
                .PrimaryKey(t => t.Cat_CompanyId_FK)
                .ForeignKey("dbo.Tb_Cat_Company", t => t.Cat_CompanyId_FK)
                .Index(t => t.Cat_CompanyId_FK);
            
            AddColumn("dbo.Tb_Cat_Company", "FolioImmex", c => c.String(nullable: false, maxLength: 120));
            CreateIndex("dbo.Tb_Admin_VideoTutorials", "Code", unique: true);
            DropColumn("dbo.Tb_Cat_CompanyStartFolio", "AutogenerateFolio_Customer");
            DropColumn("dbo.Tb_Cat_CompanyStartFolio", "FolioCustomer");
            DropColumn("dbo.Tb_Cat_CompanyStartFolio", "AutogenerateFolio_Provider");
            DropColumn("dbo.Tb_Cat_CompanyStartFolio", "FolioProvider");
            DropColumn("dbo.Tb_Cat_CompanyStartFolio", "FolioImmex");
        }
        
        public override void Down()
        {
            AddColumn("dbo.Tb_Cat_CompanyStartFolio", "FolioImmex", c => c.String());
            AddColumn("dbo.Tb_Cat_CompanyStartFolio", "FolioProvider", c => c.Int());
            AddColumn("dbo.Tb_Cat_CompanyStartFolio", "AutogenerateFolio_Provider", c => c.Boolean(nullable: false));
            AddColumn("dbo.Tb_Cat_CompanyStartFolio", "FolioCustomer", c => c.Int());
            AddColumn("dbo.Tb_Cat_CompanyStartFolio", "AutogenerateFolio_Customer", c => c.Boolean(nullable: false));
            DropForeignKey("dbo.Tb_Cat_CompanySystemAlteration", "Cat_CompanyId_FK", "dbo.Tb_Cat_Company");
            DropIndex("dbo.Tb_Admin_VideoTutorials", new[] { "Code" });
            DropIndex("dbo.Tb_Cat_CompanySystemAlteration", new[] { "Cat_CompanyId_FK" });
            DropColumn("dbo.Tb_Cat_Company", "FolioImmex");
            DropTable("dbo.Tb_Cat_CompanySystemAlteration");
        }
    }
}
