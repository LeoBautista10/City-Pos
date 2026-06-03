namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class SellerInInvoice : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_CFDI_Invoice", "Cat_SellerId_FK", c => c.Int());
            CreateIndex("dbo.Tb_CFDI_Invoice", "Cat_SellerId_FK");
            AddForeignKey("dbo.Tb_CFDI_Invoice", "Cat_SellerId_FK", "dbo.Tb_Admin_User", "Id");
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_CFDI_Invoice", "Cat_SellerId_FK", "dbo.Tb_Admin_User");
            DropIndex("dbo.Tb_CFDI_Invoice", new[] { "Cat_SellerId_FK" });
            DropColumn("dbo.Tb_CFDI_Invoice", "Cat_SellerId_FK");
        }
    }
}
