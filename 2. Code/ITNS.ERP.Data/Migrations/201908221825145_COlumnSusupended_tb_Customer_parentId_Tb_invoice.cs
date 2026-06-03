namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class COlumnSusupended_tb_Customer_parentId_Tb_invoice : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_Cat_Customer", "Suspended", c => c.Boolean(nullable: false));
            AddColumn("dbo.Tb_CFDI_Invoice", "ParentId", c => c.Int());
            CreateIndex("dbo.Tb_CFDI_Invoice", "ParentId");
            AddForeignKey("dbo.Tb_CFDI_Invoice", "ParentId", "dbo.Tb_CFDI_Invoice", "Id");
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_CFDI_Invoice", "ParentId", "dbo.Tb_CFDI_Invoice");
            DropIndex("dbo.Tb_CFDI_Invoice", new[] { "ParentId" });
            DropColumn("dbo.Tb_CFDI_Invoice", "ParentId");
            DropColumn("dbo.Tb_Cat_Customer", "Suspended");
        }
    }
}
