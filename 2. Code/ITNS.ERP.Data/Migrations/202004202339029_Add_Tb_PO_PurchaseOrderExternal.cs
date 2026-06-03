namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class Add_Tb_PO_PurchaseOrderExternal : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Tb_PO_PurchaseOrderExternal",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Folio = c.Int(nullable: false),
                        FolioOriginal = c.String(nullable: false, maxLength: 15),
                        Importation = c.Boolean(nullable: false),
                        Truck = c.Boolean(nullable: false),
                        Seller = c.String(nullable: false, maxLength: 120),
                        Used = c.Boolean(nullable: false),
                        Cat_CompanyId_FK = c.Int(nullable: false),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                        Modified_User = c.Int(),
                        Modified_Date = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Tb_Cat_Company", t => t.Cat_CompanyId_FK)
                .ForeignKey("dbo.Tb_Admin_User", t => t.Created_User)
                .Index(t => new { t.Cat_CompanyId_FK, t.Folio })
                .Index(t => t.Created_User);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_PO_PurchaseOrderExternal", "Created_User", "dbo.Tb_Admin_User");
            DropForeignKey("dbo.Tb_PO_PurchaseOrderExternal", "Cat_CompanyId_FK", "dbo.Tb_Cat_Company");
            DropIndex("dbo.Tb_PO_PurchaseOrderExternal", new[] { "Created_User" });
            DropIndex("dbo.Tb_PO_PurchaseOrderExternal", new[] { "Cat_CompanyId_FK", "Folio" });
            DropTable("dbo.Tb_PO_PurchaseOrderExternal");
        }
    }
}
