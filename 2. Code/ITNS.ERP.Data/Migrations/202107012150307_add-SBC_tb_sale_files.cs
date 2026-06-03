namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class addSBC_tb_sale_files : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Tb_SA_SaleFiles",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        SA_SaleId_FK = c.Int(nullable: false),
                        Name = c.String(nullable: false),
                        Comments = c.String(),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                        Modified_User = c.Int(),
                        Modified_Date = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Tb_SA_Sale", t => t.SA_SaleId_FK)
                .Index(t => t.SA_SaleId_FK);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_SA_SaleFiles", "SA_SaleId_FK", "dbo.Tb_SA_Sale");
            DropIndex("dbo.Tb_SA_SaleFiles", new[] { "SA_SaleId_FK" });
            DropTable("dbo.Tb_SA_SaleFiles");
        }
    }
}
