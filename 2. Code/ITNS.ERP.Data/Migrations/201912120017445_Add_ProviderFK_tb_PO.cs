namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class Add_ProviderFK_tb_PO : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_PO_PurchaseOrder", "Cat_Prodvider_CBId_FK", c => c.Int());
            CreateIndex("dbo.Tb_PO_PurchaseOrder", "Cat_Prodvider_CBId_FK");
            AddForeignKey("dbo.Tb_PO_PurchaseOrder", "Cat_Prodvider_CBId_FK", "dbo.Tb_Cat_Provider", "Id");
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_PO_PurchaseOrder", "Cat_Prodvider_CBId_FK", "dbo.Tb_Cat_Provider");
            DropIndex("dbo.Tb_PO_PurchaseOrder", new[] { "Cat_Prodvider_CBId_FK" });
            DropColumn("dbo.Tb_PO_PurchaseOrder", "Cat_Prodvider_CBId_FK");
        }
    }
}
