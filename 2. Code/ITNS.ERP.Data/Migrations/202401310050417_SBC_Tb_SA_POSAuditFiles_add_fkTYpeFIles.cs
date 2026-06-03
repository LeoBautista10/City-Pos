namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class SBC_Tb_SA_POSAuditFiles_add_fkTYpeFIles : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_SA_POSAuditFiles", "Cat_RetailTypeFileId_FK", c => c.Int(nullable: false, defaultValue:1));
            CreateIndex("dbo.Tb_SA_POSAuditFiles", "Cat_RetailTypeFileId_FK");
            AddForeignKey("dbo.Tb_SA_POSAuditFiles", "Cat_RetailTypeFileId_FK", "dbo.Tb_Cat_RetailTypeFiles", "Id");
            DropColumn("dbo.Tb_SA_POSAuditFiles", "TypeFile");
        }
        
        public override void Down()
        {
            AddColumn("dbo.Tb_SA_POSAuditFiles", "TypeFile", c => c.Int(nullable: false));
            DropForeignKey("dbo.Tb_SA_POSAuditFiles", "Cat_RetailTypeFileId_FK", "dbo.Tb_Cat_RetailTypeFiles");
            DropIndex("dbo.Tb_SA_POSAuditFiles", new[] { "Cat_RetailTypeFileId_FK" });
            DropColumn("dbo.Tb_SA_POSAuditFiles", "Cat_RetailTypeFileId_FK");
        }
    }
}
