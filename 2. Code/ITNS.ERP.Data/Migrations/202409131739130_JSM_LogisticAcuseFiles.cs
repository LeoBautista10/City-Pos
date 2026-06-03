namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class JSM_LogisticAcuseFiles : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Tb_SA_LogisticAcuseFiles",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        SA_SaleItemId_FK = c.Int(nullable: false),
                        FileName = c.String(nullable: false, maxLength: 250),
                        Comments = c.String(maxLength: 250),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                        Modified_User = c.Int(),
                        Modified_Date = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Tb_SA_SaleItem", t => t.SA_SaleItemId_FK)
                .ForeignKey("dbo.Tb_Admin_User", t => t.Created_User)
                .Index(t => t.SA_SaleItemId_FK)
                .Index(t => t.Created_User);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_SA_LogisticAcuseFiles", "Created_User", "dbo.Tb_Admin_User");
            DropForeignKey("dbo.Tb_SA_LogisticAcuseFiles", "SA_SaleItemId_FK", "dbo.Tb_SA_SaleItem");
            DropIndex("dbo.Tb_SA_LogisticAcuseFiles", new[] { "Created_User" });
            DropIndex("dbo.Tb_SA_LogisticAcuseFiles", new[] { "SA_SaleItemId_FK" });
            DropTable("dbo.Tb_SA_LogisticAcuseFiles");
        }
    }
}
