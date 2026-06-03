namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class JSM_UPDATE_TABLE : DbMigration
    {
        public override void Up()
        {
            DropIndex("dbo.Tb_ANP_ApprovalNewProducts_Process", new[] { "ANP_Id" });
            DropColumn("dbo.Tb_ANP_ApprovalNewProducts_Process", "ANP_ApprovalNewProductsId_FK");
            RenameColumn(table: "dbo.Tb_ANP_ApprovalNewProducts_Process", name: "ANP_Id", newName: "ANP_ApprovalNewProductsId_FK");
            AlterColumn("dbo.Tb_ANP_ApprovalNewProducts_Process", "ANP_ApprovalNewProductsId_FK", c => c.Int(nullable: false));
            CreateIndex("dbo.Tb_ANP_ApprovalNewProducts_Process", "ANP_ApprovalNewProductsId_FK");
        }
        
        public override void Down()
        {
            DropIndex("dbo.Tb_ANP_ApprovalNewProducts_Process", new[] { "ANP_ApprovalNewProductsId_FK" });
            AlterColumn("dbo.Tb_ANP_ApprovalNewProducts_Process", "ANP_ApprovalNewProductsId_FK", c => c.Int());
            RenameColumn(table: "dbo.Tb_ANP_ApprovalNewProducts_Process", name: "ANP_ApprovalNewProductsId_FK", newName: "ANP_Id");
            AddColumn("dbo.Tb_ANP_ApprovalNewProducts_Process", "ANP_ApprovalNewProductsId_FK", c => c.Int(nullable: false));
            CreateIndex("dbo.Tb_ANP_ApprovalNewProducts_Process", "ANP_Id");
        }
    }
}
