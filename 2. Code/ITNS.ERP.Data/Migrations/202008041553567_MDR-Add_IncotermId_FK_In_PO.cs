namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class MDRAdd_IncotermId_FK_In_PO : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_PO_PurchaseOrder", "Cat_IncotermId_FK", c => c.Int());
            CreateIndex("dbo.Tb_PO_PurchaseOrder", "Cat_IncotermId_FK");
            AddForeignKey("dbo.Tb_PO_PurchaseOrder", "Cat_IncotermId_FK", "dbo.Tb_Cat_Incoterm", "Id");
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_PO_PurchaseOrder", "Cat_IncotermId_FK", "dbo.Tb_Cat_Incoterm");
            DropIndex("dbo.Tb_PO_PurchaseOrder", new[] { "Cat_IncotermId_FK" });
            DropColumn("dbo.Tb_PO_PurchaseOrder", "Cat_IncotermId_FK");
        }
    }
}
