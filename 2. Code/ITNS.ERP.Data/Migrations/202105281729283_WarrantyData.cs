namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class WarrantyData : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_PP_Invoice", "Cat_WCurrencyId_FK", c => c.Int());
            AddColumn("dbo.Tb_PP_Invoice", "WarrantyPaid", c => c.Decimal(precision: 18, scale: 2));
            AddColumn("dbo.Tb_PP_Invoice", "WarrantyERate", c => c.Decimal(precision: 18, scale: 2));
            CreateIndex("dbo.Tb_PP_Invoice", "Cat_WCurrencyId_FK");
            AddForeignKey("dbo.Tb_PP_Invoice", "Cat_WCurrencyId_FK", "dbo.Tb_Cat_Currency", "Id");
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_PP_Invoice", "Cat_WCurrencyId_FK", "dbo.Tb_Cat_Currency");
            DropIndex("dbo.Tb_PP_Invoice", new[] { "Cat_WCurrencyId_FK" });
            DropColumn("dbo.Tb_PP_Invoice", "WarrantyERate");
            DropColumn("dbo.Tb_PP_Invoice", "WarrantyPaid");
            DropColumn("dbo.Tb_PP_Invoice", "Cat_WCurrencyId_FK");
        }
    }
}
