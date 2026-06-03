namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class JSM_table_Folios_SpareParts : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Tb_Sv_Folios_SpareParts",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        FolioId_Fk = c.Int(nullable: false),
                        SaleOrderId_FK = c.Int(nullable: false),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                        Modified_User = c.Int(),
                        Modified_Date = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Tb_Sv_Folios", t => t.FolioId_Fk)
                .ForeignKey("dbo.Tb_SA_Sale", t => t.SaleOrderId_FK)
                .ForeignKey("dbo.Tb_Admin_User", t => t.Created_User)
                .Index(t => t.FolioId_Fk)
                .Index(t => t.SaleOrderId_FK)
                .Index(t => t.Created_User);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_Sv_Folios_SpareParts", "Created_User", "dbo.Tb_Admin_User");
            DropForeignKey("dbo.Tb_Sv_Folios_SpareParts", "SaleOrderId_FK", "dbo.Tb_SA_Sale");
            DropForeignKey("dbo.Tb_Sv_Folios_SpareParts", "FolioId_Fk", "dbo.Tb_Sv_Folios");
            DropIndex("dbo.Tb_Sv_Folios_SpareParts", new[] { "Created_User" });
            DropIndex("dbo.Tb_Sv_Folios_SpareParts", new[] { "SaleOrderId_FK" });
            DropIndex("dbo.Tb_Sv_Folios_SpareParts", new[] { "FolioId_Fk" });
            DropTable("dbo.Tb_Sv_Folios_SpareParts");
        }
    }
}
